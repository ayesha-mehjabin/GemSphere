using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GemSphere
{
    public partial class GemSphere : Form
    {
        public GemSphere()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            panel2.Width += 3;

            if(panel2.Width >= 599)
            {
                timer1.Stop();
                this.Hide();
                Form1 f1 = new Form1();
                f1.ShowDialog();
                
            }
        }

        private void GemSphere_Load(object sender, EventArgs e)
        {

        }
    }
}
