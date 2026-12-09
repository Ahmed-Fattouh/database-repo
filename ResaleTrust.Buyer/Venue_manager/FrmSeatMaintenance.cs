using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ResaleTrust.Buyer.Venue_manager
{
    public partial class FrmSeatMaintenance : Form
    {
        venue_controller controller;
        int mid;

        public FrmSeatMaintenance(int managerId)
        {
            InitializeComponent();
            controller = new venue_controller();
            mid = managerId;

            comboBox1.DataSource = controller.GetVenuesByManager(mid);
            comboBox1.DisplayMember = "Name";
            comboBox1.ValueMember = "VenueID";

            if (comboBox1.SelectedValue != null)
            {
                int vid = Convert.ToInt32(comboBox1.SelectedValue);
                dataGridView1.DataSource = controller.GetSeatsByVenue(vid);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null || comboBox1.SelectedValue is DataRowView)
                return;

            int vid = Convert.ToInt32(comboBox1.SelectedValue);
            dataGridView1.DataSource = controller.GetSeatsByVenue(vid);
            textBox1.Text = "";
        }

        // Mark Damaged (IsOperational = false / 0)
        private void button1_Click(object sender, EventArgs e)
        {
            int sid = 0;

            if (textBox1.Text != "")
            {
                if (!int.TryParse(textBox1.Text, out sid) || sid <= 0)
                {
                    MessageBox.Show("Seat ID must be a positive integer");
                    return;
                }
            }
            else if (dataGridView1.CurrentRow != null)
            {
                sid = Convert.ToInt32(dataGridView1.CurrentRow.Cells["SeatID"].Value);
            }
            else
            {
                MessageBox.Show("Select a seat first or enter a Seat ID");
                return;
            }

            DataTable dt = (DataTable)dataGridView1.DataSource;
            DataRow[] rows = dt.Select("SeatID = " + sid);
            if (rows.Length == 0)
            {
                MessageBox.Show("Seat ID not found in this venue");
                return;
            }

            bool isOperational = Convert.ToBoolean(rows[0]["IsOperational"]);
            if (!isOperational)
            {
                MessageBox.Show("Seat is already marked as damaged");
                return;
            }

            if (controller.UpdateSeatOperationalStatus(sid, false) == 0)
            {
                MessageBox.Show("Update failed");
                return;
            }
            else
            {
                MessageBox.Show("Seat marked as damaged");
                textBox1.Text = "";
                int vid = Convert.ToInt32(comboBox1.SelectedValue);
                dataGridView1.DataSource = controller.GetSeatsByVenue(vid);
            }
        }

        // Mark Operational (IsOperational = true / 1)
        private void button2_Click(object sender, EventArgs e)
        {
            int sid = 0;

            if (textBox1.Text != "")
            {
                if (!int.TryParse(textBox1.Text, out sid) || sid <= 0)
                {
                    MessageBox.Show("Seat ID must be a positive integer");
                    return;
                }
            }
            else if (dataGridView1.CurrentRow != null)
            {
                sid = Convert.ToInt32(dataGridView1.CurrentRow.Cells["SeatID"].Value);
            }
            else
            {
                MessageBox.Show("Select a seat first or enter a Seat ID");
                return;
            }

            DataTable dt = (DataTable)dataGridView1.DataSource;
            DataRow[] rows = dt.Select("SeatID = " + sid);
            if (rows.Length == 0)
            {
                MessageBox.Show("Seat ID not found in this venue");
                return;
            }

            bool isOperational = Convert.ToBoolean(rows[0]["IsOperational"]);
            if (isOperational)
            {
                MessageBox.Show("Seat is already operational");
                return;
            }

            if (controller.UpdateSeatOperationalStatus(sid, true) == 0)
            {
                MessageBox.Show("Update failed");
                return;
            }
            else
            {
                MessageBox.Show("Seat marked as operational");
                textBox1.Text = "";
                int vid = Convert.ToInt32(comboBox1.SelectedValue);
                dataGridView1.DataSource = controller.GetSeatsByVenue(vid);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}