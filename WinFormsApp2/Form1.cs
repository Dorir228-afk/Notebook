using Microsoft.VisualBasic.ApplicationServices;
using System.Drawing.Text;
using System.IO;
using System.Xml.Linq;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public string name;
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
            name = openFileDialog1.FileName;
           richTextBox2.Text = File.ReadAllText(name);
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
            name = saveFileDialog2.FileName;
            File.WriteAllText(name, richTextBox2.Text);
        }
    }
}