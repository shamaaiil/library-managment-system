namespace App.WinForms.Forms
{
    partial class BookForm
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
            this.lblTitle          = new System.Windows.Forms.Label();
            this.txtTitle          = new System.Windows.Forms.TextBox();
            this.lblAuthor         = new System.Windows.Forms.Label();
            this.txtAuthor         = new System.Windows.Forms.TextBox();
            this.lblISBN           = new System.Windows.Forms.Label();
            this.txtISBN           = new System.Windows.Forms.TextBox();
            this.lblGenre          = new System.Windows.Forms.Label();
            this.cmbGenre          = new System.Windows.Forms.ComboBox();
            this.lblCopies         = new System.Windows.Forms.Label();
            this.txtCopies         = new System.Windows.Forms.TextBox();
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
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";

            // lblTitle
            this.lblTitle.Text      = "Title:";
            this.lblTitle.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTitle.Padding   = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.lblTitle.Name      = "lblTitle";
            this.tableLayoutPanel1.Controls.Add(this.lblTitle, 0, 0);

            // txtTitle
            this.txtTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTitle.Name = "txtTitle";
            this.tableLayoutPanel1.Controls.Add(this.txtTitle, 1, 0);

            // lblAuthor
            this.lblAuthor.Text      = "Author:";
            this.lblAuthor.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblAuthor.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblAuthor.Padding   = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.lblAuthor.Name      = "lblAuthor";
            this.tableLayoutPanel1.Controls.Add(this.lblAuthor, 0, 1);

            // txtAuthor
            this.txtAuthor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAuthor.Name = "txtAuthor";
            this.tableLayoutPanel1.Controls.Add(this.txtAuthor, 1, 1);

            // lblISBN
            this.lblISBN.Text      = "ISBN:";
            this.lblISBN.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblISBN.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblISBN.Padding   = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.lblISBN.Name      = "lblISBN";
            this.tableLayoutPanel1.Controls.Add(this.lblISBN, 0, 2);

            // txtISBN
            this.txtISBN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtISBN.Name = "txtISBN";
            this.tableLayoutPanel1.Controls.Add(this.txtISBN, 1, 2);

            // lblGenre
            this.lblGenre.Text      = "Genre:";
            this.lblGenre.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblGenre.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblGenre.Padding   = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.lblGenre.Name      = "lblGenre";
            this.tableLayoutPanel1.Controls.Add(this.lblGenre, 0, 3);

            // cmbGenre
            this.cmbGenre.Dock          = System.Windows.Forms.DockStyle.Fill;
            this.cmbGenre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGenre.Name          = "cmbGenre";
            this.tableLayoutPanel1.Controls.Add(this.cmbGenre, 1, 3);

            // lblCopies
            this.lblCopies.Text      = "Copies:";
            this.lblCopies.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblCopies.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCopies.Padding   = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.lblCopies.Name      = "lblCopies";
            this.tableLayoutPanel1.Controls.Add(this.lblCopies, 0, 4);

            // txtCopies
            this.txtCopies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCopies.Text = "1";
            this.txtCopies.Name = "txtCopies";
            this.tableLayoutPanel1.Controls.Add(this.txtCopies, 1, 4);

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

            // BookForm
            this.ClientSize        = new System.Drawing.Size(420, 340);
            this.FormBorderStyle   = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox       = false;
            this.StartPosition     = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Padding           = new System.Windows.Forms.Padding(16);
            this.Font              = new System.Drawing.Font("Segoe UI", 9f);
            this.Name              = "BookForm";
            this.Controls.Add(this.tableLayoutPanel1);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.pnlButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1 = null!;
        private System.Windows.Forms.Label  lblTitle  = null!, lblAuthor = null!,
                                            lblISBN   = null!, lblGenre  = null!, lblCopies = null!;
        private System.Windows.Forms.TextBox  txtTitle  = null!, txtAuthor = null!,
                                              txtISBN   = null!, txtCopies = null!;
        private System.Windows.Forms.ComboBox cmbGenre  = null!;
        private System.Windows.Forms.FlowLayoutPanel pnlButtons = null!;
        private System.Windows.Forms.Button btnSave = null!, btnCancel = null!;
    }
}
