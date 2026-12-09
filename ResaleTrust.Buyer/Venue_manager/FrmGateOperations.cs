using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ResaleTrust.Buyer.Venue_manager
{
    public partial class FrmGateOperations : Form
    {
        venue_controller controller;
        int mid;

        public FrmGateOperations(int managerId)
        {
            InitializeComponent();
            controller = new venue_controller();
            mid = managerId;

            label1.Visible = false;

            comboBox1.DataSource = controller.GetEventsForManagerVenues(mid);
            comboBox1.DisplayMember = "DisplayTitle";
            comboBox1.ValueMember = "EventID";

            if (comboBox1.SelectedValue != null)
            {
                int eid = Convert.ToInt32(comboBox1.SelectedValue);
                dataGridView1.DataSource = controller.GetGateThroughput(eid);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null || comboBox1.SelectedValue is DataRowView)
                return;

            int eid = Convert.ToInt32(comboBox1.SelectedValue);
            dataGridView1.DataSource = controller.GetGateThroughput(eid);
            label1.Visible = false;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        // Validate & Check In
        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Select an event first");
                return;
            }

            if (textBox1.Text == "" || textBox2.Text == "")
            {
                MessageBox.Show("Gate number and barcode cannot be empty");
                return;
            }

            int eid = Convert.ToInt32(comboBox1.SelectedValue);
            string gate = textBox1.Text;
            string barcode = textBox2.Text;

            DataTable dt = controller.GetTicketByBarcode(barcode);
            if (dt == null || dt.Rows.Count == 0)
            {
                label1.Text = "Invalid barcode";
                label1.ForeColor = Color.Red;
                label1.Visible = true;
                MessageBox.Show("Invalid barcode");
                return;
            }

            DataRow row = dt.Rows[0];
            if (Convert.ToInt32(row["EventID"]) != eid)
            {
                label1.Text = "Wrong event";
                label1.ForeColor = Color.Red;
                label1.Visible = true;
                MessageBox.Show("Ticket belongs to another event");
                return;
            }

            if (row["EventStatus"].ToString() == "Cancelled")
            {
                label1.Text = "Event cancelled";
                label1.ForeColor = Color.Red;
                label1.Visible = true;
                MessageBox.Show("This event is cancelled");
                return;
            }

            if (row["CheckInID"] != DBNull.Value)
            {
                label1.Text = "Already scanned at Gate " + row["CheckedInGate"].ToString();
                label1.ForeColor = Color.Red;
                label1.Visible = true;
                MessageBox.Show("Ticket already scanned");
                return;
            }

            int tid = Convert.ToInt32(row["TicketID"]);
            if (controller.InsertCheckIn(tid, gate, mid) == 0)
            {
                label1.Text = "Check-in failed";
                label1.ForeColor = Color.Red;
                label1.Visible = true;
                MessageBox.Show("Check-in failed");
                return;
            }
            else
            {
                label1.Text = "Valid - Checked in: " + row["OwnerName"].ToString();
                label1.ForeColor = Color.Green;
                label1.Visible = true;
                MessageBox.Show("Check-in successful");
                textBox2.Text = "";
                dataGridView1.DataSource = controller.GetGateThroughput(eid);
            }
        }

        // Refresh Stats
        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
                return;

            int eid = Convert.ToInt32(comboBox1.SelectedValue);
            dataGridView1.DataSource = controller.GetGateThroughput(eid);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)//combobox
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {//textbox1

        }

        private void label4_Click(object sender, EventArgs e)
        {//textbox1

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}