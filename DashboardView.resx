using App.Core.Interfaces;
using App.Core.Models;

namespace App.WinForms.Views
{
    public partial class BorrowView : UserControl
    {
        private readonly IBorrowService _borrowSvc;
        private readonly IBookService   _bookSvc;
        private readonly IMemberService _memberSvc;
        private BindingSource _bs = new();

        public BorrowView(IBorrowService borrowSvc, IBookService bookSvc, IMemberService memberSvc)
        {
            _borrowSvc = borrowSvc;
            _bookSvc   = bookSvc;
            _memberSvc = memberSvc;
            InitializeComponent();
            this.Load += async (s, e) => await InitAsync();
        }

        private async Task InitAsync()
        {
            SetBusy(true, "Loading...");
            try
            {
                var books   = await _bookSvc.GetAllAsync();
                var members = await _memberSvc.GetAllAsync();

                cmbBook.DataSource    = books.Where(b => b.Available > 0).ToList();
                cmbBook.DisplayMember = "Title";
                cmbBook.ValueMember   = "Id";

                cmbMember.DataSource    = members.Where(m => m.IsActive).ToList();
                cmbMember.DisplayMember = "FullName";
                cmbMember.ValueMember   = "Id";

                await LoadGridAsync();
            }
            catch (Exception ex) { ShowError(ex); }
            finally { SetBusy(false); }
        }

        private async Task LoadGridAsync()
        {
            var list = chkActive.Checked
                ? await _borrowSvc.GetActiveAsync()
                : await _borrowSvc.GetAllAsync();

            _bs.DataSource = list;
            dgv.DataSource = _bs;
            HideColumns();
            ColorOverdueRows();
            lblStatus.Text = $"{list.Count} record(s).";
        }

        private async void btnBorrow_Click(object sender, EventArgs e)
        {
            if (cmbBook.SelectedValue == null || cmbMember.SelectedValue == null)
            { MessageBox.Show("Select both a Book and a Member."); return; }

            string bookId   = cmbBook.SelectedValue.ToString()!;
            string memberId = cmbMember.SelectedValue.ToString()!;
            int days        = (int)nudDays.Value;

            SetBusy(true, "Processing borrow...");
            try
            {
                await _borrowSvc.BorrowAsync(bookId, memberId, days);
                MessageBox.Show("Book borrowed successfully!", "Done",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await InitAsync();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Not Available", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) { ShowError(ex); }
            finally { SetBusy(false); }
        }

        private async void btnReturn_Click(object sender, EventArgs e)
        {
            var sel = _bs.Current as BorrowRecord;
            if (sel == null) { MessageBox.Show("Select a borrow record to return."); return; }
            if (sel.Status == BorrowStatus.Returned) { MessageBox.Show("This book is already returned."); return; }

            var confirm = MessageBox.Show(
                $"Mark \"{sel.BookTitle}\" as returned by {sel.MemberName}?",
                "Confirm Return", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            SetBusy(true, "Returning...");
            try
            {
                bool ok = await _borrowSvc.ReturnAsync(sel.Id);
                if (!ok) MessageBox.Show("Record not found.");
                else MessageBox.Show("Book returned successfully!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await InitAsync();
            }
            catch (Exception ex) { ShowError(ex); }
            finally { SetBusy(false); }
        }

        private async void btnRefresh_Click(object sender, EventArgs e) => await LoadGridAsync();
        private async void chkActive_CheckedChanged(object sender, EventArgs e) => await LoadGridAsync();

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string text = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(text)) { await LoadGridAsync(); return; }
            SetBusy(true, "Searching...");
            try
            {
                var list = await _borrowSvc.SearchAsync(text);
                _bs.DataSource = list;
                dgv.DataSource = _bs;
                HideColumns();
                ColorOverdueRows();
                lblStatus.Text = $"{list.Count} result(s).";
            }
            catch (Exception ex) { ShowError(ex); }
            finally { SetBusy(false); }
        }

        private void ColorOverdueRows()
        {
            dgv.CellFormatting -= DgvCellFormatting;
            dgv.CellFormatting += DgvCellFormatting;
        }

        private void DgvCellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _bs.Count) return;
            var rec = _bs[e.RowIndex] as BorrowRecord;
            if (rec != null && rec.Status == BorrowStatus.Overdue)
            {
                dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(253, 237, 236);
                dgv.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(150, 40, 27);
            }
        }

        private void HideColumns()
        {
            if (dgv.Columns.Contains("Id"))        dgv.Columns["Id"]!.Visible = false;
            if (dgv.Columns.Contains("BookId"))    dgv.Columns["BookId"]!.Visible = false;
            if (dgv.Columns.Contains("MemberId"))  dgv.Columns["MemberId"]!.Visible = false;
            if (dgv.Columns.Contains("IsOverdue")) dgv.Columns["IsOverdue"]!.Visible = false;
            if (dgv.Columns.Contains("BookTitle"))  dgv.Columns["BookTitle"]!.HeaderText  = "Book";
            if (dgv.Columns.Contains("MemberName")) dgv.Columns["MemberName"]!.HeaderText = "Member";
            if (dgv.Columns.Contains("BorrowDate"))  dgv.Columns["BorrowDate"]!.HeaderText  = "Borrowed On";
            if (dgv.Columns.Contains("DueDate"))     dgv.Columns["DueDate"]!.HeaderText     = "Due Date";
            if (dgv.Columns.Contains("ReturnDate"))  dgv.Columns["ReturnDate"]!.HeaderText  = "Returned On";
        }

        private void SetBusy(bool busy, string msg = "")
        {
            btnBorrow.Enabled = btnReturn.Enabled = btnRefresh.Enabled = btnSearch.Enabled = !busy;
            if (busy) lblStatus.Text = msg;
        }

        private static void ShowError(Exception ex) =>
            MessageBox.Show("Error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
