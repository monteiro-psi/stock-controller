using System.Numerics;
using System.Runtime.InteropServices.Marshalling;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        int selproduct;
        List<Payloads.Product> Products = new List<Payloads.Product>();

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Payloads.Product product = new Payloads.Product();
            product.Name = insert_productname.Text;
            product.Price = Convert.ToDouble(insert_productprice.Text);
            product.Fornecedor = insert_fornecedor.Text;
            product.Tamanho = Convert.ToDouble(insert_size.Text);
            product.Cor = insert_color.Text;
            product.Id = Payloads.count;
            Products.Add(product);
            Payloads.count++;
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void insert_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
            if (Products.Count > 0)
            {
                
            }
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            Payloads.Product product = new Payloads.Product();
            product.Name = textBox1.Text;
            product.Price = Convert.ToDouble(insert_productprice.Text);
            product.Fornecedor = insert_fornecedor.Text;
            product.Tamanho = Convert.ToDouble(insert_size.Text);
            product.Cor = insert_color.Text;
            product.Id = Payloads.count;
            Products.Add(product);
            Payloads.count++;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 2;
            foreach (var product in Products)
            {
                listBox1.Items.Add(product.Name);
            }
        }

        private void removebtn_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                int selectedProduct = listBox1.SelectedIndex;
                Products.RemoveAt(selectedProduct);
                listBox1.Items.RemoveAt(selectedProduct);
                dataGridView1.Rows.RemoveAt(selectedProduct);
            }
            else
            {
                MessageBox.Show("Seleciona um produto para remover.");
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 3;
            listBox3.Items.Clear();
            foreach (var prod in Products)
            {
                listBox3.Items.Add(prod.Name);
            }
        }

        private void listBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox3.SelectedIndex == -1) return;
            selproduct = listBox3.SelectedIndex;
            textBox2.Text = Products[selproduct].Name;
            textBox3.Text = Products[selproduct].Price.ToString();
            textBox4.Text = Products[selproduct].Fornecedor;
            textBox5.Text = Products[selproduct].Tamanho.ToString();
            textBox7.Text = Products[selproduct].Cor;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Products.RemoveAt(selproduct);
            Products.Insert(selproduct, new Payloads.Product
            {
                Name = textBox2.Text,
                Price = Convert.ToDouble(textBox3.Text),
                Fornecedor = textBox4.Text,
                Tamanho = Convert.ToDouble(textBox5.Text),
                Cor = textBox7.Text
            });
            dataGridView1.Rows[selproduct].Cells["Column1"].Value = textBox2.Text;
            dataGridView1.Rows[selproduct].Cells["Column3"].Value = Convert.ToDouble(textBox5.Text);
            dataGridView1.Rows[selproduct].Cells["Column2"].Value = textBox3.Text;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            foreach (var product in Products)
            {
                if (Convert.ToInt16(textBox6.Text) == product.Id)
                {
                    label20.Text = product.Name;
                    label21.Text = product.Price.ToString();
                    label22.Text = product.Fornecedor;
                    label23.Text = product.Tamanho.ToString();
                    label24.Text = product.Cor;
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 4;
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {
            for (int i = 0; i <= Products.Count - 1; i++)
            {
                dataGridView1.Rows.Add(Products[i].Name, Products[i].Id, Products[i].Price, Products[i].Tamanho);
            }
        }

        private void tabPage2_Click_1(object sender, EventArgs e)
        {
            //for (int i = 0; i <= Products.Count - 1; i++)
            //{
            //    dataGridView1.Rows.Add(Products[i].Name, Products[i].Id, Products[i].Price, Products[i].Tamanho);
            //}
        }

        private void tabControl1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i <= Products.Count - 1; i++)
            {
                dataGridView1.Rows.Add(Products[i].Name, Products[i].Id, Products[i].Price, Products[i].Tamanho);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            for (int i = 0; i <= Products.Count - 1; i++)
            {
                dataGridView1.Rows.Add(Products[i].Name, Products[i].Id, Products[i].Price, Products[i].Tamanho);  
            }
        }
    }
}
