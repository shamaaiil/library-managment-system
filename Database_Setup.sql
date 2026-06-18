using System.Windows.Forms.DataVisualization.Charting;
using App.Core.Interfaces;

namespace App.WinForms.Views
{
    public partial class ChartView : UserControl
    {
        private readonly IBookService   _books;
        private readonly IMemberService _members;
        private readonly IBorrowService _borrows;

        public ChartView(IBookService books, IMemberService members, IBorrowService borrows)
        {
            _books   = books;
            _members = members;
            _borrows = borrows;
            InitializeComponent();
            this.Load += async (s, e) => await LoadChartsAsync();
        }

        private async Task LoadChartsAsync()
        {
            btnRefresh.Enabled = false;
            try
            {
                var allBooks   = await _books.GetAllAsync();
                var allBorrows = await _borrows.GetAllAsync();

                // ── Chart 1: Books by Genre ────────────────────────────────
                genreChart.Series.Clear();
                genreChart.ChartAreas.Clear();

                var area1 = new ChartArea("GenreArea");
                area1.BackColor                 = Color.White;
                area1.AxisY.Title               = "Count";
                area1.AxisY.Interval            = 1;
                area1.AxisY.Minimum             = 0;
                area1.AxisY.MajorGrid.LineColor = Color.LightGray;
                area1.AxisX.MajorGrid.LineColor = Color.LightGray;
                area1.AxisX.LabelStyle.Angle    = -20;
                area1.AxisX.LabelStyle.Font     = new Font("Segoe UI", 8f);
                genreChart.ChartAreas.Add(area1);

                var genreList = allBooks
                    .GroupBy(b => b.Genre.ToString())
                    .Select(g => new { Genre = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Count)
                    .ToList();

                var colors = new[]
                {
                    Color.FromArgb(41, 128, 185),
                    Color.FromArgb(243, 156, 18),
                    Color.FromArgb(192, 57, 43),
                    Color.FromArgb(39, 174, 96),
                    Color.FromArgb(142, 68, 173),
                    Color.FromArgb(26, 188, 156)
                };

                for (int i = 0; i < genreList.Count; i++)
                {
                    var s = new Series(genreList[i].Genre)
                    {
                        ChartType           = SeriesChartType.Column,
                        IsValueShownAsLabel = true,
                        ChartArea           = "GenreArea",
                        Color               = colors[i % colors.Length],
                        Label               = genreList[i].Count.ToString()
                    };
                    s.Points.Add(new DataPoint(i + 1, genreList[i].Count));
                    s.Points[0].AxisLabel = genreList[i].Genre;
                    genreChart.Series.Add(s);
                }

                area1.AxisX.Minimum  = 0.5;
                area1.AxisX.Maximum  = genreList.Count + 0.5;
                area1.AxisX.Interval = 1;
                area1.AxisX.LabelStyle.Enabled = true;

                for (int i = 0; i < genreList.Count; i++)
                    area1.AxisX.CustomLabels.Add(i + 0.5, i + 1.5, genreList[i].Genre);

                // ── Chart 2: Borrow Status (Pie) ───────────────────────────
                statusChart.Series.Clear();
                statusChart.ChartAreas.Clear();

                var area2 = new ChartArea("StatusArea");
                area2.BackColor = Color.White;
                statusChart.ChartAreas.Add(area2);

                var statusSeries = new Series("Status")
                {
                    ChartType = SeriesChartType.Pie,
                    ChartArea = "StatusArea"
                };

                var borrowed = allBorrows.Count(r => r.Status == App.Core.Models.BorrowStatus.Borrowed);
                var returned = allBorrows.Count(r => r.Status == App.Core.Models.BorrowStatus.Returned);
                var overdue  = allBorrows.Count(r => r.Status == App.Core.Models.BorrowStatus.Overdue);

                if (borrowed > 0) { var p = statusSeries.Points.Add(borrowed); p.LegendText = $"Borrowed ({borrowed})"; p.Color = Color.FromArgb(52, 152, 219); }
                if (returned > 0) { var p = statusSeries.Points.Add(returned); p.LegendText = $"Returned ({returned})"; p.Color = Color.FromArgb(39, 174, 96); }
                if (overdue  > 0) { var p = statusSeries.Points.Add(overdue);  p.LegendText = $"Overdue ({overdue})";   p.Color = Color.FromArgb(192, 57, 43); }

                statusChart.Series.Add(statusSeries);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load charts:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { btnRefresh.Enabled = true; }
        }

        private async void btnRefresh_Click(object sender, EventArgs e) => await LoadChartsAsync();
    }
}
