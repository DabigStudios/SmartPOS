namespace SmartPOS.UserControls
{
    partial class UcTransaksi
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
            cmbProduk = new ComboBox();
            lblHargaInfo = new Label();
            lblStokInfo = new Label();
            numQty = new NumericUpDown();
            btnTambah = new Button();
            dgvKeranjang = new DataGridView();
            numBayar = new NumericUpDown();
            lblTotal = new Label();
            lblKembali = new Label();
            btnBatal = new Button();
            btnSimpanTransaksi = new Button();
            ((System.ComponentModel.ISupportInitialize)numQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKeranjang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numBayar).BeginInit();
            SuspendLayout();
            // 
            // cmbProduk
            // 
            cmbProduk.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProduk.FormattingEnabled = true;
            cmbProduk.Location = new Point(33, 31);
            cmbProduk.Name = "cmbProduk";
            cmbProduk.Size = new Size(121, 23);
            cmbProduk.TabIndex = 0;
            cmbProduk.SelectedIndexChanged += cmbProduk_SelectedIndexChanged;
            // 
            // lblHargaInfo
            // 
            lblHargaInfo.AutoSize = true;
            lblHargaInfo.Location = new Point(174, 21);
            lblHargaInfo.Name = "lblHargaInfo";
            lblHargaInfo.Size = new Size(39, 15);
            lblHargaInfo.TabIndex = 1;
            lblHargaInfo.Text = "Harga";
            // 
            // lblStokInfo
            // 
            lblStokInfo.AutoSize = true;
            lblStokInfo.Location = new Point(174, 46);
            lblStokInfo.Name = "lblStokInfo";
            lblStokInfo.Size = new Size(30, 15);
            lblStokInfo.TabIndex = 2;
            lblStokInfo.Text = "Stok";
            // 
            // numQty
            // 
            numQty.Location = new Point(360, 31);
            numQty.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQty.Name = "numQty";
            numQty.Size = new Size(62, 23);
            numQty.TabIndex = 3;
            numQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnTambah
            // 
            btnTambah.Location = new Point(474, 31);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(75, 23);
            btnTambah.TabIndex = 4;
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = true;
            btnTambah.Click += btnTambah_Click;
            // 
            // dgvKeranjang
            // 
            dgvKeranjang.AllowUserToAddRows = false;
            dgvKeranjang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKeranjang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKeranjang.Location = new Point(33, 76);
            dgvKeranjang.Name = "dgvKeranjang";
            dgvKeranjang.ReadOnly = true;
            dgvKeranjang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKeranjang.Size = new Size(516, 203);
            dgvKeranjang.TabIndex = 5;
            // 
            // numBayar
            // 
            numBayar.Location = new Point(377, 297);
            numBayar.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numBayar.Name = "numBayar";
            numBayar.Size = new Size(172, 23);
            numBayar.TabIndex = 6;
            numBayar.ThousandsSeparator = true;
            numBayar.ValueChanged += numBayar_ValueChanged;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTotal.ForeColor = Color.ForestGreen;
            lblTotal.Location = new Point(269, 297);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(64, 30);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "Total";
            // 
            // lblKembali
            // 
            lblKembali.AutoSize = true;
            lblKembali.Location = new Point(299, 336);
            lblKembali.Name = "lblKembali";
            lblKembali.Size = new Size(50, 15);
            lblKembali.TabIndex = 8;
            lblKembali.Text = "Kembali";
            // 
            // btnBatal
            // 
            btnBatal.Location = new Point(377, 332);
            btnBatal.Name = "btnBatal";
            btnBatal.Size = new Size(75, 23);
            btnBatal.TabIndex = 9;
            btnBatal.Text = "Batal";
            btnBatal.UseVisualStyleBackColor = true;
            btnBatal.Click += btnBatal_Click;
            // 
            // btnSimpanTransaksi
            // 
            btnSimpanTransaksi.Location = new Point(474, 332);
            btnSimpanTransaksi.Name = "btnSimpanTransaksi";
            btnSimpanTransaksi.Size = new Size(75, 23);
            btnSimpanTransaksi.TabIndex = 10;
            btnSimpanTransaksi.Text = "Simpan";
            btnSimpanTransaksi.UseVisualStyleBackColor = true;
            btnSimpanTransaksi.Click += btnSimpanTransaksi_Click;
            // 
            // UcTransaksi
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnSimpanTransaksi);
            Controls.Add(btnBatal);
            Controls.Add(lblKembali);
            Controls.Add(lblTotal);
            Controls.Add(numBayar);
            Controls.Add(dgvKeranjang);
            Controls.Add(btnTambah);
            Controls.Add(numQty);
            Controls.Add(lblStokInfo);
            Controls.Add(lblHargaInfo);
            Controls.Add(cmbProduk);
            Name = "UcTransaksi";
            Size = new Size(580, 393);
            ((System.ComponentModel.ISupportInitialize)numQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKeranjang).EndInit();
            ((System.ComponentModel.ISupportInitialize)numBayar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbProduk;
        private Label lblHargaInfo;
        private Label lblStokInfo;
        private NumericUpDown numQty;
        private Button btnTambah;
        private DataGridView dgvKeranjang;
        private NumericUpDown numBayar;
        private Label lblTotal;
        private Label lblKembali;
        private Button btnBatal;
        private Button btnSimpanTransaksi;
    }
}
