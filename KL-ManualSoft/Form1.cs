using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KL_ManualSoft
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void axAcroPDF1_Enter(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == "Samsung tv")
            {
                axAcroPDF1.LoadFile("Samsung tv.pdf");
            }
            else if (comboBox1.SelectedItem == "Samsung képkeret")
            {
                axAcroPDF1.LoadFile("Samsung kepkeret.pdf");
            }
            else if (comboBox1.SelectedItem == "Samsung fülhallgató")
            {
                axAcroPDF1.LoadFile("Samsung fulhallgato.pdf");
            }
            else if (comboBox1.SelectedItem == "Samsung klíma")
            {
                axAcroPDF1.LoadFile("Samsung klima.pdf");
            }
            else if (comboBox1.SelectedItem == "Samsung projektor")
            {
                axAcroPDF1.LoadFile("Samsung projektor.pdf");
            }
            else if (comboBox1.SelectedItem == "Samsung soundbar")
            {
                axAcroPDF1.LoadFile("Samsung soundbar.pdf");
            }
            else if (comboBox1.SelectedItem == "Samsung mosógép")
            {
                axAcroPDF1.LoadFile("Samsung mosogep.pdf");
            }
            else if (comboBox1.SelectedItem == "Samsung monitor")
            {
                axAcroPDF1.LoadFile("Samsung monitor.pdf");
            }
            else if (comboBox1.SelectedItem == "Samsung hűtő")
            {
                axAcroPDF1.LoadFile("Samsung huto.pdf");
            }
        }
    }
}
