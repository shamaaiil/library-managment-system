using System.Windows.Forms.DataVisualization.Charting;

namespace App.WinForms.Views
{
    partial class ChartView
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeading  = new System.Windows.Forms.Label();
            this.pnlBtn      = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRefresh  = new System.Windows.Forms.Button();
            this.pnlCharts   = new System.Windows.Forms.TableLayoutPanel();
            this.genreChart  = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.statusChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlBtn.SuspendLayout();
            this.pnlCharts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.genreChart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.statusChart)).BeginInit();
            this.SuspendLayout();

            // lblHeading
            this.lblHeading.Text      = "📊 Charts & Analytics";
            this.lblHeading.Font      = new System.Drawing.Font("Segoe UI", 16f, System.Drawing.FontStyle.Bold);
            this.lblHeading.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblHeading.Dock      = System.Windows.Forms.DockStyle.Top;
            this.lblHeading.Height    = 50;
            this.lblHeading.Name      = "lblHeading";
            this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // btnRefresh
            this.btnRefresh.Text      = "⟳  Refresh Charts";
            this.btnRefresh.Width     = 140;
            this.btnRefresh.Height    = 34;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Font      = new System.Drawing.Font("Segoe UI", 9f);
            this.btnRefresh.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.Name      = "btnRefresh";
            this.btnRefresh.Click    += new System.EventHandler(this.btnRefresh_Click);

            // pnlBtn
            this.pnlBtn.Dock          = System.Windows.Forms.DockStyle.Top;
            this.pnlBtn.Height        = 50;
            this.pnlBtn.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.pnlBtn.Padding       = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.pnlBtn.Name          = "pnlBtn";
            this.pnlBtn.Controls.Add(this.btnRefresh);

            // genreChart
            this.genreChart.BackColor = System.Drawing.Color.White;
            this.genreChart.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.genreChart.Name      = "genreChart";
            var genreTitle = new System.Windows.Forms.DataVisualization.Charting.Title("Books by Genre");
            genreTitle.Font      = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Bold);
            genreTitle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.genreChart.Titles.Add(genreTitle);

            // statusChart
            this.statusChart.BackColor = System.Drawing.Color.White;
            this.statusChart.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.statusChart.Name      = "statusChart";
            var statusTitle = new System.Windows.Forms.DataVisualization.Charting.Title("Borrow Status Distribution");
            statusTitle.Font      = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Bold);
            statusTitle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.statusChart.Titles.Add(statusTitle);
            var legend = new System.Windows.Forms.DataVisualization.Charting.Legend();
            legend.Docking   = System.Windows.Forms.DataVisualization.Charting.Docking.Bottom;
            legend.Alignment = System.Drawing.StringAlignment.Center;
            this.statusChart.Legends.Add(legend);

            // pnlCharts
            this.pnlCharts.Dock        = System.Windows.Forms.DockStyle.Fill;
            this.pnlCharts.ColumnCount = 2;
            this.pnlCharts.RowCount    = 1;
            this.pnlCharts.Name        = "pnlCharts";
            this.pnlCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
            this.pnlCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
            this.pnlCharts.Controls.Add(this.genreChart, 0, 0);
            this.pnlCharts.Controls.Add(this.statusChart, 1, 0);

            // ChartView
            this.Dock    = System.Windows.Forms.DockStyle.Fill;
            this.Padding = new System.Windows.Forms.Padding(20);
            this.Name    = "ChartView";
            this.Controls.Add(this.pnlCharts);
            this.Controls.Add(this.pnlBtn);
            this.Controls.Add(this.lblHeading);
            this.pnlBtn.ResumeLayout(false);
            this.pnlCharts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.genreChart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.statusChart)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblHeading = null!;
        private System.Windows.Forms.FlowLayoutPanel pnlBtn = null!;
        private System.Windows.Forms.Button btnRefresh = null!;
        private System.Windows.Forms.TableLayoutPanel pnlCharts = null!;
        private System.Windows.Forms.DataVisualization.Charting.Chart genreChart = null!, statusChart = null!;
    }
}
