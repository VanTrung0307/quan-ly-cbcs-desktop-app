namespace QuanLyCBCS.Forms.Leave
{
    partial class FrmLeaveManagement
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            if (disposing)
            {
                // Dispose the form-level font created by the form if needed.
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 248, 255);
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Name = "FrmLeaveManagement";
            this.Text = "Quản lý nghỉ phép";
        }
    }
}