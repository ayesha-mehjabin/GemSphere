using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GemSphere
{
    public partial class ShoppingCart : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;

        private GroupBox[] groupBox;
        private Label[] label0;
        private Label[] label1;
        private NumericUpDown[] numericUpDown;
        private TextBox[] textBox;
        private Button[] button;


        public ShoppingCart()
        {

            InitializeComponent();
        }

        private int GetRowCount()
        {
            int rowCount = 0;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string query = "SELECT COUNT(*) FROM cart";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    rowCount = (int)cmd.ExecuteScalar();
                }
            }

            return rowCount;
        }


        private void ShoppingCart_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            int totalRows = GetRowCount();

            groupBox = new GroupBox[totalRows]; 
            //pictureBox = new PictureBox();                       
            label0 = new Label[totalRows];
            label1 = new Label[totalRows];
            numericUpDown = new NumericUpDown[totalRows];
            textBox = new TextBox[totalRows];
            button = new Button[totalRows];

            int marginTop = 150;
            string priceAsString;
            int subtotal = 0;
            int shipping = 50;
            int payableTotal = 0;

            string[] query1 = new string[totalRows];
            string[] query2 = new string[totalRows];
            string[] query3 = new string[totalRows];
            SqlCommand[] cmd1 = new SqlCommand[totalRows];
            SqlCommand[] cmd2 = new SqlCommand[totalRows];
            SqlCommand[] cmd3 = new SqlCommand[totalRows];
            SqlDataReader[] reader1 = new SqlDataReader[totalRows];
            SqlDataReader[] reader2 = new SqlDataReader[totalRows];
            SqlDataReader[] reader3 = new SqlDataReader[totalRows];

            for (int i = 0; i < totalRows; i++)
            {
                groupBox[i] = new GroupBox();
                label0[i] = new Label();
                label1[i] = new Label();
                numericUpDown[i] = new NumericUpDown();
                textBox[i] = new TextBox();
                button[i] = new Button();

                query1[i] = $"SELECT item_name FROM cart WHERE cart_id = {i + 1}";
                query2[i] = $"SELECT item_quantity FROM cart WHERE cart_id = {i + 1}";
                query3[i] = $"SELECT price FROM cart WHERE cart_id = {i + 1}";

                cmd1[i] = new SqlCommand(query1[i], con);
                cmd2[i] = new SqlCommand(query2[i], con);
                cmd3[i] = new SqlCommand(query3[i], con);

                // 
                // cartgroupBox[i]1
                // 
                this.Controls.Add(groupBox[i]);
                groupBox[i].Controls.Add(numericUpDown[i]);
                groupBox[i].Controls.Add(textBox[i]);
                groupBox[i].Controls.Add(label1[i]);
                groupBox[i].Controls.Add(button[i]);
                groupBox[i].Controls.Add(label0[i]);
                //groupBox[i].Controls.Add(pictureBox);
                groupBox[i].Location = new System.Drawing.Point(6, marginTop);
                groupBox[i].Name = "cartgroupBox1";
                groupBox[i].Size = new System.Drawing.Size(570, 270);
                groupBox[i].TabIndex = 335;
                groupBox[i].TabStop = false;

                // 
                // cartImage1
                // 
                /*
                pictureBox.Location = new System.Drawing.Point(6, 152);
                pictureBox.Name = "cartImage1";
                pictureBox.Size = new System.Drawing.Size(175, 176);
                pictureBox.TabIndex = 319;
                pictureBox.TabStop = false;
                pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
                pictureBox.Image = Properties.Resources.pic;
                this.Controls.Add(pictureBox);
                */

                // 
                // cartName1
                // 
                label0[i].AutoSize = true;
                label0[i].Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                label0[i].Location = new System.Drawing.Point(197, 33);

                reader1[i] = cmd1[i].ExecuteReader();
                reader1[i].Read();
                label0[i].Text = reader1[i]["item_name"].ToString();
                reader1[i].Close();

                label0[i].Name = "cartName1";
                label0[i].Size = new System.Drawing.Size(83, 25);
                label0[i].TabIndex = 320;

                // 
                // cartQuantity1
                // 
                label1[i].AutoSize = true;
                label1[i].Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                label1[i].Location = new System.Drawing.Point(195, 83);
                label1[i].Name = "cartQuantity1";
                label1[i].Size = new System.Drawing.Size(77, 22);
                label1[i].TabIndex = 325;
                label1[i].Text = "Quantity";

                // 
                // selectQuantity1
                //
                numericUpDown[i].Location = new System.Drawing.Point(287, 83);
                numericUpDown[i].Name = "selectQuantity1";
                numericUpDown[i].Size = new System.Drawing.Size(120, 26);
                numericUpDown[i].TabIndex = 333;

                reader2[i] = cmd2[i].ExecuteReader();
                reader2[i].Read();
                numericUpDown[i].Value = Convert.ToInt32(reader2[i]["item_quantity"].ToString());
                reader2[i].Close();

                // 
                // cartPrice1
                // 
                textBox[i].Location = new System.Drawing.Point(199, 183);

                reader3[i] = cmd3[i].ExecuteReader();
                reader3[i].Read();
                priceAsString = reader3[i]["price"].ToString();
                int price = Convert.ToInt32(priceAsString) * Convert.ToInt32(numericUpDown[i].Value);
                subtotal += price;
                textBox[i].Text = "৳ " + price.ToString();
                reader3[i].Close();

                textBox[i].Name = "cartPrice";
                textBox[i].Size = new System.Drawing.Size(100, 26);
                textBox[i].TabIndex = 326;

                // 
                // cartRemove1
                // 
                button[i].Location = new System.Drawing.Point(431, 188);
                button[i].Name = "cartRemove1";
                button[i].Size = new System.Drawing.Size(105, 38);
                button[i].TabIndex = 324;
                button[i].Text = "Remove";
                button[i].UseVisualStyleBackColor = true;

                marginTop = marginTop + 300;
            }

            payableTotal = subtotal + shipping;

            subtotalTextBox.Text = subtotal.ToString();
            shippingTextBox.Text = shipping.ToString();
            payableTextBox.Text = payableTotal.ToString();

            con.Close();
        }

        private void cartgroupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Woman woman = new Woman();
            woman.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            con.Open();

            int totalRows = GetRowCount();

            string query0 = "INSERT INTO orders VALUES(@customer_name, @customer_address, @phone, @item_names, @subtotal, @shipping, @payable_total);";
            string query1 = "SELECT firstName FROM signup2 WHERE phone = (SELECT phone FROM login)";
            string query2 = "SELECT lastName FROM signup2 WHERE phone = (SELECT phone FROM login)";
            string query3 = "SELECT address FROM signup2 WHERE phone = (SELECT phone FROM login)";
            string query4 = "SELECT phone FROM signup2 WHERE phone = (SELECT phone FROM login)";
            string[] query5 = new string[totalRows];

            SqlCommand cmd0 = new SqlCommand(query0, con);
            SqlCommand cmd1 = new SqlCommand(query1, con);
            SqlCommand cmd2 = new SqlCommand(query2, con);
            SqlCommand cmd3 = new SqlCommand(query3, con);
            SqlCommand cmd4 = new SqlCommand(query4, con);
            SqlCommand[] cmd5 = new SqlCommand[totalRows];

            SqlDataReader[] reader5 = new SqlDataReader[totalRows];

            SqlDataReader reader1 = cmd1.ExecuteReader();
            reader1.Read();
            string firstName = reader1["firstName"].ToString();
            reader1.Close();

            SqlDataReader reader2 = cmd2.ExecuteReader();
            reader2.Read();
            string lastName = reader2["lastName"].ToString();
            reader2.Close();

            string name = firstName + " " + lastName;

            SqlDataReader reader3 = cmd3.ExecuteReader();
            reader3.Read();
            string address = reader3["address"].ToString();
            reader3.Close();

            SqlDataReader reader4 = cmd4.ExecuteReader();
            reader4.Read();
            string phone = reader4["phone"].ToString();
            reader4.Close();

            string itemNames = "";
            for(int i = 0; i < totalRows; i++)
            {
                query5[i] = $"SELECT item_name FROM cart WHERE cart_id = {i + 1}";
                cmd5[i] = new SqlCommand(query5[i], con);

                reader5[i] = cmd5[i].ExecuteReader();
                reader5[i].Read();
                if(i == 0)
                {
                    itemNames = reader5[i]["item_name"].ToString();
                }
                else
                {
                    itemNames = itemNames + ", " + reader5[i]["item_name"].ToString();
                }
                
                reader5[i].Close();
            }
            

            cmd0.Parameters.AddWithValue("@customer_name", name);
            cmd0.Parameters.AddWithValue("@customer_address", address);
            cmd0.Parameters.AddWithValue("@phone", phone);
            cmd0.Parameters.AddWithValue("@item_names", itemNames);
            cmd0.Parameters.AddWithValue("@subtotal", subtotalTextBox.Text);
            cmd0.Parameters.AddWithValue("@shipping", shippingTextBox.Text);
            cmd0.Parameters.AddWithValue("@payable_total", payableTextBox.Text);

            cmd0.ExecuteNonQuery();

            OrderSuccess orderSuccess = new OrderSuccess();
            orderSuccess.ShowDialog();
            this.Hide();

            con.Close();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 back = new Form1();
            back.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.ShowDialog();


        }

        private void button3_Click(object sender, EventArgs e)
        {
            Man man = new Man();
            man.ShowDialog();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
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

            infoTextBox23.Text = "You have successfully signed up the website.";

            con.Close();
        }

        private void button41_Click(object sender, EventArgs e)
        {
            this.Hide();
            ShoppingCart cart = new ShoppingCart();
            cart.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login login = new Login();
            login.ShowDialog();
        }

        private void infoTextBox23_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
