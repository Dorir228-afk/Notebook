using Microsoft.VisualBasic.ApplicationServices;
using System.Drawing.Text;
using System.IO;
using System.Xml.Linq;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public string Name;
        public Form1()
        {
            InitializeComponent();
        }

        private void видToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void вырезатьCTRLToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void открытьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            Name = openFileDialog1.FileName;
           richTextBox2.Text = File.ReadAllText(Name);
        }
        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.ShowDialog();
        }

        private void печатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            printDialog1.ShowDialog();
        }

        private void сохранитьКакToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog2.ShowDialog();
            Name = saveFileDialog2.FileName;
            File.WriteAllText(Name, richTextBox2.Text);
        }
    }
}