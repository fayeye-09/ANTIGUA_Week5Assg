namespace ANTIGUA_Week5Assg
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
            dateTimePicker1 = new DateTimePicker();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            dateTimePicker2 = new DateTimePicker();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            groupBox1 = new GroupBox();
            dataGridView1 = new DataGridView();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            buttonAddColumn = new Button();
            buttonAddRow = new Button();
            tabPage2 = new TabPage();
            buttonAddColumn2 = new Button();
            buttonAddRow2 = new Button();
            dataGridView2 = new DataGridView();
            label7 = new Label();
            label8 = new Label();
            groupBox2 = new GroupBox();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            button2 = new Button();
            dateTimePicker3 = new DateTimePicker();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            dateTimePicker4 = new DateTimePicker();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarFont = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dateTimePicker1.CalendarForeColor = Color.White;
            dateTimePicker1.CalendarMonthBackground = SystemColors.Info;
            dateTimePicker1.Location = new Point(560, 40);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(513, 27);
            dateTimePicker1.TabIndex = 0;
            dateTimePicker1.Value = new DateTime(2026, 2, 20, 20, 19, 25, 0);
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(26, 38);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(485, 65);
            textBox1.TabIndex = 1;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox2.Location = new Point(25, 150);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(486, 63);
            textBox2.TabIndex = 2;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.CalendarFont = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dateTimePicker2.Location = new Point(560, 120);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(513, 27);
            dateTimePicker2.TabIndex = 3;
            dateTimePicker2.ValueChanged += dateTimePicker2_ValueChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.IndianRed;
            button1.Font = new Font("Lucida Bright", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(848, 174);
            button1.Name = "button1";
            button1.Size = new Size(225, 39);
            button1.TabIndex = 4;
            button1.Text = "Add Reservation";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(26, 15);
            label1.Name = "label1";
            label1.Size = new Size(92, 20);
            label1.TabIndex = 5;
            label1.Text = "Guest Name";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(26, 127);
            label2.Name = "label2";
            label2.Size = new Size(110, 20);
            label2.TabIndex = 6;
            label2.Text = "Room Number";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(560, 15);
            label3.Name = "label3";
            label3.Size = new Size(104, 20);
            label3.TabIndex = 7;
            label3.Text = "Check-in Date";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(560, 97);
            label4.Name = "label4";
            label4.Size = new Size(114, 20);
            label4.TabIndex = 8;
            label4.Text = "Check-out Date";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.Font = new Font("Book Antiqua", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(15, 3);
            label5.Name = "label5";
            label5.Size = new Size(1100, 65);
            label5.TabIndex = 10;
            label5.Text = "Hotel Reservation";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Bell MT", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(15, 320);
            label6.Name = "label6";
            label6.Size = new Size(239, 21);
            label6.TabIndex = 11;
            label6.Text = "Hotel Reservation Information";
            label6.Click += label6_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(dateTimePicker2);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(dateTimePicker1);
            groupBox1.Location = new Point(15, 71);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1100, 234);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToOrderColumns = true;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(15, 344);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1100, 369);
            dataGridView1.TabIndex = 13;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(4, 4);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1141, 789);
            tabControl1.TabIndex = 14;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.AntiqueWhite;
            tabPage1.Controls.Add(buttonAddColumn);
            tabPage1.Controls.Add(buttonAddRow);
            tabPage1.Controls.Add(dataGridView1);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(label6);
            tabPage1.Controls.Add(groupBox1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1133, 756);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "DataTable";
            tabPage1.Click += tabPage1_Click;
            // 
            // buttonAddColumn
            // 
            buttonAddColumn.Font = new Font("Lucida Bright", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            buttonAddColumn.Location = new Point(977, 721);
            buttonAddColumn.Name = "buttonAddColumn";
            buttonAddColumn.Size = new Size(138, 29);
            buttonAddColumn.TabIndex = 15;
            buttonAddColumn.Text = "Add Column";
            buttonAddColumn.UseVisualStyleBackColor = true;
            buttonAddColumn.Click += buttonAddColumn_Click;
            // 
            // buttonAddRow
            // 
            buttonAddRow.Font = new Font("Lucida Bright", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            buttonAddRow.Location = new Point(877, 721);
            buttonAddRow.Name = "buttonAddRow";
            buttonAddRow.Size = new Size(94, 29);
            buttonAddRow.TabIndex = 14;
            buttonAddRow.Text = "Add Row";
            buttonAddRow.UseVisualStyleBackColor = true;
            buttonAddRow.Click += buttonAddRow_Click;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.AntiqueWhite;
            tabPage2.Controls.Add(buttonAddColumn2);
            tabPage2.Controls.Add(buttonAddRow2);
            tabPage2.Controls.Add(dataGridView2);
            tabPage2.Controls.Add(label7);
            tabPage2.Controls.Add(label8);
            tabPage2.Controls.Add(groupBox2);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1133, 756);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "List";
            tabPage2.Click += tabPage2_Click;
            // 
            // buttonAddColumn2
            // 
            buttonAddColumn2.Font = new Font("Lucida Bright", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            buttonAddColumn2.Location = new Point(977, 721);
            buttonAddColumn2.Name = "buttonAddColumn2";
            buttonAddColumn2.Size = new Size(138, 29);
            buttonAddColumn2.TabIndex = 19;
            buttonAddColumn2.Text = "Add Column";
            buttonAddColumn2.UseVisualStyleBackColor = true;
            buttonAddColumn2.Click += buttonAddColumn2_Click;
            // 
            // buttonAddRow2
            // 
            buttonAddRow2.Font = new Font("Lucida Bright", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            buttonAddRow2.Location = new Point(877, 721);
            buttonAddRow2.Name = "buttonAddRow2";
            buttonAddRow2.Size = new Size(94, 29);
            buttonAddRow2.TabIndex = 18;
            buttonAddRow2.Text = "Add Row";
            buttonAddRow2.UseVisualStyleBackColor = true;
            buttonAddRow2.Click += buttonAddRow2_Click;
            // 
            // dataGridView2
            // 
            dataGridView2.AllowUserToOrderColumns = true;
            dataGridView2.AllowUserToResizeColumns = false;
            dataGridView2.AllowUserToResizeRows = false;
            dataGridView2.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(15, 344);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(1100, 369);
            dataGridView2.TabIndex = 17;
            dataGridView2.CellContentClick += dataGridView2_CellContentClick;
            // 
            // label7
            // 
            label7.Font = new Font("Book Antiqua", 25.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.Location = new Point(15, 3);
            label7.Name = "label7";
            label7.Size = new Size(1100, 65);
            label7.TabIndex = 14;
            label7.Text = "Hotel Reservation";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            label7.Click += label7_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Bell MT", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(15, 320);
            label8.Name = "label8";
            label8.Size = new Size(239, 21);
            label8.TabIndex = 15;
            label8.Text = "Hotel Reservation Information";
            label8.Click += label8_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(dateTimePicker3);
            groupBox2.Controls.Add(textBox3);
            groupBox2.Controls.Add(textBox4);
            groupBox2.Controls.Add(dateTimePicker4);
            groupBox2.Location = new Point(15, 71);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1100, 234);
            groupBox2.TabIndex = 16;
            groupBox2.TabStop = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(560, 97);
            label9.Name = "label9";
            label9.Size = new Size(114, 20);
            label9.TabIndex = 8;
            label9.Text = "Check-out Date";
            label9.Click += label9_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(560, 15);
            label10.Name = "label10";
            label10.Size = new Size(104, 20);
            label10.TabIndex = 7;
            label10.Text = "Check-in Date";
            label10.Click += label10_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(26, 127);
            label11.Name = "label11";
            label11.Size = new Size(110, 20);
            label11.TabIndex = 6;
            label11.Text = "Room Number";
            label11.Click += label11_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(26, 15);
            label12.Name = "label12";
            label12.Size = new Size(92, 20);
            label12.TabIndex = 5;
            label12.Text = "Guest Name";
            label12.Click += label12_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.IndianRed;
            button2.Font = new Font("Lucida Bright", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = SystemColors.ButtonHighlight;
            button2.Location = new Point(848, 174);
            button2.Name = "button2";
            button2.Size = new Size(225, 39);
            button2.TabIndex = 4;
            button2.Text = "Add Reservation";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // dateTimePicker3
            // 
            dateTimePicker3.CalendarFont = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dateTimePicker3.Location = new Point(560, 120);
            dateTimePicker3.Name = "dateTimePicker3";
            dateTimePicker3.Size = new Size(513, 27);
            dateTimePicker3.TabIndex = 3;
            dateTimePicker3.ValueChanged += dateTimePicker3_ValueChanged;
            // 
            // textBox3
            // 
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox3.Location = new Point(25, 150);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(486, 63);
            textBox3.TabIndex = 2;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // textBox4
            // 
            textBox4.BackColor = Color.White;
            textBox4.BorderStyle = BorderStyle.None;
            textBox4.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox4.Location = new Point(26, 38);
            textBox4.Multiline = true;
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(485, 65);
            textBox4.TabIndex = 1;
            textBox4.TextChanged += textBox4_TextChanged;
            // 
            // dateTimePicker4
            // 
            dateTimePicker4.CalendarFont = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dateTimePicker4.CalendarForeColor = Color.White;
            dateTimePicker4.CalendarMonthBackground = SystemColors.Info;
            dateTimePicker4.Location = new Point(560, 40);
            dateTimePicker4.Name = "dateTimePicker4";
            dateTimePicker4.Size = new Size(513, 27);
            dateTimePicker4.TabIndex = 0;
            dateTimePicker4.Value = new DateTime(2026, 2, 20, 20, 19, 25, 0);
            dateTimePicker4.ValueChanged += dateTimePicker4_ValueChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(1147, 797);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Hotel Reservation System";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DateTimePicker dateTimePicker1;
        private TextBox textBox1;
        private TextBox textBox2;
        private DateTimePicker dateTimePicker2;
        private Button button1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private GroupBox groupBox1;
        private DataGridView dataGridView1;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private DataGridView dataGridView2;
        private Label label7;
        private Label label8;
        private GroupBox groupBox2;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private Button button2;
        private DateTimePicker dateTimePicker3;
        private TextBox textBox3;
        private TextBox textBox4;
        private DateTimePicker dateTimePicker4;
        private Button buttonAddColumn;
        private Button buttonAddRow;
        private Button buttonAddColumn2;
        private Button buttonAddRow2;
    }
}
