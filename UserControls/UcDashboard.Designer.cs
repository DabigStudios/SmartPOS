namespace SmartPOS.UserControls
{
    partial class UcDashboard
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            chartPenjualan = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panel1 = new Panel();
            label2 = new Label();
            lblPendapatan = new Label();
            panel2 = new Panel();
            label3 = new Label();
            lblStok = new Label();
            panel3 = new Panel();
            label1 = new Label();
            lblTotalTransaksi = new Label();
            ((System.ComponentModel.ISupportInitialize)chartPenjualan).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // chartPenjualan
            // 
            chartArea1.Name = "ChartArea1";
            chartPenjualan.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartPenjualan.Legends.Add(legend1);
            chartPenjualan.Location = new Point(64, 129);
            chartPenjualan.Name = "chartPenjualan";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartPenjualan.Series.Add(series1);
            chartPenjualan.Size = new Size(445, 235);
            chartPenjualan.TabIndex = 0;
            chartPenjualan.Text = "chart1";
            // 
            // panel1
            // 
            panel1.Controls.Add(label2);
            panel1.Controls.Add(lblPendapatan);
            panel1.Location = new Point(48, 13);
            panel1.Name = "panel1";
            panel1.Size = new Size(162, 100);
            panel1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 58);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 1;
            label2.Text = "Hari ini";
            // 
            // lblPendapatan
            // 
            lblPendapatan.AutoSize = true;
            lblPendapatan.Location = new Point(16, 28);
            lblPendapatan.Name = "lblPendapatan";
            lblPendapatan.Size = new Size(70, 15);
            lblPendapatan.TabIndex = 0;
            lblPendapatan.Text = "Pendapatan";
            // 
            // panel2
            // 
            panel2.Controls.Add(label3);
            panel2.Controls.Add(lblStok);
            panel2.Location = new Point(378, 13);
            panel2.Name = "panel2";
            panel2.Size = new Size(150, 100);
            panel2.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 58);
            label3.Name = "label3";
            label3.Size = new Size(49, 15);
            label3.TabIndex = 5;
            label3.Text = "Menipis";
            // 
            // lblStok
            // 
            lblStok.AutoSize = true;
            lblStok.Location = new Point(18, 28);
            lblStok.Name = "lblStok";
            lblStok.Size = new Size(30, 15);
            lblStok.TabIndex = 4;
            lblStok.Text = "Stok";
            // 
            // panel3
            // 
            panel3.Controls.Add(label1);
            panel3.Controls.Add(lblTotalTransaksi);
            panel3.Location = new Point(216, 13);
            panel3.Name = "panel3";
            panel3.Size = new Size(156, 100);
            panel3.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 58);
            label1.Name = "label1";
            label1.Size = new Size(54, 15);
            label1.TabIndex = 3;
            label1.Text = "Transaksi";
            // 
            // lblTotalTransaksi
            // 
            lblTotalTransaksi.AutoSize = true;
            lblTotalTransaksi.Location = new Point(18, 28);
            lblTotalTransaksi.Name = "lblTotalTransaksi";
            lblTotalTransaksi.Size = new Size(32, 15);
            lblTotalTransaksi.TabIndex = 2;
            lblTotalTransaksi.Text = "Total";
            // 
            // UcDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(chartPenjualan);
            Name = "UcDashboard";
            Size = new Size(580, 393);
            ((System.ComponentModel.ISupportInitialize)chartPenjualan).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartPenjualan;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Label label2;
        private Label lblPendapatan;
        private Label label1;
        private Label lblTotalTransaksi;
        private Label label3;
        private Label lblStok;
    }
}
