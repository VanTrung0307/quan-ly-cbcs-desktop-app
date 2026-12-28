using System;
using System.Collections.Generic;

namespace QuanLyCBCS.Models.Leave;

public class LeaveRequest
{
    public int LeaveRequestId { get; set; }

    // CBCS lập đơn
    public int PersonnelId { get; set; }

    public virtual Personnel Personnel { get; set; } = null!;

    // Annual = Phép năm
    // Reward = Nghỉ thưởng
    // Sick = Nghỉ ốm
    public string LeaveType { get; set; } = "Annual";

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    // Số ngày theo khoảng thời gian đăng ký
    public int RequestedDays { get; set; }

    // Số ngày thực tế trừ vào phép năm.
    // Nghỉ ốm và nghỉ thưởng luôn bằng 0.
    public int ChargeableDays { get; set; }

    public string? Reason { get; set; }

    // PendingCommander = Chờ Chỉ huy duyệt (phép năm, bước 1)
    // PendingAdmin = Chờ Admin duyệt (nghỉ thưởng/ốm hoặc bước 2)
    // Pending = trạng thái cũ, vẫn hỗ trợ đọc dữ liệu đã có
    // Approved = Đã duyệt
    // Rejected = Từ chối
    // Cancelled = Đã hủy
    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? ReviewedAt { get; set; }

    // Lưu tên tài khoản Admin xử lý, không tạo quan hệ User
    // để tránh phụ thuộc vào cấu trúc khóa của Model User.
    public string? ReviewedBy { get; set; }

    public string? ReviewNote { get; set; }

    public virtual ICollection<LeaveApprovalHistory> ApprovalHistories
    {
        get;
        set;
    } = new List<LeaveApprovalHistory>();
}