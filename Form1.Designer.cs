namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            insert = new Button();
            panel2 = new Panel();
            label1 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            textBox1 = new TextBox();
            label8 = new Label();
            button5 = new Button();
            insert_productname = new TextBox();
            label7 = new Label();
            label3 = new Label();
            insert_color = new TextBox();
            label4 = new Label();
            label6 = new Label();
            insert_productprice = new TextBox();
            insert_size = new TextBox();
            label5 = new Label();
            insert_fornecedor = new TextBox();
            tabPage2 = new TabPage();
            button8 = new Button();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            tabPage3 = new TabPage();
            removebtn = new Button();
            listBox1 = new ListBox();
            tabPage4 = new TabPage();
            listBox3 = new ListBox();
            button6 = new Button();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            textBox7 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            tabPage5 = new TabPage();
            button7 = new Button();
            groupBox1 = new GroupBox();
            label24 = new Label();
            label23 = new Label();
            label22 = new Label();
            label21 = new Label();
            label20 = new Label();
            label19 = new Label();
            label18 = new Label();
            label17 = new Label();
            label16 = new Label();
            label15 = new Label();
            label14 = new Label();
            textBox6 = new TextBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tabPage3.SuspendLayout();
            tabPage4.SuspendLayout();
            tabPage5.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GrayText;
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(insert);
            panel1.Location = new Point(1, 155);
            panel1.Name = "panel1";
            panel1.Size = new Size(186, 285);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // button4
            // 
            button4.BackColor = Color.Gray;
            button4.FlatAppearance.BorderColor = Color.Gray;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("MS Reference Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.ForeColor = SystemColors.AppWorkspace;
            button4.Location = new Point(0, 236);
            button4.Name = "button4";
            button4.Size = new Size(200, 51);
            button4.TabIndex = 6;
            button4.Text = "Procurar produtos";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Gray;
            button3.FlatAppearance.BorderColor = Color.Gray;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("MS Reference Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.ForeColor = SystemColors.AppWorkspace;
            button3.Location = new Point(0, 179);
            button3.Name = "button3";
            button3.Size = new Size(200, 51);
            button3.TabIndex = 5;
            button3.Text = "Ver produtos";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Gray;
            button2.FlatAppearance.BorderColor = Color.Gray;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("MS Reference Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.ForeColor = SystemColors.AppWorkspace;
            button2.Location = new Point(0, 122);
            button2.Name = "button2";
            button2.Size = new Size(200, 51);
            button2.TabIndex = 4;
            button2.Text = "Editar produto";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Gray;
            button1.FlatAppearance.BorderColor = Color.Gray;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("MS Reference Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.AppWorkspace;
            button1.Location = new Point(0, 65);
            button1.Name = "button1";
            button1.Size = new Size(200, 51);
            button1.TabIndex = 3;
            button1.Text = "Remover produto";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // insert
            // 
            insert.BackColor = Color.Gray;
            insert.FlatAppearance.BorderColor = Color.Gray;
            insert.FlatAppearance.BorderSize = 0;
            insert.FlatStyle = FlatStyle.Flat;
            insert.Font = new Font("MS Reference Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            insert.ForeColor = SystemColors.AppWorkspace;
            insert.Location = new Point(0, 8);
            insert.Name = "insert";
            insert.Size = new Size(200, 51);
            insert.TabIndex = 2;
            insert.Text = "Inserir produto";
            insert.UseVisualStyleBackColor = false;
            insert.Click += insert_Click;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.GrayText;
            panel2.Controls.Add(label1);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(pictureBox1);
            panel2.Location = new Point(1, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(186, 157);
            panel2.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.GrayText;
            label1.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(-3, 90);
            label1.Name = "label1";
            label1.Size = new Size(193, 18);
            label1.TabIndex = 2;
            label1.Text = "Painel - Administração";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.GrayText;
            label2.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(8, 117);
            label2.Name = "label2";
            label2.Size = new Size(175, 18);
            label2.TabIndex = 3;
            label2.Text = "Controlo de Estoque";
            label2.Click += label2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.GrayText;
            pictureBox1.BackgroundImage = Properties.Resources.user_w;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(70, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(59, 59);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Controls.Add(tabPage5);
            tabControl1.Location = new Point(183, -24);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(727, 475);
            tabControl1.TabIndex = 15;
            tabControl1.Click += tabControl1_Click;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = SystemColors.WindowFrame;
            tabPage1.Controls.Add(textBox1);
            tabPage1.Controls.Add(label8);
            tabPage1.Controls.Add(button5);
            tabPage1.Controls.Add(insert_productname);
            tabPage1.Controls.Add(label7);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(insert_color);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(label6);
            tabPage1.Controls.Add(insert_productprice);
            tabPage1.Controls.Add(insert_size);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(insert_fornecedor);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(719, 447);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Inserir";
            tabPage1.Click += tabPage1_Click;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.WindowFrame;
            textBox1.Location = new Point(300, 87);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(232, 23);
            textBox1.TabIndex = 26;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = SystemColors.GrayText;
            label8.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(89, 87);
            label8.Name = "label8";
            label8.Size = new Size(189, 18);
            label8.TabIndex = 25;
            label8.Text = "Referencia do Produto";
            // 
            // button5
            // 
            button5.BackColor = Color.Gray;
            button5.FlatAppearance.BorderColor = Color.Gray;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("MS Reference Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button5.ForeColor = SystemColors.AppWorkspace;
            button5.Location = new Point(300, 300);
            button5.Name = "button5";
            button5.Size = new Size(232, 43);
            button5.TabIndex = 17;
            button5.Text = "Inserir";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click_1;
            // 
            // insert_productname
            // 
            insert_productname.BackColor = SystemColors.ButtonShadow;
            insert_productname.Location = new Point(214, -28);
            insert_productname.Name = "insert_productname";
            insert_productname.Size = new Size(181, 23);
            insert_productname.TabIndex = 14;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = SystemColors.GrayText;
            label7.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(197, 215);
            label7.Name = "label7";
            label7.Size = new Size(81, 18);
            label7.TabIndex = 24;
            label7.Text = "Tamanho";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.GrayText;
            label3.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(3, -28);
            label3.Name = "label3";
            label3.Size = new Size(189, 18);
            label3.TabIndex = 15;
            label3.Text = "Referência do produto";
            // 
            // insert_color
            // 
            insert_color.BackColor = SystemColors.WindowFrame;
            insert_color.Location = new Point(300, 256);
            insert_color.Name = "insert_color";
            insert_color.Size = new Size(232, 23);
            insert_color.TabIndex = 23;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.GrayText;
            label4.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(131, 130);
            label4.Name = "label4";
            label4.Size = new Size(147, 18);
            label4.TabIndex = 16;
            label4.Text = "Preço do produto";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = SystemColors.GrayText;
            label6.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(243, 256);
            label6.Name = "label6";
            label6.Size = new Size(35, 18);
            label6.TabIndex = 22;
            label6.Text = "Cor";
            // 
            // insert_productprice
            // 
            insert_productprice.BackColor = SystemColors.WindowFrame;
            insert_productprice.Location = new Point(300, 130);
            insert_productprice.Name = "insert_productprice";
            insert_productprice.Size = new Size(232, 23);
            insert_productprice.TabIndex = 18;
            // 
            // insert_size
            // 
            insert_size.BackColor = SystemColors.WindowFrame;
            insert_size.Location = new Point(300, 215);
            insert_size.Name = "insert_size";
            insert_size.Size = new Size(232, 23);
            insert_size.TabIndex = 21;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.GrayText;
            label5.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(181, 170);
            label5.Name = "label5";
            label5.Size = new Size(97, 18);
            label5.TabIndex = 19;
            label5.Text = "Fornecedor";
            // 
            // insert_fornecedor
            // 
            insert_fornecedor.BackColor = SystemColors.WindowFrame;
            insert_fornecedor.Location = new Point(300, 170);
            insert_fornecedor.Name = "insert_fornecedor";
            insert_fornecedor.Size = new Size(232, 23);
            insert_fornecedor.TabIndex = 20;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = SystemColors.WindowFrame;
            tabPage2.Controls.Add(button8);
            tabPage2.Controls.Add(dataGridView1);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(709, 402);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Listar";
            tabPage2.Click += tabPage2_Click_1;
            // 
            // button8
            // 
            button8.BackgroundImage = Properties.Resources.refresh;
            button8.BackgroundImageLayout = ImageLayout.Stretch;
            button8.Location = new Point(61, 179);
            button8.Name = "button8";
            button8.Size = new Size(63, 62);
            button8.TabIndex = 2;
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column4, Column2, Column3 });
            dataGridView1.Location = new Point(182, 95);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(441, 216);
            dataGridView1.TabIndex = 1;
            // 
            // Column1
            // 
            Column1.HeaderText = "Nome";
            Column1.Name = "Column1";
            // 
            // Column4
            // 
            Column4.HeaderText = "Id";
            Column4.Name = "Column4";
            // 
            // Column2
            // 
            Column2.HeaderText = "Preço";
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "Tamanho";
            Column3.Name = "Column3";
            // 
            // tabPage3
            // 
            tabPage3.BackColor = SystemColors.WindowFrame;
            tabPage3.BackgroundImageLayout = ImageLayout.None;
            tabPage3.Controls.Add(removebtn);
            tabPage3.Controls.Add(listBox1);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Margin = new Padding(0);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(709, 402);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Remover";
            // 
            // removebtn
            // 
            removebtn.BackColor = Color.Gray;
            removebtn.FlatAppearance.BorderColor = Color.Gray;
            removebtn.FlatAppearance.BorderSize = 0;
            removebtn.FlatStyle = FlatStyle.Flat;
            removebtn.Font = new Font("MS Reference Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            removebtn.ForeColor = SystemColors.AppWorkspace;
            removebtn.Location = new Point(353, 114);
            removebtn.Name = "removebtn";
            removebtn.Size = new Size(115, 116);
            removebtn.TabIndex = 7;
            removebtn.Text = "Remover produto";
            removebtn.UseVisualStyleBackColor = false;
            removebtn.Click += removebtn_Click;
            // 
            // listBox1
            // 
            listBox1.BackColor = SystemColors.WindowFrame;
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(16, 16);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(298, 304);
            listBox1.TabIndex = 0;
            // 
            // tabPage4
            // 
            tabPage4.BackColor = SystemColors.WindowFrame;
            tabPage4.Controls.Add(listBox3);
            tabPage4.Controls.Add(button6);
            tabPage4.Controls.Add(label13);
            tabPage4.Controls.Add(label12);
            tabPage4.Controls.Add(label11);
            tabPage4.Controls.Add(label10);
            tabPage4.Controls.Add(label9);
            tabPage4.Controls.Add(textBox7);
            tabPage4.Controls.Add(textBox4);
            tabPage4.Controls.Add(textBox5);
            tabPage4.Controls.Add(textBox3);
            tabPage4.Controls.Add(textBox2);
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Size = new Size(709, 402);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Editar";
            // 
            // listBox3
            // 
            listBox3.BackColor = SystemColors.WindowFrame;
            listBox3.FormattingEnabled = true;
            listBox3.ItemHeight = 15;
            listBox3.Location = new Point(30, 66);
            listBox3.Name = "listBox3";
            listBox3.Size = new Size(199, 274);
            listBox3.TabIndex = 9;
            listBox3.SelectedIndexChanged += listBox3_SelectedIndexChanged;
            // 
            // button6
            // 
            button6.BackColor = Color.Gray;
            button6.FlatAppearance.BorderColor = Color.Gray;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("MS Reference Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button6.ForeColor = SystemColors.AppWorkspace;
            button6.Location = new Point(385, 295);
            button6.Name = "button6";
            button6.Size = new Size(209, 56);
            button6.TabIndex = 7;
            button6.Text = "Editar produto";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = SystemColors.GrayText;
            label13.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.White;
            label13.Location = new Point(402, 241);
            label13.Name = "label13";
            label13.Size = new Size(35, 18);
            label13.TabIndex = 8;
            label13.Text = "Cor";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = SystemColors.GrayText;
            label12.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.White;
            label12.Location = new Point(356, 201);
            label12.Name = "label12";
            label12.Size = new Size(81, 18);
            label12.TabIndex = 7;
            label12.Text = "Tamanho";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = SystemColors.GrayText;
            label11.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.White;
            label11.Location = new Point(340, 155);
            label11.Name = "label11";
            label11.Size = new Size(97, 18);
            label11.TabIndex = 6;
            label11.Text = "Fornecedor";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = SystemColors.GrayText;
            label10.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.White;
            label10.Location = new Point(290, 112);
            label10.Name = "label10";
            label10.Size = new Size(147, 18);
            label10.TabIndex = 5;
            label10.Text = "Preço do produto";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = SystemColors.GrayText;
            label9.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.White;
            label9.Location = new Point(248, 68);
            label9.Name = "label9";
            label9.Size = new Size(189, 18);
            label9.TabIndex = 4;
            label9.Text = "Referência do produto";
            // 
            // textBox7
            // 
            textBox7.BackColor = SystemColors.WindowFrame;
            textBox7.Location = new Point(458, 241);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(201, 23);
            textBox7.TabIndex = 4;
            // 
            // textBox4
            // 
            textBox4.BackColor = SystemColors.WindowFrame;
            textBox4.Location = new Point(458, 155);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(201, 23);
            textBox4.TabIndex = 3;
            // 
            // textBox5
            // 
            textBox5.BackColor = SystemColors.WindowFrame;
            textBox5.Location = new Point(458, 198);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(201, 23);
            textBox5.TabIndex = 2;
            // 
            // textBox3
            // 
            textBox3.BackColor = SystemColors.WindowFrame;
            textBox3.Location = new Point(458, 112);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(201, 23);
            textBox3.TabIndex = 1;
            // 
            // textBox2
            // 
            textBox2.BackColor = SystemColors.WindowFrame;
            textBox2.Location = new Point(458, 68);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(201, 23);
            textBox2.TabIndex = 0;
            // 
            // tabPage5
            // 
            tabPage5.BackColor = SystemColors.WindowFrame;
            tabPage5.Controls.Add(button7);
            tabPage5.Controls.Add(groupBox1);
            tabPage5.Controls.Add(label14);
            tabPage5.Controls.Add(textBox6);
            tabPage5.Location = new Point(4, 24);
            tabPage5.Name = "tabPage5";
            tabPage5.Size = new Size(709, 402);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "Procurar";
            // 
            // button7
            // 
            button7.BackColor = Color.Gray;
            button7.FlatAppearance.BorderColor = Color.Gray;
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("MS Reference Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button7.ForeColor = SystemColors.AppWorkspace;
            button7.Location = new Point(513, 46);
            button7.Name = "button7";
            button7.Size = new Size(109, 35);
            button7.TabIndex = 7;
            button7.Text = "Procurar";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label24);
            groupBox1.Controls.Add(label23);
            groupBox1.Controls.Add(label22);
            groupBox1.Controls.Add(label21);
            groupBox1.Controls.Add(label20);
            groupBox1.Controls.Add(label19);
            groupBox1.Controls.Add(label18);
            groupBox1.Controls.Add(label17);
            groupBox1.Controls.Add(label16);
            groupBox1.Controls.Add(label15);
            groupBox1.Location = new Point(35, 94);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(587, 273);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.BackColor = SystemColors.WindowFrame;
            label24.Font = new Font("Segoe UI", 15.75F);
            label24.ForeColor = SystemColors.Window;
            label24.Location = new Point(173, 181);
            label24.Name = "label24";
            label24.Size = new Size(21, 30);
            label24.TabIndex = 12;
            label24.Text = "-";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.BackColor = SystemColors.WindowFrame;
            label23.Font = new Font("Segoe UI", 15.75F);
            label23.ForeColor = SystemColors.Window;
            label23.Location = new Point(173, 151);
            label23.Name = "label23";
            label23.Size = new Size(21, 30);
            label23.TabIndex = 11;
            label23.Text = "-";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.BackColor = SystemColors.WindowFrame;
            label22.Font = new Font("Segoe UI", 15.75F);
            label22.ForeColor = SystemColors.Window;
            label22.Location = new Point(173, 121);
            label22.Name = "label22";
            label22.Size = new Size(21, 30);
            label22.TabIndex = 10;
            label22.Text = "-";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.BackColor = SystemColors.WindowFrame;
            label21.Font = new Font("Segoe UI", 15.75F);
            label21.ForeColor = SystemColors.Window;
            label21.Location = new Point(173, 90);
            label21.Name = "label21";
            label21.Size = new Size(21, 30);
            label21.TabIndex = 9;
            label21.Text = "-";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.BackColor = SystemColors.WindowFrame;
            label20.Font = new Font("Segoe UI", 15.75F);
            label20.ForeColor = SystemColors.Window;
            label20.Location = new Point(173, 60);
            label20.Name = "label20";
            label20.Size = new Size(21, 30);
            label20.TabIndex = 8;
            label20.Text = "-";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.BackColor = SystemColors.WindowFrame;
            label19.Font = new Font("Segoe UI", 15.75F);
            label19.ForeColor = SystemColors.Window;
            label19.Location = new Point(45, 181);
            label19.Name = "label19";
            label19.Size = new Size(50, 30);
            label19.TabIndex = 7;
            label19.Text = "Cor:";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.BackColor = SystemColors.WindowFrame;
            label18.Font = new Font("Segoe UI", 15.75F);
            label18.ForeColor = SystemColors.Window;
            label18.Location = new Point(45, 151);
            label18.Name = "label18";
            label18.Size = new Size(103, 30);
            label18.TabIndex = 6;
            label18.Text = "Tamanho:";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.BackColor = SystemColors.WindowFrame;
            label17.Font = new Font("Segoe UI", 15.75F);
            label17.ForeColor = SystemColors.Window;
            label17.Location = new Point(45, 121);
            label17.Name = "label17";
            label17.Size = new Size(122, 30);
            label17.TabIndex = 5;
            label17.Text = "Fornecedor:";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.BackColor = SystemColors.WindowFrame;
            label16.Font = new Font("Segoe UI", 15.75F);
            label16.ForeColor = SystemColors.Window;
            label16.Location = new Point(45, 91);
            label16.Name = "label16";
            label16.Size = new Size(70, 30);
            label16.TabIndex = 4;
            label16.Text = "Preço:";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.BackColor = SystemColors.WindowFrame;
            label15.Font = new Font("Segoe UI", 15.75F);
            label15.ForeColor = SystemColors.Window;
            label15.Location = new Point(45, 61);
            label15.Name = "label15";
            label15.Size = new Size(75, 30);
            label15.TabIndex = 3;
            label15.Text = "Nome:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = SystemColors.WindowFrame;
            label14.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.ForeColor = SystemColors.Window;
            label14.Location = new Point(133, 53);
            label14.Name = "label14";
            label14.Size = new Size(108, 21);
            label14.TabIndex = 1;
            label14.Text = "Id do produto:";
            // 
            // textBox6
            // 
            textBox6.BackColor = SystemColors.WindowFrame;
            textBox6.Location = new Point(247, 53);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(246, 23);
            textBox6.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.WindowFrame;
            ClientSize = new Size(910, 448);
            Controls.Add(tabControl1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            ForeColor = SystemColors.WindowFrame;
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tabPage3.ResumeLayout(false);
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            tabPage5.ResumeLayout(false);
            tabPage5.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private PictureBox pictureBox1;
        private Label label1;
        private Button insert;
        private Button button3;
        private Button button2;
        private Button button1;
        private Label label2;
        private Button button4;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private DataGridView dataGridView1;
        private Button button5;
        private TextBox insert_productname;
        private Label label7;
        private Label label3;
        private TextBox insert_color;
        private Label label4;
        private Label label6;
        private TextBox insert_productprice;
        private TextBox insert_size;
        private Label label5;
        private TextBox insert_fornecedor;
        private TextBox textBox1;
        private Label label8;
        private TabPage tabPage3;
        private ListBox listBox1;
        private Button removebtn;
        private TabPage tabPage4;
        private TabPage tabPage5;
        private Label label13;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private TextBox textBox7;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox3;
        private TextBox textBox2;
        private Button button6;
        private ListBox listBox3;
        private GroupBox groupBox1;
        private Label label18;
        private Label label17;
        private Label label16;
        private Label label15;
        private Label label14;
        private TextBox textBox6;
        private Label label19;
        private Label label24;
        private Label label23;
        private Label label22;
        private Label label21;
        private Label label20;
        private Button button7;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private Button button8;
    }
}
