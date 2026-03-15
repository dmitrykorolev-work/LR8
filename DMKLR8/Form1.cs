using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DMKLR8
{
    public partial class Form1 : Form
    {
        Random random = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void OnClick(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (random.Next(5) != 0)
            {
                btn.Text = ( random.Next(59) + 1 ).ToString();
            }
            else
            {
                btn.Text = "Міна!";
                this.BackColor = Color.Red;
            }

            btn.Enabled = false;
        }
    }
}
