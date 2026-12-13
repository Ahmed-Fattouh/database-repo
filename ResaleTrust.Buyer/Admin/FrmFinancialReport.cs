using System.Data;
using System.Globalization;

namespace ResaleTrust.Buyer.Admin
{
    public partial class FrmFinancialReport : Form
    {
        AdminController controllerObj;

        public FrmFinancialReport()
        {
            InitializeComponent();
            controllerObj = new AdminController();

            dgvSummary.DataSource = controllerObj.GetOrderSummary();
            dgvRevenue.DataSource = controllerObj.GetRevenueByEvent();
        }

        private void ExportTable(DataTable? dt)
        {
            if (dt == null)
            {
                MessageBox.Show("Nothing to export");
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "CSV file|*.csv";
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            StreamWriter writer = new StreamWriter(dialog.FileName);

            string header = "";
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                if (i > 0)
                    header += ",";
                header += dt.Columns[i].ColumnName;
            }
            writer.WriteLine(header);

            foreach (DataRow row in dt.Rows)
            {
                string line = "";
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    if (i > 0)
                        line += ",";
                    string value = Convert.ToString(row[i], CultureInfo.InvariantCulture) ?? "";
                    line += "\"" + value.Replace("\"", "\"\"") + "\"";
                }
                writer.WriteLine(line);
            }

            writer.Close();
            MessageBox.Show("File saved");
        }

        private void btnExportSummary_Click(object? sender, EventArgs e)
        {
            ExportTable(dgvSummary.DataSource as DataTable);
        }

        private void btnExportRevenue_Click(object? sender, EventArgs e)
        {
            ExportTable(dgvRevenue.DataSource as DataTable);
        }
    }
}
