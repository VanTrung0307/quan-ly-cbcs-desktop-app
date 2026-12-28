using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using QuanLyCBCS.Data;
using QuanLyCBCS.DTOs.Leave;
using QuanLyCBCS.Helpers;
using QuanLyCBCS.Models;
using QuanLyCBCS.Services.Leave;

namespace QuanLyCBCS.Forms.Leave;

public partial class FrmLeaveRequest : Form
{
    private readonly BorderlessComboBox cboPersonnel = new();
    private readonly RadioButton rbAnnual = new();
    private readonly RadioButton rbReward = new();
    private readonly RadioButton rbSick = new();
    private readonly BorderlessDateTimePicker dtpStart = new();
    private readonly BorderlessDateTimePicker dtpEnd = new();
    private readonly TextBox txtReason = new();
    private readonly Label lblPosition = new();
    private readonly Label lblUnit = new();
    private readonly Label lblDays = new();
    private readonly Label lblBase = new();
    private readonly Label lblSeniority = new();
    private readonly Label lblTotal = new();
    private readonly Label lblUsed = new();
    private readonly Label lblPending = new();
    private readonly Label lblRemaining = new();
    private readonly Label lblHint = new();
    private readonly Button btnSubmit = new();
    private readonly Label lblAttachment = new();
    private string? _attachmentPath;
    private bool _loading;
    private int _balanceLoadVersion;
    private Form? _backdrop;

    public FrmLeaveRequest()
    {
        InitializeComponent();
        BuildForm();
    }

    private void BuildForm()
    {
        Text = "Tạo đơn nghỉ phép";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.None;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        BackColor = Color.FromArgb(244, 248, 255);
        Font = new Font("Segoe UI", 9.5F);
        ClientSize = new Size(1320, 820);
        MinimumSize = new Size(1240, 780);
        MaximumSize = new Size(1500, 960);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(12), BackColor = BackColor };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        Controls.Add(root);

