using Microsoft.EntityFrameworkCore;
using QuanLyCBCS.Data;
using QuanLyCBCS.DTOs.Leave;
using QuanLyCBCS.Models;
using QuanLyCBCS.Models.Leave;

namespace QuanLyCBCS.Services.Leave;

internal sealed class LeaveService
{
    private readonly ApplicationDbContext _db;

    public LeaveService(ApplicationDbContext db) => _db = db;

    public List<Personnel> GetPersonnel()
        => _db.Personnel.AsNoTracking()
            .Where(p => p.HoTen != null && p.HoTen != "")
            .OrderBy(p => p.HoTen)
            .ToList();

    public LeaveBalanceDto GetBalance(int personnelId, int year)
    {
        var person = _db.Personnel.AsNoTracking()
            .FirstOrDefault(p => p.PersonnelID == personnelId)
            ?? throw new InvalidOperationException("Không tìm thấy thông tin CBCS.");

        int baseDays = GetBaseAnnualDays(person);
        int seniorityDays = GetSeniorityBonus(person, year);
        int total = baseDays + seniorityDays;

        int used = _db.LeaveRequests.AsNoTracking().Where(r =>
                r.PersonnelId == personnelId && r.StartDate.Year == year &&
                r.LeaveType == "Annual" && r.Status == "Approved")
            .Sum(r => (int?)r.ChargeableDays) ?? 0;

        int pending = _db.LeaveRequests.AsNoTracking().Where(r =>
                r.PersonnelId == personnelId && r.StartDate.Year == year &&
                r.LeaveType == "Annual" &&
                (r.Status == "PendingCommander" || r.Status == "PendingAdmin" || r.Status == "Pending"))
            .Sum(r => (int?)r.ChargeableDays) ?? 0;

        return new LeaveBalanceDto
        {
            Year = year,
            BaseAnnualDays = baseDays,
            SeniorityBonusDays = seniorityDays,
            TotalAnnualDays = total,
            UsedAnnualDays = used,
            PendingAnnualDays = pending,
            RemainingAnnualDays = Math.Max(0, total - used - pending),
            IsAnnualLeaveEligible = total > 0
        };
    }

    public int CalculateWeekdays(DateTime start, DateTime end)
    {
        int count = 0;
        for (var date = start.Date; date <= end.Date; date = date.AddDays(1))
            if (date.DayOfWeek is not DayOfWeek.Saturday and not DayOfWeek.Sunday)
                count++;
        return count;
    }

