namespace QuanLyCBCS.DTOs.Leave;

internal sealed class LeaveRequestDto
{
    public int PersonnelId { get; set; }
    public string LeaveType { get; set; } = "Annual";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Reason { get; set; } = string.Empty;
}