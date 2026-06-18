namespace App.WinForms.Views
{
    partial class BorrowView
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            lblHeading = new Label();
            pnlIssue = new GroupBox();
            issueFlow = new FlowLayoutPanel();
            lblBook = new Label();
            cmbBook = new ComboBox();
            lblMember = new Label();
            cmbMember = new ComboBox();
            lblDays = new Label();
            nudDays = new NumericUpDown();
            btnBorrow = new Button();
            pnlToolbar = new FlowLayoutPanel();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnReturn = new Button();
            btnRefresh = new Button();
            chkActive = new CheckBox();
            dgv = new DataGridView();
            lblStatus = new Label();
            pnlIssue.SuspendLayout();
            issueFlow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDays).BeginInit();
            pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.Dock = DockStyle.Top;
            lblHeading.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblHeading.ForeColor = Color.FromArgb(44, 62, 80);
            lblHeading.Location = new Point(10, 10);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(1878, 44);
            lblHeading.TabIndex = 4;
            lblHeading.Text = "🔁  Borrow / Return";
            lblHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlIssue
            // 
            pnlIssue.Controls.Add(issueFlow);
            pnlIssue.Dock = DockStyle.Top;
            pnlIssue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            pnlIssue.ForeColor = Color.FromArgb(44, 62, 80);
            pnlIssue.Location = new Point(10, 54);
            pnlIssue.Name = "pnlIssue";
            pnlIssue.Padding = new Padding(8);
            pnlIssue.Size = new Size(1878, 90);
            pnlIssue.TabIndex = 3;
            pnlIssue.TabStop = false;
            pnlIssue.Text = "  Issue a Book";
            // 
            // issueFlow
            // 
            issueFlow.Controls.Add(lblBook);
            issueFlow.Controls.Add(cmbBook);
            issueFlow.Controls.Add(lblMember);
            issueFlow.Controls.Add(cmbMember);
            issueFlow.Controls.Add(lblDays);
            issueFlow.Controls.Add(nudDays);
            issueFlow.Controls.Add(btnBorrow);
            issueFlow.Dock = DockStyle.Fill;
            issueFlow.Location = new Point(8, 32);
            issueFlow.Name = "issueFlow";
            issueFlow.Padding = new Padding(4, 8, 4, 0);
            issueFlow.Size = new Size(1862, 50);
            issueFlow.TabIndex = 0;
            issueFlow.WrapContents = false;
            // 
            // lblBook
            // 
            lblBook.AutoSize = true;
            lblBook.Location = new Point(4, 14);
            lblBook.Margin = new Padding(0, 6, 0, 0);
            lblBook.Name = "lblBook";
            lblBook.Size = new Size(62, 25);
            lblBook.TabIndex = 0;
            lblBook.Text = "Book:";
            // 
            // cmbBook
            // 
            cmbBook.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBook.Location = new Point(69, 11);
            cmbBook.Name = "cmbBook";
            cmbBook.Size = new Size(220, 33);
            cmbBook.TabIndex = 1;
            // 
            // lblMember
            // 
            lblMember.AutoSize = true;
            lblMember.Location = new Point(292, 14);
            lblMember.Margin = new Padding(0, 6, 0, 0);
            lblMember.Name = "lblMember";
            lblMember.Size = new Size(99, 25);
            lblMember.TabIndex = 2;
            lblMember.Text = "  Member:";
            // 
            // cmbMember
            // 
            cmbMember.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMember.Location = new Point(394, 11);
            cmbMember.Name = "cmbMember";
            cmbMember.Size = new Size(180, 33);
            cmbMember.TabIndex = 3;
            // 
            // lblDays
            // 
            lblDays.AutoSize = true;
            lblDays.Location = new Point(577, 14);
            lblDays.Margin = new Padding(0, 6, 0, 0);
            lblDays.Name = "lblDays";
            lblDays.Size = new Size(68, 25);
            lblDays.TabIndex = 4;
            lblDays.Text = "  Days:";
            // 
            // nudDays
            // 
            nudDays.Location = new Point(648, 11);
            nudDays.Maximum = new decimal(new int[] { 90, 0, 0, 0 });
            nudDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDays.Name = "nudDays";
            nudDays.Size = new Size(60, 31);
            nudDays.TabIndex = 5;
            nudDays.Value = new decimal(new int[] { 14, 0, 0, 0 });
            // 
            // btnBorrow
            // 
            btnBorrow.AutoSize = true;
            btnBorrow.BackColor = Color.FromArgb(39, 174, 96);
            btnBorrow.Cursor = Cursors.Hand;
            btnBorrow.FlatAppearance.BorderSize = 0;
            btnBorrow.FlatStyle = FlatStyle.Flat;
            btnBorrow.Font = new Font("Segoe UI", 9F);
            btnBorrow.ForeColor = Color.White;
            btnBorrow.Location = new Point(723, 8);
            btnBorrow.Margin = new Padding(12, 0, 0, 0);
            btnBorrow.Name = "btnBorrow";
            btnBorrow.Size = new Size(131, 35);
            btnBorrow.TabIndex = 6;
            btnBorrow.Text = "✓  Issue Book";
            btnBorrow.UseVisualStyleBackColor = false;
            btnBorrow.Click += btnBorrow_Click;
            // 
            // pnlToolbar
            // 
            pnlToolbar.Controls.Add(txtSearch);
            pnlToolbar.Controls.Add(btnSearch);
            pnlToolbar.Controls.Add(btnReturn);
            pnlToolbar.Controls.Add(btnRefresh);
            pnlToolbar.Controls.Add(chkActive);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(10, 144);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new Padding(0, 4, 0, 0);
            pnlToolbar.Size = new Size(1878, 40);
            pnlToolbar.TabIndex = 2;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(3, 7);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search book / member…";
            txtSearch.Size = new Size(180, 31);
            txtSearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            btnSearch.AutoSize = true;
            btnSearch.BackColor = Color.FromArgb(52, 152, 219);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 8.5F);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(189, 7);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(99, 33);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "🔍 Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnReturn
            // 
            btnReturn.AutoSize = true;
            btnReturn.BackColor = Color.FromArgb(142, 68, 173);
            btnReturn.Cursor = Cursors.Hand;
            btnReturn.FlatAppearance.BorderSize = 0;
            btnReturn.FlatStyle = FlatStyle.Flat;
            btnReturn.Font = new Font("Segoe UI", 8.5F);
            btnReturn.ForeColor = Color.White;
            btnReturn.Location = new Point(294, 7);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(96, 33);
            btnReturn.TabIndex = 2;
            btnReturn.Text = "↩  Return";
            btnReturn.UseVisualStyleBackColor = false;
            btnReturn.Click += btnReturn_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.AutoSize = true;
            btnRefresh.BackColor = Color.FromArgb(127, 140, 141);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 8.5F);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(396, 7);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(95, 33);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "⟳ Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // chkActive
            // 
            chkActive.AutoSize = true;
            chkActive.Checked = true;
            chkActive.CheckState = CheckState.Checked;
            chkActive.Font = new Font("Segoe UI", 9F);
            chkActive.Location = new Point(504, 10);
            chkActive.Margin = new Padding(10, 6, 0, 0);
            chkActive.Name = "chkActive";
            chkActive.Size = new Size(125, 29);
            chkActive.TabIndex = 4;
            chkActive.Text = "Active only";
            chkActive.CheckedChanged += chkActive_CheckedChanged;
            // 
            // dgv
            // 
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(52, 73, 94);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgv.ColumnHeadersHeight = 34;
            dgv.Dock = DockStyle.Fill;
            dgv.Font = new Font("Segoe UI", 9F);
            dgv.Location = new Point(10, 184);
            dgv.MultiSelect = false;
            dgv.Name = "dgv";
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.RowHeadersWidth = 62;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.Size = new Size(1878, 552);
            dgv.TabIndex = 0;
            // 
            // lblStatus
            // 
            lblStatus.Dock = DockStyle.Bottom;
            lblStatus.Font = new Font("Segoe UI", 8.5F);
            lblStatus.ForeColor = Color.Gray;
            lblStatus.Location = new Point(10, 736);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(1878, 22);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Ready";
            // 
            // BorrowView
            // 
            Controls.Add(dgv);
            Controls.Add(lblStatus);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlIssue);
            Controls.Add(lblHeading);
            Name = "BorrowView";
            Padding = new Padding(10);
            Size = new Size(1898, 768);
            pnlIssue.ResumeLayout(false);
            issueFlow.ResumeLayout(false);
            issueFlow.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudDays).EndInit();
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Label    lblHeading = null!, lblBook = null!,
                                              lblMember = null!, lblDays = null!, lblStatus = null!;
        private System.Windows.Forms.GroupBox pnlIssue   = null!;
        private System.Windows.Forms.FlowLayoutPanel issueFlow = null!, pnlToolbar = null!;
        private System.Windows.Forms.ComboBox cmbBook = null!, cmbMember = null!;
        private System.Windows.Forms.NumericUpDown nudDays = null!;
        private System.Windows.Forms.Button   btnBorrow = null!, btnSearch = null!,
                                              btnReturn = null!, btnRefresh = null!;
        private System.Windows.Forms.TextBox  txtSearch = null!;
        private System.Windows.Forms.CheckBox chkActive = null!;
        private System.Windows.Forms.DataGridView dgv = null!;
    }
}
