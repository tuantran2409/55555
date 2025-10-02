using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using system.TuanTran.2471

namespace _55555
{
    public partial class Form1 : Form
    {
        private String currentFile = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (FontFamily font in new InstalledFontCollection().Families)
            {
                cmbFonts.Items.Add(font.Name);
            }
            cmbFonts.SelectedItem = "Tahoma";

            int[] size =  new int[] { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int s in size)
            {
                cmbSize.Items.Add(s);
            }
            cmbSize.SelectedItem = 14;
            richText.Font = new Font("Tahoma", 14);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            richText.Clear();
            currentFile = "";
            cmbFonts.SelectedItem = "Tahoma";
            cmbSize.SelectedItem = 14;
            richText.Font = new Font("Tahoma", 14);
        }

        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Rich Text Files|*.rtf|Text Files|*.txt";
            if(ofd.ShowDialog() == DialogResult.OK)
            {
                currentFile = ofd.FileName;
                if (Path.GetExtension(currentFile).ToLower() == ".rtf")
                {
                    richText.LoadFile(currentFile, RichTextBoxStreamType.RichText); //rtf
                }
                else
                {
                    richText.LoadFile(currentFile, RichTextBoxStreamType.PlainText); //txt
                }
            }
        }

        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            if(currentFile == "") 
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Rich Text Files|*.rtf";
                if(sfd.ShowDialog() == DialogResult.OK)
                {
                    currentFile = sfd.FileName;
                    richText.SaveFile(currentFile);
                }
            }
            else
            {
                richText.SaveFile(currentFile);
                MessageBox.Show("File saved.");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMenuStyle_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog
            {
                ShowColor = true,
                ShowApply = true,
                ShowEffects = true,
                ShowHelp = true
            };

            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                richText.SelectionFont = fontDlg.Font;
                richText.SelectionColor = fontDlg.Color;
            }
        }

        private void btnBold_Click(object sender, EventArgs e)
        {
            Font currentFont = richText.SelectionFont;
            FontStyle newStyle = currentFont.Style ^ FontStyle.Bold;
            richText.SelectionFont = new Font(currentFont, newStyle);
        }

        private void btnItalic_Click(object sender, EventArgs e)
        {
            Font currentFont = richText.SelectionFont; 
            FontStyle newStyle = currentFont.Style ^ FontStyle.Italic;
            richText.SelectionFont = new Font(currentFont, newStyle);
        }

        private void btnUnderLine_Click(object sender, EventArgs e)
        {
            Font currentFont = richText.SelectionFont;
            FontStyle newStyle = currentFont.Style ^ FontStyle.Underline;
            richText.SelectionFont = new Font(currentFont, newStyle);
        }

        private void richText_TextChanged(object sender, EventArgs e)
        {
            String[] word = richText.Text.Split(new char[] { ' ', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            lblWordCount.Text = "Word count: " + word.Length;
        }

        private void cmbFonts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cmbFonts.SelectedItem != null && cmbSize.SelectedItem != null)
            {
                try
                {
                    String fontName = cmbFonts.SelectedItem.ToString();
                    int fontSize = int.Parse(cmbSize.SelectedItem.ToString());
                    richText.SelectionFont = new Font(fontName, fontSize,richText.SelectionFont?.Style?? FontStyle.Regular); //khong quan tam den style
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void cmbSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFonts.SelectedItem != null && cmbSize.SelectedItem != null)
            {
                try
                {
                    string fontName = cmbFonts.SelectedItem.ToString();
                    int fontSize = int.Parse(cmbSize.SelectedItem.ToString());

                    richText.SelectionFont = new Font(fontName, fontSize, richText.SelectionFont?.Style ?? FontStyle.Regular);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
