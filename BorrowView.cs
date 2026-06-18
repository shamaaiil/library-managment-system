using App.Core.Models;

namespace App.WinForms.Forms
{
    public partial class MemberForm : Form
    {
        public Member? Result { get; private set; }
        private readonly Member? _existing;

        public MemberForm(Member? existing)
        {
            _existing = existing;
            InitializeComponent();

            foreach (var t in Enum.GetValues<MemberType>())
                cmbType.Items.Add(t.ToString());
            cmbType.SelectedIndex = 0;

            this.Text = _existing == null ? "Add Member" : "Edit Member";

            if (_existing != null)
            {
                txtName.Text         = _existing.FullName;
                txtEmail.Text        = _existing.Email;
                txtPhone.Text        = _existing.Phone;
                cmbType.SelectedItem = _existing.MemberType.ToString();
                chkActive.Checked    = _existing.IsActive;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))  { MessageBox.Show("Name is required.");  txtName.Focus();  return; }
            if (string.IsNullOrWhiteSpace(txtEmail.Text)) { MessageBox.Show("Email is required."); txtEmail.Focus(); return; }
            if (string.IsNullOrWhiteSpace(txtPhone.Text)) { MessageBox.Show("Phone is required."); txtPhone.Focus(); return; }

            Result = new Member
            {
                Id         = _existing?.Id ?? "",
                FullName   = txtName.Text.Trim(),
                Email      = txtEmail.Text.Trim(),
                Phone      = txtPhone.Text.Trim(),
                MemberType = Enum.Parse<MemberType>(cmbType.SelectedItem!.ToString()!),
                IsActive   = chkActive.Checked
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
