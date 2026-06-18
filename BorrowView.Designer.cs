namespace App.WinForms.Forms
{
    partial class MemberForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblName           = new System.Windows.Forms.Label();
            this.txtName           = new System.Windows.Forms.TextBox();
            this.lblEmail          = new System.Windows.Forms.Label();
            this.txtEmail          = new System.Windows.Forms.TextBox();
            this.lblPhone          = new System.Windows.Forms.Label();
            this.txtPhone          = new System.Windows.Forms.TextBox();
            this.lblType           = new System.Windows.Forms.Label();
            this.cmbType           = new System.Windows.Forms.ComboBox();
            this.lblStatus         = new System.Windows.Forms.Label();
            this.chkActive         = new System.Windows.Forms.CheckBox();
            this.pnlButtons        = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave           = new System.Windows.Forms.Button();
            this.btnCancel         = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.SuspendLayout();

            // tableLayoutPanel1
            this.tableLayoutPanel1.Dock        = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.RowCount    = 6;
            this.tableLayoutPanel1.Padding     = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            for (int i = 0; i < 5; i++) this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";

            // lblName
            this.lblName.Text      = "Name:";
            this.lblName.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblName.Padding   = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.lblName.Name      = "lblName";
            this.tableLayoutPanel1.Controls.Add(this.lblName, 0, 0);

            // txtName
            this.txtName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtName.Name = "txtName";
            this.tableLayoutPanel1.Controls.Add(this.txtName, 1, 0);

            // lblEmail
            this.lblEmail.Text      = "Email:";
            this.lblEmail.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblEmail.Padding   = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.lblEmail.Name      = "lblEmail";
            this.tableLayoutPanel1.Controls.Add(this.lblEmail, 0, 1);

            // txtEmail
            this.txtEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEmail.Name = "txtEmail";
            this.tableLayoutPanel1.Controls.Add(this.txtEmail, 1, 1);

            // lblPhone
            this.lblPhone.Text      = "Phone:";
            this.lblPhone.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblPhone.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblPhone.Padding   = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.lblPhone.Name      = "lblPhone";
            this.tableLayoutPanel1.Controls.Add(this.lblPhone, 0, 2);

            // txtPhone
            this.txtPhone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPhone.Name = "txtPhone";
            this.tableLayoutPanel1.Controls.Add(this.txtPhone, 1, 2);

            // lblType
            this.lblType.Text      = "Type:";
            this.lblType.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblType.Padding   = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.lblType.Name      = "lblType";
            this.tableLayoutPanel1.Controls.Add(this.lblType, 0, 3);

            // cmbType
            this.cmbType.Dock          = System.Windows.Forms.DockStyle.Fill;
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.Name          = "cmbType";
            this.tableLayoutPanel1.Controls.Add(this.cmbType, 1, 3);

            // lblStatus
            this.lblStatus.Text      = "Status:";
            this.lblStatus.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblStatus.Padding   = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.lblStatus.Name      = "lblStatus";
            this.tableLayoutPanel1.Controls.Add(this.lblStatus, 0, 4);

            // chkActive
            this.chkActive.Text    = "Active";
            this.chkActive.Checked = true;
            this.chkActive.Dock    = System.Windows.Forms.DockStyle.Fill;
            this.chkActive.Name    = "chkActive";
            this.tableLayoutPanel1.Controls.Add(this.chkActive, 1, 4);

            // btnSave
            this.btnSave.Text      = "Save";
            this.btnSave.Width     = 80;
            this.btnSave.Height    = 30;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Name      = "btnSave";
            this.btnSave.Click    += new System.EventHandler(this.btnSave_Click);

            // btnCancel
            this.btnCancel.Text      = "Cancel";
            this.btnCancel.Width     = 80;
            this.btnCancel.Height    = 30;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Name      = "btnCancel";
            this.btnCancel.Click    += new System.EventHandler(this.btnCancel_Click);

            // pnlButtons
            this.pnlButtons.Dock          = System.Windows.Forms.DockStyle.Fill;
            this.pnlButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlButtons.Padding       = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.pnlButtons.Name          = "pnlButtons";
            this.pnlButtons.Controls.Add(this.btnCancel);
            this.pnlButtons.Controls.Add(this.btnSave);
            this.tableLayoutPanel1.Controls.Add(this.pnlButtons, 0, 5);
            this.tableLayoutPanel1.SetColumnSpan(this.pnlButtons, 2);

            // MemberForm
            this.ClientSize      = new System.Drawing.Size(400, 310);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Padding         = new System.Windows.Forms.Padding(16);
            this.Font            = new System.Drawing.Font("Segoe UI", 9f);
            this.Name            = "MemberForm";
            this.Controls.Add(this.tableLayoutPanel1);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.pnlButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1 = null!;
        private System.Windows.Forms.Label   lblName = null!, lblEmail  = null!,
                                             lblPhone = null!, lblType  = null!, lblStatus = null!;
        private System.Windows.Forms.TextBox txtName = null!, txtEmail  = null!, txtPhone  = null!;
        private System.Windows.Forms.ComboBox  cmbType   = null!;
        private System.Windows.Forms.CheckBox  chkActive = null!;
        private System.Windows.Forms.FlowLayoutPanel pnlButtons = null!;
        private System.Windows.Forms.Button btnSave = null!, btnCancel = null!;
    }
}
