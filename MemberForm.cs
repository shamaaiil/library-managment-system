using App.Core.Models;

namespace App.WinForms.Forms
{
    public partial class BookForm : Form
    {
        public Book? Result { get; private set; }
        private readonly Book? _existing;

        public BookForm(Book? existing)
        {
            _existing = existing;
            InitializeComponent();

            // Populate genre dropdown
            foreach (var g in Enum.GetValues<BookGenre>())
                cmbGenre.Items.Add(g.ToString());
            cmbGenre.SelectedIndex = 0;

            this.Text = _existing == null ? "Add Book" : "Edit Book";

            if (_existing != null)
            {
                txtTitle.Text         = _existing.Title;
                txtAuthor.Text        = _existing.Author;
                txtISBN.Text          = _existing.ISBN;
                txtCopies.Text        = _existing.TotalCopies.ToString();
                cmbGenre.SelectedItem = _existing.Genre.ToString();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            { MessageBox.Show("Title is required.", "Validation"); txtTitle.Focus(); return; }

            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            { MessageBox.Show("Author is required.", "Validation"); txtAuthor.Focus(); return; }

            if (string.IsNullOrWhiteSpace(txtISBN.Text))
            { MessageBox.Show("ISBN is required.", "Validation"); txtISBN.Focus(); return; }

            if (!int.TryParse(txtCopies.Text.Trim(), out int copies) || copies < 1)
            { MessageBox.Show("Copies must be a positive number.", "Validation"); txtCopies.Focus(); return; }

            Result = new Book
            {
                Id          = _existing?.Id ?? "",
                Title       = txtTitle.Text.Trim(),
                Author      = txtAuthor.Text.Trim(),
                ISBN        = txtISBN.Text.Trim(),
                Genre       = Enum.Parse<BookGenre>(cmbGenre.SelectedItem!.ToString()!),
                TotalCopies = copies,
                Available   = _existing?.Available ?? copies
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
