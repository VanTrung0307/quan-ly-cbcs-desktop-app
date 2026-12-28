using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using QuanLyCBCS.Data;
using QuanLyCBCS.Helpers;
using QuanLyCBCS.Models.Leave;

// v14: refresh native ComboBox after handle/layout changes to prevent stale initial rendering.
namespace QuanLyCBCS.Forms.Leave
{
    public partial class FrmLeaveManagement : Form
    {
        private readonly Color _navy = Color.FromArgb(10, 35, 112);
        private readonly Color _blue = Color.FromArgb(0, 91, 220);
        private readonly Color _lightBlue = Color.FromArgb(224, 237, 255);
        private readonly Color _border = Color.FromArgb(190, 213, 245);
        private readonly Font _font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        private DataGridView dgvRecent = null!;
        private FlowLayoutPanel pnlStats = null!;
        private Panel pnlPageContent = null!;
        private Button btnOverview = null!;
        private Button btnList = null!;
        private bool _showingRequestList;
        private DataGridView? _dgvRequests;

        public FrmLeaveManagement()
        {
            InitializeComponent();
            BuildDashboard();
        }

        private void BuildDashboard()
        {
            _showingRequestList = false;
            SuspendLayout();
            Controls.Clear();
            BackColor = Color.FromArgb(244, 248, 255);
            FormBorderStyle = FormBorderStyle.None;
            Dock = DockStyle.Fill;
            MinimumSize = new Size(900, 600);
            Font = _font;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = BackColor,
                Padding = new Padding(16, 8, 16, 8),
                ColumnCount = 1,
                RowCount = 5
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 160));
            Controls.Add(root);

            root.Controls.Add(BuildBanner(), 0, 0);
            root.Controls.Add(BuildNavigation(), 0, 1);
            root.Controls.Add(BuildStatistics(), 0, 2);

            pnlPageContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(0, 2, 0, 4) };
            pnlPageContent.Controls.Add(BuildRecentRequests());
            root.Controls.Add(pnlPageContent, 0, 3);
            root.Controls.Add(BuildRules(), 0, 4);

            ResumeLayout(true);
        }

        private Control BuildBanner()
        {
            var banner = new GradientPanel
            {
                Dock = DockStyle.Fill,
                StartColor = Color.FromArgb(20, 112, 224),
                EndColor = Color.FromArgb(0, 77, 194),
                Radius = 15,
                Margin = new Padding(0, 0, 0, 4),
                Padding = new Padding(22, 7, 20, 7)
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 86));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // Biểu tượng lịch được vẽ vector để không phụ thuộc font/ký tự hệ thống.
            var icon = new CalendarBannerIcon
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 4, 0),
                BackColor = Color.Transparent
            };

            var texts = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };
            var title = new Label
            {
                Text = "QUẢN LÝ NGHỈ PHÉP CBCS",
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                Location = new Point(0, 5),
                BackColor = Color.Transparent
            };
            var subtitle = new Label
            {
                Text = "Theo dõi, đăng ký, xét duyệt và quản lý ngày nghỉ của cán bộ, chiến sĩ",
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Regular),
                Location = new Point(2, 51),
                BackColor = Color.Transparent
            };

            texts.Controls.Add(title);
            texts.Controls.Add(subtitle);
            layout.Controls.Add(icon, 0, 0);
            layout.Controls.Add(texts, 1, 0);
            banner.Controls.Add(layout);
            return banner;
        }

        private Control BuildNavigation()
        {
            var bar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 6,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 4, 0, 4),
                Padding = Padding.Empty
            };
            for (int i = 0; i < 5; i++)
                bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15.5F));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22.5F));

            btnOverview = CreateNavButton("Tổng quan", "Home", !_showingRequestList);
            btnList = CreateNavButton("Danh sách đơn", "List", _showingRequestList);
            var btnCalendar = CreateNavButton("Lịch nghỉ phép", "Calendar", false);
            var btnBalance = CreateNavButton("Quản lý phép năm", "Layers", false);
            var btnReport = CreateNavButton("Thống kê - Báo cáo", "Chart", false);
            var btnCreate = CreateNavButton("Tạo đơn nghỉ phép", "Plus", true);
            // Nút tạo đơn có chiều rộng cố định và neo sát mép phải,
            // không kéo giãn chiếm toàn bộ cột điều hướng cuối.
            btnCreate.Dock = DockStyle.None;
            btnCreate.Anchor = AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom;
            btnCreate.Width = 224;
            btnCreate.Margin = new Padding(0, 1, 3, 1);

            btnOverview.Click += (s, e) => BuildDashboard();
            btnList.Click += (s, e) => ShowRequestManagementPage();
            btnCalendar.Click += (s, e) => { SetActiveNavigation(btnCalendar); ShowComingSoon("Lịch nghỉ phép"); };
            btnBalance.Click += (s, e) => { SetActiveNavigation(btnBalance); ShowComingSoon("Quản lý phép năm"); };
            btnReport.Click += (s, e) => { SetActiveNavigation(btnReport); ShowComingSoon("Thống kê - Báo cáo"); };
            btnCreate.Click += (s, e) => OpenCreateRequestDialog();

            bar.Controls.Add(btnOverview, 0, 0);
            bar.Controls.Add(btnList, 1, 0);
            bar.Controls.Add(btnCalendar, 2, 0);
            bar.Controls.Add(btnBalance, 3, 0);
            bar.Controls.Add(btnReport, 4, 0);
            bar.Controls.Add(btnCreate, 5, 0);
            return bar;
        }

        private RoundedIconButton CreateNavButton(string text, string iconKind, bool active)
        {
            return new RoundedIconButton
            {
                Text = text,
                IconKind = iconKind,
                Active = active,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(3, 1, 3, 1),
                Radius = 11
            };
        }

        private void SetActiveNavigation(Button active)
        {
            Control? parent = active.Parent;
            if (parent == null) return;

            foreach (Control c in parent.Controls)
            {
                if (c is RoundedIconButton button && button.IconKind != "Plus")
                    button.Active = button == active;
            }
        }

        private Control BuildStatistics()
        {
            pnlStats = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 4, 0, 4),
                Margin = new Padding(0)
            };
            pnlStats.Controls.Add(CreateStatCard("Document", "Clock", "Chờ duyệt", "—",
                Color.FromArgb(255, 246, 232), Color.FromArgb(245, 157, 43)));
            pnlStats.Controls.Add(CreateStatCard("Users", "Bed", "Đang nghỉ", "—",
                Color.FromArgb(231, 243, 255), Color.FromArgb(24, 126, 225)));
            pnlStats.Controls.Add(CreateStatCard("CheckCircle", "CalendarCheck", "Đã duyệt tháng này", "—",
                Color.FromArgb(233, 248, 240), Color.FromArgb(35, 151, 83)));
            pnlStats.Controls.Add(CreateStatCard("Calendar", "Layers", "Tổng ngày phép còn lại", "—",
                Color.FromArgb(246, 238, 255), Color.FromArgb(132, 75, 205)));
            pnlStats.SizeChanged += (s, e) => ResizeStatCards();
            return pnlStats;
        }

        private Control CreateStatCard(string iconKind, string watermarkKind, string caption,
            string value, Color fill, Color accent)
        {
            var card = new LeaveCardPanel
            {
                BackColor = fill,
                BorderColor = Color.FromArgb(218, 230, 247),
                Radius = 14,
                Height = 82,
                Width = 300,
                Margin = new Padding(4, 2, 12, 2),
                Padding = new Padding(10, 6, 10, 6)
            };

            var iconBadge = new Panel
            {
                Dock = DockStyle.Left,
                Width = 66,
                BackColor = Color.Transparent,
                Padding = new Padding(2),
                Margin = Padding.Empty
            };
            var iconCircle = new LeaveIcon
            {
                Dock = DockStyle.Fill,
                IconKind = iconKind,
                IconColor = accent,
                BadgeColor = Color.FromArgb(42, accent),
                ShowBadge = true,
                IconScale = 0.92F
            };
            iconBadge.Controls.Add(iconCircle);

            var watermark = new LeaveIcon
            {
                Dock = DockStyle.Right,
                Width = 54,
                IconKind = watermarkKind,
                IconColor = Color.FromArgb(72, accent),
                ShowBadge = false,
                IconScale = 1.05F
            };

            var content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(4, 1, 0, 0)
            };
            var label = new Label
            {
                Text = caption,
                Dock = DockStyle.Top,
                Height = 30,
                ForeColor = _navy,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            var number = new Label
            {
                Text = value,
                Dock = DockStyle.Fill,
                ForeColor = _navy,
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            content.Controls.Add(number);
            content.Controls.Add(label);
            card.Controls.Add(content);
            card.Controls.Add(watermark);
            card.Controls.Add(iconBadge);
            return card;
        }

        private void ResizeStatCards()
        {
            if (pnlStats == null || pnlStats.Controls.Count == 0) return;
            // Tính cả Padding của FlowLayoutPanel và Margin của từng thẻ.
            // Công thức cũ trừ thiếu khoảng cách nên thẻ thứ tư bị đẩy ra ngoài.
            int count = pnlStats.Controls.Count;
            int horizontalMargins = 0;
            foreach (Control card in pnlStats.Controls)
                horizontalMargins += card.Margin.Left + card.Margin.Right;

            int available = pnlStats.ClientSize.Width
                - pnlStats.Padding.Left - pnlStats.Padding.Right
                - horizontalMargins - 2;
            int width = Math.Max(160, available / count);

            foreach (Control card in pnlStats.Controls)
                card.Width = width;
        }

        private Control BuildRecentRequests()
        {
            var outer = new LeaveCardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderColor = _border,
                Radius = 13,
                Padding = new Padding(7),
                Margin = new Padding(0, 3, 0, 5)
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.White,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var heading = new RoundedHeaderPanel
            {
                Dock = DockStyle.Fill,
                FillColor = Color.FromArgb(218, 233, 255),
                Radius = 9,
                Margin = new Padding(0, 0, 0, 5)
            };
            var headingIcon = new Panel
            {
                Width = 48,
                Dock = DockStyle.Left,
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };
            headingIcon.Paint += (sender, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(Color.FromArgb(0, 91, 190), 2.6F);
                using var brush = new SolidBrush(Color.FromArgb(0, 91, 190));
                // Căn giữa cụm biểu tượng theo đúng tâm dọc của thanh tiêu đề.
                float y = (headingIcon.ClientSize.Height - 22F) / 2F;
                for (int i = 0; i < 3; i++)
                {
                    e.Graphics.FillEllipse(brush, 10, y + 2, 4.5F, 4.5F);
                    e.Graphics.DrawLine(pen, 21, y + 4.2F, 36, y + 4.2F);
                    y += 8.5F;
                }
            };
            heading.Controls.Add(new Label
            {
                Text = "DANH SÁCH ĐƠN NGHỈ GẦN ĐÂY",
                Dock = DockStyle.Fill,
                ForeColor = _navy,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(52, 0, 0, 1),
                BackColor = Color.Transparent
            });
            heading.Controls.Add(headingIcon);

            var filters = BuildFilters();
            dgvRecent = BuildGrid();

            var gridHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            gridHost.Controls.Add(dgvRecent);

            // Lớp trạng thái rỗng chỉ phủ phần thân dữ liệu, không che hàng tiêu đề cột.
            var emptyState = BuildEmptyState();
            emptyState.Name = "pnlLeaveEmptyState";
            emptyState.BackColor = Color.White;
            // Không Dock=Fill: vị trí được tính thủ công để chừa nguyên hàng tiêu đề DataGridView.
            emptyState.Dock = DockStyle.None;
            gridHost.Controls.Add(emptyState);

            void LayoutEmptyState()
            {
                int headerHeight = dgvRecent.ColumnHeadersVisible ? dgvRecent.ColumnHeadersHeight : 0;
                emptyState.Bounds = new Rectangle(
                    0,
                    headerHeight,
                    gridHost.ClientSize.Width,
                    Math.Max(0, gridHost.ClientSize.Height - headerHeight));

                bool hasRows = dgvRecent.Rows.Count > 0;
                emptyState.Visible = !hasRows;
                if (!hasRows)
                    emptyState.BringToFront();
                else
                    dgvRecent.BringToFront();
            }

            gridHost.Resize += (s, e) => LayoutEmptyState();
            dgvRecent.SizeChanged += (s, e) => LayoutEmptyState();
            dgvRecent.ColumnHeadersHeightChanged += (s, e) => LayoutEmptyState();
            dgvRecent.RowsAdded += (s, e) => LayoutEmptyState();
            dgvRecent.RowsRemoved += (s, e) => LayoutEmptyState();
            dgvRecent.DataBindingComplete += (s, e) => LayoutEmptyState();
            gridHost.HandleCreated += (s, e) => LayoutEmptyState();

            layout.Controls.Add(heading, 0, 0);
            layout.Controls.Add(filters, 0, 1);
            layout.Controls.Add(gridHost, 0, 2);
            outer.Controls.Add(layout);
            return outer;
        }

        private Control BuildFilters()
        {
            // Một hàng lọc thống nhất: các ô có viền xanh nhạt, bo góc và căn giữa theo cùng trục.
            var row = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 6,
                RowCount = 1,
                BackColor = Color.White,
                Margin = Padding.Empty,
                Padding = new Padding(2, 4, 2, 3)
            };
            // Chừa đủ không gian cho nhãn bộ lọc và giữ nút Excel gọn ở mép phải.
            float[] widths = { 18F, 17F, 18F, 19F, 21F, 7F };
            foreach (float width in widths)
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var searchHost = new RoundedInputPanel
            {
                Dock = DockStyle.Fill,
                Radius = 7,
                BorderColor = Color.FromArgb(207, 220, 239),
                BackColor = Color.White,
                Margin = new Padding(3, 2, 7, 2),
                Padding = new Padding(8, 1, 5, 1)
            };
            var searchLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 22));
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            searchLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            searchLayout.Controls.Add(new Label
            {
                Text = "⌕",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Symbol", 14F),
                ForeColor = Color.FromArgb(75, 100, 135),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = Padding.Empty
            }, 0, 0);
            var search = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.Gray,
                Text = "Tìm CBCS, mã hồ sơ...",
                BorderStyle = BorderStyle.None,
                Margin = new Padding(0, 4, 0, 2)
            };
            search.GotFocus += (s, e) =>
            {
                if (search.ForeColor == Color.Gray)
                {
                    search.Text = string.Empty;
                    search.ForeColor = Color.FromArgb(25, 40, 65);
                }
            };
            search.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(search.Text))
                {
                    search.Text = "Tìm CBCS, mã hồ sơ...";
                    search.ForeColor = Color.Gray;
                }
            };
            searchLayout.Controls.Add(search, 1, 0);
            searchHost.Controls.Add(searchLayout);

            Control unitFilter = CreateFilter("Đơn vị:", "Tất cả đơn vị", 62);
            Control typeFilter = CreateFilter("Loại nghỉ:", "Tất cả", 82);
            Control statusFilter = CreateFilter("Trạng thái:", "Tất cả", 94);

            var dateRange = new RoundedInputPanel
            {
                Dock = DockStyle.Fill,
                Radius = 7,
                BorderColor = Color.FromArgb(190, 207, 232),
                BackColor = Color.FromArgb(249, 251, 255),
                Margin = new Padding(3, 4, 5, 4),
                Padding = new Padding(4, 3, 4, 3)
            };
            var dateLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            dateLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 23));
            dateLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            dateLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 13));
            dateLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            dateLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            dateLayout.Controls.Add(new Label
            {
                Text = "▦",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI Symbol", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 91, 190),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = Padding.Empty
            }, 0, 0);
            dateLayout.Controls.Add(CreateDatePicker(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)), 1, 0);
            dateLayout.Controls.Add(new Label
            {
                Text = "-",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(70, 85, 110),
                Margin = Padding.Empty
            }, 2, 0);
            dateLayout.Controls.Add(CreateDatePicker(DateTime.Today), 3, 0);
            dateRange.Controls.Add(dateLayout);

            var exportHost = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(2, 2, 2, 2),
                BackColor = Color.White,
                Margin = new Padding(0, 0, 0, 0)
            };
            var export = new ExcelExportButton
            {
                Text = "Excel",
                Width = 82,
                Dock = DockStyle.None,
                Anchor = AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom,
                Font = new Font("Segoe UI", 9.4F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = Padding.Empty,
                Radius = 8
            };
            exportHost.Resize += (s, e) =>
            {
                export.Height = Math.Max(28, exportHost.ClientSize.Height - 4);
                export.Left = Math.Max(0, exportHost.ClientSize.Width - export.Width - 2);
                export.Top = Math.Max(0, (exportHost.ClientSize.Height - export.Height) / 2);
            };
            export.Click += (s, e) => ShowComingSoon("Xuất Excel");
            exportHost.Controls.Add(export);

            row.Controls.Add(searchHost, 0, 0);
            row.Controls.Add(unitFilter, 1, 0);
            row.Controls.Add(typeFilter, 2, 0);
            row.Controls.Add(statusFilter, 3, 0);
            row.Controls.Add(dateRange, 4, 0);
            row.Controls.Add(exportHost, 5, 0);
            return row;
        }

        private DateTimePicker CreateDatePicker(DateTime value)
        {
            return new BorderlessDateTimePicker
            {
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Font = new Font("Segoe UI", 8.8F),
                Value = value,
                Margin = new Padding(1, 1, 1, 1),
                CalendarForeColor = _navy
            };
        }

        private Control CreateFilter(string label, string selected, int labelWidth)
        {
            var host = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(2, 2, 3, 2),
                Padding = Padding.Empty,
                ColumnCount = 2,
                RowCount = 1
            };
            host.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, labelWidth));
            host.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            host.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            host.Controls.Add(new Label
            {
                Text = label,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(18, 30, 55),
                Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
                Margin = new Padding(0),
                AutoEllipsis = false,
                UseMnemonic = false
            }, 0, 0);

            var comboHost = new RoundedInputPanel
            {
                Dock = DockStyle.Fill,
                Radius = 7,
                BorderColor = Color.FromArgb(207, 220, 239),
                BackColor = Color.White,
                Margin = new Padding(2, 2, 2, 2),
                Padding = new Padding(4, 2, 3, 2)
            };
            var combo = new FilterComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 8.9F),
                IntegralHeight = false,
                DropDownHeight = 240,
                // Giữ kiểu Flat để không xuất hiện thêm một khung chữ nhật bên trong
                // RoundedInputPanel; FilterComboBox chủ động yêu cầu native control vẽ lại.
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(25, 40, 65),
                Margin = Padding.Empty,
                MinimumSize = new Size(0, 24)
            };
            combo.Items.Add(selected);
            combo.SelectedIndex = 0;
            comboHost.Controls.Add(combo);
            host.Controls.Add(comboHost, 1, 0);
            return host;
        }

        private DataGridView BuildGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ColumnHeadersVisible = true,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AllowUserToResizeColumns = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(222, 233, 249),
                Font = new Font("Segoe UI", 10F),
                ColumnHeadersHeight = 30,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                RowTemplate = { Height = 38 },
                ScrollBars = ScrollBars.Vertical
            };

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(211, 229, 255);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = _navy;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.4F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 0, 5, 0);
            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(20, 35, 65);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(231, 241, 255);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 35, 65);
            grid.DefaultCellStyle.Padding = new Padding(5, 2, 5, 2);
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            grid.RowsDefaultCellStyle.BackColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 251, 255);

            grid.Columns.Add("STT", "STT");
            grid.Columns.Add("CBCS", "CBCS");
            grid.Columns.Add("Position", "Chức vụ / Cấp bậc");
            grid.Columns.Add("Type", "Loại nghỉ");
            grid.Columns.Add("Period", "Thời gian nghỉ");
            grid.Columns.Add("Days", "Số ngày tính phép");
            grid.Columns.Add("Status", "Trạng thái");
            grid.Columns.Add("Action", "Thao tác");

            // Tỷ lệ cột bám theo bố cục thiết kế: tên CBCS/chức vụ và thời gian có đủ không gian.
            grid.Columns["STT"].FillWeight = 70;
            grid.Columns["CBCS"].FillWeight = 112;
            grid.Columns["Position"].FillWeight = 158;
            grid.Columns["Type"].FillWeight = 118;
            grid.Columns["Period"].FillWeight = 150;
            grid.Columns["Days"].FillWeight = 140;
            grid.Columns["Status"].FillWeight = 132;
            grid.Columns["Action"].FillWeight = 100;

            grid.Columns["STT"].MinimumWidth = 55;
            grid.Columns["CBCS"].MinimumWidth = 95;
            grid.Columns["Position"].MinimumWidth = 125;
            grid.Columns["Type"].MinimumWidth = 95;
            grid.Columns["Period"].MinimumWidth = 130;
            grid.Columns["Days"].MinimumWidth = 120;
            grid.Columns["Status"].MinimumWidth = 105;
            grid.Columns["Action"].MinimumWidth = 90;

            // Bảng trong bản thiết kế không hiển thị mũi tên sắp xếp mặc định.
            foreach (DataGridViewColumn column in grid.Columns)
                column.SortMode = DataGridViewColumnSortMode.NotSortable;

            // Không tạo bản ghi giả; bảng chỉ hiển thị dữ liệu được bind từ cơ sở dữ liệu.
            grid.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.ColumnIndex >= grid.Columns.Count)
                    return;

                DataGridViewColumn column = grid.Columns[e.ColumnIndex];
                DataGridViewCellStyle style = e.CellStyle ?? grid.DefaultCellStyle;
                string cellText = Convert.ToString(e.Value) ?? string.Empty;

                if (column.Name == "Status")
                {
                    style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    if (cellText.Contains("Chờ Chỉ huy", StringComparison.OrdinalIgnoreCase))
                    {
                        style.BackColor = Color.FromArgb(255, 241, 211);
                        style.ForeColor = Color.FromArgb(137, 78, 0);
                    }
                    else if (cellText.Contains("Chờ Admin", StringComparison.OrdinalIgnoreCase))
                    {
                        style.BackColor = Color.FromArgb(220, 238, 255);
                        style.ForeColor = Color.FromArgb(0, 89, 170);
                    }
                    else if (cellText.Contains("Đã duyệt", StringComparison.OrdinalIgnoreCase))
                    {
                        style.BackColor = Color.FromArgb(218, 245, 228);
                        style.ForeColor = Color.FromArgb(15, 116, 58);
                    }
                }
                else if (column.Name == "Type")
                {
                    style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    if (cellText.Contains("Nghỉ thưởng", StringComparison.OrdinalIgnoreCase))
                        style.ForeColor = Color.FromArgb(174, 92, 15);
                    else if (cellText.Contains("Nghỉ ốm", StringComparison.OrdinalIgnoreCase))
                        style.ForeColor = Color.FromArgb(115, 50, 180);
                    else
                        style.ForeColor = Color.FromArgb(0, 91, 190);
                }
            };
            return grid;
        }

        private Control BuildEmptyState()
        {
            var host = new Panel
            {
                BackColor = Color.White,
                Dock = DockStyle.Fill
            };

            var content = new TableLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.White,
                Padding = new Padding(20, 8, 20, 8)
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 132));
            content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            content.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var illustration = new Panel
            {
                Width = 340,
                Height = 132,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 0, 4)
            };
            illustration.Paint += (sender, e) => DrawEmptyRequestsIllustration(e.Graphics, illustration.ClientRectangle);

            var title = new Label
            {
                Text = "Chưa có đơn nghỉ phép nào",
                AutoSize = true,
                ForeColor = Color.FromArgb(10, 35, 112),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Anchor = AnchorStyles.None,
                Margin = new Padding(0, 0, 0, 5)
            };
            var description = new Label
            {
                Text = "Không có dữ liệu phù hợp với điều kiện tìm kiếm.",
                AutoSize = true,
                ForeColor = Color.FromArgb(91, 119, 158),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleCenter,
                Anchor = AnchorStyles.None,
                Margin = new Padding(0, 0, 0, 2)
            };

            content.Controls.Add(illustration, 0, 0);
            content.Controls.Add(title, 0, 1);
            content.Controls.Add(description, 0, 2);
            host.Controls.Add(content);

            void CenterContent()
            {
                content.Left = Math.Max(0, (host.ClientSize.Width - content.Width) / 2);
                content.Top = Math.Max(0, (host.ClientSize.Height - content.Height) / 2);
            }

            host.Resize += (s, e) => CenterContent();
            content.SizeChanged += (s, e) => CenterContent();
            CenterContent();
            return host;
        }

        private static void DrawEmptyRequestsIllustration(Graphics graphics, Rectangle bounds)
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            float scale = Math.Min(bounds.Width / 360F, bounds.Height / 154F);
            graphics.TranslateTransform((bounds.Width - 360F * scale) / 2F, (bounds.Height - 154F * scale) / 2F);
            graphics.ScaleTransform(scale, scale);
            bounds = new Rectangle(0, 0, 360, 154);

            using var paleBlue = new SolidBrush(Color.FromArgb(22, 116, 190, 247));
            using var paleBlue2 = new SolidBrush(Color.FromArgb(35, 151, 194, 245));
            using var lineBlue = new Pen(Color.FromArgb(113, 174, 235), 5F)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            using var darkBlue = new Pen(Color.FromArgb(0, 91, 180), 6F)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            using var white = new SolidBrush(Color.White);
            using var paperBrush = new SolidBrush(Color.FromArgb(245, 251, 255));

            // Cụm lá xanh nhạt hai bên, tạo chiều sâu giống hình minh họa trong bản thiết kế.
            graphics.FillEllipse(paleBlue, 54, 48, 88, 68);
            graphics.FillEllipse(paleBlue, 218, 45, 88, 70);
            graphics.FillEllipse(paleBlue2, 82, 20, 43, 32);
            graphics.FillEllipse(paleBlue2, 235, 18, 43, 33);
            graphics.FillEllipse(paleBlue, 68, 91, 52, 32);
            graphics.FillEllipse(paleBlue, 240, 88, 52, 34);
            graphics.FillEllipse(paleBlue2, 43, 72, 34, 24);
            graphics.FillEllipse(paleBlue2, 283, 70, 34, 25);

            // Các lá nhỏ dạng giọt, xoay nhẹ để tạo cụm foliage mềm như mẫu.
            void DrawLeaf(float cx, float cy, float width, float height, float angle)
            {
                var state = graphics.Save();
                graphics.TranslateTransform(cx, cy);
                graphics.RotateTransform(angle);
                using var leaf = new GraphicsPath();
                leaf.AddBezier(0, -height / 2, width / 2, -height / 3, width / 2, height / 3, 0, height / 2);
                leaf.AddBezier(0, height / 2, -width / 2, height / 3, -width / 2, -height / 3, 0, -height / 2);
                graphics.FillPath(paleBlue2, leaf);
                graphics.Restore(state);
            }
            DrawLeaf(72, 65, 30, 46, -38);
            DrawLeaf(105, 102, 26, 41, 34);
            DrawLeaf(288, 64, 31, 47, 38);
            DrawLeaf(254, 103, 26, 41, -34);
            DrawLeaf(48, 91, 22, 34, -58);
            DrawLeaf(312, 90, 22, 34, 58);

            // Tờ hồ sơ và phần kẹp trên đầu.
            float x = bounds.Width / 2f - 48;
            float y = 18;
            using (var documentPath = new GraphicsPath())
            {
                documentPath.AddRoundedRectangle(new RectangleF(x, y + 12, 96, 112), 12);
                graphics.FillPath(paperBrush, documentPath);
                graphics.DrawPath(lineBlue, documentPath);
            }
            graphics.FillRoundedRectangle(paleBlue2, new RectangleF(x + 30, y, 36, 24), 7);
            graphics.FillEllipse(paperBrush, x + 42, y - 4, 12, 12);
            graphics.DrawEllipse(lineBlue, x + 42, y - 4, 12, 12);
            graphics.DrawLine(lineBlue, x + 17, y + 43, x + 77, y + 43);
            graphics.DrawLine(lineBlue, x + 17, y + 61, x + 77, y + 61);
            graphics.DrawLine(lineBlue, x + 17, y + 79, x + 62, y + 79);
            using (var tinyBlue = new Pen(Color.FromArgb(170, 205, 244), 3F))
            {
                graphics.DrawLine(tinyBlue, x + 17, y + 94, x + 48, y + 94);
                graphics.DrawLine(tinyBlue, x + 17, y + 105, x + 58, y + 105);
            }

            // Kính lúp đặt lệch phải, giống minh họa trạng thái rỗng trong bản thiết kế.
            graphics.FillEllipse(white, x + 72, y + 69, 48, 48);
            graphics.DrawEllipse(darkBlue, x + 75, y + 68, 43, 43);
            graphics.DrawLine(darkBlue, x + 110, y + 105, x + 137, y + 132);

            // Một vài nét lá trang trí hai bên.
            graphics.DrawArc(lineBlue, x - 88, y + 55, 50, 48, 210, 110);
            graphics.DrawArc(lineBlue, x + 130, y + 50, 50, 48, 220, 110);
        }

        private Control BuildRules()
        {
            var outer = new LeaveCardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderColor = _border,
                Radius = 13,
                Padding = new Padding(7),
                Margin = new Padding(0, 2, 0, 0)
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.White,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // Thanh tiêu đề theo bản thiết kế: biểu tượng quyển sổ và nền xanh bo góc.
            var heading = new RoundedHeaderPanel
            {
                Dock = DockStyle.Fill,
                Radius = 7,
                FillColor = Color.FromArgb(218, 233, 255),
                Margin = Padding.Empty
            };
            var headingContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(12, 0, 8, 0)
            };
            var bookIcon = new RuleBookIcon
            {
                Location = new Point(8, 5),
                Size = new Size(20, 20),
                BackColor = Color.Transparent
            };
            var headingText = new Label
            {
                Text = "QUY ĐỊNH TÍNH PHÉP",
                AutoSize = true,
                Location = new Point(42, 2),
                ForeColor = _navy,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = Color.Transparent
            };
            headingContent.Controls.Add(bookIcon);
            headingContent.Controls.Add(headingText);
            heading.Controls.Add(headingContent);

            // Bốn cột riêng biệt giúp đường phân cách nằm giữa hai nhóm nội dung,
            // không phủ lên các nhãn và không làm co hẹp chữ.
            var body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Color.White,
                Padding = new Padding(8, 5, 8, 3),
                Margin = Padding.Empty
            };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 1));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            var illustration = new RuleCalendarCheck
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 4, 0)
            };

            var left = CreateRuleText(
                "Cán bộ từ Trung sĩ trở lên: 15 ngày/năm.",
                "Chiến sĩ cấp Hạ sĩ: 10 ngày/năm.",
                "Binh nhì, Binh nhất: không có phép năm, chỉ nghỉ thưởng khi Admin duyệt.",
                "Cứ đủ 5 năm thâm niên: +1 ngày phép (làm tròn xuống).");
            var divider = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(190, 201, 218),
                Margin = new Padding(0, 5, 0, 5)
            };
            var right = CreateRuleText(
                "Chu kỳ phép: năm dương lịch.",
                "Thứ 7, Chủ nhật không trừ phép năm.",
                "Nghỉ ốm không trừ phép năm.",
                "Phép năm duyệt qua Chỉ huy và Admin.",
                "Nghỉ thưởng: Admin duyệt, không giới hạn hạn mức.");

            body.Controls.Add(illustration, 0, 0);
            body.Controls.Add(left, 1, 0);
            body.Controls.Add(divider, 2, 0);
            body.Controls.Add(right, 3, 0);
            layout.Controls.Add(heading, 0, 0);
            layout.Controls.Add(body, 0, 1);
            outer.Controls.Add(layout);
            return outer;
        }

        private Control CreateRuleText(params string[] lines)
        {
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = lines.Length,
                BackColor = Color.White,
                Padding = new Padding(10, 1, 8, 1),
                Margin = Padding.Empty
            };

            for (int i = 0; i < lines.Length; i++)
            {
                panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / lines.Length));
                var row = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = Padding.Empty };
                // Dấu tick được vẽ bằng vector thay cho glyph font để tránh
                // bị cắt phần dưới khi chiều cao từng dòng thay đổi theo DPI.
                var tick = new RuleTickIcon
                {
                    Dock = DockStyle.Left,
                    Width = 22,
                    BackColor = Color.White
                };
                var text = new Label
                {
                    Text = lines[i],
                    Dock = DockStyle.Fill,
                    ForeColor = _navy,
                    Font = new Font("Segoe UI", 9.4F, FontStyle.Regular),
                    TextAlign = ContentAlignment.MiddleCenter,
                    AutoEllipsis = false,
                    UseCompatibleTextRendering = true,
                    BackColor = Color.White
                };
                row.Controls.Add(text);
                row.Controls.Add(tick);
                panel.Controls.Add(row, 0, i);
            }
            return panel;
        }

        /// <summary>Biểu tượng quyển sổ nhỏ trên thanh tiêu đề Quy định tính phép.</summary>
        private sealed class RuleTickIcon : Control
        {
            public RuleTickIcon()
            {
                SetStyle(ControlStyles.UserPaint |
                         ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.OptimizedDoubleBuffer, true);
                BackColor = Color.White;
                Margin = Padding.Empty;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (var pen = new Pen(Color.FromArgb(0, 91, 190), 1.8F))
                {
                    pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                    pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

                    float centerY = ClientSize.Height / 2F;
                    float startX = 5F;
                    float startY = centerY + 0.5F;
                    e.Graphics.DrawLine(pen, startX, startY, startX + 4F, startY + 4F);
                    e.Graphics.DrawLine(pen, startX + 4F, startY + 4F, startX + 13F, startY - 7F);
                }
            }
        }

        private sealed class RuleBookIcon : Control
        {
            public RuleBookIcon()
            {
                // Control tùy chỉnh phải bật SupportsTransparentBackColor trước khi
                // gán BackColor = Color.Transparent ở BuildRules().
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                         ControlStyles.SupportsTransparentBackColor, true);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(Color.FromArgb(0, 78, 160), 1.8F);
                using var fill = new SolidBrush(Color.FromArgb(0, 91, 190));
                g.DrawLine(pen, 9, 3, 9, 18);
                g.DrawLine(pen, 10, 4, 17, 4);
                g.DrawLine(pen, 10, 17, 17, 17);
                g.DrawLine(pen, 10, 4, 10, 17);
                g.DrawLine(pen, 17, 4, 17, 17);
                g.DrawLine(pen, 2, 4, 7, 4);
                g.DrawLine(pen, 2, 17, 7, 17);
                g.DrawLine(pen, 2, 4, 2, 17);
                g.DrawLine(pen, 3, 7, 7, 7);
                g.DrawLine(pen, 3, 10, 7, 10);
                g.DrawLine(pen, 3, 13, 7, 13);
            }
        }

        /// <summary>Minh họa lịch có dấu xác nhận, vẽ vector để không phụ thuộc tài nguyên ảnh.</summary>
        private sealed class RuleCalendarCheck : Control
        {
            public RuleCalendarCheck()
            {
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float scale = Math.Min((ClientSize.Width - 12) / 94F, (ClientSize.Height - 8) / 94F);
                if (scale <= 0) return;
                float ox = (ClientSize.Width - 94F * scale) / 2F;
                float oy = (ClientSize.Height - 94F * scale) / 2F;
                var state = g.Save();
                g.TranslateTransform(ox, oy);
                g.ScaleTransform(scale, scale);

                using var pale = new SolidBrush(Color.FromArgb(225, 239, 255));
                using var blue = new Pen(Color.FromArgb(72, 151, 231), 3F) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };
                using var white = new SolidBrush(Color.White);
                using var dark = new SolidBrush(Color.FromArgb(45, 130, 220));

                // Quầng nền nhẹ phía sau biểu tượng.
                g.FillEllipse(pale, 7, 25, 30, 30);
                g.FillEllipse(pale, 58, 20, 30, 30);
                g.FillEllipse(pale, 18, 59, 25, 24);

                // Thân lịch.
                using (var calendarPath = new GraphicsPath())
                {
                    calendarPath.AddRoundedRectangle(new RectangleF(17, 17, 62, 65), 7);
                    g.FillPath(white, calendarPath);
                    g.DrawPath(blue, calendarPath);
                }
                g.DrawLine(blue, 17, 32, 79, 32);
                g.DrawLine(blue, 31, 10, 31, 23);
                g.DrawLine(blue, 63, 10, 63, 23);
                g.DrawLine(blue, 29, 45, 39, 45);
                g.DrawLine(blue, 47, 45, 65, 45);
                g.DrawLine(blue, 29, 57, 39, 57);
                g.DrawLine(blue, 47, 57, 65, 57);

                // Dấu xác nhận ở góc dưới phải.
                g.FillEllipse(dark, 57, 55, 32, 32);
                using (var checkPen = new Pen(Color.White, 3F) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                {
                    g.DrawLine(checkPen, 65, 71, 71, 77);
                    g.DrawLine(checkPen, 71, 77, 82, 64);
                }
                g.Restore(state);
            }
        }

        /// <summary>
        /// Màn hình Quản lý đơn nghỉ phép theo bản thiết kế: bộ lọc, thanh thao tác,
        /// bảng dữ liệu có chọn nhiều dòng và phân trang. Không nạp dữ liệu giả;
        /// lớp nghiệp vụ có thể bind dữ liệu thật vào dgvRequests sau này.
        /// </summary>
        private void ShowRequestManagementPage()
        {
            _showingRequestList = true;
            SuspendLayout();
            Controls.Clear();
            BackColor = Color.FromArgb(244, 248, 255);
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = BackColor,
                Padding = new Padding(16, 8, 16, 8),
                ColumnCount = 1,
                RowCount = 3
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.Controls.Add(BuildBanner(), 0, 0);
            root.Controls.Add(BuildNavigation(), 0, 1);
            root.Controls.Add(BuildRequestManagementCard(), 0, 2);
            Controls.Add(root);
            ResumeLayout(true);
            LoadRequestsFromDatabase();
        }

        private Control BuildRequestManagementCard()
        {
            var card = new LeaveCardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderColor = _border,
                Radius = 13,
                Padding = new Padding(7),
                Margin = new Padding(0, 3, 0, 5)
            };
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                ColumnCount = 1,
                RowCount = 4,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var heading = new RoundedHeaderPanel
            {
                Dock = DockStyle.Fill,
                FillColor = Color.FromArgb(224, 238, 255),
                Radius = 9,
                Margin = new Padding(0, 0, 0, 5)
            };
            var headingIcon = new Panel { Dock = DockStyle.Left, Width = 48, BackColor = Color.Transparent };
            headingIcon.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(Color.FromArgb(0, 91, 190), 2.6F);
                using var brush = new SolidBrush(Color.FromArgb(0, 91, 190));
                float y = (headingIcon.ClientSize.Height - 22F) / 2F;
                for (int i = 0; i < 3; i++) { e.Graphics.FillEllipse(brush, 10, y + 2, 4.5F, 4.5F); e.Graphics.DrawLine(pen, 21, y + 4.2F, 36, y + 4.2F); y += 8.5F; }
            };
            heading.Controls.Add(new Label
            {
                Text = "QUẢN LÝ ĐƠN NGHỈ PHÉP",
                Dock = DockStyle.Fill,
                ForeColor = _navy,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(52, 0, 0, 1),
                BackColor = Color.Transparent
            });
            heading.Controls.Add(headingIcon);

            var filters = BuildRequestFilters();
            var actions = BuildRequestActions();
            var gridHost = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = Padding.Empty,
                Margin = Padding.Empty,
                ColumnCount = 1,
                RowCount = 2
            };
            gridHost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            gridHost.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            gridHost.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            var dgvRequests = BuildRequestGrid();
            dgvRequests.Name = "dgvLeaveRequests";
            _dgvRequests = dgvRequests;
            gridHost.Controls.Add(dgvRequests, 0, 0);
            gridHost.Controls.Add(BuildRequestPagination(), 0, 1);
            // Lưu tham chiếu trên Form để tầng dữ liệu có thể bind sau khi hoàn thiện repository/service.
            gridHost.Tag = dgvRequests;

            layout.Controls.Add(heading, 0, 0);
            layout.Controls.Add(filters, 0, 1);
            layout.Controls.Add(actions, 0, 2);
            layout.Controls.Add(gridHost, 0, 3);
            card.Controls.Add(layout);
            return card;
        }

        private Control BuildRequestFilters()
        {
            // Sáu vùng riêng giúp nhãn và ô lọc luôn nằm cùng một hàng, không bị rớt xuống dưới.
            var row = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 6,
                RowCount = 1,
                BackColor = Color.White,
                Margin = Padding.Empty,
                Padding = new Padding(1, 1, 1, 1)
            };
            float[] widths = { 17F, 20F, 19F, 21F, 16F, 7F };
            foreach (float w in widths) row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, w));
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var searchHost = new RoundedInputPanel
            {
                Dock = DockStyle.Fill,
                Radius = 7,
                BorderColor = Color.FromArgb(207, 220, 239),
                BackColor = Color.White,
                Margin = new Padding(2, 2, 6, 2),
                // Chừa khoảng đệm trên/dưới để TextBox không chạm hoặc che đường viền bo góc.
                Padding = new Padding(8, 4, 5, 4)
            };
            var search = new TextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 8.8F),
                ForeColor = Color.Gray,
                Text = "⌕  Tìm CBCS, mã hồ sơ...",
                TextAlign = HorizontalAlignment.Left,
                Margin = Padding.Empty
            };
            search.GotFocus += (s, e) => { if (search.ForeColor == Color.Gray) { search.Text = ""; search.ForeColor = Color.FromArgb(25, 40, 65); } };
            search.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(search.Text)) { search.Text = "⌕  Tìm CBCS, mã hồ sơ..."; search.ForeColor = Color.Gray; } };
            searchHost.Controls.Add(search);

            Control unit = CreateManagementFilter("Đơn vị:", "Tất cả đơn vị", 82, "Đại đội 1", "Đại đội 2", "Đại đội 3");
            Control type = CreateManagementFilter("Loại nghỉ:", "Tất cả", 86, "Phép năm", "Nghỉ ốm", "Nghỉ thưởng");
            Control status = CreateManagementFilter("Trạng thái:", "Tất cả", 94, "Chờ Chỉ huy", "Chờ Admin", "Đã duyệt", "Từ chối");

            var dateHost = new RoundedInputPanel
            {
                Dock = DockStyle.Fill,
                Radius = 7,
                BorderColor = Color.FromArgb(207, 220, 239),
                BackColor = Color.White,
                Margin = new Padding(2, 2, 3, 2),
                // Tạo khoảng hở để DateTimePicker nằm gọn trong khung viền.
                Padding = new Padding(3, 3, 3, 3)
            };
            var dateLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, BackColor = Color.Transparent, Margin = Padding.Empty };
            dateLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47));
            dateLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 18));
            dateLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 53));
            dateLayout.Controls.Add(CreateDatePicker(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)), 0, 0);
            dateLayout.Controls.Add(new Label { Text = "–", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = _navy, Font = new Font("Segoe UI", 9F, FontStyle.Bold) }, 1, 0);
            dateLayout.Controls.Add(CreateDatePicker(DateTime.Today), 2, 0);
            dateHost.Controls.Add(dateLayout);

            var export = new ExcelExportButton
            {
                Text = "Excel",
                Dock = DockStyle.Fill,
                Radius = 8,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(3, 2, 0, 2)
            };
            export.Click += (s, e) => ShowComingSoon("Xuất danh sách đơn ra Excel");

            row.Controls.Add(searchHost, 0, 0);
            row.Controls.Add(unit, 1, 0);
            row.Controls.Add(type, 2, 0);
            row.Controls.Add(status, 3, 0);
            row.Controls.Add(dateHost, 4, 0);
            row.Controls.Add(export, 5, 0);
            return row;
        }

        private Control CreateManagementFilter(string label, string initial, int labelWidth, params string[] options)
        {
            var host = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.White,
                Margin = new Padding(2, 2, 4, 2),
                Padding = Padding.Empty,
                MinimumSize = new Size(labelWidth + 105, 30)
            };
            host.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            host.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, labelWidth));
            host.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            host.Controls.Add(new Label
            {
                // Dùng khoảng trắng không ngắt dòng để nhãn luôn nằm trên một hàng.
                Text = label.Replace(" ", "\u00A0"),
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(18, 30, 55),
                Font = new Font("Segoe UI", 8.4F, FontStyle.Bold),
                Margin = Padding.Empty,
                Padding = new Padding(2, 0, 2, 0),
                AutoEllipsis = true,
                UseMnemonic = false
            }, 0, 0);
            var comboHost = new RoundedInputPanel
            {
                Dock = DockStyle.Fill,
                Radius = 7,
                BorderColor = Color.FromArgb(207, 220, 239),
                BackColor = Color.White,
                Margin = new Padding(1, 2, 1, 2),
                // Giữ ComboBox cách đều đường viền trên và dưới.
                Padding = new Padding(3, 2, 3, 2)
            };
            var combo = new FilterComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.4F),
                BackColor = Color.White,
                Height = 22,
                ForeColor = Color.FromArgb(25, 40, 65),
                IntegralHeight = false,
                DropDownHeight = 220,
                Margin = Padding.Empty
            };
            combo.Items.Add(initial);
            foreach (var item in options) combo.Items.Add(item);
            combo.SelectedIndex = 0;
            comboHost.Controls.Add(combo);
            host.Controls.Add(comboHost, 1, 0);
            return host;
        }

        private Control BuildRequestActions()
        {
            var bar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 6,
                RowCount = 1,
                BackColor = Color.FromArgb(250, 252, 255),
                Margin = Padding.Empty,
                Padding = new Padding(2, 4, 2, 4)
            };
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 148));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            AddActionButton(bar, "✓  Duyệt đơn", Color.FromArgb(225, 248, 234), Color.FromArgb(20, 133, 64), 0);
            AddActionButton(bar, "◷  Từ chối", Color.FromArgb(255, 235, 235), Color.FromArgb(205, 45, 45), 1);
            AddActionButton(bar, "⊕  Xem chi tiết", Color.FromArgb(232, 243, 255), Color.FromArgb(0, 91, 190), 2);
            AddActionButton(bar, "✎  Sửa đơn", Color.FromArgb(232, 243, 255), Color.FromArgb(0, 91, 190), 3);
            AddActionButton(bar, "⊗  Hủy đơn", Color.FromArgb(232, 243, 255), Color.FromArgb(0, 91, 190), 4);
            bar.Controls.Add(new Label { Name = "lblSelectedCount", Text = "Đã chọn: 0 đơn", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, ForeColor = _navy, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Padding = new Padding(0, 0, 5, 0) }, 5, 0);
            return bar;
        }

        private void AddActionButton(TableLayoutPanel parent, string text, Color fill, Color fore, int column)
        {
            var button = new RoundedActionButton
            {
                Text = text,
                Dock = DockStyle.Fill,
                FillColor = fill,
                BorderColor = Color.FromArgb(174, 205, 245),
                ForeColor = fore,
                Font = new Font("Segoe UI", 8.9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(2, 1, 7, 1),
                Radius = 8
            };
            button.Click += (s, e) => ShowComingSoon(text.Trim());
            parent.Controls.Add(button, column, 0);
        }

        private Control BuildRequestPagination()
        {
            var footer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = Color.FromArgb(249, 251, 255),
                Margin = Padding.Empty,
                Padding = new Padding(5, 4, 4, 3)
            };
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            footer.Controls.Add(new Label
            {
                Text = "Hiển thị 0 / 0 đơn",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = _navy,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold)
            }, 0, 0);
            var pages = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.FromArgb(249, 251, 255),
                Anchor = AnchorStyles.None,
                AutoSize = false,
                Padding = new Padding(0, 2, 0, 0)
            };
            foreach (string caption in new[] { "≪", "‹", "1", "›", "≫" })
            {
                var b = new RoundedActionButton
                {
                    Text = caption,
                    Width = 34,
                    Height = 30,
                    Radius = 7,
                    FillColor = caption == "1" ? Color.FromArgb(0, 91, 220) : Color.White,
                    BorderColor = Color.FromArgb(205, 222, 246),
                    ForeColor = caption == "1" ? Color.White : Color.FromArgb(0, 91, 190),
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Margin = new Padding(3, 0, 3, 0),
                    Cursor = Cursors.Hand,
                    HoverFillColor = caption == "1" ? Color.FromArgb(0, 105, 235) : Color.FromArgb(232, 243, 255)
                };
                b.BackColor = pages.BackColor;
                b.Click += (sender, args) =>
                {
                    foreach (Control item in pages.Controls)
                    {
                        if (item is RoundedActionButton pageButton)
                        {
                            bool active = pageButton == b || (b.Text != "1" && pageButton.Text == "1");
                            pageButton.FillColor = active ? Color.FromArgb(0, 91, 220) : Color.White;
                            pageButton.ForeColor = active ? Color.White : Color.FromArgb(0, 91, 190);
                            pageButton.Invalidate();
                        }
                    }
                };
                pages.Controls.Add(b);
            }
            footer.Controls.Add(pages, 1, 0);
            var right = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 4, 0, 0)
            };
            var size = new ComboBox
            {
                Width = 66,
                Height = 27,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F),
                FlatStyle = FlatStyle.Flat
            };
            size.Items.AddRange(new object[] { "10", "20", "50", "100" });
            size.SelectedIndex = 0;
            right.Controls.Add(size);
            right.Controls.Add(new Label
            {
                Text = "Số dòng/trang:",
                AutoSize = true,
                ForeColor = _navy,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                Margin = new Padding(0, 5, 7, 0)
            });
            footer.Controls.Add(right, 2, 0);
            return footer;
        }

        private DataGridView BuildRequestGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AllowUserToResizeColumns = false,
                ReadOnly = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = true,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(224, 234, 248),
                Font = new Font("Segoe UI", 9F),
                ColumnHeadersHeight = 36,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                RowTemplate = { Height = 42 },
                ScrollBars = ScrollBars.Vertical
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(220, 235, 255);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = _navy;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(20, 35, 65);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(231, 241, 255);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 35, 65);
            grid.DefaultCellStyle.Padding = new Padding(3, 1, 3, 1);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 255);

            var selectAll = new DataGridViewCheckBoxColumn { Name = "Select", HeaderText = "", FillWeight = 35, MinimumWidth = 32 };
            grid.Columns.Add(selectAll);
            string[] names = { "STT", "RequestNo", "Personnel", "Position", "LeaveType", "Period", "Days", "Status", "Step", "Actions" };
            string[] headers = { "STT", "Số đơn", "CBCS", "Chức vụ / Cấp bậc", "Loại nghỉ", "Thời gian nghỉ", "Số ngày", "Trạng thái", "Bước xử lý", "Thao tác" };
            float[] weights = { 34, 78, 110, 115, 90, 125, 48, 92, 75, 88 };
            for (int i = 0; i < names.Length; i++)
            {
                grid.Columns.Add(names[i], headers[i]);
                var createdColumn = grid.Columns[names[i]];
                if (createdColumn == null) continue;
                createdColumn.FillWeight = weights[i];
                createdColumn.MinimumWidth = i == 3 || i == 5 ? 105 : (i == 9 ? 82 : 48);
                createdColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            var selectColumn = grid.Columns["Select"];
            if (selectColumn != null) selectColumn.ReadOnly = false;
            for (int i = 1; i < grid.Columns.Count; i++) grid.Columns[i].ReadOnly = true;
            grid.CellContentClick += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 || grid.Columns[e.ColumnIndex]?.Name != "Select") return;
                grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
                int count = 0;
                foreach (DataGridViewRow r in grid.Rows) if (Convert.ToBoolean(r.Cells["Select"].Value ?? false)) count++;
                var label = FindControlByName(this, "lblSelectedCount") as Label;
                if (label != null) label.Text = $"Đã chọn: {count} đơn";
            };
            if (selectColumn != null) selectColumn.HeaderCell = new DataGridViewCheckBoxHeaderCell();
            grid.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
                var column = grid.Columns[e.ColumnIndex];
                var style = e.CellStyle;
                if (column == null || style == null) return;
                string col = column.Name;
                string value = Convert.ToString(e.Value) ?? string.Empty;
                if (col == "Status" || col == "LeaveType" || col == "Step" || col == "Actions")
                {
                    style.BackColor = e.RowIndex % 2 == 0 ? Color.White : Color.FromArgb(249, 251, 255);
                    style.SelectionBackColor = style.BackColor;
                    style.ForeColor = Color.Transparent;
                    style.SelectionForeColor = Color.Transparent;
                    style.Padding = new Padding(2);
                }
            };

            // Vẽ thẻ bo góc cho Loại nghỉ, Trạng thái, Bước xử lý và ba nút thao tác.
            grid.CellPainting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
                string col = grid.Columns[e.ColumnIndex].Name;
                if (col != "LeaveType" && col != "Status" && col != "Step" && col != "Actions") return;
                e.PaintBackground(e.ClipBounds, true);
                if (e.Graphics is not Graphics g) return;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle cell = e.CellBounds;
                if (col == "Actions")
                {
                    string[] glyphs = { "◉", "✎", "⋯" };
                    int w = Math.Min(25, Math.Max(20, (cell.Width - 14) / 3));
                    int gap = 3;
                    int total = w * 3 + gap * 2;
                    int x = cell.X + (cell.Width - total) / 2;
                    for (int i = 0; i < glyphs.Length; i++)
                    {
                        Rectangle r = new Rectangle(x + i * (w + gap), cell.Y + (cell.Height - 27) / 2, w, 27);
                        using var path = RoundedPath(r, 6);
                        using var fill = new SolidBrush(Color.White);
                        using var border = new Pen(Color.FromArgb(195, 216, 245));
                        g.FillPath(fill, path); g.DrawPath(border, path);
                        using var glyphFont = new Font("Segoe UI Symbol", 10F, FontStyle.Bold);
                        TextRenderer.DrawText(g, glyphs[i], glyphFont, r,
                            Color.FromArgb(0, 91, 190), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                    }
                }
                else
                {
                    string value = Convert.ToString(e.FormattedValue) ?? string.Empty;
                    Color back = Color.FromArgb(225, 240, 255);
                    Color fore = Color.FromArgb(0, 91, 190);
                    if (col == "Status")
                    {
                        if (value.Contains("Chờ")) { back = Color.FromArgb(255, 241, 211); fore = Color.FromArgb(137, 78, 0); }
                        else if (value.Contains("Đã duyệt")) { back = Color.FromArgb(218, 245, 228); fore = Color.FromArgb(15, 116, 58); }
                        else if (value.Contains("Từ chối")) { back = Color.FromArgb(255, 225, 225); fore = Color.FromArgb(180, 35, 35); }
                    }
                    else if (col == "LeaveType")
                    {
                        if (value.Contains("Nghỉ thưởng")) { back = Color.FromArgb(255, 239, 211); fore = Color.FromArgb(174, 92, 15); }
                        else if (value.Contains("Nghỉ ốm")) { back = Color.FromArgb(242, 226, 255); fore = Color.FromArgb(115, 50, 180); }
                    }
                    else if (col == "Step")
                    {
                        back = value.Contains("Hoàn tất") ? Color.FromArgb(232, 248, 237) : Color.FromArgb(232, 243, 255);
                        fore = value.Contains("Hoàn tất") ? Color.FromArgb(20, 125, 62) : Color.FromArgb(0, 91, 190);
                    }
                    using var font = new Font("Segoe UI", 8.4F, FontStyle.Bold);
                    Size textSize = TextRenderer.MeasureText(value, font);
                    int chipWidth = Math.Min(cell.Width - 8, Math.Max(54, textSize.Width + 20));
                    Rectangle chip = new Rectangle(cell.X + (cell.Width - chipWidth) / 2,
                        cell.Y + (cell.Height - 27) / 2, chipWidth, 27);
                    using var path = RoundedPath(chip, 7);
                    using var brush = new SolidBrush(back);
                    g.FillPath(brush, path);
                    TextRenderer.DrawText(g, value, font, chip, fore,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                }
                e.Handled = true;
            };

            grid.CellMouseClick += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 || grid.Columns[e.ColumnIndex].Name != "Actions") return;
                Rectangle cell = grid.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                int w = Math.Min(25, Math.Max(20, (cell.Width - 14) / 3));
                int gap = 3;
                int total = w * 3 + gap * 2;
                int x0 = (cell.Width - total) / 2;
                int localX = e.X;
                int index = -1;
                for (int i = 0; i < 3; i++)
                {
                    Rectangle hit = new Rectangle(x0 + i * (w + gap), 0, w, cell.Height);
                    if (hit.Contains(localX, e.Y)) { index = i; break; }
                }
                if (index < 0) return;
                string requestNo = Convert.ToString(grid.Rows[e.RowIndex].Cells["RequestNo"].Value) ?? "";
                string person = Convert.ToString(grid.Rows[e.RowIndex].Cells["Personnel"].Value) ?? "";
                if (index == 0)
                    MessageBox.Show($"Thông tin đơn: {requestNo}\nCBCS: {person}", "Chi tiết đơn nghỉ phép", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else if (index == 1)
                    MessageBox.Show($"Đã chọn đơn {requestNo} để chỉnh sửa. Biểu mẫu chỉnh sửa sẽ được kết nối với dữ liệu khi hoàn thiện nghiệp vụ.", "Sửa đơn nghỉ phép", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                {
                    var menu = new ContextMenuStrip();
                    menu.Items.Add("Xem chi tiết", null, (sender, args) => MessageBox.Show($"Đơn: {requestNo}\nCBCS: {person}", "Chi tiết đơn"));
                    menu.Items.Add("Sửa đơn", null, (sender, args) => MessageBox.Show($"Đã chọn đơn {requestNo} để sửa.", "Sửa đơn"));
                    menu.Items.Add("Hủy đơn", null, (sender, args) =>
                    {
                        if (MessageBox.Show($"Bạn có chắc muốn hủy đơn {requestNo}?", "Xác nhận hủy đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                            MessageBox.Show("Chức năng hủy đơn sẽ được kết nối với dữ liệu CSDL ở bước triển khai nghiệp vụ.", "Hủy đơn");
                    });
                    menu.Show(grid, grid.PointToClient(Cursor.Position));
                }
            };

            // Không nạp dữ liệu mẫu. Bảng để trống cho đến khi được bind dữ liệu thật từ CSDL.
            grid.RowTemplate.Height = 48;
            grid.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            if (grid.Columns["Personnel"] is DataGridViewColumn personnelColumn)
                personnelColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            if (grid.Columns["RequestNo"] is DataGridViewColumn requestNoColumn)
            {
                requestNoColumn.DefaultCellStyle.ForeColor = Color.FromArgb(10, 35, 112);
                requestNoColumn.DefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            }
            if (grid.Columns["Step"] is DataGridViewColumn stepColumn)
            {
                stepColumn.DefaultCellStyle.ForeColor = Color.FromArgb(0, 91, 190);
                stepColumn.DefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            }

            // Bo góc hai đầu của dải tiêu đề (cột checkbox bên trái và cột Thao tác bên phải).
            grid.CellPainting += (s, e) =>
            {
                if (e.RowIndex != -1 || e.ColumnIndex != 0 && e.ColumnIndex != grid.Columns.Count - 1) return;
                e.PaintBackground(e.ClipBounds, false);
                // Graphics có thể được nullable annotation đánh dấu; kiểm tra trước khi sử dụng.
                if (e.Graphics is not Graphics graphics) return;
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle r = e.CellBounds;
                using var path = new GraphicsPath();
                int radius = 8;
                if (e.ColumnIndex == 0)
                {
                    path.AddArc(r.X, r.Y, radius * 2, radius * 2, 180, 90);
                    path.AddLine(r.X + radius, r.Y, r.Right, r.Y);
                    path.AddLine(r.Right, r.Y, r.Right, r.Bottom);
                    path.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
                    path.AddLine(r.X, r.Bottom, r.X, r.Y + radius);
                }
                else
                {
                    path.AddLine(r.X, r.Y, r.Right - radius, r.Y);
                    path.AddArc(r.Right - radius * 2, r.Y, radius * 2, radius * 2, 270, 90);
                    path.AddLine(r.Right, r.Y + radius, r.Right, r.Bottom);
                    path.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
                    path.AddLine(r.X, r.Bottom, r.X, r.Y);
                }
                path.CloseFigure();
                using var brush = new SolidBrush(Color.FromArgb(220, 235, 255));
                graphics.FillPath(brush, path);
                if (e.ColumnIndex == 0)
                {
                    var checkBounds = new Rectangle(r.X + (r.Width - 16) / 2, r.Y + (r.Height - 16) / 2, 16, 16);
                    ControlPaint.DrawCheckBox(graphics, checkBounds, ButtonState.Normal);
                }
                else
                    TextRenderer.DrawText(graphics, Convert.ToString(e.FormattedValue) ?? "",
                        e.CellStyle?.Font ?? grid.ColumnHeadersDefaultCellStyle.Font ?? grid.Font,
                        Rectangle.Inflate(r, -3, 0), _navy, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                e.Handled = true;
            };
            return grid;
        }

        private static GraphicsPath RoundedPath(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            int d = Math.Max(2, Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height)));
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static Control? FindControlByName(Control parent, string name)
        {
            foreach (Control c in parent.Controls)
            {
                if (c.Name == name) return c;
                Control? found = FindControlByName(c, name);
                if (found != null) return found;
            }
            return null;
        }

        private void OpenCreateRequestDialog()
        {
            using var dialog = new FrmLeaveRequest();
            var owner = FindForm() ?? this;
            double oldOpacity = owner is Form ownerForm ? ownerForm.Opacity : 1d;
            try
            {
                if (owner is Form form) form.Opacity = 0.58d;
                if (dialog.ShowDialog(owner) == DialogResult.OK)
                    ShowRequestManagementPage();
            }
            finally
            {
                if (owner is Form form && !form.IsDisposed) form.Opacity = oldOpacity;
            }
        }

        private void LoadRequestsFromDatabase()
        {
            if (_dgvRequests == null || _dgvRequests.IsDisposed) return;
            try
            {
                using var db = new ApplicationDbContext();
                var requests = db.LeaveRequests
                    .AsNoTracking()
                    .Include(x => x.Personnel)
                    .OrderByDescending(x => x.CreatedAt)
                    .ThenByDescending(x => x.LeaveRequestId)
                    .ToList();

                _dgvRequests.Rows.Clear();
                int index = 1;
                foreach (var request in requests)
                {
                    var person = request.Personnel;
                    string name = person == null ? "(Không xác định)" :
                        $"{person.HoTen}\n{person.SoHieu}";
                    string position = person == null ? "—" :
                        string.Join(" - ", new[] { person.ChucVu, person.CapBacHam }
                            .Where(x => !string.IsNullOrWhiteSpace(x)));
                    string type = request.LeaveType switch
                    {
                        "Annual" => "Phép năm",
                        "Reward" => "Nghỉ thưởng",
                        "Sick" => "Nghỉ ốm",
                        _ => request.LeaveType
                    };
                    string status = request.Status switch
                    {
                        "PendingCommander" => "Chờ Chỉ huy",
                        "PendingAdmin" => "Chờ Admin",
                        "Pending" => "Chờ Admin",
                        "Approved" => "Đã duyệt",
                        "Rejected" => "Từ chối",
                        "Cancelled" => "Đã hủy",
                        _ => request.Status
                    };
                    string step = request.Status switch
                    {
                        "PendingCommander" => "Bước 1/2",
                        "PendingAdmin" => "Bước 2/2",
                        "Pending" => "Bước 2/2",
                        "Approved" or "Rejected" or "Cancelled" => "Hoàn tất",
                        _ => "—"
                    };
                    string requestNo = $"DP{request.CreatedAt:yyyy}-{request.LeaveRequestId:0000}";
                    string period = $"{request.StartDate:dd-MM-yyyy} đến\n{request.EndDate:dd-MM-yyyy}";
                    _dgvRequests.Rows.Add(false, index++, requestNo, name, position, type,
                        period, request.RequestedDays, status, step, "◉   ✎   ⋯");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh sách đơn nghỉ phép từ cơ sở dữ liệu.\n\n" + ex.Message,
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowComingSoon(string feature)
        {
            MessageBox.Show($"Chức năng \"{feature}\" sẽ được triển khai ở bước tiếp theo.",
                "Quản lý nghỉ phép", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    /// <summary>Nút bo góc tự vẽ, có hover ổn định và không xuất hiện nền chữ nhật native.</summary>
    internal sealed class RoundedActionButton : Button
    {
        public int Radius { get; set; } = 8;
        public Color FillColor { get; set; } = Color.White;
        public Color BorderColor { get; set; } = Color.FromArgb(205, 222, 246);
        public Color HoverFillColor { get; set; } = Color.FromArgb(232, 243, 255);
        private bool _hovered;
        private bool _pressed;

        public RoundedActionButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; _pressed = false; Invalidate(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _pressed = false; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(BackColor);
            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            using var path = new GraphicsPath();
            path.AddRoundedRectangle(bounds, Radius);
            Color fill = _pressed ? ControlPaint.Dark(FillColor, .04F) : _hovered ? HoverFillColor : FillColor;
            using var brush = new SolidBrush(fill);
            using var pen = new Pen(BorderColor, 1F);
            e.Graphics.FillPath(brush, path);
            e.Graphics.DrawPath(pen, path);
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }
    }

    internal sealed class DataGridViewCheckBoxHeaderCell : DataGridViewColumnHeaderCell
    {
        protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds,
            int rowIndex, DataGridViewElementStates dataGridViewElementState, object? value,
            object? formattedValue, string? errorText, DataGridViewCellStyle cellStyle,
            DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts)
        {
            base.Paint(graphics, clipBounds, cellBounds, rowIndex, dataGridViewElementState,
                value, formattedValue, errorText, cellStyle, advancedBorderStyle,
                paintParts & ~DataGridViewPaintParts.ContentForeground);
            var box = new Rectangle(cellBounds.X + (cellBounds.Width - 16) / 2,
                cellBounds.Y + (cellBounds.Height - 16) / 2, 16, 16);
            ControlPaint.DrawCheckBox(graphics, box, ButtonState.Normal);
        }
    }

    /// <summary>Thanh tiêu đề nền xanh nhạt có bo góc và chống cắt chữ.</summary>
    internal sealed class RoundedHeaderPanel : Panel
    {
        public int Radius { get; set; } = 9;
        public Color FillColor { get; set; } = Color.FromArgb(218, 233, 255);
        public RoundedHeaderPanel()
        {
            // Panel tùy chỉnh có BackColor trong suốt để hiển thị nền cha ở các góc bo.
            // Phải bật style này trước khi gán Color.Transparent.
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var r = ClientRectangle; r.Width -= 1; r.Height -= 1;
            using var path = new GraphicsPath();
            path.AddRoundedRectangle(r, Radius);
            using var brush = new SolidBrush(FillColor);
            e.Graphics.FillPath(brush, path);
            base.OnPaint(e);
        }
    }

    /// <summary>Khung nhập liệu viền mảnh, bo góc cho ô tìm kiếm, bộ lọc và ngày.</summary>
    internal sealed class RoundedInputPanel : Panel
    {
        public int Radius { get; set; } = 7;
        public Color BorderColor { get; set; } = Color.FromArgb(207, 220, 239);
        public RoundedInputPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var r = ClientRectangle; r.Width -= 1; r.Height -= 1;
            using var path = new GraphicsPath();
            path.AddRoundedRectangle(r, Radius);
            using var brush = new SolidBrush(BackColor);
            using var pen = new Pen(BorderColor, 1F);
            e.Graphics.FillPath(brush, path);
            e.Graphics.DrawPath(pen, path);
        }
    }

    /// <summary>
    /// ComboBox bộ lọc yêu cầu native control vẽ lại sau khi handle và layout đã ổn định.
    /// Khắc phục hiện tượng nút xổ/viền chỉ hiển thị đầy đủ sau khi rê chuột vào control.
    /// </summary>
    internal sealed class FilterComboBox : ComboBox
    {
        private bool _refreshQueued;

        public FilterComboBox()
        {
            SetStyle(ControlStyles.ResizeRedraw, true);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            QueueNativeRedraw();
        }

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            QueueNativeRedraw();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible)
                QueueNativeRedraw();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            QueueNativeRedraw();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            QueueNativeRedraw();
        }

        private void QueueNativeRedraw()
        {
            if (_refreshQueued || !IsHandleCreated || IsDisposed || Disposing)
                return;

            _refreshQueued = true;
            try
            {
                BeginInvoke((MethodInvoker)(() =>
                {
                    _refreshQueued = false;
                    if (IsDisposed || Disposing || !IsHandleCreated)
                        return;

                    // Invalidate + Update buộc ComboBox native vẽ ngay, không đợi WM_MOUSEMOVE.
                    Invalidate(true);
                    Update();

                    // Đồng bộ lại nền của host để tránh còn pixel cũ quanh nút xổ.
                    Parent?.Invalidate(true);
                    Parent?.Update();
                }));
            }
            catch (InvalidOperationException)
            {
                _refreshQueued = false;
            }
        }
    }

    /// <summary>
    /// DateTimePicker không viền: loại bỏ border native và cắt phần pixel viền còn sót
    /// của common-control trên một số phiên bản Windows, vẫn giữ nút xổ lịch native.
    /// </summary>
    internal sealed class BorderlessDateTimePicker : DateTimePicker
    {
        protected override CreateParams CreateParams
        {
            get
            {
                const int WS_BORDER = 0x00800000;
                const int WS_EX_CLIENTEDGE = 0x00000200;
                CreateParams cp = base.CreateParams;
                cp.Style &= ~WS_BORDER;
                cp.ExStyle &= ~WS_EX_CLIENTEDGE;
                return cp;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            UpdateBorderClip();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateBorderClip();
        }

        private void UpdateBorderClip()
        {
            if (!IsHandleCreated || ClientSize.Width <= 4 || ClientSize.Height <= 4)
                return;

            // Một số theme Windows vẫn tự vẽ hairline border dù WS_BORDER đã bị bỏ.
            // Clip 2 px quanh mép để phần nền của RoundedInputPanel thay thế viền vuông.
            var inner = new Rectangle(2, 1, ClientSize.Width - 4, ClientSize.Height - 2);
            var region = new Region(inner);
            Region = region;
        }
    }

    /// <summary>Nút Excel tự vẽ hoàn toàn bằng Control để loại bỏ nền/trạng thái hover mặc định của Button Windows.</summary>
    internal sealed class ExcelExportButton : Control
    {
        public int Radius { get; set; } = 8;
        private bool _hovered;
        private bool _pressed;

        public ExcelExportButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.StandardClick | ControlStyles.StandardDoubleClick |
                     ControlStyles.Selectable, true);
            SetStyle(ControlStyles.SupportsTransparentBackColor, false);
            BackColor = Color.White;
            ForeColor = Color.FromArgb(25, 132, 69);
            TabStop = false;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hovered = false;
            _pressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                _pressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _pressed = false;
            // Đọc lại vị trí con trỏ để tránh trạng thái hover bị lưu khi chuột rời control.
            _hovered = ClientRectangle.Contains(PointToClient(Cursor.Position));
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            if (!Enabled)
            {
                _hovered = false;
                _pressed = false;
            }
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Luôn phủ kín bề mặt bằng màu nền do control quản lý; không để lại pixel hover cũ.
            e.Graphics.Clear(BackColor);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            var bounds = new Rectangle(0, 0, Math.Max(0, ClientSize.Width - 1), Math.Max(0, ClientSize.Height - 1));
            if (bounds.Width <= 1 || bounds.Height <= 1) return;

            // Trạng thái được xác định lại từ tọa độ chuột thực tế, không phụ thuộc cờ hover cũ.
            bool pointerInside = Enabled && ClientRectangle.Contains(PointToClient(Cursor.Position));
            _hovered = pointerInside;
            Color background = !Enabled
                ? Color.FromArgb(245, 247, 250)
                : (_pressed && pointerInside ? Color.FromArgb(222, 242, 230)
                   : (pointerInside ? Color.FromArgb(244, 251, 246) : Color.White));

            using var path = new GraphicsPath();
            path.AddRoundedRectangle(bounds, Radius);
            using var fill = new SolidBrush(background);
            using var border = new Pen(Color.FromArgb(48, 164, 91), 1.2F);
            g.FillPath(fill, path);
            g.DrawPath(border, path);

            int textWidth = TextRenderer.MeasureText(Text, Font).Width;
            int contentWidth = 17 + 5 + textWidth;
            int iconX = Math.Max(6, (Width - contentWidth) / 2);
            int iconY = (Height - 17) / 2;
            using var green = new SolidBrush(Color.FromArgb(25, 135, 70));
            using var dark = new SolidBrush(Color.FromArgb(13, 105, 54));
            using var white = new SolidBrush(Color.White);
            using var iconFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            g.FillRectangle(green, iconX, iconY, 17, 17);
            g.FillRectangle(dark, iconX, iconY, 5, 17);
            g.DrawString("X", iconFont, white, iconX + 5.1F, iconY + 1.1F);
            TextRenderer.DrawText(g, Text, Font,
                new Rectangle(iconX + 21, 0, Math.Max(0, Width - iconX - 24), Height),
                Enabled ? Color.FromArgb(25, 132, 69) : Color.Gray,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    /// <summary>Bot dieu huong bo goc, icon vector va hover ro rang.</summary>
    internal sealed class RoundedIconButton : Button
    {
        public string IconKind { get; set; } = "Home";
        private bool _active;
        public bool Active
        {
            get => _active;
            set { if (_active == value) return; _active = value; Invalidate(); }
        }
        public int Radius { get; set; } = 11;
        private bool _hovered;

        public RoundedIconButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(244, 248, 255));

            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = RoundedPath(r, Radius))
            {
                Color fill = Active
                    ? (_hovered ? Color.FromArgb(0, 105, 235) : Color.FromArgb(0, 91, 220))
                    : (_hovered ? Color.FromArgb(218, 234, 255) : Color.FromArgb(246, 249, 255));
                using (var brush = new SolidBrush(fill)) g.FillPath(brush, path);
                using (var pen = new Pen(Active ? Color.FromArgb(0, 91, 220) :
                    (_hovered ? Color.FromArgb(105, 164, 239) : Color.FromArgb(190, 213, 245)), 1))
                    g.DrawPath(pen, path);
            }

            Color foreground = Active ? Color.White : Color.FromArgb(10, 35, 112);
            int iconSize = 26;
            int totalWidth = TextRenderer.MeasureText(Text, Font).Width + iconSize + 14;
            int x = Math.Max(7, (ClientSize.Width - totalWidth) / 2);
            int y = (ClientSize.Height - iconSize) / 2;
            LeaveIconPainter.DrawIcon(g, IconKind,
                new Rectangle(x, y, iconSize, iconSize), foreground, 0.92F);
            TextRenderer.DrawText(g, Text, Font,
                new Rectangle(x + iconSize + 8, 0, Math.Max(0, ClientSize.Width - (x + iconSize + 7) - 4), Height),
                foreground, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private static GraphicsPath RoundedPath(Rectangle r, int radius)
        {
            int d = Math.Max(2, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    /// <summary>Bo icon vector cho thanh tab va cac the thong ke.</summary>
    internal sealed class LeaveIcon : Control
    {
        public string IconKind { get; set; } = "Home";
        public Color IconColor { get; set; } = Color.RoyalBlue;
        public Color BadgeColor { get; set; } = Color.Transparent;
        public bool ShowBadge { get; set; }
        public float IconScale { get; set; } = 1F;

        public LeaveIcon()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint |
                ControlStyles.SupportsTransparentBackColor,
                true);

            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            LeaveIconPainter.DrawIcon(e.Graphics, IconKind, ClientRectangle, IconColor, IconScale, ShowBadge, BadgeColor);
        }
    }

    internal static class LeaveIconPainter
    {
        public static void DrawIcon(Graphics g, string kind, Rectangle bounds, Color color,
            float scale = 1F, bool badge = false, Color badgeColor = default)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float size = Math.Min(bounds.Width, bounds.Height) * 0.78F * scale;
            float ox = bounds.X + (bounds.Width - size) / 2F;
            float oy = bounds.Y + (bounds.Height - size) / 2F;
            if (badge)
            {
                using var b = new SolidBrush(badgeColor == default ? Color.FromArgb(35, color) : badgeColor);
                g.FillEllipse(b, bounds.X + bounds.Width * .08F, bounds.Y + bounds.Height * .08F,
                    bounds.Width * .84F, bounds.Height * .84F);
            }
            g.TranslateTransform(ox, oy);
            g.ScaleTransform(size / 48F, size / 48F);
            using var pen = new Pen(color, 3.2F) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            using var fill = new SolidBrush(color);
            switch (kind)
            {
                case "Home":
                    g.FillPolygon(fill, new[] { new PointF(5, 22), new PointF(24, 6), new PointF(43, 22), new PointF(39, 26), new PointF(24, 13), new PointF(9, 26) });
                    g.DrawRectangle(pen, 13, 23, 22, 19);
                    g.FillRectangle(fill, 21, 31, 7, 11);
                    break;
                case "List":
                    for (int i = 0; i < 3; i++) { float y = 11 + i * 13; g.FillEllipse(fill, 7, y, 4, 4); g.DrawLine(pen, 17, y + 2, 41, y + 2); }
                    break;
                case "Calendar":
                    g.DrawRectangle(pen, 7, 11, 34, 31);
                    g.DrawLine(pen, 7, 20, 41, 20);
                    g.DrawLine(pen, 16, 5, 16, 15); g.DrawLine(pen, 32, 5, 32, 15);
                    for (int row = 0; row < 2; row++) for (int col = 0; col < 3; col++)
                        g.FillRectangle(fill, 14 + col * 9, 26 + row * 8, 3.5F, 3.5F);
                    break;
                case "Layers":
                    g.DrawPolygon(pen, new[] { new PointF(24, 5), new PointF(43, 16), new PointF(24, 27), new PointF(5, 16), new PointF(24, 5) });
                    g.DrawLines(pen, new[] { new PointF(7, 25), new PointF(24, 35), new PointF(41, 25) });
                    g.DrawLines(pen, new[] { new PointF(7, 34), new PointF(24, 44), new PointF(41, 34) });
                    break;
                case "Chart":
                    g.FillRectangle(fill, 7, 28, 7, 14); g.FillRectangle(fill, 20, 19, 7, 23); g.FillRectangle(fill, 33, 8, 7, 34);
                    break;
                case "Plus":
                    g.DrawLine(pen, 24, 9, 24, 39); g.DrawLine(pen, 9, 24, 39, 24);
                    break;
                case "Document":
                    g.DrawRectangle(pen, 10, 5, 28, 38);
                    g.DrawLine(pen, 16, 15, 32, 15); g.DrawLine(pen, 16, 23, 32, 23);
                    g.DrawLine(pen, 16, 31, 32, 31); g.DrawLine(pen, 16, 39, 28, 39);
                    break;
                case "Users":
                    g.FillEllipse(fill, 17, 6, 14, 14);
                    g.FillEllipse(fill, 3, 14, 11, 11); g.FillEllipse(fill, 34, 14, 11, 11);
                    g.DrawArc(pen, 10, 22, 28, 24, 180, 180);
                    g.DrawArc(pen, -2, 27, 20, 17, 180, 160); g.DrawArc(pen, 30, 27, 20, 17, 200, 160);
                    break;
                case "CheckCircle":
                    g.DrawEllipse(pen, 4, 4, 40, 40);
                    g.DrawLines(pen, new[] { new PointF(13, 25), new PointF(21, 33), new PointF(36, 16) });
                    break;
                case "Clock":
                    g.DrawEllipse(pen, 5, 5, 38, 38);
                    g.DrawLine(pen, 24, 12, 24, 25); g.DrawLine(pen, 24, 25, 34, 31);
                    break;
                case "Bed":
                    g.DrawLine(pen, 5, 12, 5, 39); g.DrawLine(pen, 5, 31, 43, 31); g.DrawLine(pen, 43, 21, 43, 39);
                    g.DrawRectangle(pen, 8, 22, 13, 8); g.DrawLine(pen, 21, 26, 43, 26);
                    break;
                case "CalendarCheck":
                    g.DrawRectangle(pen, 6, 10, 36, 32);
                    g.DrawLine(pen, 6, 19, 42, 19); g.DrawLine(pen, 15, 4, 15, 14); g.DrawLine(pen, 33, 4, 33, 14);
                    g.DrawLines(pen, new[] { new PointF(14, 30), new PointF(21, 36), new PointF(34, 24) });
                    break;
            }
            g.ResetTransform();
        }
    }

    internal static class ControlExtensions
    {
        public static T Also<T>(this T control, Action<T> action) where T : Control
        {
            action(control);
            return control;
        }
    }

    internal static class GraphicsRoundedExtensions
    {
        public static void AddRoundedRectangle(this GraphicsPath path, RectangleF bounds, float radius)
        {
            float d = Math.Min(radius * 2F, Math.Min(bounds.Width, bounds.Height));
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
        }

        public static void FillRoundedRectangle(this Graphics graphics, Brush brush, RectangleF bounds, float radius)
        {
            using var path = new GraphicsPath();
            path.AddRoundedRectangle(bounds, radius);
            graphics.FillPath(brush, path);
        }
    }

    internal class LeaveCardPanel : Panel
    {
        public int Radius { get; set; } = 12;
        public Color BorderColor { get; set; } = Color.LightGray;

        public LeaveCardPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Không để Panel tô nền hình chữ nhật trước khi vẽ bo góc.
            // Các góc ngoài card được trả về đúng màu nền của vùng cha.
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Color outsideColor = Parent?.BackColor ?? SystemColors.Control;
            if (outsideColor.A == 0)
                outsideColor = Parent?.Parent?.BackColor ?? SystemColors.Control;
            if (outsideColor.A == 0)
                outsideColor = SystemColors.Control;
            e.Graphics.Clear(outsideColor);

            var rect = ClientRectangle;
            rect.Width -= 1;
            rect.Height -= 1;
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using (var path = RoundedRectangle(rect, Radius))
            using (var brush = new SolidBrush(BackColor))
                e.Graphics.FillPath(brush, path);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = ClientRectangle;
            rect.Width -= 1;
            rect.Height -= 1;
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using (var path = RoundedRectangle(rect, Radius))
            using (var pen = new Pen(BorderColor, 1))
                e.Graphics.DrawPath(pen, path);
        }

        private static GraphicsPath RoundedRectangle(Rectangle bounds, int radius)
        {
            int d = Math.Max(2, radius * 2);
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    /// <summary>
    /// Biểu tượng lịch nét trắng dùng riêng cho banner Nghỉ phép.
    /// Vẽ bằng GDI+ để giữ hình dạng ổn định trên mọi máy, không phụ thuộc glyph font.
    /// </summary>
    internal sealed class CalendarBannerIcon : Control
    {
        public CalendarBannerIcon()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            ForeColor = Color.White;
            MinimumSize = new Size(64, 64);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            float scale = Math.Min(ClientSize.Width / 70f, ClientSize.Height / 70f);
            if (scale <= 0) return;

            float ox = (ClientSize.Width - 70f * scale) / 2f;
            float oy = (ClientSize.Height - 70f * scale) / 2f;

            GraphicsState state = g.Save();
            g.TranslateTransform(ox, oy);
            g.ScaleTransform(scale, scale);

            using (var pen = new Pen(Color.White, 3.2f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            })
            {
                // Hai vòng móc phía trên lịch.
                g.DrawLine(pen, 22, 8, 22, 23);
                g.DrawLine(pen, 48, 8, 48, 23);

                // Thân lịch và đường phân cách phần đầu.
                using (var path = new GraphicsPath())
                {
                    path.AddArc(10, 17, 9, 9, 180, 90);
                    path.AddArc(51, 17, 9, 9, 270, 90);
                    path.AddArc(51, 57, 9, 9, 0, 90);
                    path.AddArc(10, 57, 9, 9, 90, 90);
                    path.CloseFigure();
                    g.DrawPath(pen, path);
                }

                g.DrawLine(pen, 12, 30, 58, 30);

                // Các dòng lịch ngắn, cân đối như biểu tượng trong thiết kế.
                g.DrawLine(pen, 20, 40, 27, 40);
                g.DrawLine(pen, 36, 40, 48, 40);
                g.DrawLine(pen, 20, 49, 27, 49);
                g.DrawLine(pen, 36, 49, 48, 49);
            }

            g.Restore(state);
        }
    }

    internal class GradientPanel : Panel
    {
        public Color StartColor { get; set; } = Color.RoyalBlue;
        public Color EndColor { get; set; } = Color.Navy;
        public int Radius { get; set; } = 12;

        public GradientPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = new GraphicsPath())
            {
                int d = Radius * 2;
                var r = ClientRectangle;
                r.Width -= 1;
                r.Height -= 1;
                path.AddArc(r.X, r.Y, d, d, 180, 90);
                path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                using (var brush = new LinearGradientBrush(ClientRectangle, StartColor, EndColor, LinearGradientMode.Horizontal))
                    e.Graphics.FillPath(brush, path);
            }
            base.OnPaint(e);
        }
    }
}