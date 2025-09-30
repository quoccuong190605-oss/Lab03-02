namespace Lab03_02
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.hệThốngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tạoVănBảnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mởTậpTinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.lưuNộiDungVănBảnToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thoátToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.địnhDạngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rtbNhap = new System.Windows.Forms.RichTextBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tscbN = new System.Windows.Forms.ToolStripButton();
            this.tscbS = new System.Windows.Forms.ToolStripButton();
            this.tscbCs = new System.Windows.Forms.ToolStripComboBox();
            this.tscbCC = new System.Windows.Forms.ToolStripComboBox();
            this.tscbB = new System.Windows.Forms.ToolStripButton();
            this.tscbI = new System.Windows.Forms.ToolStripButton();
            this.tscbU = new System.Windows.Forms.ToolStripButton();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hệThốngToolStripMenuItem,
            this.địnhDạngToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // hệThốngToolStripMenuItem
            // 
            this.hệThốngToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tạoVănBảnToolStripMenuItem,
            this.mởTậpTinToolStripMenuItem,
            this.toolStripSeparator1,
            this.lưuNộiDungVănBảnToolStripMenuItem,
            this.thoátToolStripMenuItem});
            this.hệThốngToolStripMenuItem.Name = "hệThốngToolStripMenuItem";
            this.hệThốngToolStripMenuItem.Size = new System.Drawing.Size(88, 24);
            this.hệThốngToolStripMenuItem.Text = "Hệ Thống";
            // 
            // tạoVănBảnToolStripMenuItem
            // 
            this.tạoVănBảnToolStripMenuItem.Image = global::Lab03_02.Properties.Resources.new_document;
            this.tạoVănBảnToolStripMenuItem.Name = "tạoVănBảnToolStripMenuItem";
            this.tạoVănBảnToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.tạoVănBảnToolStripMenuItem.Size = new System.Drawing.Size(285, 26);
            this.tạoVănBảnToolStripMenuItem.Text = "Tạo văn bản";
            this.tạoVănBảnToolStripMenuItem.Click += new System.EventHandler(this.tạoVănBảnToolStripMenuItem_Click);
            // 
            // mởTậpTinToolStripMenuItem
            // 
            this.mởTậpTinToolStripMenuItem.Image = global::Lab03_02.Properties.Resources.folder;
            this.mởTậpTinToolStripMenuItem.Name = "mởTậpTinToolStripMenuItem";
            this.mởTậpTinToolStripMenuItem.Size = new System.Drawing.Size(285, 26);
            this.mởTậpTinToolStripMenuItem.Text = "Mở tập tin";
            this.mởTậpTinToolStripMenuItem.Click += new System.EventHandler(this.mởTậpTinToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(282, 6);
            // 
            // lưuNộiDungVănBảnToolStripMenuItem
            // 
            this.lưuNộiDungVănBảnToolStripMenuItem.Image = global::Lab03_02.Properties.Resources.diskette;
            this.lưuNộiDungVănBảnToolStripMenuItem.Name = "lưuNộiDungVănBảnToolStripMenuItem";
            this.lưuNộiDungVănBảnToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.lưuNộiDungVănBảnToolStripMenuItem.Size = new System.Drawing.Size(285, 26);
            this.lưuNộiDungVănBảnToolStripMenuItem.Text = "Lưu nội dung văn bản";
            this.lưuNộiDungVănBảnToolStripMenuItem.Click += new System.EventHandler(this.lưuNộiDungVănBảnToolStripMenuItem_Click);
            // 
            // thoátToolStripMenuItem
            // 
            this.thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
            this.thoátToolStripMenuItem.Size = new System.Drawing.Size(285, 26);
            this.thoátToolStripMenuItem.Text = "Thoát";
            // 
            // địnhDạngToolStripMenuItem
            // 
            this.địnhDạngToolStripMenuItem.Name = "địnhDạngToolStripMenuItem";
            this.địnhDạngToolStripMenuItem.Size = new System.Drawing.Size(92, 24);
            this.địnhDạngToolStripMenuItem.Text = "Định dạng";
            this.địnhDạngToolStripMenuItem.Click += new System.EventHandler(this.địnhDạngToolStripMenuItem_Click);
            // 
            // rtbNhap
            // 
            this.rtbNhap.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.rtbNhap.Location = new System.Drawing.Point(0, 59);
            this.rtbNhap.Name = "rtbNhap";
            this.rtbNhap.Size = new System.Drawing.Size(800, 391);
            this.rtbNhap.TabIndex = 2;
            this.rtbNhap.Text = "";
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tscbN,
            this.tscbS,
            this.tscbCs,
            this.tscbCC,
            this.tscbB,
            this.tscbI,
            this.tscbU});
            this.toolStrip1.Location = new System.Drawing.Point(0, 28);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(800, 28);
            this.toolStrip1.TabIndex = 4;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tscbN
            // 
            this.tscbN.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tscbN.Image = global::Lab03_02.Properties.Resources.new_document;
            this.tscbN.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tscbN.Name = "tscbN";
            this.tscbN.Size = new System.Drawing.Size(29, 25);
            this.tscbN.Text = "toolStripButton1";
            this.tscbN.Click += new System.EventHandler(this.tscbN_Click);
            // 
            // tscbS
            // 
            this.tscbS.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tscbS.Image = global::Lab03_02.Properties.Resources.diskette;
            this.tscbS.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tscbS.Name = "tscbS";
            this.tscbS.Size = new System.Drawing.Size(29, 25);
            this.tscbS.Text = "toolStripButton2";
            this.tscbS.Click += new System.EventHandler(this.tscbS_Click);
            // 
            // tscbCs
            // 
            this.tscbCs.Name = "tscbCs";
            this.tscbCs.Size = new System.Drawing.Size(121, 28);
            // 
            // tscbCC
            // 
            this.tscbCC.Name = "tscbCC";
            this.tscbCC.Size = new System.Drawing.Size(121, 28);
            this.tscbCC.SelectedIndexChanged += new System.EventHandler(this.tscbCC_SelectedIndexChanged);
            this.tscbCC.Click += new System.EventHandler(this.tscbCC_Click);
            // 
            // tscbB
            // 
            this.tscbB.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tscbB.Image = ((System.Drawing.Image)(resources.GetObject("tscbB.Image")));
            this.tscbB.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tscbB.Name = "tscbB";
            this.tscbB.Size = new System.Drawing.Size(29, 25);
            this.tscbB.Text = "toolStripButton1";
            this.tscbB.Click += new System.EventHandler(this.tscbB_Click);
            // 
            // tscbI
            // 
            this.tscbI.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tscbI.Image = ((System.Drawing.Image)(resources.GetObject("tscbI.Image")));
            this.tscbI.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tscbI.Name = "tscbI";
            this.tscbI.Size = new System.Drawing.Size(29, 25);
            this.tscbI.Text = "toolStripButton2";
            this.tscbI.Click += new System.EventHandler(this.tscbI_Click);
            // 
            // tscbU
            // 
            this.tscbU.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tscbU.Image = ((System.Drawing.Image)(resources.GetObject("tscbU.Image")));
            this.tscbU.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tscbU.Name = "tscbU";
            this.tscbU.Size = new System.Drawing.Size(29, 25);
            this.tscbU.Text = "toolStripButton3";
            this.tscbU.Click += new System.EventHandler(this.tscbU_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.rtbNhap);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.Name = "Form1";
            this.Text = "Soạn thảo văn bản";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.RichTextBox rtbNhap;
        private System.Windows.Forms.ToolStripMenuItem hệThốngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem địnhDạngToolStripMenuItem;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tscbN;
        private System.Windows.Forms.ToolStripButton tscbS;
        private System.Windows.Forms.ToolStripComboBox tscbCs;
        private System.Windows.Forms.ToolStripComboBox tscbCC;
        private System.Windows.Forms.ToolStripButton tscbB;
        private System.Windows.Forms.ToolStripButton tscbI;
        private System.Windows.Forms.ToolStripButton tscbU;
        private System.Windows.Forms.ToolStripMenuItem tạoVănBảnToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mởTậpTinToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lưuNộiDungVănBảnToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thoátToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    }
}

