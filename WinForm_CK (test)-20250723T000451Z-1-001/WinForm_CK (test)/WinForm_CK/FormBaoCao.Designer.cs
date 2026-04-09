namespace WinForm_CK
{
    partial class FormBaoCao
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.guna2HtmlLabel9 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.panelHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.panelButton = new Guna.UI2.WinForms.Guna2Panel();
            this.cbChonDinhDang = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnXuatBaoCao = new Guna.UI2.WinForms.Guna2Button();
            this.cbViTri = new Guna.UI2.WinForms.Guna2ComboBox();
            this.gunaChart = new Guna.UI2.WinForms.Guna2Panel();
            this.lbViTri = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.circleProgressBar = new Guna.UI2.WinForms.Guna2CircleProgressBar();
            this.lbThongSo = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.panelDgv = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvBaoCao = new Guna.UI2.WinForms.Guna2DataGridView();
            this.panelHeader.SuspendLayout();
            this.panelButton.SuspendLayout();
            this.gunaChart.SuspendLayout();
            this.panelDgv.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCao)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2HtmlLabel9
            // 
            this.guna2HtmlLabel9.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel9.Font = new System.Drawing.Font("Montserrat", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.guna2HtmlLabel9.Location = new System.Drawing.Point(21, 12);
            this.guna2HtmlLabel9.Name = "guna2HtmlLabel9";
            this.guna2HtmlLabel9.Size = new System.Drawing.Size(390, 40);
            this.guna2HtmlLabel9.TabIndex = 9;
            this.guna2HtmlLabel9.Text = "Báo Cáo Hiệu Quả Tuyển Dụng";
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(240)))));
            this.panelHeader.Controls.Add(this.guna2HtmlLabel9);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1104, 62);
            this.panelHeader.TabIndex = 10;
            // 
            // panelButton
            // 
            this.panelButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(240)))));
            this.panelButton.Controls.Add(this.cbChonDinhDang);
            this.panelButton.Controls.Add(this.btnXuatBaoCao);
            this.panelButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelButton.Location = new System.Drawing.Point(0, 62);
            this.panelButton.Name = "panelButton";
            this.panelButton.Size = new System.Drawing.Size(1104, 56);
            this.panelButton.TabIndex = 11;
            // 
            // cbChonDinhDang
            // 
            this.cbChonDinhDang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbChonDinhDang.BackColor = System.Drawing.Color.Transparent;
            this.cbChonDinhDang.BorderRadius = 10;
            this.cbChonDinhDang.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbChonDinhDang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbChonDinhDang.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbChonDinhDang.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbChonDinhDang.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbChonDinhDang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbChonDinhDang.ItemHeight = 30;
            this.cbChonDinhDang.Items.AddRange(new object[] {
            "Word",
            "Excel",
            "PDF"});
            this.cbChonDinhDang.Location = new System.Drawing.Point(937, 3);
            this.cbChonDinhDang.Name = "cbChonDinhDang";
            this.cbChonDinhDang.Size = new System.Drawing.Size(140, 36);
            this.cbChonDinhDang.TabIndex = 9;
            // 
            // btnXuatBaoCao
            // 
            this.btnXuatBaoCao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXuatBaoCao.BorderRadius = 8;
            this.btnXuatBaoCao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXuatBaoCao.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnXuatBaoCao.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnXuatBaoCao.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnXuatBaoCao.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnXuatBaoCao.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.btnXuatBaoCao.Font = new System.Drawing.Font("Montserrat", 8.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnXuatBaoCao.ForeColor = System.Drawing.Color.White;
            this.btnXuatBaoCao.HoverState.BorderColor = System.Drawing.Color.LightSlateGray;
            this.btnXuatBaoCao.HoverState.CustomBorderColor = System.Drawing.Color.Black;
            this.btnXuatBaoCao.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(184)))), ((int)(((byte)(166)))));
            this.btnXuatBaoCao.HoverState.ForeColor = System.Drawing.Color.Black;
            this.btnXuatBaoCao.Location = new System.Drawing.Point(777, 3);
            this.btnXuatBaoCao.Name = "btnXuatBaoCao";
            this.btnXuatBaoCao.Size = new System.Drawing.Size(141, 34);
            this.btnXuatBaoCao.TabIndex = 8;
            this.btnXuatBaoCao.Text = "Xuất báo cáo";
            this.btnXuatBaoCao.TextTransform = Guna.UI2.WinForms.Enums.TextTransform.UpperCase;
            this.btnXuatBaoCao.Click += new System.EventHandler(this.btnXuatBaoCao_Click);
            // 
            // cbViTri
            // 
            this.cbViTri.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cbViTri.BackColor = System.Drawing.Color.Transparent;
            this.cbViTri.BorderRadius = 10;
            this.cbViTri.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbViTri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbViTri.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbViTri.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbViTri.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbViTri.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbViTri.ItemHeight = 28;
            this.cbViTri.Location = new System.Drawing.Point(744, 6);
            this.cbViTri.Name = "cbViTri";
            this.cbViTri.Size = new System.Drawing.Size(244, 34);
            this.cbViTri.TabIndex = 1;
            this.cbViTri.SelectedIndexChanged += new System.EventHandler(this.CbViTri_SelectedIndexChanged);
            // 
            // gunaChart
            // 
            this.gunaChart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(240)))));
            this.gunaChart.Controls.Add(this.lbViTri);
            this.gunaChart.Controls.Add(this.cbViTri);
            this.gunaChart.Controls.Add(this.circleProgressBar);
            this.gunaChart.Controls.Add(this.lbThongSo);
            this.gunaChart.Dock = System.Windows.Forms.DockStyle.Top;
            this.gunaChart.Location = new System.Drawing.Point(0, 118);
            this.gunaChart.Name = "gunaChart";
            this.gunaChart.Size = new System.Drawing.Size(1104, 283);
            this.gunaChart.TabIndex = 12;
            this.gunaChart.Paint += new System.Windows.Forms.PaintEventHandler(this.gunaChart_Paint);
            // 
            // lbViTri
            // 
            this.lbViTri.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lbViTri.BackColor = System.Drawing.Color.Transparent;
            this.lbViTri.Font = new System.Drawing.Font("Montserrat", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbViTri.Location = new System.Drawing.Point(688, 16);
            this.lbViTri.Name = "lbViTri";
            this.lbViTri.Size = new System.Drawing.Size(37, 26);
            this.lbViTri.TabIndex = 10;
            this.lbViTri.Text = "Vị trí";
            // 
            // circleProgressBar
            // 
            this.circleProgressBar.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.circleProgressBar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.circleProgressBar.FillThickness = 50;
            this.circleProgressBar.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.circleProgressBar.ForeColor = System.Drawing.Color.White;
            this.circleProgressBar.Location = new System.Drawing.Point(432, 6);
            this.circleProgressBar.Minimum = 0;
            this.circleProgressBar.Name = "circleProgressBar";
            this.circleProgressBar.ProgressBrushMode = Guna.UI2.WinForms.Enums.BrushMode.Solid;
            this.circleProgressBar.ProgressColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.circleProgressBar.ProgressEndCap = System.Drawing.Drawing2D.LineCap.Round;
            this.circleProgressBar.ProgressStartCap = System.Drawing.Drawing2D.LineCap.Round;
            this.circleProgressBar.ProgressThickness = 50;
            this.circleProgressBar.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.circleProgressBar.Size = new System.Drawing.Size(229, 229);
            this.circleProgressBar.TabIndex = 0;
            this.circleProgressBar.Text = "guna2CircleProgressBar1";
            // 
            // lbThongSo
            // 
            this.lbThongSo.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lbThongSo.BackColor = System.Drawing.Color.Transparent;
            this.lbThongSo.Font = new System.Drawing.Font("Montserrat", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbThongSo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbThongSo.Location = new System.Drawing.Point(432, 243);
            this.lbThongSo.Name = "lbThongSo";
            this.lbThongSo.Size = new System.Drawing.Size(171, 26);
            this.lbThongSo.TabIndex = 1;
            this.lbThongSo.Text = "Số ứng viên đã tuyển: ";
            // 
            // panelDgv
            // 
            this.panelDgv.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(240)))));
            this.panelDgv.Controls.Add(this.dgvBaoCao);
            this.panelDgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDgv.Location = new System.Drawing.Point(0, 401);
            this.panelDgv.Name = "panelDgv";
            this.panelDgv.Size = new System.Drawing.Size(1104, 189);
            this.panelDgv.TabIndex = 13;
            // 
            // dgvBaoCao
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvBaoCao.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvBaoCao.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(240)))));
            this.dgvBaoCao.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(66)))), ((int)(((byte)(66)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(66)))), ((int)(((byte)(66)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBaoCao.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvBaoCao.ColumnHeadersHeight = 4;
            this.dgvBaoCao.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(228)))), ((int)(((byte)(210)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBaoCao.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvBaoCao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBaoCao.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvBaoCao.Location = new System.Drawing.Point(0, 0);
            this.dgvBaoCao.Name = "dgvBaoCao";
            this.dgvBaoCao.RowHeadersVisible = false;
            this.dgvBaoCao.RowHeadersWidth = 51;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Montserrat", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvBaoCao.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvBaoCao.RowTemplate.DividerHeight = 1;
            this.dgvBaoCao.Size = new System.Drawing.Size(1104, 189);
            this.dgvBaoCao.TabIndex = 0;
            this.dgvBaoCao.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvBaoCao.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvBaoCao.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvBaoCao.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvBaoCao.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvBaoCao.ThemeStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(240)))));
            this.dgvBaoCao.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvBaoCao.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvBaoCao.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvBaoCao.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvBaoCao.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvBaoCao.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvBaoCao.ThemeStyle.HeaderStyle.Height = 4;
            this.dgvBaoCao.ThemeStyle.ReadOnly = false;
            this.dgvBaoCao.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvBaoCao.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvBaoCao.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvBaoCao.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvBaoCao.ThemeStyle.RowsStyle.Height = 22;
            this.dgvBaoCao.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvBaoCao.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvBaoCao.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvBaoCao_CellFormatting);
            // 
            // FormBaoCao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1104, 590);
            this.Controls.Add(this.panelDgv);
            this.Controls.Add(this.gunaChart);
            this.Controls.Add(this.panelButton);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormBaoCao";
            this.ShowInTaskbar = false;
            this.Text = "FormBaoCao";
            this.Load += new System.EventHandler(this.FormBaoCao_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelButton.ResumeLayout(false);
            this.gunaChart.ResumeLayout(false);
            this.gunaChart.PerformLayout();
            this.panelDgv.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCao)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel9;
        private Guna.UI2.WinForms.Guna2Panel panelHeader;
        private Guna.UI2.WinForms.Guna2Panel panelButton;
        private Guna.UI2.WinForms.Guna2Button btnXuatBaoCao;
        private Guna.UI2.WinForms.Guna2Panel gunaChart;
        private Guna.UI2.WinForms.Guna2CircleProgressBar circleProgressBar;
        private Guna.UI2.WinForms.Guna2ComboBox cbViTri;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbThongSo;
        private Guna.UI2.WinForms.Guna2Panel panelDgv;
        private Guna.UI2.WinForms.Guna2DataGridView dgvBaoCao;
        private Guna.UI2.WinForms.Guna2ComboBox cbChonDinhDang;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbViTri;
    }
}