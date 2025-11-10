using ClinicBusinessLayer;
using System;
using System.Data;
using System.Windows.Forms;

namespace Clinic.SystemLogs
{
    /// <summary>
    /// Form to display and manage activity system logs.
    /// </summary>
    public partial class frmActivitySystemLogs : Form
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="frmActivitySystemLogs"/> class.
        /// </summary>
        public frmActivitySystemLogs()
        {
            InitializeComponent();
        }

        // Loads all available filter options into the combo box and sets the default selection.
        private void _LoadCbFilterItems()
        {
            cbFilter.Items.Clear();
            cbFilter.Items.Add("None");
            cbFilter.Items.Add("Log ID");
            cbFilter.Items.Add("User ID");
            cbFilter.Items.Add("Operation Type");

            // Default selection
            cbFilter.SelectedItem = "None";
        }

        // Applies the selected filter to the activity system logs grid.
        private void _ApplyLogsFilter()
        {
            string filterColumn = "";

            switch (cbFilter.Text)
            {
                case "Log ID":
                    filterColumn = "LogID";
                    break;
                case "User ID":
                    filterColumn = "UserID";
                    break;
                case "Operation Type":
                    filterColumn = "OperationType";
                    break;
                default:
                    filterColumn = "None";
                    break;
            }

            if (string.IsNullOrWhiteSpace(txtFilterValue.Text) || filterColumn == "None")
            {
                ((DataTable)dGVActivitySystemLogs.DataSource).DefaultView.RowFilter = "";
                _UpdateCountLogs();
                return;
            }

            if (!((DataTable)dGVActivitySystemLogs.DataSource).Columns.Contains(filterColumn))
                return;

            if (filterColumn == "LogID" || filterColumn == "UserID")
            {
                ((DataTable)dGVActivitySystemLogs.DataSource).DefaultView.RowFilter =
                    string.Format("[{0}] = {1}", filterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                ((DataTable)dGVActivitySystemLogs.DataSource).DefaultView.RowFilter =
                    string.Format("[{0}] LIKE '{1}%'", filterColumn, txtFilterValue.Text.Trim());
            }

            _UpdateCountLogs();
        }

        // Configures the filter input visibility and event handling based on the selected filter.
        private void _ConfigureFilterInput()
        {
            if (cbFilter.Text == "None")
            {
                txtFilterValue.Visible = false;
                txtFilterValue.Text = "";
                return;
            }

            txtFilterValue.Visible = true;
            txtFilterValue.Text = "";

            txtFilterValue.KeyPress -= txtFilterValue_KeyPress;
            txtFilterValue.KeyPress += txtFilterValue_KeyPress;
        }

        // Formats the DataGridView columns for activity logs display.
        private void _FormatActivityLogsGrid()
        {
            dGVActivitySystemLogs.Columns[0].HeaderText = "Log ID";
            dGVActivitySystemLogs.Columns[0].Width = 100;

            dGVActivitySystemLogs.Columns[1].HeaderText = "User ID";
            dGVActivitySystemLogs.Columns[1].Width = 100;

            dGVActivitySystemLogs.Columns[2].HeaderText = "Operation Type";
            dGVActivitySystemLogs.Columns[2].Width = 150;

            dGVActivitySystemLogs.Columns[3].HeaderText = "Date Time";
            dGVActivitySystemLogs.Columns[3].Width = 120;

            dGVActivitySystemLogs.Columns[4].HeaderText = "Details";
            dGVActivitySystemLogs.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dGVActivitySystemLogs.AllowUserToAddRows = false;
        }

        // Updates the label showing the total count of logs displayed.
        private void _UpdateCountLogs()
        {
            lblCountActivitySLogs.Text =
                $"All Activity System Logs : # {((DataTable)dGVActivitySystemLogs.DataSource).DefaultView.Count}";
        }

        // Loads activity system logs into the DataGridView and applies formatting.
        private void _LoadActivitySystemLogs()
        {
            _LoadCbFilterItems();
            dGVActivitySystemLogs.DataSource = clsActivitySystemLog.GetAllActivitySystemLogs();
            _UpdateCountLogs();
            _FormatActivityLogsGrid();
        }

        // Handles the form load event to initialize activity logs display.
        private void frmActivitySystemLogs_Load(object sender, EventArgs e)
        {
            _LoadActivitySystemLogs();
        }

        // Handles key press events for the filter input to allow only digits for Log ID and User ID filters.
        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            string selectedFilter = cbFilter.Text;

            if (selectedFilter == "Log ID" || selectedFilter == "User ID")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            }
        }

        // Handles text changes in the filter input to apply the current filter.
        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _ApplyLogsFilter();
        }

        // Handles filter selection changes to configure the input box accordingly.
        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            _ConfigureFilterInput();
        }
    }
}
