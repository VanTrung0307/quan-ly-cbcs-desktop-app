namespace QuanLyCBCS.Models.Leave;

public class LeaveApprovalHistory
{
    public int LeaveApprovalHistoryId { get; set; }

    public int LeaveRequestId { get; set; }

    public virtual LeaveRequest LeaveRequest { get; set; } = null!;

    // Submitted = Gửi đơn
    // Approved = Duyệt đơn
    // Rejected = Từ chối đơn
    // Cancelled = Hủy đơn
    public string Action { get; set; } = "";

    // Tài khoản thực hiện thao tác
    public string ActorUsername { get; set; } = "";

    public string? Note { get; set; }

    public DateTime ActionAt { get; set; } = DateTime.Now;
}