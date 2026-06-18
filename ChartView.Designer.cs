using App.Core.Interfaces;
using App.Core.Models;
using App.WinForms.Forms;

namespace App.WinForms.Views
{
    public partial class BooksView : UserControl
    {
        private readonly IBookService _service;
        private BindingSource _bs = new();

        public BooksView(IBookService service)
        {
            _service = service;
            InitializeComponent();

            // Populate genre dropdown
            cmbGenre.Items.Add("All Genres");
            foreach (var g in Enum.GetValues<BookGenre>())
                cmbGenre.Items.Add(g.ToString());
            cmbGenre.SelectedIndex = 0;

            this.Load += async (s, e) => await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            SetBusy(true, "Loading books...");
            try
            {
                var list = await _service.GetAllAsync();
                _bs.DataSource = list;
                dgv.DataSource = _bs;
                HideColumns();
                lblStatus.Text = $"{list.Count} book(s) loaded.";
            }
            catch (Exception ex) { ShowError(ex); }
            finally { SetBusy(false); }
        }

        private async Task SearchAsync()
        {
            SetBusy(true, "Searching...");
            try
            {
                string text = txtSearch.Text.Trim();
                BookGenre? genre = cmbGenre.SelectedIndex > 0
                    ? (BookGenre?)Enum.Parse<BookGenre>(cmbGenre.SelectedItem!.ToString()!)
                    : null;
                var list = await _service.SearchAsync(text, genre);
                _bs.DataSource = list;
                dgv.DataSource = _bs;
                HideColumns();
                lblStatus.Text = $"{list.Count} result(s).";
            }
            catch (Exception ex) { ShowError(ex); }
            finally { SetBusy(false); }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            using var form = new BookForm(null);
            if (form.ShowDialog() == DialogResult.OK)
            {
                SetBusy(true, "Adding...");
                try { await _service.AddAsync(form.Result!); await LoadDataAsync(); }
                catch (Exception ex) { ShowError(ex); }
                finally { SetBusy(false); }
            }
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            var selected = _bs.Current as Book;
            if (selected == null) { MessageBox.Show("Select a book to edit."); return; }
            using var form = new BookForm(selected);
            if (form.ShowDialog() == DialogResult.OK)
            {
                SetBusy(true, "Saving...");
                try { await _service.UpdateAsync(form.Result!); await LoadDataAsync(); }
                catch (Exception ex) { ShowError(ex); }
                finally { SetBusy(false); }
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            var selected = _bs.Current as Book;
            if (selected == null) { MessageBox.Show("Select a book to delete."); return; }
            if (MessageBox.Show($"Delete \"{selected.Title}\"?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            SetBusy(true, "Deleting...");
            try
            {
                bool ok = await _service.DeleteAsync(selected.Id);
                if (!ok) MessageBox.Show("Book not found.");
                else await LoadDataAsync();
            }
            catch (Exception ex) { ShowError(ex); }
            finally { SetBusy(false); }
        }

        private async void btnRefresh_Click(object sender, EventArgs e) => await LoadDataAsync();
        private async void btnSearch_Click(object sender, EventArgs e)  => await SearchAsync();
        private async void txtSearch_KeyDown(object sender, KeyEventArgs e)
        { if (e.KeyCode == Keys.Enter) await SearchAsync(); }

        private void HideColumns()
        {
            if (dgv.Columns.Contains("Id"))                 dgv.Columns["Id"]!.Visible = false;
            if (dgv.Columns.Contains("TotalCopies"))        dgv.Columns["TotalCopies"]!.Visible = false;
            if (dgv.Columns.Contains("Available"))          dgv.Columns["Available"]!.Visible = false;
            if (dgv.Columns.Contains("AddedOn"))            dgv.Columns["AddedOn"]!.HeaderText = "Added On";
            if (dgv.Columns.Contains("AvailabilityDisplay"))
            {
                dgv.Columns["AvailabilityDisplay"]!.HeaderText    = "Available";
                dgv.Columns["AvailabilityDisplay"]!.DisplayIndex  = 5;
            }
        }

        private void SetBusy(bool busy, string msg = "Ready")
        {
            btnAdd.Enabled = btnEdit.Enabled = btnDelete.Enabled = btnRefresh.Enabled = !busy;
            lblStatus.Text = busy ? msg : lblStatus.Text;
        }

        private static void ShowError(Exception ex) =>
            MessageBox.Show("Database error:\n" + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
