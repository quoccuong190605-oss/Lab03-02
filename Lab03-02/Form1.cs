using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace Lab03_02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            tscbCs.Text = "Tahoma";
            tscbCC.Text = "14";
            foreach (FontFamily font in new InstalledFontCollection().Families)
            {
                tscbCs.Items.Add(font.Name);
            }
            List<int> listSize = new List<int> { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (var s in listSize)
            {
                tscbCC.Items.Add(s);
            }
        }

        private void địnhDạngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowHelp = true;
            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                rtbNhap.ForeColor = fontDlg.Color;
                rtbNhap.Font = fontDlg.Font;
            }
        }

        private void tạoVănBảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Xóa nội dung hiện có trên rtbNhap và tạo lại các giá trị mặc định như Font, Size, (note sau code công dụng của nó)
            rtbNhap.Clear();
            rtbNhap.Font = new Font("Tahoma", 14);
            rtbNhap.ForeColor = Color.Black;
            rtbNhap.BackColor = Color.White;
            tscbCs.Text = "Tahoma";
            tscbCC.Text = "14";
            rtbNhap.Focus();

        }

        private void tscbN_Click(object sender, EventArgs e)
        {
            rtbNhap.Clear();
            rtbNhap.Font = new Font("Tahoma", 14);
            rtbNhap.ForeColor = Color.Black;
            rtbNhap.BackColor = Color.White;
            tscbCs.Text = "Tahoma";
            tscbCC.Text = "14";

            rtbNhap.Focus();
        }

        private void tscbS_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Rich Text Files (*.rtf)|*.rtf|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                if (sfd.FileName.EndsWith(".rtf"))
                {
                    rtbNhap.SaveFile(sfd.FileName, RichTextBoxStreamType.RichText);
                }
                else
                {
                    rtbNhap.SaveFile(sfd.FileName, RichTextBoxStreamType.PlainText);
                }
                MessageBox.Show("Lưu tập tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void mởTậpTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Text Files (*.txt)|*.txt|Rich Text Files (*.rtf)|*.rtf|All Files (*.*)|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                if (ofd.FileName.EndsWith(".rtf"))
                {

                    rtbNhap.LoadFile(ofd.FileName, RichTextBoxStreamType.RichText);
                }
                else
                {

                    rtbNhap.Text = System.IO.File.ReadAllText(ofd.FileName, System.Text.Encoding.UTF8);
                }
            }
        }

        private void lưuNộiDungVănBảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Rich Text Files (*.rtf)|*.rtf|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                if (sfd.FileName.EndsWith(".rtf"))
                {
                    rtbNhap.SaveFile(sfd.FileName, RichTextBoxStreamType.RichText);
                }
                else
                {
                    rtbNhap.SaveFile(sfd.FileName, RichTextBoxStreamType.PlainText);
                }
                MessageBox.Show("Lưu tập tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void tscbB_Click(object sender, EventArgs e)
        {
            if (rtbNhap.SelectionFont != null)
            {
                FontStyle newFontStyle;
                if (rtbNhap.SelectionFont.Bold)
                {
                    newFontStyle = rtbNhap.SelectionFont.Style & ~FontStyle.Bold; // Loại bỏ in đậm
                }
                else
                {
                    newFontStyle = rtbNhap.SelectionFont.Style | FontStyle.Bold; // Thêm in đậm
                }
                rtbNhap.SelectionFont = new Font(rtbNhap.SelectionFont.FontFamily, rtbNhap.SelectionFont.Size, newFontStyle);
            }
            rtbNhap.Focus();
        }

        private void tscbI_Click(object sender, EventArgs e)
        {
            if (rtbNhap.SelectionFont != null)
            {
                FontStyle newFontStyle;
                if (rtbNhap.SelectionFont.Italic)
                {
                    newFontStyle = rtbNhap.SelectionFont.Style & ~FontStyle.Italic; // Loại bỏ in nghiêng
                }
                else
                {
                    newFontStyle = rtbNhap.SelectionFont.Style | FontStyle.Italic; // Thêm in nghiêng
                }
                rtbNhap.SelectionFont = new Font(rtbNhap.SelectionFont.FontFamily, rtbNhap.SelectionFont.Size, newFontStyle);
            }
            rtbNhap.Focus();
        }

        private void tscbU_Click(object sender, EventArgs e)
        {
            if (rtbNhap.SelectionFont != null)
            {
                FontStyle newFontStyle;
                if (rtbNhap.SelectionFont.Underline)
                {
                    newFontStyle = rtbNhap.SelectionFont.Style & ~FontStyle.Underline; // Loại bỏ gạch dưới
                }
                else
                {
                    newFontStyle = rtbNhap.SelectionFont.Style | FontStyle.Underline; // Thêm gạch dưới
                }
                rtbNhap.SelectionFont = new Font(rtbNhap.SelectionFont.FontFamily, rtbNhap.SelectionFont.Size, newFontStyle);
            }
            rtbNhap.Focus();
        }

        private void tscbCC_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rtbNhap.SelectionFont != null && tscbCC.SelectedItem != null)
            {

                Font currentFont = rtbNhap.SelectionFont;


                float newSize = float.Parse(tscbCC.SelectedItem.ToString());


                rtbNhap.SelectionFont = new Font(currentFont.FontFamily, newSize, currentFont.Style);
            }
        }

        private void tscbCC_Click(object sender, EventArgs e)
        {

        }
    }
}
