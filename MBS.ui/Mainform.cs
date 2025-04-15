using System.Text.Json;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using MBS.ui.Models;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;
//using Zuby.ADGV;

namespace MBS.ui
{

    public partial class Mainform : System.Windows.Forms.Form
    {
        private static List<AvailableModule> _fetchedData; // Make _fetchedData static to persist across instances
        private List<string> _selectedModuleIds = new List<string>();
        
        private Document _doc;
        private ExternalCommandData _commandData; // Store the ExternalCommandData
        private ProjectInfoModel _projectInfoModel;


        // ✅ Initialize API access
        APIMethod apiMethod = new APIMethod();

        public Mainform(ExternalCommandData commandData, ProjectInfoModel projectInfoModel)
        {
            InitializeComponent();
            _commandData = commandData; // Store the ExternalCommandData
            _doc = commandData.Application.ActiveUIDocument.Document;
            _projectInfoModel = projectInfoModel;

            #region Fetched from database
            // Fetched data table
            ModuleHelper.LoadInitialData(availableModuleTable, moduleQuantity, _fetchedData);

            // Built-in filter function like Excel
            availableModuleTable.ColumnHeaderMouseClick += AvailableModuleTable_ColumnHeaderMouseClick;


            #endregion

            #region New and End Project panel
            NewEndProjectPanelHelper.InitializeNewProjectInfoTable(projectInfoTable, _projectInfoModel);
            NewEndProjectPanelHelper.InitializeEndProjectInfoTable(endProjectInfoTable, _projectInfoModel);
            #endregion 

            // Handle the CellValueChanged and CurrentCellDirtyStateChanged events
            availableModuleTable.CellValueChanged += AvailableModuleTable_CellValueChanged;
            availableModuleTable.CurrentCellDirtyStateChanged += AvailableModuleTable_CurrentCellDirtyStateChanged;

            // Populate moduleQuantity DataGridView with RevitLinkType data
            ModuleHelper.PopulateModuleQuantityByCreationGUID(moduleQuantity, _doc);

            // Check and update the check cells
            ModuleHelper.CheckAndUpdateCells(moduleQuantity);

            // Register selection blocking behavior
            NewEndProjectPanelHelper.HandleSelectionBlocking(availableModuleTable, moduleQuantity);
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

        private void Mainform_Load(object sender, EventArgs e)
        {
            // Restore data grid if available
            if (_fetchedData != null)
            {
                LoadDataIntoGrid(_fetchedData);
            }

            // Restore timestamp label
            string lastTimestamp = ModuleHelper.GetLastLoadedTimestamp();
            lblLastLoadTime.Text = string.IsNullOrEmpty(lastTimestamp)
                ? "Last loaded: --"
                : $"Last loaded: {lastTimestamp}";
        }

        #region Built-in filter function like Excel
        // Add this to your form as a field to track filtered columns
        private Dictionary<string, string> _activeFilters = new();

        private void AvailableModuleTable_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right) return;

            int colIndex = e.ColumnIndex;
            string columnName = availableModuleTable.Columns[colIndex].Name;

            var filterableColumns = new HashSet<string> {
                "moduleTypeId",
                "locationId",
                "useCycle",
                "select"
            };

            if (!filterableColumns.Contains(columnName)) return;

            // Get unique values
            var uniqueValues = new HashSet<string>();
            foreach (DataGridViewRow row in availableModuleTable.Rows)
            {
                if (!row.IsNewRow)
                {
                    var val = row.Cells[colIndex].Value?.ToString() ?? "(Empty)";
                    uniqueValues.Add(val);
                }
            }

            // Create filter menu
            ContextMenuStrip filterMenu = new ContextMenuStrip();
            foreach (var val in uniqueValues.OrderBy(v => v))
            {
                var item = new ToolStripMenuItem(val);
                item.Checked = _activeFilters.ContainsKey(columnName) && _activeFilters[columnName] == val;
                item.Click += (s, args) =>
                {
                    // Apply filter
                    foreach (DataGridViewRow row in availableModuleTable.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            string cellVal = row.Cells[colIndex].Value?.ToString() ?? "(Empty)";
                            row.Visible = (cellVal == val);
                        }
                    }

                    // Track filter and update visual
                    _activeFilters[columnName] = val;
                    availableModuleTable.Columns[columnName].HeaderCell.Style.Font = new Font(availableModuleTable.Font, FontStyle.Bold);
                    availableModuleTable.Columns[columnName].HeaderCell.Style.ForeColor = System.Drawing.Color.Blue;
                };
                filterMenu.Items.Add(item);
            }

            // Clear filter option
            filterMenu.Items.Add(new ToolStripSeparator());
            var clearItem = new ToolStripMenuItem("Clear Filter");
            clearItem.Click += (s, args) =>
            {
                foreach (DataGridViewRow row in availableModuleTable.Rows)
                {
                    row.Visible = true;
                }

                // Remove filter state and reset style
                if (_activeFilters.ContainsKey(columnName))
                {
                    _activeFilters.Remove(columnName);
                    availableModuleTable.Columns[columnName].HeaderCell.Style.Font = availableModuleTable.Font;
                    availableModuleTable.Columns[columnName].HeaderCell.Style.ForeColor = System.Drawing.Color.Black;
                }
            };
            filterMenu.Items.Add(clearItem);

            // Show menu
            var mousePos = availableModuleTable.PointToClient(Cursor.Position);
            filterMenu.Show(availableModuleTable, mousePos);
        }


        #endregion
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
            //ModuleHelper.DisplaySelectedItems(availableModuleTable, selectedModuleTable);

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
            // 1. Validate and assign project start date
            if (!NewEndProjectPanelHelper.IsValidDateFormat(projectInfoTable, "Project Start Date", out string errorMessage, out DateTime parsedDate))
            {
                MessageBox.Show(errorMessage, "Invalid Date Format", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                _projectInfoModel.ProjectStartDate = parsedDate.ToString("yyyy-MM-dd");
            }

            // 2. Validate selected modules match the required ones
            if (!NewEndProjectPanelHelper.ValidateSelectedModulesAgainstRequirements(availableModuleTable, moduleQuantity, out string mismatchError))
            {
                MessageBox.Show(mismatchError, "Module Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 4. Build selected module list
            _selectedModuleIds.Clear();

            foreach (DataGridViewRow row in availableModuleTable.Rows)
            {
                if (row.IsNewRow) continue;

                bool isSelected = row.Cells["select"]?.Value != null && Convert.ToBoolean(row.Cells["select"].Value);
                string moduleId = row.Cells["moduleId"]?.Value?.ToString();

                if (isSelected && !string.IsNullOrEmpty(moduleId))
                {
                    _selectedModuleIds.Add(moduleId);
                }
            }

            if (_selectedModuleIds.Count == 0)
            {
                MessageBox.Show("No modules selected.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            // 5. Confirm with user before proceeding
            DialogResult confirmResult = MessageBox.Show(
                "Are you sure you want to proceed with assigning the selected modules to this project?",
                "Confirm Module Use",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmResult != DialogResult.Yes)
            {
                return; // User canceled, do not call API
            }
            // 6. Call the async method to POST to API
            //MessageBox.Show(
            //    $"Selected modules: {string.Join(", ", _selectedModuleIds)}",
            //    "API running",
            //    MessageBoxButtons.OK,
            //    MessageBoxIcon.Information
            //);

            bool success = await APIMethod.ModuleUseAsync(_selectedModuleIds, _projectInfoModel);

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
