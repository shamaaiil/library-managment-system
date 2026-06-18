namespace App.WinForms.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnBooks = new System.Windows.Forms.Button();
            this.btnMembers = new System.Windows.Forms.Button();
            this.btnBorrow = new System.Windows.Forms.Button();
            this.btnCharts = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            this.SuspendLayout();

            // ── pnlSidebar ────────────────────────────────────────────────
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.pnlSidebar.Controls.Add(this.btnCharts);
            this.pnlSidebar.Controls.Add(this.btnBorrow);
            this.pnlSidebar.Controls.Add(this.btnMembers);
            this.pnlSidebar.Controls.Add(this.btnBooks);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.lblTitle);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Width = 200;

            // ── lblTitle ──────────────────────────────────────────────────
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
            this.lblTitle.Height = 60;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "📚 LibraryMS";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ── btnDashboard ──────────────────────────────────────────────
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Height = 48;
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnDashboard.Text = "🏠  Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);

            // ── btnBooks ──────────────────────────────────────────────────
            this.btnBooks.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnBooks.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnBooks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBooks.FlatAppearance.BorderSize = 0;
            this.btnBooks.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.btnBooks.ForeColor = System.Drawing.Color.White;
            this.btnBooks.Height = 48;
            this.btnBooks.Name = "btnBooks";
            this.btnBooks.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnBooks.Text = "📗  Books";
            this.btnBooks.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBooks.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBooks.Click += new System.EventHandler(this.btnBooks_Click);

            // ── btnMembers ────────────────────────────────────────────────
            this.btnMembers.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnMembers.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMembers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMembers.FlatAppearance.BorderSize = 0;
            this.btnMembers.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.btnMembers.ForeColor = System.Drawing.Color.White;
            this.btnMembers.Height = 48;
            this.btnMembers.Name = "btnMembers";
            this.btnMembers.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnMembers.Text = "👥  Members";
            this.btnMembers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMembers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMembers.Click += new System.EventHandler(this.btnMembers_Click);

            // ── btnBorrow ─────────────────────────────────────────────────
            this.btnBorrow.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnBorrow.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnBorrow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBorrow.FlatAppearance.BorderSize = 0;
            this.btnBorrow.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.btnBorrow.ForeColor = System.Drawing.Color.White;
            this.btnBorrow.Height = 48;
            this.btnBorrow.Name = "btnBorrow";
            this.btnBorrow.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnBorrow.Text = "🔁  Borrow / Return";
            this.btnBorrow.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBorrow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBorrow.Click += new System.EventHandler(this.btnBorrow_Click);

            // ── btnCharts ─────────────────────────────────────────────────
            this.btnCharts.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnCharts.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnCharts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCharts.FlatAppearance.BorderSize = 0;
            this.btnCharts.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.btnCharts.ForeColor = System.Drawing.Color.White;
            this.btnCharts.Height = 48;
            this.btnCharts.Name = "btnCharts";
            this.btnCharts.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnCharts.Text = "📊  Charts";
            this.btnCharts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCharts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCharts.Click += new System.EventHandler(this.btnCharts_Click);

            // ── pnlContent ────────────────────────────────────────────────
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(10);

            // ── MainForm ──────────────────────────────────────────────────
            this.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9f);
            this.MinimumSize = new System.Drawing.Size(900, 580);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "📚 Library Management System";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlSidebar = null!;
        private System.Windows.Forms.Label lblTitle = null!;
        private System.Windows.Forms.Panel pnlContent = null!;
        private System.Windows.Forms.Button btnDashboard = null!, btnBooks = null!,
                                            btnMembers = null!, btnBorrow = null!,
                                            btnCharts = null!;
    }
}