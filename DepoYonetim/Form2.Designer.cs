namespace DepoYonetim
{
    partial class Form2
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            lblKullanici = new Label();
            tabControl1 = new TabControl();
            tabUrunler = new TabPage();
            panel2 = new Panel();
            label16 = new Label();
            label1 = new Label();
            btnUrunSil = new Button();
            txtUrunAd = new TextBox();
            btnUrunEkle = new Button();
            label2 = new Label();
            nudUrunHacim = new NumericUpDown();
            txtBarkod = new TextBox();
            label4 = new Label();
            label3 = new Label();
            cmbUrunTip = new ComboBox();
            dgvUrunler = new DataGridView();
            tabRaflar = new TabPage();
            panel3 = new Panel();
            label19 = new Label();
            label18 = new Label();
            btnRafSil = new Button();
            label5 = new Label();
            btnRafEkle = new Button();
            txtRafKod = new TextBox();
            nudRafHacim = new NumericUpDown();
            label6 = new Label();
            label7 = new Label();
            cmbRafTip = new ComboBox();
            dgvRaflar = new DataGridView();
            tabMalKabul = new TabPage();
            panel4 = new Panel();
            label20 = new Label();
            label8 = new Label();
            btnLotSil = new Button();
            cmbKabulUrun = new ComboBox();
            btnKabulEt = new Button();
            label9 = new Label();
            dtpSkt = new DateTimePicker();
            txtTedarikci = new TextBox();
            chkSkt = new CheckBox();
            label10 = new Label();
            nudLotAdet = new NumericUpDown();
            txtLotNo = new TextBox();
            label11 = new Label();
            dgvLotlar = new DataGridView();
            tabYerlestirme = new TabPage();
            btnCikis = new Button();
            panel5 = new Panel();
            label21 = new Label();
            label12 = new Label();
            btnYerlestir = new Button();
            btnYerlesimSil = new Button();
            cmbLot = new ComboBox();
            label13 = new Label();
            cmbRaf = new ComboBox();
            nudAdet = new NumericUpDown();
            label14 = new Label();
            dgvStok = new DataGridView();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label15 = new Label();
            tabControl1.SuspendLayout();
            tabUrunler.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudUrunHacim).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvUrunler).BeginInit();
            tabRaflar.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudRafHacim).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRaflar).BeginInit();
            tabMalKabul.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudLotAdet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLotlar).BeginInit();
            tabYerlestirme.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAdet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvStok).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblKullanici
            // 
            lblKullanici.AutoSize = true;
            lblKullanici.ForeColor = Color.White;
            lblKullanici.Location = new Point(906, 58);
            lblKullanici.Margin = new Padding(4, 0, 4, 0);
            lblKullanici.Name = "lblKullanici";
            lblKullanici.Size = new Size(112, 20);
            lblKullanici.TabIndex = 0;
            lblKullanici.Text = "HOŞ GELDİNİZ";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabUrunler);
            tabControl1.Controls.Add(tabRaflar);
            tabControl1.Controls.Add(tabMalKabul);
            tabControl1.Controls.Add(tabYerlestirme);
            tabControl1.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl1.Location = new Point(14, 84);
            tabControl1.Margin = new Padding(4, 3, 4, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1078, 597);
            tabControl1.TabIndex = 1;
            tabControl1.DrawItem += tabControl1_DrawItem;
            // 
            // tabUrunler
            // 
            tabUrunler.Controls.Add(panel2);
            tabUrunler.Controls.Add(dgvUrunler);
            tabUrunler.Location = new Point(4, 29);
            tabUrunler.Margin = new Padding(4, 3, 4, 3);
            tabUrunler.Name = "tabUrunler";
            tabUrunler.Padding = new Padding(4, 3, 4, 3);
            tabUrunler.Size = new Size(1070, 564);
            tabUrunler.TabIndex = 0;
            tabUrunler.Text = "Ürünler";
            tabUrunler.UseVisualStyleBackColor = true;
           
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(45, 55, 65);
            panel2.Controls.Add(label16);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(btnUrunSil);
            panel2.Controls.Add(txtUrunAd);
            panel2.Controls.Add(btnUrunEkle);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(nudUrunHacim);
            panel2.Controls.Add(txtBarkod);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(cmbUrunTip);
            panel2.Location = new Point(4, 6);
            panel2.Margin = new Padding(4, 3, 4, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(1062, 167);
            panel2.TabIndex = 11;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label16.ForeColor = Color.White;
            label16.Location = new Point(11, 6);
            label16.Margin = new Padding(4, 0, 4, 0);
            label16.Name = "label16";
            label16.Size = new Size(143, 23);
            label16.TabIndex = 12;
            label16.Text = "YENİ ÜRÜN EKLE";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.White;
            label1.Location = new Point(11, 38);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(72, 20);
            label1.TabIndex = 0;
            label1.Text = "Ürün Adı";
            
            // 
            // btnUrunSil
            // 
            btnUrunSil.BackColor = Color.FromArgb(192, 57, 43);
            btnUrunSil.FlatAppearance.BorderSize = 0;
            btnUrunSil.FlatStyle = FlatStyle.Flat;
            btnUrunSil.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnUrunSil.ForeColor = Color.White;
            btnUrunSil.Location = new Point(907, 84);
            btnUrunSil.Margin = new Padding(4, 3, 4, 3);
            btnUrunSil.Name = "btnUrunSil";
            btnUrunSil.Size = new Size(106, 29);
            btnUrunSil.TabIndex = 9;
            btnUrunSil.Text = "Seçiliyi Sil";
            btnUrunSil.UseVisualStyleBackColor = false;
            btnUrunSil.Click += btnUrunSil_Click;
            // 
            // txtUrunAd
            // 
            txtUrunAd.Location = new Point(11, 72);
            txtUrunAd.Margin = new Padding(4, 3, 4, 3);
            txtUrunAd.Name = "txtUrunAd";
            txtUrunAd.Size = new Size(140, 27);
            txtUrunAd.TabIndex = 1;
            // 
            // btnUrunEkle
            // 
            btnUrunEkle.BackColor = Color.FromArgb(41, 128, 185);
            btnUrunEkle.FlatAppearance.BorderSize = 0;
            btnUrunEkle.FlatStyle = FlatStyle.Flat;
            btnUrunEkle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnUrunEkle.ForeColor = Color.White;
            btnUrunEkle.Location = new Point(907, 38);
            btnUrunEkle.Margin = new Padding(4, 3, 4, 3);
            btnUrunEkle.Name = "btnUrunEkle";
            btnUrunEkle.Size = new Size(106, 29);
            btnUrunEkle.TabIndex = 8;
            btnUrunEkle.Text = "EKLE";
            btnUrunEkle.UseVisualStyleBackColor = false;
            btnUrunEkle.Click += btnUrunEkle_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.White;
            label2.Location = new Point(221, 38);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(59, 20);
            label2.TabIndex = 2;
            label2.Text = "Barkod";
           
            // 
            // nudUrunHacim
            // 
            nudUrunHacim.DecimalPlaces = 2;
            nudUrunHacim.Location = new Point(647, 72);
            nudUrunHacim.Margin = new Padding(4, 3, 4, 3);
            nudUrunHacim.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudUrunHacim.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            nudUrunHacim.Name = "nudUrunHacim";
            nudUrunHacim.Size = new Size(169, 27);
            nudUrunHacim.TabIndex = 7;
            nudUrunHacim.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // txtBarkod
            // 
            txtBarkod.Location = new Point(221, 71);
            txtBarkod.Margin = new Padding(4, 3, 4, 3);
            txtBarkod.MaxLength = 13;
            txtBarkod.Name = "txtBarkod";
            txtBarkod.Size = new Size(140, 27);
            txtBarkod.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.ForeColor = Color.White;
            label4.Location = new Point(647, 38);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(95, 20);
            label4.TabIndex = 6;
            label4.Text = "Birim Hacim";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.ForeColor = Color.White;
            label3.Location = new Point(418, 38);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(74, 20);
            label3.TabIndex = 4;
            label3.Text = "Ürün Tipi";
            // 
            // cmbUrunTip
            // 
            cmbUrunTip.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUrunTip.FormattingEnabled = true;
            cmbUrunTip.Items.AddRange(new object[] { "Standart", "Kirilgan", "Soguk" });
            cmbUrunTip.Location = new Point(418, 71);
            cmbUrunTip.Margin = new Padding(4, 3, 4, 3);
            cmbUrunTip.Name = "cmbUrunTip";
            cmbUrunTip.Size = new Size(170, 28);
            cmbUrunTip.TabIndex = 5;
            // 
            // dgvUrunler
            // 
            dgvUrunler.AllowUserToAddRows = false;
            dgvUrunler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUrunler.BackgroundColor = Color.FromArgb(35, 43, 52);
            dgvUrunler.BorderStyle = BorderStyle.None;
            dgvUrunler.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(38, 48, 58);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvUrunler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvUrunler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(45, 55, 65);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(52, 73, 94);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvUrunler.DefaultCellStyle = dataGridViewCellStyle2;
            dgvUrunler.EnableHeadersVisualStyles = false;
            dgvUrunler.GridColor = Color.FromArgb(65, 80, 95);
            dgvUrunler.Location = new Point(4, 173);
            dgvUrunler.Margin = new Padding(4, 3, 4, 3);
            dgvUrunler.Name = "dgvUrunler";
            dgvUrunler.ReadOnly = true;
            dgvUrunler.RowHeadersVisible = false;
            dgvUrunler.RowHeadersWidth = 51;
            dgvUrunler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUrunler.Size = new Size(1062, 388);
            dgvUrunler.TabIndex = 10;
            dgvUrunler.CellContentClick += dataGridView1_CellContentClick;
            // 
            // tabRaflar
            // 
            tabRaflar.BackColor = Color.FromArgb(30, 38, 46);
            tabRaflar.Controls.Add(panel3);
            tabRaflar.Controls.Add(dgvRaflar);
            tabRaflar.Location = new Point(4, 29);
            tabRaflar.Margin = new Padding(4, 3, 4, 3);
            tabRaflar.Name = "tabRaflar";
            tabRaflar.Padding = new Padding(4, 3, 4, 3);
            tabRaflar.Size = new Size(1070, 564);
            tabRaflar.TabIndex = 1;
            tabRaflar.Text = "Raflar";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(45, 55, 65);
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(label19);
            panel3.Controls.Add(label18);
            panel3.Controls.Add(btnRafSil);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(btnRafEkle);
            panel3.Controls.Add(txtRafKod);
            panel3.Controls.Add(nudRafHacim);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(label7);
            panel3.Controls.Add(cmbRafTip);
            panel3.Location = new Point(0, 6);
            panel3.Name = "panel3";
            panel3.Size = new Size(1067, 157);
            panel3.TabIndex = 9;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label19.ForeColor = Color.White;
            label19.Location = new Point(4, 5);
            label19.Margin = new Padding(4, 0, 4, 0);
            label19.Name = "label19";
            label19.Size = new Size(127, 23);
            label19.TabIndex = 13;
            label19.Text = "YENİ RAF EKLE";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(10, 5);
            label18.Name = "label18";
            label18.Size = new Size(0, 20);
            label18.TabIndex = 0;
            // 
            // btnRafSil
            // 
            btnRafSil.BackColor = Color.FromArgb(192, 57, 43);
            btnRafSil.FlatAppearance.BorderSize = 0;
            btnRafSil.FlatStyle = FlatStyle.Flat;
            btnRafSil.ForeColor = Color.White;
            btnRafSil.Location = new Point(871, 89);
            btnRafSil.Margin = new Padding(4, 3, 4, 3);
            btnRafSil.Name = "btnRafSil";
            btnRafSil.Size = new Size(106, 32);
            btnRafSil.TabIndex = 7;
            btnRafSil.Text = "Seçiliyi Sil";
            btnRafSil.UseVisualStyleBackColor = false;
            btnRafSil.Click += btnRafSil_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.White;
            label5.Location = new Point(13, 49);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(74, 20);
            label5.TabIndex = 0;
            label5.Text = "Raf Kodu";
            // 
            // btnRafEkle
            // 
            btnRafEkle.BackColor = Color.FromArgb(41, 128, 185);
            btnRafEkle.FlatAppearance.BorderSize = 0;
            btnRafEkle.FlatStyle = FlatStyle.Flat;
            btnRafEkle.ForeColor = Color.White;
            btnRafEkle.Location = new Point(871, 42);
            btnRafEkle.Margin = new Padding(4, 3, 4, 3);
            btnRafEkle.Name = "btnRafEkle";
            btnRafEkle.Size = new Size(106, 34);
            btnRafEkle.TabIndex = 6;
            btnRafEkle.Text = "Ekle";
            btnRafEkle.UseVisualStyleBackColor = false;
            btnRafEkle.Click += btnRafEkle_Click;
            // 
            // txtRafKod
            // 
            txtRafKod.Location = new Point(13, 81);
            txtRafKod.Margin = new Padding(4, 3, 4, 3);
            txtRafKod.Name = "txtRafKod";
            txtRafKod.Size = new Size(140, 27);
            txtRafKod.TabIndex = 1;
            // 
            // nudRafHacim
            // 
            nudRafHacim.Location = new Point(441, 81);
            nudRafHacim.Margin = new Padding(4, 3, 4, 3);
            nudRafHacim.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudRafHacim.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudRafHacim.Name = "nudRafHacim";
            nudRafHacim.Size = new Size(169, 27);
            nudRafHacim.TabIndex = 5;
            nudRafHacim.Value = new decimal(new int[] { 500, 0, 0, 0 });
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.White;
            label6.Location = new Point(213, 49);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(63, 20);
            label6.TabIndex = 2;
            label6.Text = "Raf Tipi";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.White;
            label7.Location = new Point(441, 49);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(87, 20);
            label7.TabIndex = 4;
            label7.Text = "Max Hacim";
            // 
            // cmbRafTip
            // 
            cmbRafTip.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRafTip.FormattingEnabled = true;
            cmbRafTip.Items.AddRange(new object[] { "Standart", "Soguk" });
            cmbRafTip.Location = new Point(213, 81);
            cmbRafTip.Margin = new Padding(4, 3, 4, 3);
            cmbRafTip.Name = "cmbRafTip";
            cmbRafTip.Size = new Size(170, 28);
            cmbRafTip.TabIndex = 3;
            // 
            // dgvRaflar
            // 
            dgvRaflar.AllowUserToAddRows = false;
            dgvRaflar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRaflar.BackgroundColor = Color.FromArgb(35, 43, 52);
            dgvRaflar.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(38, 48, 58);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvRaflar.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvRaflar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(45, 55, 65);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvRaflar.DefaultCellStyle = dataGridViewCellStyle4;
            dgvRaflar.EnableHeadersVisualStyles = false;
            dgvRaflar.GridColor = Color.FromArgb(65, 80, 95);
            dgvRaflar.Location = new Point(-4, 169);
            dgvRaflar.Margin = new Padding(4, 3, 4, 3);
            dgvRaflar.Name = "dgvRaflar";
            dgvRaflar.ReadOnly = true;
            dgvRaflar.RowHeadersVisible = false;
            dgvRaflar.RowHeadersWidth = 51;
            dgvRaflar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRaflar.Size = new Size(1071, 376);
            dgvRaflar.TabIndex = 8;
            // 
            // tabMalKabul
            // 
            tabMalKabul.BackColor = Color.FromArgb(30, 38, 46);
            tabMalKabul.Controls.Add(panel4);
            tabMalKabul.Controls.Add(dgvLotlar);
            tabMalKabul.Location = new Point(4, 29);
            tabMalKabul.Margin = new Padding(4, 3, 4, 3);
            tabMalKabul.Name = "tabMalKabul";
            tabMalKabul.Size = new Size(1070, 564);
            tabMalKabul.TabIndex = 2;
            tabMalKabul.Text = "Mal Kabul";
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(45, 55, 65);
            panel4.BorderStyle = BorderStyle.FixedSingle;
            panel4.Controls.Add(label20);
            panel4.Controls.Add(label8);
            panel4.Controls.Add(btnLotSil);
            panel4.Controls.Add(cmbKabulUrun);
            panel4.Controls.Add(btnKabulEt);
            panel4.Controls.Add(label9);
            panel4.Controls.Add(dtpSkt);
            panel4.Controls.Add(txtTedarikci);
            panel4.Controls.Add(chkSkt);
            panel4.Controls.Add(label10);
            panel4.Controls.Add(nudLotAdet);
            panel4.Controls.Add(txtLotNo);
            panel4.Controls.Add(label11);
            panel4.Location = new Point(3, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(1064, 230);
            panel4.TabIndex = 13;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label20.ForeColor = Color.White;
            label20.Location = new Point(4, 12);
            label20.Margin = new Padding(4, 0, 4, 0);
            label20.Name = "label20";
            label20.Size = new Size(149, 23);
            label20.TabIndex = 14;
            label20.Text = "YENİ MAL KABUL";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.White;
            label8.Location = new Point(4, 42);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(44, 20);
            label8.TabIndex = 0;
            label8.Text = "Ürün";
            // 
            // btnLotSil
            // 
            btnLotSil.BackColor = Color.FromArgb(192, 57, 43);
            btnLotSil.FlatAppearance.BorderSize = 0;
            btnLotSil.FlatStyle = FlatStyle.Flat;
            btnLotSil.ForeColor = Color.White;
            btnLotSil.Location = new Point(932, 151);
            btnLotSil.Margin = new Padding(4, 3, 4, 3);
            btnLotSil.Name = "btnLotSil";
            btnLotSil.Size = new Size(106, 29);
            btnLotSil.TabIndex = 11;
            btnLotSil.Text = "Seçiliyi Sil";
            btnLotSil.UseVisualStyleBackColor = false;
            btnLotSil.Click += btnLotSil_Click;
            // 
            // cmbKabulUrun
            // 
            cmbKabulUrun.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKabulUrun.FormattingEnabled = true;
            cmbKabulUrun.Location = new Point(4, 76);
            cmbKabulUrun.Margin = new Padding(4, 3, 4, 3);
            cmbKabulUrun.Name = "cmbKabulUrun";
            cmbKabulUrun.Size = new Size(170, 28);
            cmbKabulUrun.TabIndex = 4;
            // 
            // btnKabulEt
            // 
            btnKabulEt.BackColor = Color.FromArgb(41, 128, 185);
            btnKabulEt.FlatAppearance.BorderSize = 0;
            btnKabulEt.FlatStyle = FlatStyle.Flat;
            btnKabulEt.ForeColor = Color.White;
            btnKabulEt.Location = new Point(798, 151);
            btnKabulEt.Margin = new Padding(4, 3, 4, 3);
            btnKabulEt.Name = "btnKabulEt";
            btnKabulEt.Size = new Size(106, 29);
            btnKabulEt.TabIndex = 10;
            btnKabulEt.Text = "Kabul Et";
            btnKabulEt.UseVisualStyleBackColor = false;
            btnKabulEt.Click += btnKabulEt_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.White;
            label9.Location = new Point(225, 42);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(71, 20);
            label9.TabIndex = 1;
            label9.Text = "Tedarikçi";
            // 
            // dtpSkt
            // 
            dtpSkt.Format = DateTimePickerFormat.Short;
            dtpSkt.Location = new Point(301, 156);
            dtpSkt.Margin = new Padding(4, 3, 4, 3);
            dtpSkt.Name = "dtpSkt";
            dtpSkt.Size = new Size(281, 27);
            dtpSkt.TabIndex = 9;
            // 
            // txtTedarikci
            // 
            txtTedarikci.Location = new Point(225, 76);
            txtTedarikci.Margin = new Padding(4, 3, 4, 3);
            txtTedarikci.Name = "txtTedarikci";
            txtTedarikci.Size = new Size(140, 27);
            txtTedarikci.TabIndex = 5;
            // 
            // chkSkt
            // 
            chkSkt.AutoSize = true;
            chkSkt.ForeColor = Color.White;
            chkSkt.Location = new Point(44, 156);
            chkSkt.Margin = new Padding(4, 3, 4, 3);
            chkSkt.Name = "chkSkt";
            chkSkt.Size = new Size(170, 24);
            chkSkt.TabIndex = 8;
            chkSkt.Text = "Son Kullanma Tarihi";
            chkSkt.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.ForeColor = Color.White;
            label10.Location = new Point(397, 29);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(57, 20);
            label10.TabIndex = 2;
            label10.Text = "Lot No";
            // 
            // nudLotAdet
            // 
            nudLotAdet.Location = new Point(612, 65);
            nudLotAdet.Margin = new Padding(4, 3, 4, 3);
            nudLotAdet.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudLotAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudLotAdet.Name = "nudLotAdet";
            nudLotAdet.Size = new Size(169, 27);
            nudLotAdet.TabIndex = 7;
            nudLotAdet.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // txtLotNo
            // 
            txtLotNo.Location = new Point(397, 77);
            txtLotNo.Margin = new Padding(4, 3, 4, 3);
            txtLotNo.Name = "txtLotNo";
            txtLotNo.Size = new Size(140, 27);
            txtLotNo.TabIndex = 6;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.ForeColor = Color.White;
            label11.Location = new Point(592, 29);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(43, 20);
            label11.TabIndex = 3;
            label11.Text = "Adet";
            // 
            // dgvLotlar
            // 
            dgvLotlar.AllowUserToAddRows = false;
            dgvLotlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLotlar.BackgroundColor = Color.FromArgb(35, 43, 52);
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(38, 48, 58);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvLotlar.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvLotlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(35, 43, 52);
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle6.ForeColor = Color.White;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvLotlar.DefaultCellStyle = dataGridViewCellStyle6;
            dgvLotlar.EnableHeadersVisualStyles = false;
            dgvLotlar.Location = new Point(4, 239);
            dgvLotlar.Margin = new Padding(4, 3, 4, 3);
            dgvLotlar.Name = "dgvLotlar";
            dgvLotlar.ReadOnly = true;
            dgvLotlar.RowHeadersVisible = false;
            dgvLotlar.RowHeadersWidth = 51;
            dgvLotlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLotlar.Size = new Size(1062, 339);
            dgvLotlar.TabIndex = 12;
            // 
            // tabYerlestirme
            // 
            tabYerlestirme.BackColor = Color.FromArgb(30, 38, 46);
            tabYerlestirme.Controls.Add(btnCikis);
            tabYerlestirme.Controls.Add(panel5);
            tabYerlestirme.Controls.Add(dgvStok);
            tabYerlestirme.Location = new Point(4, 29);
            tabYerlestirme.Margin = new Padding(4, 3, 4, 3);
            tabYerlestirme.Name = "tabYerlestirme";
            tabYerlestirme.Size = new Size(1070, 564);
            tabYerlestirme.TabIndex = 3;
            tabYerlestirme.Text = "Raf Yerleştirme";
            // 
            // btnCikis
            // 
            btnCikis.BackColor = Color.FromArgb(192, 57, 43);
            btnCikis.FlatAppearance.BorderSize = 0;
            btnCikis.FlatStyle = FlatStyle.Flat;
            btnCikis.ForeColor = Color.White;
            btnCikis.Location = new Point(955, 531);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(94, 29);
            btnCikis.TabIndex = 11;
            btnCikis.Text = "ÇIKIŞ YAP";
            btnCikis.UseVisualStyleBackColor = false;
            btnCikis.Click += btnCikis_Click;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(45, 55, 65);
            panel5.BorderStyle = BorderStyle.FixedSingle;
            panel5.Controls.Add(label21);
            panel5.Controls.Add(label12);
            panel5.Controls.Add(btnYerlestir);
            panel5.Controls.Add(btnYerlesimSil);
            panel5.Controls.Add(cmbLot);
            panel5.Controls.Add(label13);
            panel5.Controls.Add(cmbRaf);
            panel5.Controls.Add(nudAdet);
            panel5.Controls.Add(label14);
            panel5.Location = new Point(6, 3);
            panel5.Name = "panel5";
            panel5.Size = new Size(1064, 192);
            panel5.TabIndex = 10;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label21.ForeColor = Color.White;
            label21.Location = new Point(3, 0);
            label21.Name = "label21";
            label21.Size = new Size(198, 23);
            label21.TabIndex = 0;
            label21.Text = "YENİ RAF YERLEŞTİRME";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.ForeColor = Color.White;
            label12.Location = new Point(4, 57);
            label12.Margin = new Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new Size(99, 20);
            label12.TabIndex = 0;
            label12.Text = "Bekleyen Lot";
            // 
            // btnYerlestir
            // 
            btnYerlestir.BackColor = Color.FromArgb(41, 128, 185);
            btnYerlestir.FlatAppearance.BorderSize = 0;
            btnYerlestir.FlatStyle = FlatStyle.Flat;
            btnYerlestir.ForeColor = Color.White;
            btnYerlestir.Location = new Point(764, 108);
            btnYerlestir.Margin = new Padding(4, 3, 4, 3);
            btnYerlestir.Name = "btnYerlestir";
            btnYerlestir.Size = new Size(106, 29);
            btnYerlestir.TabIndex = 6;
            btnYerlestir.Text = "Yerleştir";
            btnYerlestir.UseVisualStyleBackColor = false;
            btnYerlestir.Click += btnYerlestir_Click;
            // 
            // btnYerlesimSil
            // 
            btnYerlesimSil.BackColor = Color.FromArgb(192, 57, 43);
            btnYerlesimSil.FlatAppearance.BorderSize = 0;
            btnYerlesimSil.FlatStyle = FlatStyle.Flat;
            btnYerlesimSil.ForeColor = Color.White;
            btnYerlesimSil.Location = new Point(913, 108);
            btnYerlesimSil.Margin = new Padding(4, 3, 4, 3);
            btnYerlesimSil.Name = "btnYerlesimSil";
            btnYerlesimSil.Size = new Size(106, 29);
            btnYerlesimSil.TabIndex = 7;
            btnYerlesimSil.Text = "Seçiliyi Sil";
            btnYerlesimSil.UseVisualStyleBackColor = false;
            btnYerlesimSil.Click += btnYerlesimSil_Click;
            // 
            // cmbLot
            // 
            cmbLot.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLot.FormattingEnabled = true;
            cmbLot.Location = new Point(4, 91);
            cmbLot.Margin = new Padding(4, 3, 4, 3);
            cmbLot.Name = "cmbLot";
            cmbLot.Size = new Size(170, 28);
            cmbLot.TabIndex = 1;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.ForeColor = Color.White;
            label13.Location = new Point(261, 57);
            label13.Margin = new Padding(4, 0, 4, 0);
            label13.Name = "label13";
            label13.Size = new Size(43, 20);
            label13.TabIndex = 2;
            label13.Text = "Adet";
            // 
            // cmbRaf
            // 
            cmbRaf.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRaf.FormattingEnabled = true;
            cmbRaf.Location = new Point(514, 80);
            cmbRaf.Margin = new Padding(4, 3, 4, 3);
            cmbRaf.Name = "cmbRaf";
            cmbRaf.Size = new Size(170, 28);
            cmbRaf.TabIndex = 5;
            // 
            // nudAdet
            // 
            nudAdet.Location = new Point(261, 80);
            nudAdet.Margin = new Padding(4, 3, 4, 3);
            nudAdet.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAdet.Name = "nudAdet";
            nudAdet.Size = new Size(169, 27);
            nudAdet.TabIndex = 3;
            nudAdet.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.ForeColor = Color.White;
            label14.Location = new Point(514, 57);
            label14.Margin = new Padding(4, 0, 4, 0);
            label14.Name = "label14";
            label14.Size = new Size(33, 20);
            label14.TabIndex = 4;
            label14.Text = "Raf";
            // 
            // dgvStok
            // 
            dgvStok.AllowUserToAddRows = false;
            dgvStok.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStok.BackgroundColor = Color.FromArgb(35, 43, 52);
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(38, 48, 58);
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle7.ForeColor = Color.White;
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            dgvStok.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dgvStok.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(45, 55, 65);
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dataGridViewCellStyle8.ForeColor = Color.White;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dgvStok.DefaultCellStyle = dataGridViewCellStyle8;
            dgvStok.Location = new Point(6, 201);
            dgvStok.Margin = new Padding(4, 3, 4, 3);
            dgvStok.Name = "dgvStok";
            dgvStok.ReadOnly = true;
            dgvStok.RowHeadersWidth = 51;
            dgvStok.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStok.Size = new Size(1060, 324);
            dgvStok.TabIndex = 8;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(38, 48, 58);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label15);
            panel1.Controls.Add(lblKullanici);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1105, 78);
            panel1.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(872, 51);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(27, 27);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label15.ForeColor = Color.White;
            label15.Location = new Point(14, 26);
            label15.Margin = new Padding(4, 0, 4, 0);
            label15.Name = "label15";
            label15.Size = new Size(158, 25);
            label15.TabIndex = 0;
            label15.Text = "ÜRÜN YÖNETİMİ";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 38, 46);
            ClientSize = new Size(1105, 703);
            Controls.Add(panel1);
            Controls.Add(tabControl1);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form2";
            Text = "DEPO YÖNETİM SİSTEMİ 2";
            FormClosed += Form2_FormClosed;
            Load += Form2_Load;
            tabControl1.ResumeLayout(false);
            tabUrunler.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudUrunHacim).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvUrunler).EndInit();
            tabRaflar.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudRafHacim).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRaflar).EndInit();
            tabMalKabul.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudLotAdet).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLotlar).EndInit();
            tabYerlestirme.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAdet).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvStok).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblKullanici;
        private TabControl tabControl1;
        private TabPage tabUrunler;
        private TabPage tabRaflar;
        private TabPage tabMalKabul;
        private TabPage tabYerlestirme;
        private ComboBox cmbUrunTip;
        private Label label3;
        private TextBox txtBarkod;
        private Label label2;
        private TextBox txtUrunAd;
        private Label label1;
        private Button btnUrunSil;
        private Button btnUrunEkle;
        private NumericUpDown nudUrunHacim;
        private Label label4;
        private DataGridView dgvUrunler;
        private NumericUpDown nudRafHacim;
        private Label label7;
        private ComboBox cmbRafTip;
        private Label label6;
        private TextBox txtRafKod;
        private Label label5;
        private Button btnRafSil;
        private Button btnRafEkle;
        private DataGridView dgvRaflar;
        private TextBox txtLotNo;
        private TextBox txtTedarikci;
        private ComboBox cmbKabulUrun;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Button btnLotSil;
        private Button btnKabulEt;
        private DateTimePicker dtpSkt;
        private CheckBox chkSkt;
        private NumericUpDown nudLotAdet;
        private DataGridView dgvLotlar;
        private Button btnYerlesimSil;
        private Button btnYerlestir;
        private ComboBox cmbRaf;
        private Label label14;
        private NumericUpDown nudAdet;
        private Label label13;
        private ComboBox cmbLot;
        private Label label12;
        private DataGridView dgvStok;
        private Panel panel1;
        private Panel panel2;
        private Label label15;
        private Label label16;
        private Panel panel3;
        private Label label19;
        private Label label18;
        private Panel panel4;
        private Panel panel5;
        private Label label20;
        private Label label21;
        private PictureBox pictureBox1;
        private Button btnCikis;
    }
}