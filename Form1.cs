using System.Data;

namespace ANTIGUA_Week5Assg
{
    public partial class Form1 : Form
    {
        DataTable dt = new DataTable();

        List<Reservation> reservations = new List<Reservation>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dt.Columns.Add("Guest Name");
            dt.Columns.Add("Room Number");
            dt.Columns.Add("Check-in Date");
            dt.Columns.Add("Check-out Date");
            dt.Columns.Add("Total Cost");

            dataGridView1.DataSource = dt;

            dataGridView2.Columns.Add("GuestName", "Guest Name");
            dataGridView2.Columns.Add("RoomNumber", "Room Number");
            dataGridView2.Columns.Add("CheckInDate", "Check-in Date");
            dataGridView2.Columns.Add("CheckOutDate", "Check-out Date");
            dataGridView2.Columns.Add("TotalCost", "Total Cost");

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.RowHeadersVisible = false;

            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.RowHeadersVisible = false;
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string guestName = textBox1.Text;
            string roomNumber = textBox2.Text;

            DateTime checkIn = dateTimePicker1.Value;
            DateTime checkOut = dateTimePicker2.Value;

            int days = (checkOut - checkIn).Days;

            if (days <= 0)
            {
                MessageBox.Show("Check-out must be after Check-in.");
                return;
            }

            double ratePerNight = 1000;
            double totalCost = days * ratePerNight;

            dt.Rows.Add(
                guestName,
                roomNumber,
                checkIn.ToShortDateString(),
                checkOut.ToShortDateString(),
                "Php " + totalCost.ToString("N2")
            );

            textBox1.Clear();
            textBox2.Clear();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.RowHeadersVisible = false;
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker4_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker3_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string guestName = textBox4.Text;
            string roomNumber = textBox3.Text;

            DateTime checkIn = dateTimePicker4.Value;
            DateTime checkOut = dateTimePicker3.Value;

            int days = (checkOut - checkIn).Days;

            if (days <= 0)
            {
                MessageBox.Show("Check-out must be after Check-in.");
                return;
            }

            double ratePerNight = 1000;
            double totalCost = days * ratePerNight;

            Reservation res = new Reservation()
            {
                GuestName = guestName,
                RoomNumber = roomNumber,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                TotalCost = totalCost
            };

            reservations.Add(res);

            dataGridView2.Rows.Add(
                res.GuestName,
                res.RoomNumber,
                res.CheckInDate.ToShortDateString(),
                res.CheckOutDate.ToShortDateString(),
                "Php " + res.TotalCost.ToString("N2")
            );

            textBox4.Clear();
            textBox3.Clear();

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.Dock = DockStyle.Fill;
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.RowHeadersVisible = false;
        }

        private void buttonAddRow_Click(object sender, EventArgs e)
        {
            if (dt.Columns.Count == 0)
            {
                MessageBox.Show("No columns available.");
                return;
            }

            DataRow newRow = dt.NewRow();

            // Optional default values
            foreach (DataColumn column in dt.Columns)
            {
                newRow[column.ColumnName] = "";
            }

            dt.Rows.Add(newRow);
        }

        private void buttonAddColumn_Click(object sender, EventArgs e)
        {
            string columnName = "New Column " + (dt.Columns.Count + 1);

            // Prevent duplicate column names
            if (!dt.Columns.Contains(columnName))
            {
                dt.Columns.Add(columnName);
            }
            else
            {
                MessageBox.Show("Column already exists.");
            }

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void buttonAddRow2_Click(object sender, EventArgs e)
        {
            if (dt.Columns.Count == 0)
            {
                MessageBox.Show("No columns available.");
                return;
            }

            DataRow newRow = dt.NewRow();

            // Optional default values
            foreach (DataColumn column in dt.Columns)
            {
                newRow[column.ColumnName] = "";
            }

            dt.Rows.Add(newRow);
        }

        private void buttonAddColumn2_Click(object sender, EventArgs e)
        {
            string columnName = "New Column " + (dt.Columns.Count + 1);

            // Prevent duplicate column names
            if (!dt.Columns.Contains(columnName))
            {
                dt.Columns.Add(columnName);
            }
            else
            {
                MessageBox.Show("Column already exists.");
            }

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
    public class Reservation
    {
        public string GuestName { get; set; }
        public string RoomNumber { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public double TotalCost { get; set; }
    }
}
