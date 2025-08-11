using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GemSphere
{
    public partial class Man : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
        public Man()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (panel1.Height == 166)
            {
                panel1.Height = 28;
            }
            else

            {
                panel1.Height = 166;
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (panel2.Height == 166)
            {
                panel2.Height = 28;
            }
            else

            {
                panel2.Height = 166;
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            if (panel3.Height == 166)
            {
                panel3.Height = 28;
            }
            else

            {
                panel3.Height = 166;
            }
        }

        private void Man_Load(object sender, EventArgs e)
        {
            panel1.Height = 28;
            panel2.Height = 28;
            panel3.Height = 28;
            panel4.Height = 28;
            panel5.Height = 28;
            panel6.Height = 28;
        }

        private void button20_Click(object sender, EventArgs e)
        {
            if (panel4.Height == 166)
            {
                panel4.Height = 28;
            }
            else

            {
                panel4.Height = 166;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        { 
            this.Hide();
            BraceletS_M braceletS_m = new BraceletS_M();
            braceletS_m.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            RingsD_W ringsD_W = new RingsD_W();
            ringsD_W.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            RingsS_M ringsS_M = new RingsS_M();
            ringsS_M.ShowDialog();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            this.Hide();
            Chain_NecklaceG_M bchain_NecklaceG_M = new Chain_NecklaceG_M();
            bchain_NecklaceG_M.ShowDialog();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            this.Hide();
            Chain_NecklaceD_M chain_NecklaceD_M = new Chain_NecklaceD_M();
            chain_NecklaceD_M.ShowDialog();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            this.Hide();
            Chain_NecklaceS_M chain_NecklaceS_M = new Chain_NecklaceS_M();
            chain_NecklaceS_M.ShowDialog ();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 back = new Form1();
            back.ShowDialog();
        }

        private void button9_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Form1 back = new Form1();
            back.ShowDialog();

        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            RingsG_M ringsG_M = new RingsG_M();
            ringsG_M.ShowDialog();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            BraceletG_M braceletG_M = new BraceletG_M();
            braceletG_M.ShowDialog();
            this.Hide();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            BraceletD_M braceletD_m = new BraceletD_M();
            braceletD_m.ShowDialog(); 
            this.Hide();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            BraceletS_M braceletS_m = new BraceletS_M();
            braceletS_m.ShowDialog(); 
            this.Hide();
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            RingsD_M ringsD_m = new RingsD_M();
            ringsD_m.ShowDialog();  
            this.Hide();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            RingsS_M ringsS_M = new RingsS_M();
            ringsS_M.ShowDialog();
            this.Hide();
        }

        private void button16_Click_1(object sender, EventArgs e)
        {
            Chain_NecklaceG_M chain_NecklaceG_M = new Chain_NecklaceG_M();
            chain_NecklaceG_M.ShowDialog();
            this.Hide();
        }

        private void button13_Click_1(object sender, EventArgs e)
        {
            Chain_NecklaceD_M chain_NecklaceD_M = new Chain_NecklaceD_M();
            chain_NecklaceD_M.ShowDialog();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button40_Click(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection(cs);

            con.Open();

            string query0 = "DELETE FROM cart; DBCC CHECKIDENT ('cart', RESEED, 0);";
            string query1 = "DELETE FROM login;";

            SqlCommand cmd0 = new SqlCommand(query0, con);
            SqlCommand cmd1 = new SqlCommand(query1, con);

            cmd0.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();

            infoTextBox14.Text = "You have successfully signed up the website.";

            con.Close();
        }

        private void button41_Click(object sender, EventArgs e)
        {
            this.Hide();
            ShoppingCart cart = new ShoppingCart();
            cart.ShowDialog();
        }
    }
}
 