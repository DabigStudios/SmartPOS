namespace SmartPOS.UserControls
{
    partial class UcProduk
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
            txtKode = new TextBox();
            txtNama = new TextBox();
            cmbKategori = new ComboBox();
            numHarga = new NumericUpDown();
            numStok = new NumericUpDown();
            btnSimpan = new Button();
            btnReset = new Button();
            btnHapus = new Button();
            btnUbah = new Button();
            txtCari = new TextBox();
            dgvProduk = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)numHarga).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numStok).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProduk).BeginInit();
            SuspendLayout();
            // 
            // txtKode
            // 
            txtKode.ForeColor = SystemColors.WindowFrame;
            txtKode.Location = new Point(14, 17);
            txtKode.Name = "txtKode";
            txtKode.Size = new Size(100, 23);
            txtKode.TabIndex = 0;
            txtKode.Text = "Kode Barang";
            // 
            // txtNama
            // 
            txtNama.ForeColor = SystemColors.WindowFrame;
            txtNama.Location = new Point(144, 17);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(100, 23);
            txtNama.TabIndex = 1;
            txtNama.Text = "Nama Barang";
            // 
            // cmbKategori
            // 
            cmbKategori.BackColor = Color.White;
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(284, 17);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(135, 23);
            cmbKategori.TabIndex = 2;
            // 
            // numHarga
            // 
            numHarga.Location = new Point(14, 46);
            numHarga.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numHarga.Name = "numHarga";
            numHarga.Size = new Size(120, 23);
            numHarga.TabIndex = 3;
            // 
            // numStok
            // 
            numStok.Location = new Point(144, 46);
            numStok.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numStok.Name = "numStok";
            numStok.Size = new Size(120, 23);
            numStok.TabIndex = 4;
            // 
            // btnSimpan
            // 
            btnSimpan.BackColor = SystemColors.ControlLightLight;
            btnSimpan.FlatStyle = FlatStyle.Flat;
            btnSimpan.ForeColor = SystemColors.ControlText;
            btnSimpan.Location = new Point(298, 46);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(75, 23);
            btnSimpan.TabIndex = 5;
            btnSimpan.Text = "Simpan";
            btnSimpan.UseVisualStyleBackColor = false;
            btnSimpan.Click += btnSimpan_Click;
            // 
            // btnReset
            // 
            btnReset.BackColor = SystemColors.ControlLightLight;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Location = new Point(403, 46);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(75, 23);
            btnReset.TabIndex = 6;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // btnHapus
            // 
            btnHapus.BackColor = SystemColors.ControlLightLight;
            btnHapus.FlatStyle = FlatStyle.Flat;
            btnHapus.Location = new Point(14, 75);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(75, 23);
            btnHapus.TabIndex = 7;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = false;
            btnHapus.Click += btnHapus_Click;
            // 
            // btnUbah
            // 
            btnUbah.BackColor = SystemColors.ControlLightLight;
            btnUbah.FlatStyle = FlatStyle.Flat;
            btnUbah.Location = new Point(95, 75);
            btnUbah.Name = "btnUbah";
            btnUbah.Size = new Size(75, 23);
            btnUbah.TabIndex = 8;
            btnUbah.Text = "Ubah";
            btnUbah.UseVisualStyleBackColor = false;
            btnUbah.Click += btnUbah_Click;
            // 
            // txtCari
            // 
            txtCari.ForeColor = SystemColors.WindowFrame;
            txtCari.Location = new Point(176, 75);
            txtCari.Name = "txtCari";
            txtCari.Size = new Size(172, 23);
            txtCari.TabIndex = 9;
            txtCari.Text = "Pencarian";
            // 
            // dgvProduk
            // 
            dgvProduk.AllowUserToAddRows = false;
            dgvProduk.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProduk.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProduk.Location = new Point(14, 125);
            dgvProduk.Name = "dgvProduk";
            dgvProduk.ReadOnly = true;
            dgvProduk.RowHeadersVisible = false;
            dgvProduk.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProduk.Size = new Size(553, 250);
            dgvProduk.TabIndex = 10;
            // 
            // UcProduk
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvProduk);
            Controls.Add(txtCari);
            Controls.Add(btnUbah);
            Controls.Add(btnHapus);
            Controls.Add(btnReset);
            Controls.Add(btnSimpan);
            Controls.Add(numStok);
            Controls.Add(numHarga);
            Controls.Add(cmbKategori);
            Controls.Add(txtNama);
            Controls.Add(txtKode);
            Name = "UcProduk";
            Size = new Size(580, 393);
            ((System.ComponentModel.ISupportInitialize)numHarga).EndInit();
            ((System.ComponentModel.ISupportInitialize)numStok).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProduk).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtKode;
        private TextBox txtNama;
        private ComboBox cmbKategori;
        private NumericUpDown numHarga;
        private NumericUpDown numStok;
        private Button btnSimpan;
        private Button btnReset;
        private Button btnHapus;
        private Button btnUbah;
        private TextBox txtCari;
        private DataGridView dgvProduk;
    }
}
