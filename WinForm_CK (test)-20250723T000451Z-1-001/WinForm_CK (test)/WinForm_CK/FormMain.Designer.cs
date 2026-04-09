namespace WinForm_CK
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelMain = new Guna.UI2.WinForms.Guna2ShadowPanel();
            this.panelChildForm = new Guna.UI2.WinForms.Guna2Panel();
            this.panelButton = new Guna.UI2.WinForms.Guna2Panel();
            this.panelLogo = new Guna.UI2.WinForms.Guna2Panel();
            this.lbLogo = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2Separator1 = new Guna.UI2.WinForms.Guna2Separator();
            this.btnDangXuat = new Guna.UI2.WinForms.Guna2Button();
            this.picLogo = new Guna.UI2.WinForms.Guna2PictureBox();
            this.panelBunttonHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.lbBoxMenu = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.MenuButton = new System.Windows.Forms.PictureBox();
            this.btnTrangChu = new Guna.UI2.WinForms.Guna2Button();
            this.btnUngVien = new Guna.UI2.WinForms.Guna2Button();
            this.btnViTri = new Guna.UI2.WinForms.Guna2Button();
            this.btnBaoCao = new Guna.UI2.WinForms.Guna2Button();
            this.sideBarTimer = new System.Windows.Forms.Timer(this.components);
            this.panelHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.panelMain.SuspendLayout();
            this.panelButton.SuspendLayout();
            this.panelLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.panelBunttonHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MenuButton)).BeginInit();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.panelMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMain.Controls.Add(this.panelChildForm);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.FillColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.panelMain.ForeColor = System.Drawing.Color.White;
            this.panelMain.Location = new System.Drawing.Point(186, 54);
            this.panelMain.Margin = new System.Windows.Forms.Padding(10, 20, 10, 20);
            this.panelMain.Name = "panelMain";
            this.panelMain.ShadowColor = System.Drawing.Color.Black;
            this.panelMain.Size = new System.Drawing.Size(1123, 627);
            this.panelMain.TabIndex = 3;
            // 
            // panelChildForm
            // 
            this.panelChildForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(240)))));
            this.panelChildForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelChildForm.Location = new System.Drawing.Point(0, 0);
            this.panelChildForm.Name = "panelChildForm";
            this.panelChildForm.Size = new System.Drawing.Size(1121, 625);
            this.panelChildForm.TabIndex = 0;
            // 
            // panelButton
            // 
            this.panelButton.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panelButton.BorderColor = System.Drawing.Color.IndianRed;
            this.panelButton.Controls.Add(this.panelLogo);
            this.panelButton.Controls.Add(this.panelBunttonHeader);
            this.panelButton.Controls.Add(this.btnTrangChu);
            this.panelButton.Controls.Add(this.btnUngVien);
            this.panelButton.Controls.Add(this.btnViTri);
            this.panelButton.Controls.Add(this.btnBaoCao);
            this.panelButton.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(75)))), ((int)(((byte)(78)))));
            this.panelButton.Location = new System.Drawing.Point(0, 0);
            this.panelButton.MaximumSize = new System.Drawing.Size(186, 0);
            this.panelButton.MinimumSize = new System.Drawing.Size(50, 0);
            this.panelButton.Name = "panelButton";
            this.panelButton.Size = new System.Drawing.Size(186, 681);
            this.panelButton.TabIndex = 10;
            // 
            // panelLogo
            // 
            this.panelLogo.BackColor = System.Drawing.Color.Transparent;
            this.panelLogo.Controls.Add(this.lbLogo);
            this.panelLogo.Controls.Add(this.guna2Separator1);
            this.panelLogo.Controls.Add(this.btnDangXuat);
            this.panelLogo.Controls.Add(this.picLogo);
            this.panelLogo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelLogo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.panelLogo.ForeColor = System.Drawing.Color.Transparent;
            this.panelLogo.Location = new System.Drawing.Point(0, 573);
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Size = new System.Drawing.Size(186, 108);
            this.panelLogo.TabIndex = 6;
            // 
            // lbLogo
            // 
            this.lbLogo.BackColor = System.Drawing.Color.Transparent;
            this.lbLogo.Font = new System.Drawing.Font("UVN Bay Buom", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbLogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(199)))), ((int)(((byte)(104)))));
            this.lbLogo.Location = new System.Drawing.Point(49, 72);
            this.lbLogo.Name = "lbLogo";
            this.lbLogo.Padding = new System.Windows.Forms.Padding(0, 0, 20, 0);
            this.lbLogo.Size = new System.Drawing.Size(125, 33);
            this.lbLogo.TabIndex = 1;
            this.lbLogo.Text = "Nhóm 10";
            this.lbLogo.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // guna2Separator1
            // 
            this.guna2Separator1.BackColor = System.Drawing.Color.Transparent;
            this.guna2Separator1.FillColor = System.Drawing.Color.DarkGray;
            this.guna2Separator1.Location = new System.Drawing.Point(3, 55);
            this.guna2Separator1.Name = "guna2Separator1";
            this.guna2Separator1.Size = new System.Drawing.Size(170, 10);
            this.guna2Separator1.TabIndex = 8;
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.BackColor = System.Drawing.Color.Transparent;
            this.btnDangXuat.BorderColor = System.Drawing.Color.Transparent;
            this.btnDangXuat.BorderRadius = 10;
            this.btnDangXuat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDangXuat.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDangXuat.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDangXuat.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDangXuat.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDangXuat.FillColor = System.Drawing.Color.Transparent;
            this.btnDangXuat.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnDangXuat.Font = new System.Drawing.Font("Montserrat", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDangXuat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.btnDangXuat.HoverState.BorderColor = System.Drawing.Color.Transparent;
            this.btnDangXuat.HoverState.CustomBorderColor = System.Drawing.Color.Transparent;
            this.btnDangXuat.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(84)))), ((int)(((byte)(87)))));
            this.btnDangXuat.HoverState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.btnDangXuat.Image = global::WinForm_CK.Properties.Resources.log_out;
            this.btnDangXuat.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnDangXuat.ImageOffset = new System.Drawing.Point(5, 0);
            this.btnDangXuat.ImageSize = new System.Drawing.Size(22, 22);
            this.btnDangXuat.Location = new System.Drawing.Point(0, 7);
            this.btnDangXuat.Margin = new System.Windows.Forms.Padding(20);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnDangXuat.Size = new System.Drawing.Size(186, 43);
            this.btnDangXuat.TabIndex = 7;
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Image = global::WinForm_CK.Properties.Resources.Logo;
            this.picLogo.ImageRotate = 0F;
            this.picLogo.Location = new System.Drawing.Point(7, 69);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(33, 32);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // panelBunttonHeader
            // 
            this.panelBunttonHeader.Controls.Add(this.lbBoxMenu);
            this.panelBunttonHeader.Controls.Add(this.MenuButton);
            this.panelBunttonHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBunttonHeader.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(75)))), ((int)(((byte)(78)))));
            this.panelBunttonHeader.Location = new System.Drawing.Point(0, 0);
            this.panelBunttonHeader.Name = "panelBunttonHeader";
            this.panelBunttonHeader.Size = new System.Drawing.Size(186, 54);
            this.panelBunttonHeader.TabIndex = 0;
            // 
            // lbBoxMenu
            // 
            this.lbBoxMenu.BackColor = System.Drawing.Color.Transparent;
            this.lbBoxMenu.Font = new System.Drawing.Font("Montserrat", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lbBoxMenu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbBoxMenu.Location = new System.Drawing.Point(52, 14);
            this.lbBoxMenu.Name = "lbBoxMenu";
            this.lbBoxMenu.Size = new System.Drawing.Size(58, 32);
            this.lbBoxMenu.TabIndex = 1;
            this.lbBoxMenu.Text = "Menu";
            // 
            // MenuButton
            // 
            this.MenuButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(75)))), ((int)(((byte)(78)))));
            this.MenuButton.Image = global::WinForm_CK.Properties.Resources.layouting;
            this.MenuButton.Location = new System.Drawing.Point(12, 12);
            this.MenuButton.Name = "MenuButton";
            this.MenuButton.Size = new System.Drawing.Size(25, 25);
            this.MenuButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.MenuButton.TabIndex = 0;
            this.MenuButton.TabStop = false;
            this.MenuButton.Click += new System.EventHandler(this.MenuButton_Click);
            // 
            // btnTrangChu
            // 
            this.btnTrangChu.BackColor = System.Drawing.Color.Transparent;
            this.btnTrangChu.BorderColor = System.Drawing.Color.Transparent;
            this.btnTrangChu.BorderRadius = 10;
            this.btnTrangChu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTrangChu.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnTrangChu.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnTrangChu.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnTrangChu.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnTrangChu.FillColor = System.Drawing.Color.Transparent;
            this.btnTrangChu.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnTrangChu.Font = new System.Drawing.Font("Montserrat", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrangChu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.btnTrangChu.HoverState.BorderColor = System.Drawing.Color.Transparent;
            this.btnTrangChu.HoverState.CustomBorderColor = System.Drawing.Color.Transparent;
            this.btnTrangChu.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(84)))), ((int)(((byte)(87)))));
            this.btnTrangChu.HoverState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.btnTrangChu.Image = global::WinForm_CK.Properties.Resources.home1;
            this.btnTrangChu.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnTrangChu.ImageOffset = new System.Drawing.Point(5, 0);
            this.btnTrangChu.ImageSize = new System.Drawing.Size(22, 22);
            this.btnTrangChu.Location = new System.Drawing.Point(-1, 112);
            this.btnTrangChu.Margin = new System.Windows.Forms.Padding(20);
            this.btnTrangChu.Name = "btnTrangChu";
            this.btnTrangChu.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnTrangChu.Size = new System.Drawing.Size(189, 43);
            this.btnTrangChu.TabIndex = 0;
            this.btnTrangChu.Text = "Trang chủ";
            this.btnTrangChu.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnTrangChu.Click += new System.EventHandler(this.btnTrangChu_Click);
            // 
            // btnUngVien
            // 
            this.btnUngVien.BackColor = System.Drawing.Color.Transparent;
            this.btnUngVien.BorderColor = System.Drawing.Color.Transparent;
            this.btnUngVien.BorderRadius = 10;
            this.btnUngVien.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUngVien.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnUngVien.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnUngVien.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnUngVien.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnUngVien.FillColor = System.Drawing.Color.Transparent;
            this.btnUngVien.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnUngVien.Font = new System.Drawing.Font("Montserrat", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUngVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.btnUngVien.HoverState.BorderColor = System.Drawing.Color.Transparent;
            this.btnUngVien.HoverState.CustomBorderColor = System.Drawing.Color.Transparent;
            this.btnUngVien.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(84)))), ((int)(((byte)(87)))));
            this.btnUngVien.HoverState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.btnUngVien.Image = global::WinForm_CK.Properties.Resources.user1;
            this.btnUngVien.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnUngVien.ImageOffset = new System.Drawing.Point(5, 0);
            this.btnUngVien.ImageSize = new System.Drawing.Size(22, 22);
            this.btnUngVien.Location = new System.Drawing.Point(0, 154);
            this.btnUngVien.Margin = new System.Windows.Forms.Padding(20);
            this.btnUngVien.Name = "btnUngVien";
            this.btnUngVien.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnUngVien.Size = new System.Drawing.Size(188, 43);
            this.btnUngVien.TabIndex = 0;
            this.btnUngVien.Text = "Ứng viên";
            this.btnUngVien.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnUngVien.Click += new System.EventHandler(this.btnUngVien_Click);
            // 
            // btnViTri
            // 
            this.btnViTri.BackColor = System.Drawing.Color.Transparent;
            this.btnViTri.BorderColor = System.Drawing.Color.Transparent;
            this.btnViTri.BorderRadius = 10;
            this.btnViTri.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViTri.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnViTri.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnViTri.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnViTri.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnViTri.FillColor = System.Drawing.Color.Transparent;
            this.btnViTri.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnViTri.Font = new System.Drawing.Font("Montserrat", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViTri.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.btnViTri.HoverState.BorderColor = System.Drawing.Color.Transparent;
            this.btnViTri.HoverState.CustomBorderColor = System.Drawing.Color.Transparent;
            this.btnViTri.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(84)))), ((int)(((byte)(87)))));
            this.btnViTri.HoverState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.btnViTri.Image = global::WinForm_CK.Properties.Resources.briefcase11;
            this.btnViTri.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnViTri.ImageOffset = new System.Drawing.Point(5, 0);
            this.btnViTri.ImageSize = new System.Drawing.Size(22, 22);
            this.btnViTri.Location = new System.Drawing.Point(0, 196);
            this.btnViTri.Margin = new System.Windows.Forms.Padding(20);
            this.btnViTri.Name = "btnViTri";
            this.btnViTri.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnViTri.Size = new System.Drawing.Size(188, 43);
            this.btnViTri.TabIndex = 1;
            this.btnViTri.Text = "Vị trí ";
            this.btnViTri.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnViTri.Click += new System.EventHandler(this.btnViTri_Click);
            // 
            // btnBaoCao
            // 
            this.btnBaoCao.BackColor = System.Drawing.Color.Transparent;
            this.btnBaoCao.BorderColor = System.Drawing.Color.Transparent;
            this.btnBaoCao.BorderRadius = 10;
            this.btnBaoCao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBaoCao.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBaoCao.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBaoCao.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBaoCao.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBaoCao.FillColor = System.Drawing.Color.Transparent;
            this.btnBaoCao.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnBaoCao.Font = new System.Drawing.Font("Montserrat", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBaoCao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.btnBaoCao.HoverState.BorderColor = System.Drawing.Color.Transparent;
            this.btnBaoCao.HoverState.CustomBorderColor = System.Drawing.Color.Transparent;
            this.btnBaoCao.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(84)))), ((int)(((byte)(87)))));
            this.btnBaoCao.HoverState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.btnBaoCao.Image = global::WinForm_CK.Properties.Resources.file1;
            this.btnBaoCao.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnBaoCao.ImageOffset = new System.Drawing.Point(5, 0);
            this.btnBaoCao.ImageSize = new System.Drawing.Size(22, 22);
            this.btnBaoCao.Location = new System.Drawing.Point(-2, 239);
            this.btnBaoCao.Margin = new System.Windows.Forms.Padding(20);
            this.btnBaoCao.Name = "btnBaoCao";
            this.btnBaoCao.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnBaoCao.Size = new System.Drawing.Size(188, 43);
            this.btnBaoCao.TabIndex = 3;
            this.btnBaoCao.Text = "Báo cáo ";
            this.btnBaoCao.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnBaoCao.Click += new System.EventHandler(this.btnBaoCao_Click);
            // 
            // sideBarTimer
            // 
            this.sideBarTimer.Interval = 10;
            this.sideBarTimer.Tick += new System.EventHandler(this.sideBarTimer_Tick);
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(240)))));
            this.panelHeader.Controls.Add(this.pictureBox1);
            this.panelHeader.Controls.Add(this.guna2Button1);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.ForeColor = System.Drawing.SystemColors.Control;
            this.panelHeader.Location = new System.Drawing.Point(186, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1123, 54);
            this.panelHeader.TabIndex = 8;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.Image = global::WinForm_CK.Properties.Resources.pngtree_circular_pattern_user_cartoon_avatar_image_1200102;
            this.pictureBox1.Location = new System.Drawing.Point(1025, 8);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(37, 37);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // guna2Button1
            // 
            this.guna2Button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2Button1.BorderRadius = 10;
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button1.FillColor = System.Drawing.Color.Transparent;
            this.guna2Button1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.guna2Button1.ForeColor = System.Drawing.Color.White;
            this.guna2Button1.HoverState.BorderColor = System.Drawing.Color.Transparent;
            this.guna2Button1.HoverState.FillColor = System.Drawing.Color.Gray;
            this.guna2Button1.Image = global::WinForm_CK.Properties.Resources.option;
            this.guna2Button1.ImageOffset = new System.Drawing.Point(0, 13);
            this.guna2Button1.ImageSize = new System.Drawing.Size(25, 25);
            this.guna2Button1.Location = new System.Drawing.Point(1073, 10);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.PressedColor = System.Drawing.Color.Silver;
            this.guna2Button1.Size = new System.Drawing.Size(35, 35);
            this.guna2Button1.TabIndex = 0;
            this.guna2Button1.Text = "guna2Button1";
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(1309, 681);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelButton);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.ForeColor = System.Drawing.Color.Coral;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.IsMdiContainer = true;
            this.Name = "FormMain";
            this.Text = "FormMain";
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.panelMain.ResumeLayout(false);
            this.panelButton.ResumeLayout(false);
            this.panelLogo.ResumeLayout(false);
            this.panelLogo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.panelBunttonHeader.ResumeLayout(false);
            this.panelBunttonHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MenuButton)).EndInit();
            this.panelHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2Button btnUngVien;
        private Guna.UI2.WinForms.Guna2Button btnViTri;
        private Guna.UI2.WinForms.Guna2Button btnTrangChu;
        private Guna.UI2.WinForms.Guna2Button btnBaoCao;
        private Guna.UI2.WinForms.Guna2ShadowPanel panelMain;
        private Guna.UI2.WinForms.Guna2Panel panelButton;
        private Guna.UI2.WinForms.Guna2Panel panelChildForm;
        private Guna.UI2.WinForms.Guna2Panel panelBunttonHeader;
        private System.Windows.Forms.PictureBox MenuButton;
        private System.Windows.Forms.Timer sideBarTimer;
        private Guna.UI2.WinForms.Guna2Panel panelHeader;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbBoxMenu;
        private Guna.UI2.WinForms.Guna2PictureBox picLogo;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbLogo;
        private Guna.UI2.WinForms.Guna2Button btnDangXuat;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator1;
        private Guna.UI2.WinForms.Guna2Panel panelLogo;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}