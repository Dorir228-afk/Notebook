using System;
using System.Drawing.Printing;
using System.IO;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using static System.Windows.Forms.LinkLabel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public string file;
        public Form1()
        {
            InitializeComponent();
        }
        private void открытьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                using (StreamReader reader = new StreamReader(openFileDialog1.FileName))
                {
                    string Rtf = reader.ReadToEnd();
                    richTextBox2.Rtf = Rtf;
                }
            }
        }
        private void печатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
                PrintDocument printDoc = new PrintDocument();
                PrintPreviewDialog previewDialog = new PrintPreviewDialog();
                printDoc.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);
                previewDialog.Document = printDoc;
                previewDialog.ShowDialog();
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            string text = richTextBox2.Text;
            Font font = richTextBox2.Font;
            SolidBrush brush = new SolidBrush(richTextBox2.ForeColor);
            RectangleF area = new RectangleF(e.MarginBounds.Left, e.MarginBounds.Top, e.MarginBounds.Width, e.MarginBounds.Height);
            e.Graphics.DrawString(text, font, brush, area, StringFormat.GenericDefault);
            e.HasMorePages = false; 
            brush.Dispose();
        }

        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog savefileDialog1 = new SaveFileDialog();
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter writer = new StreamWriter(saveFileDialog1.FileName))
                {
                    writer.Write(richTextBox2.Rtf);
                }
            }
        }

        private void шрифтToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                richTextBox2.SelectionFont = fontDialog1.Font;
            }
        }

        private void цветШрифтаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                richTextBox2.SelectionColor = colorDialog1.Color;
            }
        }
    }
}
