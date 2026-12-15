using SmartPOS.Helpers;
using SmartPOS.UserControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SmartPOS;

public partial class FormMain : Form
{
    public FormMain()
    {
        InitializeComponent();
        lblUserInfo.Text = $"{Session.FullName} ({Session.Role})";
        //Halaman pertama yang dibuka adalah manajemen produk
        LoadPage(new UcProduk(), "Manajemen Data Produk", btnProduk);
    }

    // Method untuk mengganti halaman UserControl di dalam pnlContent
    private void LoadPage(
        UserControl page,
        string title,
        Button activeBtn)
    {
        lblTitle.Text = title;

        //Kembalikan warna semua tombol sidebar ke warna dasar
        foreach (Control c in pnlSidebar.Controls)
        {
            if (c is Button btn)
            {
                btn.BackColor = Color.FromArgb(10, 94, 74);
            }
        }
        //Beri Warna lebih terang pada tombol menu yang sedang aktif
        activeBtn.BackColor = Color.FromArgb(12, 133, 104);

        pnlContent.Controls.Clear();
        page.Dock = DockStyle.Fill;
        pnlContent.Controls.Add(page);
    }

    private void btnProduk_Click(object sender, EventArgs e)
    {
        LoadPage(new UcProduk(), "Manajemen Data Produk", btnProduk);
    }

    private void btnTransaksi_Click(object sender, EventArgs e)
    {
        LoadPage(new UcTransaksi(), "Transaksi Kasir(POS)", btnTransaksi);
    }

    private void btnDashboard_Click(object sender, EventArgs e)
    {
        //LoadPage(new UcDashboard()"Dashboard & Grafik Penjualan", btnDashboard);
    }

    private void btnLogout_Click(object sender, EventArgs e)
    {
        new FormLogin().Show();
        this.Close();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        base.OnFormClosed(e);
        if (Application.OpenForms.Count == 0)
        {
            Application.Exit();
        }
    }

}
