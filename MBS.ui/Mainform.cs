using System.Text.Json;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;

namespace MBS.ui
{

    public partial class Mainform : System.Windows.Forms.Form
    {
        private static List<AvailableModule> _fetchedData; // Make _fetchedData static to persist across instances
        private Document _doc;
        private ExternalCommandData _commandData; // Store the ExternalCommandData
        //private string _creationGuid; // Store the CreationGUID
        //private Transaction _transaction;
        private ProjectInfoModel _projectInfoModel;

        // ✅ Initialize API access
        APIMethod apiMethod = new APIMethod();

        public Mainform(ExternalCommandData commandData, ProjectInfoModel projectInfoModel)
        {
            InitializeComponent();
            _commandData = commandData; // Store the ExternalCommandData
            _doc = commandData.Application.ActiveUIDocument.Document;
            _projectInfoModel = projectInfoModel;

            LoadInitialData();

            // New and End Project panel
            NewEndProjectPanelHelper.InitializeNewProjectInfoTable(projectInfoTable, _projectInfoModel);
            NewEndProjectPanelHelper.InitializeEndProjectInfoTable(endProjectInfoTable, _projectInfoModel);

            // Handle the CellValueChanged and CurrentCellDirtyStateChanged events
            availableModuleTable.CellValueChanged += AvailableModuleTable_CellValueChanged;
            availableModuleTable.CurrentCellDirtyStateChanged += AvailableModuleTable_CurrentCellDirtyStateChanged;

            // Populate moduleQuantity DataGridView with RevitLinkType data
            ModuleHelper.PopulateModuleQuantityByCreationGUID(moduleQuantity, _doc);

            // Check and update the check cells
            ModuleHelper.CheckAndUpdateCells(moduleQuantity);

        }

        private void LoadInitialData()
        {
            ModuleHelper.LoadInitialData(availableModuleTable, moduleQuantity, _fetchedData);
        }

        private void LoadDataIntoGrid(List<AvailableModule> data)
        {
            ModuleHelper.LoadDataIntoGrid(availableModuleTable, data);

            // Restore selected modules 
            SelectedDataStore.LoadSelectedModules(availableModuleTable, moduleQuantity);
        }

        #region Refresh data function and trigger event
        private async void LoadData()
        {
            _fetchedData = await ModuleHelper.LoadData(availableModuleTable, moduleQuantity, progressBar1, lblLastLoadTime);
        }
        private void loadButton_Click(object sender, EventArgs e)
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

            // Display selected items in the selectedModuleTable
            ModuleHelper.DisplaySelectedItems(availableModuleTable, selectedModuleTable);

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

        #region New and End Project tabs, switching tab buttons code
        

        private void TabControl2_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (!allowTabSwitch)
            {
                e.Cancel = true; // Prevent manual tab switching
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Allow tab switch
            allowTabSwitch = true;

            // Switch to the "Available Modules" tab
            tabControl2.SelectedTab = tabPage4;

            // Prevent manual tab switch
            allowTabSwitch = false;
        }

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

        #region Module-Use and End-Module-Use panel -> Confirm button logic
        private async void confirmUse_Click(object sender, EventArgs e) /// Confirm button for New Project
        {

            // Call the POST API method here
            // Example: PostSelectedModulesToAPI();

            List<string> selectedModuleIds = new List<string>();

            // Gather selected module IDs
            foreach (DataGridViewRow row in availableModuleTable.Rows)
            {
                if (Convert.ToBoolean(row.Cells["select"].Value) == true)
                {
                    string moduleId = row.Cells["moduleId"].Value?.ToString();
                    if (!string.IsNullOrEmpty(moduleId))
                    {
                        selectedModuleIds.Add(moduleId);

                        selectedModuleTable.Rows.Add(
                            row.Cells["moduleId"].Value
                        );
                    }
                }
            }
            if (selectedModuleIds.Count == 0) // fix this later. to check if the selection is not ok
            {
                MessageBox.Show("No modules selected.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            // Call the async method to POST to API
            bool success = await APIMethod.ModuleUseAsync(selectedModuleIds, _projectInfoModel);

            if (success)
            {
                MessageBox.Show(
                    "Selected modules have been successfully assigned to the project.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                this.Close();
            }
            else
            {
                MessageBox.Show(
                    "Failed to assign selected modules to the project.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }





            #region might use later
            // Switch to tabPage2 (Selected and Assigned Modules)
            //allowTabSwitch = true;
            //tabControl1.SelectedTab = tabPage2;
            //allowTabSwitch = false;

            //// Disable the backButton
            //backButton.Enabled = false;
            #endregion


        }

        private async void confirmEnd_Click(object sender, EventArgs e) // Confirm button event handler
        {
            // Set project end date to today
            _projectInfoModel.ProjectEndDate = DateTime.Today.ToString("yyyy-MM-dd");

            // Call the API
            bool success = await APIMethod.ModuleUseEndAsync(_projectInfoModel);

            if (success)
            {
                MessageBox.Show("Project use ended successfully. You may now reuse these modules.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close(); // Optionally close the form or refresh UI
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

        private void button7_Click(object sender, EventArgs e) // OK button
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void button6_Click(object sender, EventArgs e) // Cancel button
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void applyButton_Click(object sender, EventArgs e) // Apply button
        {
            // Save selected data to the static store
            SelectedDataStore.SaveSelectedModules(availableModuleTable);

            MessageBox.Show("Selected data has been saved temporarily.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

            applyButton.Enabled = false; // Disable the Apply button after saving
        }

    }
}
