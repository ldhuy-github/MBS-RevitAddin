using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MBS;
using MBS.ui;
using Autodesk.Revit.DB;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Autodesk.Revit.UI;
using System.Reflection;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MBS.ui
{

    public partial class Mainform : System.Windows.Forms.Form
    {
        private static List<AvailableModule> _fetchedData; // Make _fetchedData static to persist across instances
        private Document _doc;
        private ExternalCommandData _commandData; // Store the ExternalCommandData
        private string _creationGuid; // Store the CreationGUID

        public Mainform(ExternalCommandData commandData)
        {
            InitializeComponent();
            _commandData = commandData; // Store the ExternalCommandData
            _doc = commandData.Application.ActiveUIDocument.Document;
            _creationGuid = _doc.CreationGUID.ToString(); // Get and store the CreationGUID
            LoadInitialData();

            // Initialize project info table
            InitializeNewProjectInfoTable();
            InitializeEndProjectInfoTable();

            // Handle the CellValueChanged and CurrentCellDirtyStateChanged events
            availableModuleTable.CellValueChanged += AvailableModuleTable_CellValueChanged;
            availableModuleTable.CurrentCellDirtyStateChanged += AvailableModuleTable_CurrentCellDirtyStateChanged;

            // Populate moduleQuantity DataGridView with RevitLinkType data
            ModuleHelper.PopulateModuleQuantity(moduleQuantity, _doc);



            // Check and update the check cells
            ModuleHelper.CheckAndUpdateCells(moduleQuantity);
        }

        private void LoadInitialData()
        {
            if (_fetchedData != null)
            {
                LoadDataIntoGrid(_fetchedData);

            }
            else
            {
                SelectedDataStore.LoadSelectedModules(availableModuleTable, moduleQuantity);
            }
        }

        private void LoadDataIntoGrid(List<AvailableModule> data)
        {
            if (data == null) return;

            // Clear existing rows 
            availableModuleTable.Rows.Clear();

            // Map data to DataGridView rows 
            foreach (var item in data)
            {
                availableModuleTable.Rows.Add(
                    item.module_id,
                    item.module_type_id,
                    item.production_year.ToString("yyyy-MM-dd"),
                    item.production_date.ToString("yyyy-MM-dd"),
                    item.status,
                    item.location_id,
                    item.last_update.ToString("yyyy-MM-dd HH:mm:ss"),
                    item.last_updated_by,
                    item.installation_date?.ToString("yyyy-MM-dd"),
                    item.disassembly_date?.ToString("yyyy-MM-dd"),
                    item.use_period?.ToString("yyyy-MM-dd"),
                    item.carbon_credits,
                    item.carbon_loads,
                    false // Assuming 'Select' is a checkbox column, initialize it to false
                );
            }

            // Restore selected modules 
            SelectedDataStore.LoadSelectedModules(availableModuleTable, moduleQuantity);
        }

        #region Refresh data function and trigger event
        private async void LoadData()
        {
            try
            {
                progressBar1.Visible = true; // Show the ProgressBar
                APIMethod apiMethod = new APIMethod();
                _fetchedData = await apiMethod.GetAvailableModuleAsync();
                LoadDataIntoGrid(_fetchedData);
            }
            catch
            {
                MessageBox.Show("Error fetching data", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                progressBar1.Visible = false; // Hide the ProgressBar
            }
        }
        private void refreshButton_Click(object sender, EventArgs e)
        {
            LoadData();
        }
        #endregion

        private void AvailableModuleTable_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (availableModuleTable.IsCurrentCellDirty)
            {
                availableModuleTable.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void AvailableModuleTable_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == availableModuleTable.Columns["select"].Index)
            {
                ModuleHelper.UpdateModuleTypeCount(availableModuleTable, moduleQuantity);
                ModuleHelper.UpdateCarbonCreditsAndLoads(availableModuleTable, projectInfoTable);
                applyButton.Enabled = true; // Enable the Apply button on change

                // Check and update the check cells
                ModuleHelper.CheckAndUpdateCells(moduleQuantity);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Mainform_Load(object sender, EventArgs e)
        {
            if (_fetchedData != null)
            {
                LoadDataIntoGrid(_fetchedData); // Reload data when the form is loaded
            }
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void availableModuleTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Update the state of the Next button when a cell is clicked
            applyButton.Enabled = true; // Enable the Apply button on change

            // Check and update the check cells
            ModuleHelper.CheckAndUpdateCells(moduleQuantity);

            // Update the projectInfoTable
            ModuleHelper.UpdateCarbonCreditsAndLoads(availableModuleTable, projectInfoTable);
        }

        private bool allowTabSwitch = false; // Add a flag to allow tab switching programatically

        private void TabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (!allowTabSwitch)
            {
                e.Cancel = true; // Prevent manual tab switching
            }
        }

        private void nextButton_Click(object sender, EventArgs e)
        {
            // Allow tab switch
            allowTabSwitch = true;

            // Clear existing rows in the selectedModuleTable
            selectedModuleTable.Rows.Clear();

            // Add selected rows from availableModuleTable to selectedModuleTable
            foreach (DataGridViewRow row in availableModuleTable.Rows)
            {
                if (Convert.ToBoolean(row.Cells["select"].Value))
                {
                    selectedModuleTable.Rows.Add(
                        row.Cells["module_id"].Value,
                        row.Cells["module_type_id"].Value,
                        row.Cells["production_year"].Value,
                        row.Cells["production_date"].Value,
                        row.Cells["status"].Value,
                        row.Cells["location_id"].Value,
                        row.Cells["last_update"].Value,
                        row.Cells["last_updated_by"].Value,
                        row.Cells["installation_date"].Value,
                        row.Cells["disassembly_date"].Value,
                        row.Cells["use_period"].Value,
                        row.Cells["carbon_credits"].Value,
                        row.Cells["carbon_loads"].Value

                    );
                }
            }

            // Switch to the "Selected and Assigned Modules" tab
            tabControl1.SelectedTab = tabPage2;

            // Prevent manual tab switch
            allowTabSwitch = false;
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            // Allow tab switch
            allowTabSwitch = true;

            // Switch to the "Available Modules" tab
            tabControl1.SelectedTab = tabPage1;

            // Prevent manual tab switch
            allowTabSwitch = false;
        }

        private void applyButton_Click(object sender, EventArgs e)
        {
            // Save selected data to the static store
            SelectedDataStore.SaveSelectedModules(availableModuleTable);

            MessageBox.Show("Selected data has been saved temporarily.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

            applyButton.Enabled = false; // Disable the Apply button after saving
        }





        #region New and End Project tabs, switching tab buttons code
        private void button2_Click(object sender, EventArgs e) /// Confirm button event handler
        {
            // Check if the "Value" cell of the "Start Date/Installation Date" row is null or empty            
            foreach (DataGridViewRow row in projectInfoTable.Rows)
            {
                if (row.Cells["Member"].Value.ToString() == "Start Date/Installation Date")
                {
                    string startDateValue = row.Cells["Value"].Value?.ToString();

                    if (string.IsNullOrEmpty(startDateValue))
                    {
                        MessageBox.Show("Please input the Start Date/Installation Date.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Validate the input format
                    if (!DateTime.TryParseExact(startDateValue, "yyyy/MM/dd", null, System.Globalization.DateTimeStyles.None, out _))
                    {
                        MessageBox.Show("Please input the Start Date/Installation Date in the format yyyy/MM/dd.", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            // If the input is valid, proceed to show the confirmation dialog
            var result = MessageBox.Show("Do you want to update the modules?", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                // Call the POST API method here
                // Example: PostSelectedModulesToAPI();

                // Proceed with the expected API call
                // Example: PostSelectedModulesToAPI();

                // Additional logic if needed

                // Switch to tabPage2 (Selected and Assigned Modules)
                allowTabSwitch = true;
                tabControl1.SelectedTab = tabPage2;
                allowTabSwitch = false;

                // Disable the backButton
                backButton.Enabled = false;
            }
        }

        /// <summary>
        /// Disable manual tab switching
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TabControl2_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (!allowTabSwitch)
            {
                e.Cancel = true; // Prevent manual tab switching
            }
        }

        /// <summary>
        /// Switch to the "End Project" tab
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click(object sender, EventArgs e)
        {
            // Allow tab switch
            allowTabSwitch = true;

            // Switch to the "Available Modules" tab
            tabControl2.SelectedTab = tabPage4;

            // Prevent manual tab switch
            allowTabSwitch = false;
        }

        /// <summary>
        /// Switch back to the "New Project" tab
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button4_Click(object sender, EventArgs e)
        {
            // Allow tab switch
            allowTabSwitch = true;

            // Switch to the "Available Modules" tab
            tabControl2.SelectedTab = tabPage3;

            // Prevent manual tab switch
            allowTabSwitch = false;
        }
        #endregion

        #region New Project tab
        private void InitializeNewProjectInfoTable()
        {
            // Get the project information list
            var projectInfoList = ProjectInformation.GetNewProjectInformationList();


            // List of members that should be editable
            var editableMembers = new List<string>
            {
                "Start Date/Installation Date",
                //"End Date/Disassembly Date"
            };

            // Clear existing rows
            projectInfoTable.Rows.Clear();

            // Add project information to the New Project table
            foreach (var info in projectInfoList)
            {
                int rowIndex = projectInfoTable.Rows.Add(info.Member, info.Value);
                if (editableMembers.Contains(info.Member))
                {
                    projectInfoTable.Rows[rowIndex].Cells["Value"].ReadOnly = false;
                }
                else
                {
                    projectInfoTable.Rows[rowIndex].Cells["Value"].ReadOnly = true;
                }

                // Set _creationGuid to the "Building GUID" row
                if (info.Member == "Building GUID")
                {
                    projectInfoTable.Rows[rowIndex].Cells["Value"].Value = _creationGuid;
                }
            }


        }
        #endregion

        #region End Project tab
        private void InitializeEndProjectInfoTable()
        {
            try
            {
                var endProjectInfoList = ProjectInformation.GetEndProjectInformationList();

                // List of members that should be editable
                var editableMembers = new List<string>
                {
                    "End Date/Disassembly Date"
                };

                // Clear existing rows
                endProjectInfoTable.Rows.Clear();

                // Add project information to the End Project table
                foreach (var info in endProjectInfoList)
                {
                    int rowIndex = endProjectInfoTable.Rows.Add(info.Member, info.Value);
                    if (editableMembers.Contains(info.Member))
                    {
                        endProjectInfoTable.Rows[rowIndex].Cells["Column2"].ReadOnly = false;
                    }
                    else
                    {
                        endProjectInfoTable.Rows[rowIndex].Cells["Column2"].ReadOnly = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing End Project Info Table: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e) // Confirm button event handler
        {
            // Check if the "Value" cell of the "Start Date/Installation Date" row is null or empty
            foreach (DataGridViewRow row in endProjectInfoTable.Rows)
            {
                if (row.Cells["Column1"].Value.ToString() == "End Date/Disassembly Date")
                {
                    string endDateValue = row.Cells["Column2"].Value?.ToString();

                    if (string.IsNullOrEmpty(endDateValue))
                    {
                        MessageBox.Show("Please input the End Date/Disassembly Date.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Validate the input format
                    if (!DateTime.TryParseExact(endDateValue, "yyyy/MM/dd", null, System.Globalization.DateTimeStyles.None, out _))
                    {
                        MessageBox.Show("Please input the End Date/Disassembly Date in the format yyyy/MM/dd.", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            // If the input is valid, proceed to show the confirmation dialog
            var result = MessageBox.Show("Do you want to update the modules?", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                // Call the POST API method here
                // Example: PostSelectedModulesToAPI();

                // Proceed with the expected API call
                // Example: PostSelectedModulesToAPI();

                // Additional logic if needed
            }
        }
        #endregion

        private void dataGridView1_CellContentClick_2(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }


        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }


        private void button5_Click(object sender, EventArgs e)
        {

        }


        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e) 
        {
            
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        
    }
}
