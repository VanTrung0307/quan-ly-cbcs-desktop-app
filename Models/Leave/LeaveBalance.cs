namespace QuanLyCBCS.Models.Leave;

public class LeaveBalance
{
    public int LeaveBalanceId { get; set; }

    public int PersonnelId { get; set; }

    public virtual Personnel Personnel { get; set; } = null!;

    // Năm tính phép, ví dụ: 2026
    public int Year { get; set; }

    // Số ngày phép cơ bản:
    // Cán bộ: 15 ngày
    // Chiến sĩ Hạ sĩ: 10 ngày
    // Binh nhì, Binh nhất: 0 ngày
    public int BaseAnnualDays { get; set; }

    // Số ngày phép được cộng thêm theo thâm niên
    public int SeniorityBonusDays { get; set; }

    // Tổng số ngày phép được hưởng
    public int TotalAnnualDays { get; set; }

    // Số ngày phép năm đã sử dụng
    public int UsedAnnualDays { get; set; }

    // Số ngày phép năm còn lại
    public int RemainingAnnualDays { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? UpdatedAt { get; set; }
}