        var header = new GradientHeaderPanel { Dock = DockStyle.Fill, Radius = 13, Margin = new Padding(0, 0, 0, 10) };
        header.Controls.Add(new Label { Text = "\uE787", Location = new Point(20, 13), Size = new Size(44, 54), Font = new Font("Segoe MDL2 Assets", 26F), ForeColor = Color.White, BackColor = Color.Transparent, TextAlign = ContentAlignment.MiddleCenter });
        header.Controls.Add(new Label { Text = "TẠO ĐƠN NGHỈ PHÉP", Location = new Point(68, 10), Size = new Size(650, 38), Font = new Font("Segoe UI", 17F, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.Transparent });
        header.Controls.Add(new Label { Text = "Lập đề nghị nghỉ phép, nghỉ thưởng hoặc nghỉ ốm", Location = new Point(70, 47), Size = new Size(650, 25), Font = new Font("Segoe UI", 9.5F), ForeColor = Color.White, BackColor = Color.Transparent });
        var btnClose = new Button
        {
            Text = "×",
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Size = new Size(42, 42),
            Location = new Point(1058, 0),
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 18F, FontStyle.Regular),
            TextAlign = ContentAlignment.MiddleCenter,
            Padding = Padding.Empty,
            Margin = Padding.Empty,
            UseVisualStyleBackColor = false,
            Cursor = Cursors.Hand
        };
        btnClose.FlatAppearance.BorderSize = 0;
        // Không hiển thị nền khi rê chuột qua nút đóng.
        btnClose.FlatAppearance.MouseOverBackColor = Color.Transparent;
        btnClose.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        header.Controls.Add(btnClose);
        void CenterCloseButton()
        {
            btnClose.Location = new Point(
                header.ClientSize.Width - btnClose.Width - 12,
                (header.ClientSize.Height - btnClose.Height) / 2);
        }
        header.Resize += (s, e) => CenterCloseButton();
        header.HandleCreated += (s, e) => CenterCloseButton();
        root.Controls.Add(header, 0, 0);

        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = BackColor, Margin = Padding.Empty };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));
        root.Controls.Add(body, 0, 1);

        var left = CardPanel(); left.Margin = new Padding(0, 0, 8, 0); left.Padding = new Padding(16);
        var leftLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 9, BackColor = Color.White, Padding = Padding.Empty };
        // Chiều cao từng hàng được cố định để các trường không đẩy lẫn nhau khi form thay đổi kích thước.
        leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40)); // Tiêu đề
        leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46)); // CBCS đề nghị
        leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); // Chức vụ / đơn vị
        leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76)); // Loại nghỉ - tăng thêm 12 px để nút hiển thị trọn vẹn; các hàng bên dưới tự dịch xuống
        leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 84)); // Thời gian nghỉ
        leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38)); // Số ngày
        leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 166)); // Lý do nghỉ
        leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52)); // Tệp đính kèm
        leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26)); // Ghi chú
        left.Controls.Add(leftLayout);
        leftLayout.Controls.Add(SectionTitle("\uE8A5   THÔNG TIN ĐƠN NGHỈ"), 0, 0);

        cboPersonnel.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPersonnel.FlatStyle = FlatStyle.Flat;
        cboPersonnel.Font = new Font("Segoe UI", 10F);
        cboPersonnel.Dock = DockStyle.Fill;
        ApplyRoundedControl(cboPersonnel, 6);
        cboPersonnel.SelectedIndexChanged += async (s, e) => await RefreshBalanceAsync();
        leftLayout.Controls.Add(Labeled("CBCS đề nghị:", cboPersonnel, true, 112), 0, 1);

        var personnelMeta = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Margin = new Padding(0, 1, 0, 1), Padding = Padding.Empty };
        // Giữ nhãn đủ rộng để hiển thị trọn vẹn; thu hẹp phần ô thông tin.
        personnelMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
        personnelMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        personnelMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78));
        personnelMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        lblPosition.Text = "—"; lblUnit.Text = "—";
        StyleInfoLabel(lblPosition); StyleInfoLabel(lblUnit);
        ApplyRoundedControl(lblPosition, 6);
        ApplyRoundedControl(lblUnit, 6);
        personnelMeta.Controls.Add(FieldLabel("Chức vụ/Cấp bậc"), 0, 0); personnelMeta.Controls.Add(lblPosition, 1, 0);
        personnelMeta.Controls.Add(FieldLabel("Đơn vị"), 2, 0); personnelMeta.Controls.Add(lblUnit, 3, 0);
        leftLayout.Controls.Add(personnelMeta, 0, 2);

        var typeHost = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Margin = Padding.Empty, Padding = Padding.Empty };
        typeHost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F)); typeHost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F)); typeHost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
        ConfigureTypeRadio(rbAnnual, "Phép năm", true, Color.FromArgb(0, 91, 220));
        ConfigureTypeRadio(rbReward, "Nghỉ thưởng", false, Color.FromArgb(220, 125, 20));
        ConfigureTypeRadio(rbSick, "Nghỉ ốm", false, Color.FromArgb(130, 70, 190));
        rbAnnual.CheckedChanged += TypeChanged; rbReward.CheckedChanged += TypeChanged; rbSick.CheckedChanged += TypeChanged;
        typeHost.Controls.Add(TypeCard(rbAnnual, "\uE787", Color.FromArgb(0, 91, 220)), 0, 0);
        typeHost.Controls.Add(TypeCard(rbReward, "\uE7BF", Color.FromArgb(220, 125, 20)), 1, 0);
        typeHost.Controls.Add(TypeCard(rbSick, "\uE95E", Color.FromArgb(130, 70, 190)), 2, 0);
        var typeField = Labeled("Loại nghỉ:", typeHost, true, 118, false);
        typeField.Margin = Padding.Empty;
        leftLayout.Controls.Add(typeField, 0, 3);

        var dateRow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 1, 0, 1), Padding = Padding.Empty };
        dateRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); dateRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        ConfigureDatePicker(dtpStart); ConfigureDatePicker(dtpEnd);
        ApplyRoundedControl(dtpStart, 6); ApplyRoundedControl(dtpEnd, 6);
        dtpStart.ValueChanged += DateChanged; dtpEnd.ValueChanged += DateChanged;
        // Tăng bề rộng nhãn để không bị cắt; ô ngày tự thu hẹp tương ứng.
        var startDateField = Labeled("Từ ngày:", dtpStart, true, 84);
        var endDateField = Labeled("Đến ngày:", dtpEnd, true, 84);
        // Chừa khoảng trống ở mép phải mỗi trường để hai ô ngày gọn hơn.
        startDateField.Margin = new Padding(0, 0, 18, 0);
        endDateField.Margin = new Padding(8, 0, 18, 0);
        dateRow.Controls.Add(startDateField, 0, 0);
        dateRow.Controls.Add(endDateField, 1, 0);
        // Dành đủ chiều cao cho cả nhãn và DateTimePicker, tránh bị hàng phía trên che.
        dateRow.Margin = new Padding(0, 5, 0, 5);
        leftLayout.Controls.Add(dateRow, 0, 4);

        var dayRow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Margin = new Padding(0, 1, 0, 1), Padding = Padding.Empty };
        dayRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112)); dayRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104)); dayRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        dayRow.Controls.Add(FieldLabel("Số ngày nghỉ:"), 0, 0);
        lblDays.Text = "0 ngày"; lblDays.TextAlign = ContentAlignment.MiddleCenter; lblDays.Font = new Font("Segoe UI", 10F, FontStyle.Bold); lblDays.ForeColor = Color.FromArgb(0, 70, 170); lblDays.BackColor = Color.FromArgb(230, 241, 255); lblDays.Dock = DockStyle.Fill;
        dayRow.Controls.Add(lblDays, 1, 0);
        dayRow.Controls.Add(new Label { Text = "(Không tính Thứ 7, Chủ nhật)", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(80, 110, 150), Font = new Font("Segoe UI", 8.5F, FontStyle.Italic), Padding = new Padding(10, 0, 0, 0) }, 2, 0);
        leftLayout.Controls.Add(dayRow, 0, 5);

        // Label luôn nằm ở cột trái; vùng nhập lý do nằm bên phải và có chiều cao vừa phải.
        var reason = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 7, 0, 5), Padding = Padding.Empty, BackColor = Color.White };
        reason.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118));
        reason.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        txtReason.Dock = DockStyle.Fill;
        txtReason.Multiline = true;
        txtReason.ScrollBars = ScrollBars.Vertical;
        txtReason.MaxLength = 500;
        txtReason.Font = new Font("Segoe UI", 9.5F);
        txtReason.BorderStyle = BorderStyle.None;
        txtReason.BackColor = Color.White;
        txtReason.Margin = Padding.Empty;
        var reasonInput = new RoundedInputPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(2, 0, 2, 0),
            Padding = new Padding(6, 4, 6, 4)
        };
        reasonInput.Controls.Add(txtReason);
        reason.Controls.Add(FieldLabelRequired("Lý do nghỉ:"), 0, 0);
        reason.Controls.Add(reasonInput, 1, 0);
        leftLayout.Controls.Add(reason, 0, 6);

        var attachmentRow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Margin = new Padding(0, 5, 0, 2), Padding = Padding.Empty };
        attachmentRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118));
        attachmentRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230));
        attachmentRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        attachmentRow.Controls.Add(FieldLabel("Tệp đính kèm:"), 0, 0);
        var btnAttach = new RoundedOutlineButton { Text = "＋  Tải lên đơn xin nghỉ phép", Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(237, 245, 255), ForeColor = Color.FromArgb(0, 80, 190), Font = new Font("Segoe UI", 8.2F, FontStyle.Bold), Cursor = Cursors.Hand, Margin = new Padding(2, 4, 4, 4), UseVisualStyleBackColor = false, Padding = new Padding(2, 0, 2, 0) };
        btnAttach.FlatAppearance.BorderSize = 0;
        btnAttach.BorderColor = Color.FromArgb(160, 195, 240);
        btnAttach.FlatAppearance.MouseOverBackColor = Color.FromArgb(224, 238, 255);
        ApplyRoundedControl(btnAttach, 7);
        btnAttach.Click += (s, e) =>
        {
            using var picker = new OpenFileDialog { Title = "Chọn tệp đính kèm", Filter = "Tệp được hỗ trợ|*.pdf;*.doc;*.docx;*.jpg;*.jpeg;*.png|Tất cả tệp|*.*" };
            if (picker.ShowDialog(this) == DialogResult.OK)
            {
                var info = new FileInfo(picker.FileName);
                if (info.Length > 10 * 1024 * 1024) { MessageBox.Show("Tệp đính kèm không được vượt quá 10 MB."); return; }
                _attachmentPath = picker.FileName;
                lblAttachment.Text = Path.GetFileName(_attachmentPath);
            }
        };
        attachmentRow.Controls.Add(btnAttach, 1, 0);
        lblAttachment.Text = "(Tối đa 10 MB, định dạng: .pdf, .doc, .docx, .jpg, .png)";
        lblAttachment.Dock = DockStyle.Fill; lblAttachment.TextAlign = ContentAlignment.MiddleLeft; lblAttachment.ForeColor = Color.FromArgb(80, 110, 150); lblAttachment.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
        attachmentRow.Controls.Add(lblAttachment, 2, 0);
        leftLayout.Controls.Add(attachmentRow, 0, 7);

        lblHint.Text = "* Thông tin bắt buộc."; lblHint.Dock = DockStyle.Fill; lblHint.ForeColor = Color.FromArgb(95, 110, 135); lblHint.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
        leftLayout.Controls.Add(lblHint, 0, 8);

        var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = BackColor, Margin = Padding.Empty };
        // Thu gọn thẻ phép năm theo bản thiết kế và dành thêm không gian cho thẻ quy trình.
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 52));
        var balanceCard = CardPanel(); balanceCard.Margin = new Padding(0, 0, 0, 8); balanceCard.Padding = new Padding(14);
        // Chỉ có 7 hàng thực tế: 1 tiêu đề + 6 dòng dữ liệu. Không tạo hàng rỗng cuối thẻ.
        var balanceLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 7, BackColor = Color.White };
        balanceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65)); balanceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        balanceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        for (int i = 1; i < 7; i++) balanceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 37));
        balanceLayout.Controls.Add(SectionTitle($"\uE8C1   THÔNG TIN PHÉP NĂM ({DateTime.Today.Year})"), 0, 0); balanceLayout.SetColumnSpan(balanceLayout.GetControlFromPosition(0, 0)!, 2);
        AddBalanceRow(balanceLayout, 1, "Phép năm được hưởng:", lblBase);
        AddBalanceRow(balanceLayout, 2, "Phép thâm niên:", lblSeniority);
        AddBalanceRow(balanceLayout, 3, "Tổng phép năm:", lblTotal, true);
        AddBalanceRow(balanceLayout, 4, "Đã sử dụng:", lblUsed);
        AddBalanceRow(balanceLayout, 5, "Đang chờ duyệt:", lblPending);
        AddBalanceRow(balanceLayout, 6, "Còn lại:", lblRemaining, true);
        balanceCard.Controls.Add(balanceLayout);
        right.Controls.Add(balanceCard, 0, 0);

        var flowCard = CardPanel(); flowCard.Padding = new Padding(14);
        var flowLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, BackColor = Color.White, Margin = Padding.Empty, Padding = Padding.Empty };
        flowLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        // Hai bước được trình bày dạng timeline gọn giống bản thiết kế.
        flowLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        flowLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        flowLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        flowLayout.Controls.Add(SectionTitle("\uE73E   QUY TRÌNH DUYỆT"), 0, 0);
        flowLayout.Controls.Add(ApprovalStep("1", "Chỉ huy đơn vị duyệt", "Bước 1: Tiếp nhận và xem xét đề nghị", true, true), 0, 1);
        flowLayout.Controls.Add(ApprovalStep("2", "Admin phê duyệt", "Bước 2: Phê duyệt cuối cùng", false, false), 0, 2);
        flowLayout.Controls.Add(new Label { Text = "Nghỉ thưởng và nghỉ ốm chuyển Admin xử lý.", Dock = DockStyle.Fill, ForeColor = Color.FromArgb(90, 110, 145), Font = new Font("Segoe UI", 7.8F, FontStyle.Italic), TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(2, 0, 0, 0) }, 0, 3);
        flowCard.Controls.Add(flowLayout);
        right.Controls.Add(flowCard, 0, 1);

        body.Controls.Add(left, 0, 0); body.Controls.Add(right, 1, 0);

        var footer = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Padding = new Padding(0, 10, 0, 0), BackColor = Color.Transparent };
        btnSubmit.Text = "➤  Gửi đề nghị"; btnSubmit.Size = new Size(150, 42); btnSubmit.BackColor = Color.FromArgb(0, 91, 220); btnSubmit.ForeColor = Color.White; btnSubmit.FlatStyle = FlatStyle.Flat; btnSubmit.FlatAppearance.BorderSize = 0; btnSubmit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); btnSubmit.Cursor = Cursors.Hand; btnSubmit.Click += Submit_Click; ApplyRoundedControl(btnSubmit, 7);
        // Dùng RoundedOutlineButton để tự vẽ viền bo góc đồng nhất với thiết kế,
        // tránh viền mặc định dạng chữ nhật của Button WinForms.
        var btnCancel = new RoundedOutlineButton
        {
            Text = "✕  Hủy",
            // Viền được vẽ thụt vào 1 px mỗi cạnh, vì vậy tăng bounds lên 2 px
            // để kích thước hiển thị thực tế bằng nút Gửi đề nghị (150 x 42).
            Size = new Size(152, 44),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(0, 80, 180),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 3, 10, 0),
            UseVisualStyleBackColor = false
        };
        btnCancel.BorderColor = Color.FromArgb(160, 195, 240);
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 247, 255);
        btnCancel.FlatAppearance.MouseDownBackColor = Color.FromArgb(232, 241, 253);
        ApplyRoundedControl(btnCancel, 7);
        btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        footer.Controls.Add(btnSubmit); footer.Controls.Add(btnCancel); root.Controls.Add(footer, 0, 2);
        ApplyRoundedWindow();
        Resize += (s, e) => ApplyRoundedWindow();
    }

    private static void ApplyRoundedControl(Control control, int radius)
    {
        void UpdateRegion()
        {
            if (control.Width <= 0 || control.Height <= 0) return;
            using var path = RoundedPath(new Rectangle(0, 0, control.Width - 1, control.Height - 1), radius);
            control.Region?.Dispose();
            control.Region = new Region(path);
        }
        control.Resize += (_, _) => UpdateRegion();
        control.HandleCreated += (_, _) => UpdateRegion();
        UpdateRegion();
    }

    private void ApplyRoundedWindow()
    {
        if (Width <= 0 || Height <= 0) return;
        using var path = new GraphicsPath();
        int r = 16, d = r * 2;
        path.AddArc(0, 0, d, d, 180, 90);
        path.AddArc(Width - d - 1, 0, d, d, 270, 90);
        path.AddArc(Width - d - 1, Height - d - 1, d, d, 0, 90);
        path.AddArc(0, Height - d - 1, d, d, 90, 90);
        path.CloseFigure();
        Region = new Region(path);
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (Owner is not null && !Owner.IsDisposed)
        {
            _backdrop = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.Manual,
                Bounds = Owner.Bounds,
                BackColor = Color.FromArgb(18, 35, 62),
                Opacity = 0.42,
                ShowInTaskbar = false,
                ShowIcon = false
            };
            _backdrop.Show(Owner);
            Owner.LocationChanged += OwnerGeometryChanged;
            Owner.SizeChanged += OwnerGeometryChanged;
            _backdrop.SendToBack();
            BringToFront();
        }
        await LoadPersonnelAsync();
    }

    private void OwnerGeometryChanged(object? sender, EventArgs e)
    {
        if (_backdrop is not null && Owner is not null && !Owner.IsDisposed)
            _backdrop.Bounds = Owner.Bounds;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        if (Owner is not null)
        {
            Owner.LocationChanged -= OwnerGeometryChanged;
            Owner.SizeChanged -= OwnerGeometryChanged;
        }
        if (_backdrop is not null)
        {
            _backdrop.Close();
            _backdrop.Dispose();
            _backdrop = null;
        }
        base.OnFormClosed(e);
    }

    // Tải danh sách CBCS sau khi form đã hiển thị để không chặn luồng giao diện.
    private async Task LoadPersonnelAsync()
    {
        try
        {
            _loading = true;
            cboPersonnel.Enabled = false;
            lblHint.Text = "Đang tải danh sách CBCS...";

            var people = await Task.Run(() =>
            {
                using var db = new ApplicationDbContext();
                return new LeaveService(db).GetPersonnel();
            });

            if (IsDisposed) return;

            cboPersonnel.DataSource = people;
            cboPersonnel.DisplayMember = nameof(Personnel.HoTen);
            cboPersonnel.ValueMember = nameof(Personnel.PersonnelID);
            cboPersonnel.Enabled = people.Count > 0;
            btnSubmit.Enabled = people.Count > 0;
            RefreshPersonnelMeta();
            lblHint.Text = people.Count == 0 ? "Không tìm thấy CBCS phù hợp." : "* Phép năm không tính Thứ 7, Chủ nhật và được trừ vào số dư phép năm.";
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                lblHint.Text = "Không thể tải danh sách CBCS.";
                btnSubmit.Enabled = false;
                MessageBox.Show("Không thể tải danh sách CBCS từ cơ sở dữ liệu.\n\n" + ex.Message,
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        finally
        {
            _loading = false;
        }

        if (!IsDisposed && cboPersonnel.SelectedItem is Personnel)
            await RefreshBalanceAsync();
        else
            UpdateDayCount();
    }

    private void RefreshPersonnelMeta()
    {
        if (cboPersonnel.SelectedItem is not Personnel p) { lblPosition.Text = "—"; lblUnit.Text = "—"; return; }
        lblPosition.Text = string.Join(" - ", new[] { p.ChucVu, p.CapBacHam }.Where(x => !string.IsNullOrWhiteSpace(x)));
        lblUnit.Text = p.DonVi ?? "—";
    }

    private async Task RefreshBalanceAsync()
    {
        if (_loading || cboPersonnel.SelectedItem is not Personnel person) return;

        RefreshPersonnelMeta();
        int requestVersion = ++_balanceLoadVersion;
        int personnelId = person.PersonnelID;
        int year = dtpStart.Value.Year;
        lblBase.Text = lblSeniority.Text = lblTotal.Text = lblUsed.Text = lblPending.Text = lblRemaining.Text = "…";

        try
        {
            var balance = await Task.Run(() =>
            {
                using var db = new ApplicationDbContext();
                return new LeaveService(db).GetBalance(personnelId, year);
            });

            // Bỏ qua kết quả cũ nếu người dùng đã đổi CBCS hoặc năm trong lúc đang tải.
            if (IsDisposed || requestVersion != _balanceLoadVersion ||
                cboPersonnel.SelectedItem is not Personnel current || current.PersonnelID != personnelId ||
                dtpStart.Value.Year != year) return;

            lblBase.Text = $"{balance.TotalAnnualDays - balance.SeniorityBonusDays} ngày";
            lblSeniority.Text = $"{balance.SeniorityBonusDays} ngày";
            lblTotal.Text = $"{balance.TotalAnnualDays} ngày";
            lblUsed.Text = $"{balance.UsedAnnualDays} ngày";
            lblPending.Text = $"{balance.PendingAnnualDays} ngày";
            lblRemaining.Text = $"{balance.RemainingAnnualDays} ngày";
            lblRemaining.ForeColor = balance.RemainingAnnualDays > 0 ? Color.FromArgb(20, 120, 55) : Color.Firebrick;
            rbAnnual.Enabled = balance.IsAnnualLeaveEligible;
            if (!balance.IsAnnualLeaveEligible && rbAnnual.Checked) rbReward.Checked = true;
        }
        catch (Exception ex)
        {
            if (!IsDisposed && requestVersion == _balanceLoadVersion)
            {
                lblBase.Text = lblSeniority.Text = lblTotal.Text = lblUsed.Text = lblPending.Text = lblRemaining.Text = "—";
                lblHint.Text = "Không tải được số dư phép: " + ex.Message;
            }
        }

        if (!IsDisposed) UpdateDayCount();
    }

    private async void DateChanged(object? sender, EventArgs e)
    {
        if (dtpEnd.Value.Date < dtpStart.Value.Date)
        {
            if (ReferenceEquals(sender, dtpStart)) dtpEnd.Value = dtpStart.Value.Date;
            else dtpStart.Value = dtpEnd.Value.Date;
        }
        await RefreshBalanceAsync();
    }

    private void TypeChanged(object? sender, EventArgs e)
    {
        if (sender is RadioButton selected && selected.Checked)
        {
            if (!ReferenceEquals(selected, rbAnnual)) rbAnnual.Checked = false;
            if (!ReferenceEquals(selected, rbReward)) rbReward.Checked = false;
            if (!ReferenceEquals(selected, rbSick)) rbSick.Checked = false;
        }
        UpdateDayCount();
    }

    private void UpdateDayCount()
    {
        int days = 0;
        for (var d = dtpStart.Value.Date; d <= dtpEnd.Value.Date; d = d.AddDays(1))
            if (d.DayOfWeek is not DayOfWeek.Saturday and not DayOfWeek.Sunday) days++;
        lblDays.Text = $"{days} ngày";
        lblHint.Text = rbAnnual.Checked
            ? "* Phép năm không tính Thứ 7, Chủ nhật và được trừ vào số dư phép năm."
            : "* Nghỉ thưởng / nghỉ ốm không trừ vào phép năm; chờ Admin xử lý.";
    }

    private void Submit_Click(object? sender, EventArgs e)
    {
        if (cboPersonnel.SelectedItem is not Personnel person) { MessageBox.Show("Vui lòng chọn CBCS."); return; }
        if (string.IsNullOrWhiteSpace(txtReason.Text)) { MessageBox.Show("Vui lòng nhập lý do nghỉ.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtReason.Focus(); return; }
        if (dtpStart.Value.Year != dtpEnd.Value.Year) { MessageBox.Show("Một đơn chỉ được đăng ký trong cùng một năm dương lịch.", "Khoảng thời gian không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        var dto = new LeaveRequestDto
        {
            PersonnelId = person.PersonnelID,
            LeaveType = rbAnnual.Checked ? "Annual" : rbReward.Checked ? "Reward" : "Sick",
            StartDate = dtpStart.Value.Date,
            EndDate = dtpEnd.Value.Date,
            Reason = txtReason.Text.Trim()
        };
        try
        {
            btnSubmit.Enabled = false;
            using var db = new ApplicationDbContext();
            new LeaveService(db).CreateRequest(dto, CurrentUser.Username);
            MessageBox.Show("Đã tạo đơn nghỉ phép và lưu thành công vào cơ sở dữ liệu.", "Tạo đơn thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Không thể tạo đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally { if (!IsDisposed) btnSubmit.Enabled = true; }
    }

    private static Panel CardPanel() => new RoundedCardPanel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(1) };
    private static Control SectionTitle(string text) => new SectionHeaderPanel(text);

    private static Label FieldLabel(string text) => new()
    {
        Text = text,
        Dock = DockStyle.Fill,
        AutoSize = false,
        TextAlign = ContentAlignment.MiddleLeft,
        AutoEllipsis = false,
        ForeColor = Color.FromArgb(20, 35, 75),
        Font = new Font("Segoe UI", 8.0F, FontStyle.Bold),
        UseMnemonic = false,
        Padding = new Padding(0, 0, 4, 0)
    };

    private static Label FieldLabelRequired(string text)
    {
        var label = FieldLabel(text);
        label.Text = string.Empty;
        label.Paint += (_, e) =>
        {
            Size textSize = TextRenderer.MeasureText(
                e.Graphics, text, label.Font,
                new Size(label.Width, label.Height),
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

            int y = Math.Max(0, (label.Height - textSize.Height) / 2);
            TextRenderer.DrawText(
                e.Graphics, text, label.Font, new Point(0, y),
                label.ForeColor, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            TextRenderer.DrawText(
                e.Graphics, "*", label.Font,
                new Point(Math.Min(label.Width - 8, textSize.Width + 1), y),
                Color.Firebrick, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        };
        return label;
    }

    private static Control Labeled(string label, Control control, bool required, int labelWidth = 112, bool frameComposite = true)
    {
        var host = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            BackColor = Color.White
        };
        host.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, labelWidth));
        host.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var caption = FieldLabel(label);
        caption.AutoEllipsis = false;
        caption.TextAlign = ContentAlignment.MiddleLeft;
        if (required)
        {
            caption.Text = string.Empty;
            caption.Paint += (_, e) =>
            {
                string plain = label.TrimEnd();
                Size textSize = TextRenderer.MeasureText(e.Graphics, plain, caption.Font,
                    new Size(caption.Width, caption.Height),
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
                int y = Math.Max(0, (caption.Height - textSize.Height) / 2);
                TextRenderer.DrawText(e.Graphics, plain, caption.Font, new Point(0, y),
                    caption.ForeColor, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
                TextRenderer.DrawText(e.Graphics, "*", caption.Font,
                    new Point(Math.Min(caption.Width - 7, textSize.Width + 1), y),
                    Color.Firebrick, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            };
        }
        host.Controls.Add(caption, 0, 0);

        bool composite = control is TableLayoutPanel;
        if (composite && !frameComposite)
        {
            control.Dock = DockStyle.Fill;
            host.Controls.Add(control, 1, 0);
            return host;
        }
        var holder = new RoundedInputPanel
        {
            Dock = composite ? DockStyle.Fill : DockStyle.None,
            BackColor = Color.White,
            Margin = new Padding(2, 3, 2, 3),
            Padding = composite ? new Padding(1) : new Padding(5, 2, 5, 2),
            Height = composite ? 0 : 34,
            Anchor = composite ? AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
                               : AnchorStyles.Left | AnchorStyles.Right
        };
        control.Dock = DockStyle.Fill;
        holder.Controls.Add(control);
        host.Controls.Add(holder, 1, 0);
        return host;
    }

    // ComboBox không vẽ viền native bên trong; viền bo góc bên ngoài
    // được RoundedInputPanel của Labeled() đảm nhiệm.
    private sealed class BorderlessComboBox : ComboBox
    {
        protected override CreateParams CreateParams
        {
            get
            {
                const int WsBorder = 0x00800000;
                const int WsExClientEdge = 0x00000200;
                const int WsExStaticEdge = 0x00020000;
                var cp = base.CreateParams;
                cp.Style &= ~WsBorder;
                cp.ExStyle &= ~(WsExClientEdge | WsExStaticEdge);
                return cp;
            }
        }
    }

    private sealed class BorderlessDateTimePicker : DateTimePicker
    {
        // Chỉ loại bỏ các style tạo viền native của Windows.
        // Không gọi SetWindowTheme(..., "", ""): thao tác đó ép control về
        // classic theme và có thể làm xuất hiện khung đen bên trong.
        // Cũng không chặn WM_NCPAINT vì DateTimePicker cần tự xử lý vùng
        // non-client để nút xổ lịch và vùng nhập ngày hoạt động bình thường.
        protected override CreateParams CreateParams
        {
            get
            {
                const int WsBorder = 0x00800000;
                const int WsExClientEdge = 0x00000200;
                const int WsExStaticEdge = 0x00020000;
                var cp = base.CreateParams;
                cp.Style &= ~WsBorder;
                cp.ExStyle &= ~(WsExClientEdge | WsExStaticEdge);
                return cp;
            }
        }
    }

    private sealed class RoundedOutlineButton : Button
    {
        public Color BorderColor { get; set; } = Color.FromArgb(160, 195, 240);

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width < 3 || Height < 3) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = RoundedPath(new Rectangle(1, 1, Width - 3, Height - 3), 7);
            using var pen = new Pen(BorderColor, 1F);
            e.Graphics.DrawPath(pen, path);
        }
    }

    private sealed class RoundedInputPanel : Panel
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = ClientRectangle;
            r.Width -= 1;
            r.Height -= 1;
            using var path = RoundedPath(r, 6);
            using var pen = new Pen(Color.FromArgb(190, 210, 238));
            e.Graphics.DrawPath(pen, path);
        }
    }

    private static void StyleInfoLabel(Label label) { label.Dock = DockStyle.Fill; label.TextAlign = ContentAlignment.MiddleLeft; label.Padding = new Padding(8, 0, 0, 0); label.BackColor = Color.FromArgb(238, 245, 255); label.ForeColor = Color.FromArgb(20, 40, 70); label.Font = new Font("Segoe UI", 8.8F); }
    private static void ConfigureDatePicker(DateTimePicker picker) { picker.Dock = DockStyle.Fill; picker.Format = DateTimePickerFormat.Custom; picker.CustomFormat = "dd/MM/yyyy"; picker.Font = new Font("Segoe UI", 9.5F); picker.MinDate = new DateTime(2000, 1, 1); picker.Value = DateTime.Today; }
    private static void ConfigureTypeRadio(RadioButton radio, string text, bool selected, Color color)
    {
        radio.Tag = text;
        radio.Text = text;
        radio.Checked = selected;
        radio.Dock = DockStyle.Fill;
        radio.Appearance = Appearance.Button;
        radio.TextAlign = ContentAlignment.MiddleCenter;
        radio.FlatStyle = FlatStyle.Flat;
        radio.FlatAppearance.BorderColor = Color.FromArgb(205, 220, 242);
        radio.FlatAppearance.CheckedBackColor = Color.FromArgb(229, 241, 255);
        radio.ForeColor = color;
        radio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        radio.Cursor = Cursors.Hand;
        radio.Text = string.Empty; // Nội dung được vẽ bằng glyph + nhãn riêng để đúng font biểu tượng.
    }

    private static Control TypeCard(RadioButton radio, string glyph, Color color)
    {
        // Panel chiếm toàn bộ ô của TableLayoutPanel; RadioButton được đặt giữa
        // theo chiều dọc với chiều cao cố định để không bị cắt hoặc tạo khoảng trắng lệch.
        var cardHost = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            BackColor = Color.White
        };

        radio.Appearance = Appearance.Button;
        radio.FlatStyle = FlatStyle.Flat;
        radio.FlatAppearance.BorderSize = 0;
        radio.FlatAppearance.CheckedBackColor = Color.Transparent;
        radio.FlatAppearance.MouseOverBackColor = Color.Transparent;
        radio.FlatAppearance.MouseDownBackColor = Color.Transparent;
        radio.Text = string.Empty;
        radio.Dock = DockStyle.None;
        radio.Anchor = AnchorStyles.None;
        radio.Size = new Size(100, 36);
        radio.Margin = Padding.Empty;
        radio.Padding = Padding.Empty;
        radio.BackColor = Color.White;
        radio.Tag = new TypeCardInfo(radio.Tag as string ?? string.Empty, glyph, color);

        void PositionRadio()
        {
            int width = Math.Max(0, cardHost.ClientSize.Width - 6);
            int height = Math.Min(36, cardHost.ClientSize.Height);
            radio.Bounds = new Rectangle(
                3,
                Math.Max(0, (cardHost.ClientSize.Height - height) / 2),
                width,
                height);
        }

        cardHost.Resize += (_, _) => PositionRadio();
        cardHost.HandleCreated += (_, _) => PositionRadio();
        cardHost.Controls.Add(radio);

        radio.Paint += (_, e) =>
        {
            var info = (TypeCardInfo)radio.Tag!;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = new Rectangle(1, 1, Math.Max(0, radio.Width - 3), Math.Max(0, radio.Height - 3));
            using var path = RoundedPath(bounds, 8);
            using var fill = new SolidBrush(radio.Checked ? Color.FromArgb(229, 241, 255) : Color.White);
            using var border = new Pen(radio.Checked ? info.Color : Color.FromArgb(205, 220, 242), radio.Checked ? 1.5F : 1F);
            g.FillPath(fill, path);
            g.DrawPath(border, path);

            using var iconFont = new Font("Segoe MDL2 Assets", 11F);
            using var textFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            string caption = info.Caption;
            Size iconSize = TextRenderer.MeasureText(g, info.Glyph, iconFont, Size.Empty, TextFormatFlags.NoPadding);
            Size textSize = TextRenderer.MeasureText(g, caption, textFont, Size.Empty, TextFormatFlags.NoPadding);
            int gap = 6;
            int totalWidth = iconSize.Width + gap + textSize.Width;
            int x = Math.Max(6, (radio.Width - totalWidth) / 2);
            int y = (radio.Height - Math.Max(iconSize.Height, textSize.Height)) / 2;

            TextRenderer.DrawText(g, info.Glyph, iconFont, new Point(x, y), info.Color,
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            TextRenderer.DrawText(g, caption, textFont, new Point(x + iconSize.Width + gap, y), info.Color,
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        };

        radio.CheckedChanged += (_, _) => radio.Invalidate();
        PositionRadio();
        return cardHost;
    }

    private sealed record TypeCardInfo(string Caption, string Glyph, Color Color);

    private static GraphicsPath RoundedPath(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        int d = Math.Max(2, radius * 2);
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    private static void AddBalanceRow(TableLayoutPanel table, int row, string caption, Label value, bool highlight = false)
    {
        bool remainingRow = caption == "Còn lại:";
        Color rowBackColor = remainingRow
            ? Color.FromArgb(235, 248, 238)
            : highlight ? Color.FromArgb(232, 243, 255) : Color.White;

        if (highlight)
        {
            // Một panel duy nhất trải qua cả hai cột giúp dải màu liền mạch,
            // không còn khe trắng ở vị trí tiếp giáp giữa nhãn và số ngày.
            var band = new RoundedBalanceRowPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(2, 2, 2, 2),
                FillColor = rowBackColor,
                Radius = 7
            };
            var content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 2,
                RowCount = 1,
                Margin = Padding.Empty,
                Padding = new Padding(3, 0, 3, 0)
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));

            var leftHighlight = new Label
            {
                Text = caption,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(35, 55, 90),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                BackColor = Color.Transparent,
                Padding = new Padding(2, 0, 0, 0)
            };
            value.Text = "—";
            value.Dock = DockStyle.Fill;
            value.TextAlign = ContentAlignment.MiddleRight;
            value.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            value.ForeColor = remainingRow ? Color.FromArgb(25, 130, 70) : Color.FromArgb(10, 35, 112);
            value.BackColor = Color.Transparent;
            value.Padding = new Padding(0, 0, 5, 0);

            content.Controls.Add(leftHighlight, 0, 0);
            content.Controls.Add(value, 1, 0);
            band.Controls.Add(content);
            table.Controls.Add(band, 0, row);
            table.SetColumnSpan(band, 2);
            return;
        }

        var left = new Label
        {
            Text = caption,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(35, 55, 90),
            Font = new Font("Segoe UI", 8.5F),
            Padding = new Padding(2, 0, 0, 0),
            BackColor = Color.White
        };
        value.Text = "—";
        value.Dock = DockStyle.Fill;
        value.TextAlign = ContentAlignment.MiddleRight;
        value.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        value.ForeColor = Color.FromArgb(10, 35, 112);
        value.BackColor = Color.White;
        value.Padding = new Padding(0, 0, 5, 0);
        table.Controls.Add(left, 0, row);
        table.Controls.Add(value, 1, row);
    }

    private sealed class RoundedBalanceRowPanel : Panel
    {
        public Color FillColor { get; set; } = Color.FromArgb(232, 243, 255);
        public int Radius { get; set; } = 7;

        public RoundedBalanceRowPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var bounds = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
            using var path = GradientHeaderPanel.RoundedPathForCard(bounds, Radius);
            using var brush = new SolidBrush(FillColor);
            e.Graphics.FillPath(brush, path);
            base.OnPaint(e);
        }
    }
    private static Control ApprovalStep(string number, string title, string description, bool isActive, bool connectToNext)
    {
        return new ApprovalTimelineStepPanel(number, title, description, isActive, connectToNext)
        {
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            BackColor = Color.White
        };
    }

    /// <summary>Hiển thị một bước trong timeline phê duyệt.</summary>
    private sealed class ApprovalTimelineStepPanel : Panel
    {
        private readonly string _number;
        private readonly string _title;
        private readonly string _description;
        private readonly bool _isActive;
        private readonly bool _connectToNext;

        public ApprovalTimelineStepPanel(string number, string title, string description, bool isActive, bool connectToNext)
        {
            _number = number;
            _title = title;
            _description = description;
            _isActive = isActive;
            _connectToNext = connectToNext;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            const int nodeSize = 28;
            const int nodeX = 13;
            const int nodeY = 5;
            int centerX = nodeX + nodeSize / 2;
            int centerY = nodeY + nodeSize / 2;

            Color nodeColor = _isActive
                ? Color.FromArgb(0, 105, 220)
                : Color.FromArgb(125, 145, 170);

            using var connectorPen = new Pen(Color.FromArgb(145, 174, 207), 1.4F);
            using var nodeBrush = new SolidBrush(nodeColor);
            using var nodePen = new Pen(nodeColor, 1F);

            if (_connectToNext)
                g.DrawLine(connectorPen, centerX, centerY + nodeSize / 2, centerX, Height);

            g.DrawLine(connectorPen, 0, centerY, nodeX, centerY);
            g.DrawLine(connectorPen, nodeX + nodeSize, centerY, nodeX + nodeSize + 9, centerY);
            g.FillEllipse(nodeBrush, nodeX, nodeY, nodeSize, nodeSize);
            g.DrawEllipse(nodePen, nodeX, nodeY, nodeSize, nodeSize);

            using var numberFont = new Font("Segoe UI", 10F, FontStyle.Bold);
            TextRenderer.DrawText(g, _number, numberFont,
                new Rectangle(nodeX, nodeY, nodeSize, nodeSize), Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            int textX = nodeX + nodeSize + 16;
            using var titleFont = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            using var descriptionFont = new Font("Segoe UI", 8.1F, FontStyle.Regular);

            TextRenderer.DrawText(g, _title, titleFont,
                new Rectangle(textX, 1, Math.Max(0, Width - textX - 3), 21),
                Color.FromArgb(25, 45, 90),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);

            TextRenderer.DrawText(g, _description, descriptionFont,
                new Rectangle(textX, 23, Math.Max(0, Width - textX - 3), Math.Max(18, Height - 24)),
                Color.FromArgb(75, 100, 140),
                TextFormatFlags.Left | TextFormatFlags.Top |
                TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
        }
    }

    private sealed class SectionHeaderPanel : Panel
    {
        private readonly string _caption;

        public SectionHeaderPanel(string caption)
        {
            _caption = caption;
            Dock = DockStyle.Fill;
            BackColor = Color.Transparent;
            Height = 38;
            Margin = new Padding(0, 0, 0, 2);
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var bounds = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
            using var path = GradientHeaderPanel.RoundedPathForCard(bounds, 7);
            using var fill = new SolidBrush(Color.FromArgb(226, 239, 255));
            e.Graphics.FillPath(fill, path);

            string caption = _caption;
            bool hasGlyph = caption.Length > 0 && caption[0] >= '\uE000' && caption[0] <= '\uF8FF';
            if (hasGlyph)
                caption = caption.Substring(1).TrimStart();

            if (hasGlyph)
            {
                using var iconFont = new Font("Segoe MDL2 Assets", 13F);
                TextRenderer.DrawText(
                    e.Graphics,
                    _caption.Substring(0, 1),
                    iconFont,
                    new Rectangle(12, 0, 24, Height),
                    Color.FromArgb(0, 72, 170),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            using var captionFont = new Font("Segoe UI", 10F, FontStyle.Bold);
            TextRenderer.DrawText(
                e.Graphics,
                caption,
                captionFont,
                new Rectangle(hasGlyph ? 44 : 16, 0, Math.Max(0, Width - (hasGlyph ? 52 : 24)), Height),
                Color.FromArgb(10, 35, 112),
                TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }
    }

    private sealed class RoundedCardPanel : Panel
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var bounds = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
            using var path = GradientHeaderPanel.RoundedPathForCard(bounds, 11);
            using var fill = new SolidBrush(Color.White);
            using var pen = new Pen(Color.FromArgb(215, 229, 248), 1F);
            e.Graphics.FillPath(fill, path);
            e.Graphics.DrawPath(pen, path);
        }
    }

    private sealed class GradientHeaderPanel : Panel
    {
        public int Radius { get; set; } = 12;
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e); e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = RoundedPathForCard(ClientRectangle, Radius);
            using var brush = new LinearGradientBrush(ClientRectangle, Color.FromArgb(20, 112, 224), Color.FromArgb(0, 77, 194), 0F);
            e.Graphics.FillPath(brush, path); Region = new Region(path);
        }
        public static GraphicsPath RoundedPathForCard(Rectangle r, int radius)
        {
            var p = new GraphicsPath(); int d = radius * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90); p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90); p.CloseFigure(); return p;
        }
    }
}