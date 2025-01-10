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
        private string _creationGuid; // Store the CreationGUID

        public Mainform(ExternalCommandData commandData)
        {
            InitializeComponent();
            _commandData = commandData; // Store the ExternalCommandData
            _doc = commandData.Application.ActiveUIDocument.Document;
            _creationGuid = _doc.CreationGUID.ToString(); // Get and store the CreationGUID
            LoadInitialData();

            // Initialize project info table
            InitializeProjectInfoPanel();
            //InitializeEndProjectInfoTable();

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
            _fetchedData = await ModuleHelper.LoadData(availableModuleTable, moduleQuantity, progressBar1);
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

        private void applyButton_Click(object sender, EventArgs e)
        {
            // Save selected data to the static store
            SelectedDataStore.SaveSelectedModules(availableModuleTable);

            MessageBox.Show("Selected data has been saved temporarily.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

            applyButton.Enabled = false; // Disable the Apply button after saving
        }

        #region New and End Project tabs, switching tab buttons code
        private void button2_Click(object sender, EventArgs e) /// Confirm button for New Project
        {
            if (!NewEndProjectPanelHelper.ValidateStartDate(projectInfoTable)) {return;}
            
            // If the input is valid, proceed to show the confirmation dialog
            var result = MessageBox.Show("Do you want to update the modules?", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                // Call the POST API method here
                // Example: PostSelectedModulesToAPI();

                // Switch to tabPage2 (Selected and Assigned Modules)
                allowTabSwitch = true;
                tabControl1.SelectedTab = tabPage2;
                allowTabSwitch = false;

                // Disable the backButton
                backButton.Enabled = false;
            }
        }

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

        #region New and End Project panel
        private void InitializeProjectInfoPanel()
        {
            NewEndProjectPanelHelper.InitializeNewProjectInfoTable(projectInfoTable, _doc, _creationGuid);
            NewEndProjectPanelHelper.InitializeEndProjectInfoTable(endProjectInfoTable, _doc);
        
        }
        
        private void button3_Click(object sender, EventArgs e) // Confirm button event handler
        {
            if (!NewEndProjectPanelHelper.ValidateEndDate(endProjectInfoTable)){return;}

            // If the input is valid, proceed to show the confirmation dialog
            var result = MessageBox.Show("Do you want to update the modules?", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                // Call the POST API method here
                // Example: PostSelectedModulesToAPI();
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
            try
            {
                using (Transaction trans = new Transaction(_doc, "Set Project Name"))
                {
                    trans.Start();

                    ProjectInfo projectInfo = _doc.ProjectInformation;
                    Parameter param = projectInfo.get_Parameter(BuiltInParameter.PROJECT_NAME);

                    if (param != null && param.StorageType == StorageType.String)
                    {
                        param.Set("New Project Name"); // Replace with your desired name
                    }

                    trans.Commit();
                    TaskDialog.Show("Success", "Project name updated successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error");
            }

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
