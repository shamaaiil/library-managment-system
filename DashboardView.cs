namespace App.WinForms.Views
{
    partial class BooksView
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
            pnlToolbar = new FlowLayoutPanel();
            txtSearch = new TextBox();
            cmbGenre = new ComboBox();
            btnSearch = new Button();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            dgv = new DataGridView();
            lblStatus = new Label();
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
            lblHeading.Size = new Size(1802, 44);
            lblHeading.TabIndex = 3;
            lblHeading.Text = "📗  Books";
            lblHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlToolbar
            // 
            pnlToolbar.Controls.Add(txtSearch);
            pnlToolbar.Controls.Add(cmbGenre);
            pnlToolbar.Controls.Add(btnSearch);
            pnlToolbar.Controls.Add(btnAdd);
            pnlToolbar.Controls.Add(btnEdit);
            pnlToolbar.Controls.Add(btnDelete);
            pnlToolbar.Controls.Add(btnRefresh);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(10, 54);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new Padding(0, 4, 0, 0);
            pnlToolbar.Size = new Size(1802, 42);
            pnlToolbar.TabIndex = 2;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(3, 7);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search title / author…";
            txtSearch.Size = new Size(180, 31);
            txtSearch.TabIndex = 0;
            txtSearch.KeyDown += txtSearch_KeyDown;
            // 
            // cmbGenre
            // 
            cmbGenre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGenre.Location = new Point(189, 7);
            cmbGenre.Name = "cmbGenre";
            cmbGenre.Size = new Size(120, 33);
            cmbGenre.TabIndex = 1;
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
            btnSearch.Location = new Point(315, 7);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(99, 33);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "🔍 Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnAdd
            // 
            btnAdd.AutoSize = true;
            btnAdd.BackColor = Color.FromArgb(39, 174, 96);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 8.5F);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(420, 7);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 33);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "＋ Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.AutoSize = true;
            btnEdit.BackColor = Color.FromArgb(243, 156, 18);
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 8.5F);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(501, 7);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(76, 33);
            btnEdit.TabIndex = 4;
            btnEdit.Text = "✎  Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.AutoSize = true;
            btnDelete.BackColor = Color.FromArgb(192, 57, 43);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 8.5F);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(583, 7);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(93, 33);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "✕  Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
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
            btnRefresh.Location = new Point(682, 7);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(95, 33);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "⟳ Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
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
            dgv.Location = new Point(10, 96);
            dgv.MultiSelect = false;
            dgv.Name = "dgv";
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.RowHeadersWidth = 62;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.Size = new Size(1802, 464);
            dgv.TabIndex = 0;
            // 
            // lblStatus
            // 
            lblStatus.Dock = DockStyle.Bottom;
            lblStatus.Font = new Font("Segoe UI", 8.5F);
            lblStatus.ForeColor = Color.Gray;
            lblStatus.Location = new Point(10, 560);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(1802, 22);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Ready";
            // 
            // BooksView
            // 
            Controls.Add(dgv);
            Controls.Add(lblStatus);
            Controls.Add(pnlToolbar);
            Controls.Add(lblHeading);
            Name = "BooksView";
            Padding = new Padding(10);
            Size = new Size(1822, 592);
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Label           lblHeading = null!, lblStatus = null!;
        private System.Windows.Forms.FlowLayoutPanel pnlToolbar = null!;
        private System.Windows.Forms.TextBox         txtSearch  = null!;
        private System.Windows.Forms.ComboBox        cmbGenre   = null!;
        private System.Windows.Forms.Button          btnSearch  = null!, btnAdd    = null!,
                                                     btnEdit    = null!, btnDelete = null!, btnRefresh = null!;
        private System.Windows.Forms.DataGridView    dgv        = null!;
    }
}
