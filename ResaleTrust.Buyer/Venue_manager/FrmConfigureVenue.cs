using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ResaleTrust.Buyer.Venue_manager
{
    public partial class FrmConfigureVenue : Form
    {
        venue_controller controller;
        int mid;
        int vid = 0;

        public FrmConfigureVenue(int managerId)
        {
            InitializeComponent();
            controller = new venue_controller();
            mid = managerId;
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "")
            {
                MessageBox.Show("All venue fields must be filled");
                return;
            }

            int a, b;
            if (!int.TryParse(textBox3.Text, out a) || a <= 0 || !int.TryParse(textBox4.Text, out b) || b <= 0)
            {
                MessageBox.Show("Capacity and gate count must be positive integers");
                return;
            }

            string name = textBox1.Text;
            string address = textBox2.Text;
            int cap = Convert.ToInt32(textBox3.Text);
            int gates = Convert.ToInt32(textBox4.Text);

            vid = controller.CreateVenue(name, address, cap, gates, mid);
            if (vid == 0)
            {
                MessageBox.Show("Venue creation failed");
                return;
            }
            else
            {
                MessageBox.Show("Venue added");
                button1.Enabled = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (vid == 0)
            {
                MessageBox.Show("Save the venue first");
                return;
            }

            if (textBox5.Text == "" || textBox7.Text == "" || textBox8.Text == "" || textBox9.Text == "")
            {
                MessageBox.Show("Only floor level can be empty");
                return;
            }

            int r, s;
            if (!int.TryParse(textBox8.Text, out r) || r <= 0 || !int.TryParse(textBox9.Text, out s) || s <= 0)
            {
                MessageBox.Show("Rows and seats per row must be positive integers");
                return;
            }

            string section = textBox5.Text;
            string floor = textBox6.Text;
            string gate = textBox7.Text;
            int rows = Convert.ToInt32(textBox8.Text);
            int seatsPerRow = Convert.ToInt32(textBox9.Text);

            if (controller.BulkAddSeats(vid, section, floor, gate, rows, seatsPerRow) == 0)
            {
                MessageBox.Show("Adding seats failed");
                return;
            }
            else
            {
                MessageBox.Show("Seats added");
                dataGridView1.DataSource = controller.GetSeatsByVenue(vid);
            }
        }
    }
}