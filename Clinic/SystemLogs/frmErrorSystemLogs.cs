using ClinicBusinessLayer;
using System;
using System.Data;
using System.Windows.Forms;

namespace Clinic.SystemLogs
{
    /// <summary>
    /// Form to display and manage error system logs.
    /// </summary>
    public partial class frmErrorSystemLogs : Form
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="frmErrorSystemLogs"/> class.
        /// </summary>
        public frmErrorSystemLogs()
        {
            InitializeComponent();
        }

        // Loads all error system logs and initializes the grid and filters.
        private void _LoadErrorSystemLogs()
        {
            _LoadCbFilterItems();
            dGVErrorSystemLogs.DataSource = clsErrorSystemLog.GetAllErrorSystemLogs();
            _UpdateCountLogs();
            _FormatActivityLogsGrid();
        }

        // Loads all available filter options into the combo box and sets the default selection.
        private void _LoadCbFilterItems()
        {
            cbFilter.Items.Clear();
            cbFilter.Items.Add("None");
            cbFilter.Items.Add("Log ID");
            cbFilter.Items.Add("User ID");
            cbFilter.Items.Add("Class Name");
            cbFilter.Items.Add("Method Name");
            cbFilter.Items.Add("Error Message");
            cbFilter.Items.Add("Error Type");

            // Default selection
            cbFilter.SelectedItem = "None";
        }

        // Applies the selected filter to the error system logs grid.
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
                case "Class Name":
                    filterColumn = "ClassName";
                    break;
                case "Method Name":
                    filterColumn = "MethodName";
                    break;
                case "Error Message":
                    filterColumn = "ErrorMessage";
                    break;
                case "Error Type":
                    filterColumn = "ErrorType";
                    break;
                default:
                    filterColumn = "None";
                    break;
            }

            if (string.IsNullOrWhiteSpace(txtFilterValue.Text) || filterColumn == "None")
            {
                ((DataTable)dGVErrorSystemLogs.DataSource).DefaultView.RowFilter = "";
                _UpdateCountLogs();
                return;
            }

            if (!((DataTable)dGVErrorSystemLogs.DataSource).Columns.Contains(filterColumn))
                return;

            if (filterColumn == "LogID" || filterColumn == "UserID")
            {
                ((DataTable)dGVErrorSystemLogs.DataSource).DefaultView.RowFilter =
                    string.Format("[{0}] = {1}", filterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                ((DataTable)dGVErrorSystemLogs.DataSource).DefaultView.RowFilter =
                    string.Format("[{0}] LIKE '{1}%'", filterColumn, txtFilterValue.Text.Trim());
            }

            _UpdateCountLogs();
        }

        // Configures the filter input visibility and KeyPress event based on the selected filter.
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

        // Formats the DataGridView columns for error logs display.
        private void _FormatActivityLogsGrid()
        {
            dGVErrorSystemLogs.Columns[0].HeaderText = "Log ID";
            dGVErrorSystemLogs.Columns[0].Width = 50;

            dGVErrorSystemLogs.Columns[1].HeaderText = "Date Time";
            dGVErrorSystemLogs.Columns[1].Width = 100;

            dGVErrorSystemLogs.Columns[2].HeaderText = "UserID";
            dGVErrorSystemLogs.Columns[2].Width = 50;

            dGVErrorSystemLogs.Columns[3].HeaderText = "Class Name";
            dGVErrorSystemLogs.Columns[3].Width = 80;

            dGVErrorSystemLogs.Columns[4].HeaderText = "Method Name";
            dGVErrorSystemLogs.Columns[4].Width = 80;

            dGVErrorSystemLogs.Columns[5].HeaderText = "Error Message";
            dGVErrorSystemLogs.Columns[5].Width = 300;

            dGVErrorSystemLogs.Columns[6].HeaderText = "Error Type";
            dGVErrorSystemLogs.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dGVErrorSystemLogs.AllowUserToAddRows = false;
        }

        // Updates the label showing the total count of error logs displayed.
        private void _UpdateCountLogs()
        {
            lblCountErrorSLogs.Text =
                $"All Error System Logs : # {((DataTable)dGVErrorSystemLogs.DataSource).DefaultView.Count}";
        }

        // Handles key press events to allow only digits for Log ID and User ID filters.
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

        // Handles the form load event to initialize error logs display.
        private void frmErrorSystemLogs_Load(object sender, EventArgs e)
        {
            _LoadErrorSystemLogs();
        }
    }
}
