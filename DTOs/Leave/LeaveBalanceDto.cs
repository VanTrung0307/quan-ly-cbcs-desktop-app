namespace QuanLyCBCS.DTOs.Leave;

internal sealed class LeaveBalanceDto
{
    public int Year { get; set; }
    public int BaseAnnualDays { get; set; }
    public int SeniorityBonusDays { get; set; }
    public int TotalAnnualDays { get; set; }
    public int UsedAnnualDays { get; set; }
    public int PendingAnnualDays { get; set; }
    public int RemainingAnnualDays { get; set; }
    public bool IsAnnualLeaveEligible { get; set; }
}