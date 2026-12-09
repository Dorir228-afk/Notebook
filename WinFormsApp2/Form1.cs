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
            openFileDialog1.ShowDialog();
            Name = openFileDialog1.FileName;
            richTextBox2.Text = File.ReadAllText(Name);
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
            saveFileDialog1.ShowDialog();
            Name = saveFileDialog1.FileName;
            File.WriteAllText(Name, richTextBox2.Text);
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
