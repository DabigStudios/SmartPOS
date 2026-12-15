using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using SmartPOS.Helpers;

namespace SmartPOS.UserControls;

public partial class UcDashboard : UserControl
{
    public UcDashboard()
    {
        InitializeComponent();
        LoadRingkasan();
        LoadGrafik();
    }

    private void LoadRingkasan()
    {
        //Hitung total Omzet hari ini
        string sqlOmzet = @"SELECT ISNULL(SUM(TotalAmount), 0 ) FROM Transactions
                            WHERE CAST(TransactionDate AS DATE) = CAST(GETDATE() AS DATE)";
        object? rev = Db.GetScalar(sqlOmzet);
        lblPendapatan.Text = $"Rp {Convert.ToDecimal(rev):N0}";

        //Hitung jumlah transaksi hari ini
        string sqlCount = @"SELECT COUNT(*) FROM Transactions
                            WHERE CAST(TransactionDate AS DATE) = CAST(GETDATE() AS DATE)";
        object? trxCount = Db.GetScalar(sqlCount);
        lblTotalTransaksi.Text = $"{trxCount} Transaksi";

        //Hitung jumlah produk yang stoknya menipis (<= 5)
        object? lowStock = Db.GetScalar("SELECT COUNT(*) FROM Products WHERE Stock <= 5");
        lblStok.Text = $"{lowStock} Item";
    }

    private void LoadGrafik()
    {
        //Ambil total pendapatan per hari (maksimal 7 hari terakhir)
        DataTable dt = Db.GetTable(@"SELECT TOP 7 FORMAT(CAST(TransactionDate AS DATE), 'dd MMM') AS Tanggal,
                                     SUM(TotalAmount) AS Omzet FROM Transactions GROUP BY CAST(TransactionDate AS DATE)
                                     ORDER BY CAST(TransactionDate AS DATE) ASC");
        
        // Bersihkan Seri dan Judul lama sebelum mengisi data baru
        chartPenjualan.Series.Clear();
        chartPenjualan.Titles.Clear();
        chartPenjualan.Titles.Add("Grafik Pendapatan Harian (7 hari terakhir)");

        //Buat Seri grafik batang (Column)
        Series seri = new Series("Omzet Harian");
        seri.ChartType = SeriesChartType.Column;
        seri.Color = Color.FromArgb(12, 133, 104);
        seri.IsValueShownAsLabel = true;

        // Masukkan setiap baris data dari database ke dalam grafik
        foreach(DataRow row in dt.Rows)
        {
            string tanggal = row["Tanggal"].ToString()!;
            decimal omzet = Convert.ToDecimal(row["Omzet"]);
            seri.Points.AddXY(tanggal, omzet);
        }

        chartPenjualan.Series.Add(seri);

        //Rapikan tampilan garis bantu dan format angka sumbu Y
        chartPenjualan.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
        chartPenjualan.ChartAreas[0].AxisY.LabelStyle.Format = "N0";
    }
}
