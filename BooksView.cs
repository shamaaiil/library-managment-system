using App.Core.Interfaces;
using App.Core.Services;
using App.WinForms.Views;

namespace App.WinForms.Forms
{
    public partial class MainForm : Form
    {
        // ── Shared services ───────────────────────────────────────────────
        private readonly string _connStr =
            "Server=SAWERA; Database=LibraryDB; Integrated Security=True; TrustServerCertificate=True;";

        private readonly IBookService _bookService;
        private readonly IMemberService _memberService;
        private readonly IBorrowService _borrowService;

        // ── Cache-Aside: store each view once, reuse on re-navigation ─────
        private readonly Dictionary<Type, UserControl> _viewCache = new();

        public MainForm()
        {
            InitializeComponent();

            _bookService = new DbBookService(_connStr);
            _memberService = new DbMemberService(_connStr);
            _borrowService = new DbBorrowService(_connStr);
        }

        // ── Cache-Aside + Factory helper ──────────────────────────────────
        private void ShowView<T>(Func<T> factory) where T : UserControl
        {
            var key = typeof(T);

            if (!_viewCache.TryGetValue(key, out var view))
            {
                view = factory();
                view.Dock = DockStyle.Fill;
                _viewCache[key] = view;
            }

            if (!pnlContent.Controls.Contains(view))
            {
                pnlContent.Controls.Clear();
                pnlContent.Controls.Add(view);
            }

            view.Visible = true;
            view.BringToFront();
            UpdateActiveButton(key);
        }

        // ── Navigation handlers ───────────────────────────────────────────
        private void btnDashboard_Click(object sender, EventArgs e) =>
            ShowView(() => new DashboardView(_bookService, _memberService, _borrowService));

        private void btnBooks_Click(object sender, EventArgs e) =>
            ShowView(() => new BooksView(_bookService));

        private void btnMembers_Click(object sender, EventArgs e) =>
            ShowView(() => new MembersView(_memberService));

        private void btnBorrow_Click(object sender, EventArgs e) =>
            ShowView(() => new BorrowView(_borrowService, _bookService, _memberService));

        private void btnCharts_Click(object sender, EventArgs e) =>
            ShowView(() => new ChartView(_bookService, _memberService, _borrowService));

        private void MainForm_Load(object sender, EventArgs e)
        {
            btnDashboard_Click(this, EventArgs.Empty);
        }

        // ── Highlight active sidebar button ───────────────────────────────
        private void UpdateActiveButton(Type viewType)
        {
            var map = new Dictionary<Type, Button>
            {
                { typeof(DashboardView), btnDashboard },
                { typeof(BooksView),     btnBooks     },
                { typeof(MembersView),   btnMembers   },
                { typeof(BorrowView),    btnBorrow    },
                { typeof(ChartView),     btnCharts    }
            };

            foreach (var kv in map)
                kv.Value.BackColor = kv.Key == viewType
                    ? Color.FromArgb(52, 73, 94)
                    : Color.FromArgb(44, 62, 80);
        }
    }
}