    public void CreateRequest(LeaveRequestDto dto, string actorUsername)
    {
        if (dto.PersonnelId <= 0) throw new InvalidOperationException("Vui lòng chọn CBCS đề nghị nghỉ.");
        if (dto.EndDate.Date < dto.StartDate.Date) throw new InvalidOperationException("Ngày kết thúc không được trước ngày bắt đầu.");
        if (dto.StartDate.Year != dto.EndDate.Year) throw new InvalidOperationException("Một đơn nghỉ phép chỉ được đăng ký trong cùng một năm dương lịch.");
        if (string.IsNullOrWhiteSpace(dto.Reason)) throw new InvalidOperationException("Vui lòng nhập lý do nghỉ.");

        var person = _db.Personnel.FirstOrDefault(p => p.PersonnelID == dto.PersonnelId)
            ?? throw new InvalidOperationException("Không tìm thấy CBCS được chọn.");

        bool overlap = _db.LeaveRequests.Any(r => r.PersonnelId == dto.PersonnelId &&
            r.StartDate.Date <= dto.EndDate.Date && r.EndDate.Date >= dto.StartDate.Date &&
            r.Status != "Rejected" && r.Status != "Cancelled");
        if (overlap) throw new InvalidOperationException("CBCS đã có đơn nghỉ trùng với khoảng thời gian này.");

        int requestedDays = CalculateWeekdays(dto.StartDate, dto.EndDate);
        if (requestedDays <= 0) throw new InvalidOperationException("Khoảng thời gian đã chọn không có ngày làm việc (Thứ 2 đến Thứ 6).");

        int chargeableDays = 0;
        string status;
        LeaveBalanceDto? currentBalance = null;
        if (dto.LeaveType == "Annual")
        {
            int eligibleDays = GetBaseAnnualDays(person) + GetSeniorityBonus(person, dto.StartDate.Year);
            if (eligibleDays <= 0)
                throw new InvalidOperationException("CBCS này không thuộc đối tượng được hưởng phép năm theo quy tắc hiện tại.");

            currentBalance = GetBalance(dto.PersonnelId, dto.StartDate.Year);
            if (requestedDays > currentBalance.RemainingAnnualDays)
                throw new InvalidOperationException($"Số ngày phép còn có thể đăng ký là {currentBalance.RemainingAnnualDays} ngày, không đủ cho đơn này ({requestedDays} ngày).");
            chargeableDays = requestedDays;
            status = "PendingCommander";
        }
        else if (dto.LeaveType == "Reward")
        {
            status = "PendingAdmin";
        }
        else if (dto.LeaveType == "Sick")
        {
            status = "PendingAdmin";
        }
        else
        {
            throw new InvalidOperationException("Loại nghỉ không hợp lệ.");
        }

        var request = new LeaveRequest
        {
            PersonnelId = dto.PersonnelId,
            LeaveType = dto.LeaveType,
            StartDate = dto.StartDate.Date,
            EndDate = dto.EndDate.Date,
            RequestedDays = requestedDays,
            ChargeableDays = chargeableDays,
            Reason = dto.Reason.Trim(),
            Status = status,
            CreatedAt = DateTime.Now
        };

        using var transaction = _db.Database.BeginTransaction();
        if (dto.LeaveType == "Annual")
        {
            var annualBalance = _db.LeaveBalances.FirstOrDefault(x =>
                x.PersonnelId == dto.PersonnelId && x.Year == dto.StartDate.Year);
            int baseDays = GetBaseAnnualDays(person);
            int seniorityDays = GetSeniorityBonus(person, dto.StartDate.Year);
            int totalDays = baseDays + seniorityDays;
            if (annualBalance == null)
            {
                annualBalance = new LeaveBalance
                {
                    PersonnelId = dto.PersonnelId,
                    Year = dto.StartDate.Year
                };
                _db.LeaveBalances.Add(annualBalance);
            }
            annualBalance.BaseAnnualDays = baseDays;
            annualBalance.SeniorityBonusDays = seniorityDays;
            annualBalance.TotalAnnualDays = totalDays;
            annualBalance.UsedAnnualDays = currentBalance?.UsedAnnualDays ?? 0;
            annualBalance.RemainingAnnualDays = Math.Max(0, totalDays - annualBalance.UsedAnnualDays);
            annualBalance.UpdatedAt = DateTime.Now;
        }
        _db.LeaveRequests.Add(request);
        _db.SaveChanges();
        _db.LeaveApprovalHistories.Add(new LeaveApprovalHistory
        {
            LeaveRequestId = request.LeaveRequestId,
            Action = "Submitted",
            ActorUsername = string.IsNullOrWhiteSpace(actorUsername) ? "system" : actorUsername,
            Note = "Gửi đơn nghỉ phép",
            ActionAt = DateTime.Now
        });
        _db.SaveChanges();
        transaction.Commit();
    }

    private static int GetBaseAnnualDays(Personnel person)
    {
        string rank = Normalize(person.CapBacHam);
        if (person.PersonnelType == 2) return 15; // Cán bộ từ Trung sĩ trở lên theo quy tắc giao diện.
        if (rank.Contains("ha si")) return 10;
        return 0; // Binh nhì, Binh nhất không hưởng phép năm.
    }

    private static int GetSeniorityBonus(Personnel person, int year)
    {
        if (person.ThangNamVaoNganh == null) return 0;
        DateTime hireDate = person.ThangNamVaoNganh.Value.Date;
        DateTime asOf = new DateTime(year, 12, 31);
        if (hireDate > asOf) return 0;
        int fullYears = asOf.Year - hireDate.Year;
        if (hireDate.AddYears(fullYears) > asOf) fullYears--;
        return Math.Max(0, fullYears / 5);
    }

    private static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;
        string normalized = value.Trim().ToLowerInvariant()
            .Replace('ạ', 'a').Replace('á', 'a').Replace('à', 'a').Replace('ả', 'a').Replace('ã', 'a').Replace('ậ', 'a').Replace('ấ', 'a').Replace('ầ', 'a').Replace('ẩ', 'a').Replace('ẫ', 'a')
            .Replace('ẹ', 'e').Replace('é', 'e').Replace('è', 'e').Replace('ẻ', 'e').Replace('ẽ', 'e').Replace('ế', 'e').Replace('ề', 'e').Replace('ể', 'e').Replace('ễ', 'e')
            .Replace('ị', 'i').Replace('í', 'i').Replace('ì', 'i').Replace('ỉ', 'i').Replace('ĩ', 'i')
            .Replace('ọ', 'o').Replace('ó', 'o').Replace('ò', 'o').Replace('ỏ', 'o').Replace('õ', 'o').Replace('ộ', 'o').Replace('ố', 'o').Replace('ồ', 'o').Replace('ổ', 'o').Replace('ỗ', 'o')
            .Replace('ụ', 'u').Replace('ú', 'u').Replace('ù', 'u').Replace('ủ', 'u').Replace('ũ', 'u').Replace('ự', 'u').Replace('ứ', 'u').Replace('ừ', 'u').Replace('ử', 'u').Replace('ữ', 'u')
            .Replace('đ', 'd');
        return normalized;
    }
}