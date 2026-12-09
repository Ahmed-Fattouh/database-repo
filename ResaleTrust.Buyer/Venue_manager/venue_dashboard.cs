using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
//using DBapplication;

namespace ResaleTrust.Buyer.Venue_manager
{
    public partial class venue_dashboard : Form
    {
        venue_controller controller;
        int mid;

        public venue_dashboard(int managerId)
        {
            InitializeComponent();
            controller = new venue_controller();
            mid = managerId;
            dataGridView1.DataSource = controller.GetVenuesByManager(managerId);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
           FrmConfigureVenue f = new FrmConfigureVenue(mid);
           f.ShowDialog();
            dataGridView1.DataSource = controller.GetVenuesByManager(mid);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FrmSeatMaintenance f = new FrmSeatMaintenance(mid);
           f.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FrmGateOperations f = new FrmGateOperations(mid);
           f.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controller.GetVenuesByManager(mid);
        }
    }
}