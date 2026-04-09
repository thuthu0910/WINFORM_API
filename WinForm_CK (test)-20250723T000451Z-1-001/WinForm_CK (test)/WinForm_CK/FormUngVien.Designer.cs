namespace WinForm_CK
{
    partial class FormUngVien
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormUngVien));
            this.dgvDanhSachUngVien = new Guna.UI2.WinForms.Guna2DataGridView();
            this.test = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelDGV = new Guna.UI2.WinForms.Guna2Panel();
            this.panelButton = new Guna.UI2.WinForms.Guna2Panel();
            this.panelTimKiem = new Guna.UI2.WinForms.Guna2Panel();
            this.txtTimKiemUngVien = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnTimKiem = new Guna.UI2.WinForms.Guna2ImageButton();
            this.cbViTriUngVien = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lbBoLoc = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.cbTimTrangThai = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cbSapXep = new Guna.UI2.WinForms.Guna2ComboBox();
            this.panelHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.lbDanhSachUngVien = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.panelbtn = new Guna.UI2.WinForms.Guna2Panel();
            this.btnThem = new Guna.UI2.WinForms.Guna2Button();
            this.btnSua = new Guna.UI2.WinForms.Guna2Button();
            this.btnXoa = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachUngVien)).BeginInit();
            this.panelDGV.SuspendLayout();
            this.panelButton.SuspendLayout();
            this.panelTimKiem.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.panelbtn.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvDanhSachUngVien
            // 
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            this.dgvDanhSachUngVien.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvDanhSachUngVien.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(240)))));
            this.dgvDanhSachUngVien.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(66)))), ((int)(((byte)(66)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(66)))), ((int)(((byte)(66)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDanhSachUngVien.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvDanhSachUngVien.ColumnHeadersHeight = 40;
            this.dgvDanhSachUngVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvDanhSachUngVien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.test});
            this.dgvDanhSachUngVien.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(228)))), ((int)(((byte)(210)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDanhSachUngVien.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgvDanhSachUngVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDanhSachUngVien.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.dgvDanhSachUngVien.ImeMode = System.Windows.Forms.ImeMode.Off;
            this.dgvDanhSachUngVien.Location = new System.Drawing.Point(0, 0);
            this.dgvDanhSachUngVien.Name = "dgvDanhSachUngVien";
            this.dgvDanhSachUngVien.ReadOnly = true;
            this.dgvDanhSachUngVien.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.Transparent;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Montserrat", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.Transparent;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.Transparent;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.Transparent;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDanhSachUngVien.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dgvDanhSachUngVien.RowHeadersVisible = false;
            this.dgvDanhSachUngVien.RowHeadersWidth = 51;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Montserrat", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvDanhSachUngVien.RowsDefaultCellStyle = dataGridViewCellStyle10;
            this.dgvDanhSachUngVien.RowTemplate.DividerHeight = 1;
            this.dgvDanhSachUngVien.RowTemplate.Height = 40;
            this.dgvDanhSachUngVien.Size = new System.Drawing.Size(1120, 466);
            this.dgvDanhSachUngVien.TabIndex = 5;
            this.dgvDanhSachUngVien.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvDanhSachUngVien.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvDanhSachUngVien.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvDanhSachUngVien.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvDanhSachUngVien.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvDanhSachUngVien.ThemeStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(240)))));
            this.dgvDanhSachUngVien.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.dgvDanhSachUngVien.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(79)))), ((int)(((byte)(79)))));
            this.dgvDanhSachUngVien.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvDanhSachUngVien.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.dgvDanhSachUngVien.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvDanhSachUngVien.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvDanhSachUngVien.ThemeStyle.HeaderStyle.Height = 40;
            this.dgvDanhSachUngVien.ThemeStyle.ReadOnly = true;
            this.dgvDanhSachUngVien.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.dgvDanhSachUngVien.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvDanhSachUngVien.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Montserrat", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.dgvDanhSachUngVien.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.dgvDanhSachUngVien.ThemeStyle.RowsStyle.Height = 40;
            this.dgvDanhSachUngVien.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(228)))), ((int)(((byte)(210)))));
            this.dgvDanhSachUngVien.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.dgvDanhSachUngVien.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDanhSachUngVien_CellClick);
            // 
            // test
            // 
            this.test.HeaderText = "test";
            this.test.Name = "test";
            this.test.ReadOnly = true;
            this.test.Visible = false;
            // 
            // panelDGV
            // 
            this.panelDGV.BackColor = System.Drawing.Color.Transparent;
            this.panelDGV.Controls.Add(this.dgvDanhSachUngVien);
            this.panelDGV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDGV.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(240)))));
            this.panelDGV.Location = new System.Drawing.Point(0, 163);
            this.panelDGV.Name = "panelDGV";
            this.panelDGV.Size = new System.Drawing.Size(1120, 466);
            this.panelDGV.TabIndex = 9;
            // 
            // panelButton
            // 
            this.panelButton.BackColor = System.Drawing.Color.Transparent;
            this.panelButton.Controls.Add(this.panelTimKiem);
            this.panelButton.Controls.Add(this.cbViTriUngVien);
            this.panelButton.Controls.Add(this.lbBoLoc);
            this.panelButton.Controls.Add(this.cbTimTrangThai);
            this.panelButton.Controls.Add(this.cbSapXep);
            this.panelButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(240)))));
            this.panelButton.Location = new System.Drawing.Point(0, 60);
            this.panelButton.Name = "panelButton";
            this.panelButton.Size = new System.Drawing.Size(1120, 47);
            this.panelButton.TabIndex = 10;
            // 
            // panelTimKiem
            // 
            this.panelTimKiem.BackColor = System.Drawing.Color.Transparent;
            this.panelTimKiem.BorderRadius = 10;
            this.panelTimKiem.Controls.Add(this.txtTimKiemUngVien);
            this.panelTimKiem.Controls.Add(this.btnTimKiem);
            this.panelTimKiem.FillColor = System.Drawing.Color.White;
            this.panelTimKiem.Location = new System.Drawing.Point(22, 7);
            this.panelTimKiem.Name = "panelTimKiem";
            this.panelTimKiem.Size = new System.Drawing.Size(414, 31);
            this.panelTimKiem.TabIndex = 3;
            // 
            // txtTimKiemUngVien
            // 
            this.txtTimKiemUngVien.BackColor = System.Drawing.Color.Transparent;
            this.txtTimKiemUngVien.BorderColor = System.Drawing.Color.Transparent;
            this.txtTimKiemUngVien.BorderRadius = 20;
            this.txtTimKiemUngVien.BorderThickness = 0;
            this.txtTimKiemUngVien.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTimKiemUngVien.DefaultText = "";
            this.txtTimKiemUngVien.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtTimKiemUngVien.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtTimKiemUngVien.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTimKiemUngVien.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTimKiemUngVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTimKiemUngVien.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtTimKiemUngVien.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimKiemUngVien.ForeColor = System.Drawing.Color.Black;
            this.txtTimKiemUngVien.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtTimKiemUngVien.Location = new System.Drawing.Point(0, 0);
            this.txtTimKiemUngVien.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTimKiemUngVien.Name = "txtTimKiemUngVien";
            this.txtTimKiemUngVien.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtTimKiemUngVien.PlaceholderText = "Tìm Kiếm";
            this.txtTimKiemUngVien.SelectedText = "";
            this.txtTimKiemUngVien.Size = new System.Drawing.Size(374, 31);
            this.txtTimKiemUngVien.TabIndex = 7;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.BackColor = System.Drawing.Color.Transparent;
            this.btnTimKiem.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.btnTimKiem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimKiem.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnTimKiem.HoverState.ImageSize = new System.Drawing.Size(0, 0);
            this.btnTimKiem.Image = ((System.Drawing.Image)(resources.GetObject("btnTimKiem.Image")));
            this.btnTimKiem.ImageOffset = new System.Drawing.Point(0, 0);
            this.btnTimKiem.ImageRotate = 0F;
            this.btnTimKiem.ImageSize = new System.Drawing.Size(20, 20);
            this.btnTimKiem.Location = new System.Drawing.Point(374, 0);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.PressedState.ImageSize = new System.Drawing.Size(0, 0);
            this.btnTimKiem.Size = new System.Drawing.Size(40, 31);
            this.btnTimKiem.TabIndex = 7;
            // 
            // cbViTriUngVien
            // 
            this.cbViTriUngVien.BackColor = System.Drawing.Color.Transparent;
            this.cbViTriUngVien.BorderRadius = 10;
            this.cbViTriUngVien.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbViTriUngVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbViTriUngVien.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbViTriUngVien.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbViTriUngVien.Font = new System.Drawing.Font("Montserrat", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbViTriUngVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbViTriUngVien.ItemHeight = 25;
            this.cbViTriUngVien.Location = new System.Drawing.Point(813, 7);
            this.cbViTriUngVien.Name = "cbViTriUngVien";
            this.cbViTriUngVien.Size = new System.Drawing.Size(268, 31);
            this.cbViTriUngVien.TabIndex = 8;
            // 
            // lbBoLoc
            // 
            this.lbBoLoc.BackColor = System.Drawing.Color.Transparent;
            this.lbBoLoc.Font = new System.Drawing.Font("Montserrat", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbBoLoc.Location = new System.Drawing.Point(461, 13);
            this.lbBoLoc.Name = "lbBoLoc";
            this.lbBoLoc.Size = new System.Drawing.Size(53, 23);
            this.lbBoLoc.TabIndex = 5;
            this.lbBoLoc.Text = "Bộ Lọc";
            // 
            // cbTimTrangThai
            // 
            this.cbTimTrangThai.BackColor = System.Drawing.Color.Transparent;
            this.cbTimTrangThai.BorderRadius = 10;
            this.cbTimTrangThai.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbTimTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTimTrangThai.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbTimTrangThai.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbTimTrangThai.Font = new System.Drawing.Font("Montserrat", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbTimTrangThai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbTimTrangThai.ItemHeight = 25;
            this.cbTimTrangThai.Location = new System.Drawing.Point(660, 8);
            this.cbTimTrangThai.Name = "cbTimTrangThai";
            this.cbTimTrangThai.Size = new System.Drawing.Size(147, 31);
            this.cbTimTrangThai.TabIndex = 3;
            // 
            // cbSapXep
            // 
            this.cbSapXep.BackColor = System.Drawing.Color.Transparent;
            this.cbSapXep.BorderRadius = 10;
            this.cbSapXep.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbSapXep.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSapXep.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbSapXep.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbSapXep.Font = new System.Drawing.Font("Montserrat", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbSapXep.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbSapXep.ItemHeight = 25;
            this.cbSapXep.Location = new System.Drawing.Point(520, 8);
            this.cbSapXep.Name = "cbSapXep";
            this.cbSapXep.Size = new System.Drawing.Size(134, 31);
            this.cbSapXep.TabIndex = 4;
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(240)))));
            this.panelHeader.Controls.Add(this.lbDanhSachUngVien);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(240)))));
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1120, 60);
            this.panelHeader.TabIndex = 11;
            // 
            // lbDanhSachUngVien
            // 
            this.lbDanhSachUngVien.BackColor = System.Drawing.Color.Transparent;
            this.lbDanhSachUngVien.Font = new System.Drawing.Font("Montserrat", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lbDanhSachUngVien.Location = new System.Drawing.Point(22, 12);
            this.lbDanhSachUngVien.Name = "lbDanhSachUngVien";
            this.lbDanhSachUngVien.Size = new System.Drawing.Size(264, 35);
            this.lbDanhSachUngVien.TabIndex = 6;
            this.lbDanhSachUngVien.Text = "Danh Sách Ứng Viên";
            // 
            // panelbtn
            // 
            this.panelbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.panelbtn.Controls.Add(this.btnThem);
            this.panelbtn.Controls.Add(this.btnSua);
            this.panelbtn.Controls.Add(this.btnXoa);
            this.panelbtn.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelbtn.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(240)))));
            this.panelbtn.Location = new System.Drawing.Point(0, 107);
            this.panelbtn.Name = "panelbtn";
            this.panelbtn.Size = new System.Drawing.Size(1120, 56);
            this.panelbtn.TabIndex = 6;
            // 
            // btnThem
            // 
            this.btnThem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThem.BorderRadius = 8;
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnThem.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnThem.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnThem.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnThem.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.btnThem.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.HoverState.BorderColor = System.Drawing.Color.LightSlateGray;
            this.btnThem.HoverState.CustomBorderColor = System.Drawing.Color.Transparent;
            this.btnThem.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(92)))), ((int)(((byte)(86)))));
            this.btnThem.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnThem.Image = global::WinForm_CK.Properties.Resources.plus1;
            this.btnThem.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnThem.ImageOffset = new System.Drawing.Point(1, 0);
            this.btnThem.Location = new System.Drawing.Point(870, 1);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(86, 38);
            this.btnThem.TabIndex = 0;
            this.btnThem.Text = "Tạo";
            this.btnThem.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSua.BorderRadius = 8;
            this.btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSua.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSua.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSua.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSua.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSua.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.btnSua.Font = new System.Drawing.Font("Montserrat", 8.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.HoverState.BorderColor = System.Drawing.Color.LightSlateGray;
            this.btnSua.HoverState.CustomBorderColor = System.Drawing.Color.Black;
            this.btnSua.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(92)))), ((int)(((byte)(86)))));
            this.btnSua.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnSua.Image = global::WinForm_CK.Properties.Resources.edit_text1;
            this.btnSua.Location = new System.Drawing.Point(977, 1);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(42, 38);
            this.btnSua.TabIndex = 1;
            this.btnSua.TextTransform = Guna.UI2.WinForms.Enums.TextTransform.UpperCase;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXoa.BorderRadius = 8;
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnXoa.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnXoa.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnXoa.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnXoa.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.btnXoa.Font = new System.Drawing.Font("Montserrat", 8.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.HoverState.BorderColor = System.Drawing.Color.LightSlateGray;
            this.btnXoa.HoverState.CustomBorderColor = System.Drawing.Color.Black;
            this.btnXoa.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(92)))), ((int)(((byte)(86)))));
            this.btnXoa.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnXoa.Image = global::WinForm_CK.Properties.Resources.trash1;
            this.btnXoa.Location = new System.Drawing.Point(1037, 1);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(44, 38);
            this.btnXoa.TabIndex = 2;
            this.btnXoa.TextTransform = Guna.UI2.WinForms.Enums.TextTransform.UpperCase;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // FormUngVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1120, 629);
            this.Controls.Add(this.panelDGV);
            this.Controls.Add(this.panelbtn);
            this.Controls.Add(this.panelButton);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormUngVien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormUngVien";
            this.Load += new System.EventHandler(this.FormUngVien_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachUngVien)).EndInit();
            this.panelDGV.ResumeLayout(false);
            this.panelButton.ResumeLayout(false);
            this.panelButton.PerformLayout();
            this.panelTimKiem.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelbtn.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2DataGridView dgvDanhSachUngVien;
        private Guna.UI2.WinForms.Guna2Panel panelDGV;
        private Guna.UI2.WinForms.Guna2Panel panelButton;
        private Guna.UI2.WinForms.Guna2Panel panelHeader;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbDanhSachUngVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn test;
        private Guna.UI2.WinForms.Guna2ComboBox cbTimTrangThai;
        private Guna.UI2.WinForms.Guna2ComboBox cbViTriUngVien;
        private Guna.UI2.WinForms.Guna2TextBox txtTimKiemUngVien;
        private Guna.UI2.WinForms.Guna2Panel panelTimKiem;
        private Guna.UI2.WinForms.Guna2ImageButton btnTimKiem;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbBoLoc;
        private Guna.UI2.WinForms.Guna2ComboBox cbSapXep;
        private Guna.UI2.WinForms.Guna2Button btnXoa;
        private Guna.UI2.WinForms.Guna2Button btnSua;
        private Guna.UI2.WinForms.Guna2Button btnThem;
        private Guna.UI2.WinForms.Guna2Panel panelbtn;
    }
}