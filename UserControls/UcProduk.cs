using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Windows.Forms;

using Microsoft.Data.SqlClient;
using SmartPOS.Helpers;

namespace SmartPOS.UserControls;

public partial class UcProduk : UserControl
{
    private int _selectedId = 0;

    public UcProduk()
    {
        InitializeComponent();
        LoadKategori();
        LoadData();
    }

    private void LoadKategori()
    {
        string sql = "SELECT CategoryId, CategoryName FROM Categories";
        cmbKategori.DataSource = Db.GetTable(sql);
        cmbKategori.DisplayMember = "CategoryName";
        cmbKategori.ValueMember = "CategoryId";
    }

    private void LoadData(string keyword = "")
    {
        string sql = @"SELECT p.ProductId, p.ProductCode AS [Kode],
                       p.ProductName AS [Nama Produk], c.CategoryName AS [Kategori],
                       p.CategoryId, p.Price AS [Harga], p.Stock AS [Stok]
                       FROM Products p JOIN Categories c ON p.CategoryId = c CategoryId
                       WHERE p.ProductName LIKE @kw OR p.ProductCode LIKE @kw ORDER BY
                       p.ProductId DESC";

        dgvProduk.DataSource = Db.GetTable(
            sql,
            new SqlParameter("@kw", $"%{keyword}%")
         );
        //Sembunyikan Kolom ID agar tampilan tabel lebih rapih
        if (dgvProduk.Columns["ProductId"] != null)
            dgvProduk.Columns["ProductId"].Visible = false;
        if (dgvProduk.Columns["CategoryId"] != null)
            dgvProduk.Columns["CategoryId"].Visible = false;
    }

    private void ClearForm()
    {
        _selectedId = 0;
        txtKode.Clear();
        txtNama.Clear();
        numHarga.Value = 0;
        numStok.Value = 0;
        if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
        txtKode.Focus();
    }

    private bool IsValid()
    {
        if(string.IsNullOrWhiteSpace(txtKode.Text) || string.IsNullOrWhiteSpace(txtNama.Text))
        {
            MessageBox.Show("Kode dan Nama Produk wajib diisi!", "Validasi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning
                            );
            return false;
        }
        if (numHarga.Value <= 0)
        {
            MessageBox.Show("Harga Jual Harus Lebih Dari 0!", "Validasi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning
                            );
            return false;
        }
        return true;
    }

    private void btnSimpan_Click(object sender, EventArgs e)
    {
        if (!IsValid()) return;

        try
        {
            string sql = @"INSERT INTO Products (ProductCode, ProductName, CategoryId, Price
                           Stock) VALUES (@kode, @nama, @kat, @harga, @stok)";
            Db.Execute(
                sql,
                new SqlParameter("@kode", txtKode.Text.Trim()),
                new SqlParameter("@nama", txtKode.Text.Trim()),
                new SqlParameter("@kat", cmbKategori.SelectedValue),
                new SqlParameter("@harga", numHarga.Value),
                new SqlParameter("@stok", (int)numStok.Value)
            );
            LoadData();
            ClearForm();
            MessageBox.Show(
                "Produk Berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information
                );
        } catch (SqlException ex)
        {

        }
    }

}
