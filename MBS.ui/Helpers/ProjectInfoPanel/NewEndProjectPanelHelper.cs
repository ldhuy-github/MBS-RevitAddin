using System;
using System.Windows.Forms;
using Autodesk.Revit.DB;
using Color = System.Drawing.Color;

namespace MBS.ui
{
    public static class NewEndProjectPanelHelper
    {
        public static void InitializeNewProjectInfoTable(DataGridView projectInfoTable, ProjectInfoModel projectInfoModel)
        {
            try
            {
                // Clear existing rows
                projectInfoTable.Rows.Clear();
                projectInfoTable.Columns.Clear();

                // Add columns to the DataGridView
                var memberColumn = new DataGridViewTextBoxColumn
                {
                    Name = "Member",
                    HeaderText = "Member",
                    Width = 200,
                    //AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                };
                var valueColumn = new DataGridViewTextBoxColumn
                {
                    Name = "Value",
                    HeaderText = "Value",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                };
                projectInfoTable.Columns.Add(memberColumn);
                projectInfoTable.Columns.Add(valueColumn);

                // Add rows and store their indices
                int guidRow = projectInfoTable.Rows.Add("Creation GUID", projectInfoModel.CreationGUID);
                int statusRow = projectInfoTable.Rows.Add("Project Status", projectInfoModel.ProjectStatus);
                int projectIdRow = projectInfoTable.Rows.Add("Project ID", projectInfoModel.ProjectID);
                int nameRow = projectInfoTable.Rows.Add("Project Name", projectInfoModel.ProjectName);
                int addressRow = projectInfoTable.Rows.Add("Location ID", projectInfoModel.LocationID);
                // Handle start date logic
                int startDateRow;
                if (string.IsNullOrEmpty(projectInfoModel.ProjectStartDate))
                {
                    startDateRow = projectInfoTable.Rows.Add("Project Start Date", "Please input yyyy-mm-dd");
                }
                else
                {
                    startDateRow = projectInfoTable.Rows.Add("Project Start Date", projectInfoModel.ProjectStartDate);
                }
                int creditsRow = projectInfoTable.Rows.Add("Total Carbon Credits", projectInfoModel.TotalCarbonCredits.ToString());
                int loadsRow = projectInfoTable.Rows.Add("Total Carbon Loads", projectInfoModel.TotalCarbonLoads.ToString());

                // Style cells
                foreach (DataGridViewRow row in projectInfoTable.Rows)
                {
                    var memberCell = row.Cells[0];
                    var valueCell = row.Cells[1];
                    string memberLabel = memberCell.Value?.ToString();

                    // Always make member column read-only
                    memberCell.ReadOnly = true;
                    memberCell.Style.BackColor = Color.White;
                    memberCell.ToolTipText = "Read-only";

                    // Make start date editable or not
                    if (memberLabel == "Project Start Date")
                    {
                        bool isEditable = string.IsNullOrEmpty(projectInfoModel.ProjectStartDate);
                        valueCell.ReadOnly = !isEditable;
                        valueCell.Style.BackColor = isEditable ? Color.White : SystemColors.Control;
                        valueCell.Style.ForeColor = isEditable ? Color.Black : Color.Gray;
                        valueCell.ToolTipText = isEditable ? "Editable" : "Read-only";
                    }
                    else
                    {
                        // All other Value cells are read-only
                        valueCell.ReadOnly = true;
                        valueCell.Style.BackColor = SystemColors.Control;
                        valueCell.Style.ForeColor = Color.Gray;
                        valueCell.ToolTipText = "Read-only";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing New Project Info Table: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void InitializeProjectStartDateRow(DataGridView projectInfoTable, string? startDateString)
        {
            int startDateRow = projectInfoTable.Rows.Add("Project Start Date", string.Empty);
            var valueCell = projectInfoTable.Rows[startDateRow].Cells[1];

            if (string.IsNullOrEmpty(startDateString))
            {
                valueCell.Value = "Please input yyyy-MM-dd";
                valueCell.ReadOnly = false;
            }
            else
            {
                valueCell.Value = startDateString;
                valueCell.ReadOnly = true;
                projectInfoTable.Rows[startDateRow].DefaultCellStyle.BackColor = Color.LightGray; // optional visual hint
            }
        }


        public static void InitializeEndProjectInfoTable(DataGridView endProjectInfoTable, ProjectInfoModel projectInfoModel)
        {
            try
            {
                // Clear existing rows
                endProjectInfoTable.Rows.Clear();
                endProjectInfoTable.Columns.Clear();

                // Add columns to the DataGridView
                var memberColumn = new DataGridViewTextBoxColumn
                {
                    Name = "Member",
                    HeaderText = "Member",
                    Width = 200,
                    //AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                };
                var valueColumn = new DataGridViewTextBoxColumn
                {
                    Name = "Value",
                    HeaderText = "Value",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                };
                endProjectInfoTable.Columns.Add(memberColumn);
                endProjectInfoTable.Columns.Add(valueColumn);

                // Add project information to the End Project table
                int endDateRow;
                if (string.IsNullOrEmpty(projectInfoModel.ProjectEndDate))
                {
                    endDateRow = endProjectInfoTable.Rows.Add("Project End Date", "Please input yyyy-mm-dd");
                }
                else
                {
                    endDateRow = endProjectInfoTable.Rows.Add("Project End Date", projectInfoModel.ProjectEndDate);
                }

                int destinationRow = endProjectInfoTable.Rows.Add("Module Destination", string.Empty);
                // currently working
                endProjectInfoTable.Rows.Add("Storage ID", projectInfoModel.StorageID);
                endProjectInfoTable.Rows.Add("Storage Location", projectInfoModel.StorageLocation);
                endProjectInfoTable.Rows.Add("Impacts beyond current system boundary", projectInfoModel.ImpactsBeyondCurrentSystemBoundary);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing End Project Info Table: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region Validate Date format
        public static bool IsValidDateFormat(DataGridView table, string labelName, out string errorMessage, out DateTime parsedDate)
        {
            errorMessage = string.Empty;
            parsedDate = default;

            foreach (DataGridViewRow row in table.Rows)
            {
                if (row.Cells[0].Value?.ToString() == labelName)
                {
                    string input = row.Cells[1].Value?.ToString();

                    if (DateTime.TryParseExact(input, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out parsedDate))
                    {
                        return true;
                    }
                    else
                    {
                        errorMessage = $"Please enter the {labelName} in the format yyyy-MM-dd.";
                        return false;
                    }
                }
            }

            errorMessage = $"{labelName} row not found.";
            return false;
        }

        #endregion

        #region Validate selection of modules for project
        public static bool AreAllCheckCellsOK(DataGridView dtgv, out string errorMessage)
        {
            errorMessage = string.Empty;

            foreach (DataGridViewRow row in dtgv.Rows)
            {
                string checkValue = row.Cells["check"].Value?.ToString();

                if (checkValue != "OK")
                {
                    errorMessage = "Some module selections are incomplete or incorrect. Please review the module quantity table.";
                    return false;
                }
            }

            return true;
        }

        public static bool ValidateSelectedModulesAgainstRequirements(
            DataGridView availableModulesTable,
            DataGridView moduleQuantityTable,
            out string errorMessage)
        {
            errorMessage = string.Empty;

            var selectedCounts = new Dictionary<string, int>();
            var requiredTypes = new HashSet<string>();

            // First gather all selected module types
            foreach (DataGridViewRow row in availableModulesTable.Rows)
            {
                if (row.IsNewRow) continue;

                bool isSelected = Convert.ToBoolean(row.Cells["select"]?.Value ?? false);
                string moduleType = row.Cells["moduleTypeId"]?.Value?.ToString();

                if (isSelected && !string.IsNullOrEmpty(moduleType))
                {
                    if (!selectedCounts.ContainsKey(moduleType))
                        selectedCounts[moduleType] = 0;

                    selectedCounts[moduleType]++;
                }
            }

            // Gather required module types and validate counts
            foreach (DataGridViewRow row in moduleQuantityTable.Rows)
            {
                if (row.IsNewRow) continue;

                string requiredType = row.Cells["moduleType"]?.Value?.ToString();
                requiredTypes.Add(requiredType);

                int requiredCount = Convert.ToInt32(row.Cells["Inmodel"]?.Value ?? 0);
                int selectedCount = selectedCounts.ContainsKey(requiredType) ? selectedCounts[requiredType] : 0;

                if (selectedCount != requiredCount)
                {
                    errorMessage = $"Mismatch for Module Type {requiredType}: required {requiredCount}, selected {selectedCount}.";
                    return false;
                }
            }

            // Final check: Make sure no extra types are selected
            foreach (var selectedType in selectedCounts.Keys)
            {
                if (!requiredTypes.Contains(selectedType))
                {
                    errorMessage = $"Module Type {selectedType} is not required for this project.";
                    return false;
                }
            }

            return true;
        }
        public static void HandleSelectionBlocking(DataGridView availableModulesTable, DataGridView moduleQuantityTable)
        {
            var requiredCounts = new Dictionary<string, int>();
            foreach (DataGridViewRow row in moduleQuantityTable.Rows)
            {
                if (row.IsNewRow) continue;

                string requiredType = row.Cells["moduleType"]?.Value?.ToString();
                int requiredCount = Convert.ToInt32(row.Cells["Inmodel"]?.Value ?? 0);

                if (!string.IsNullOrEmpty(requiredType))
                    requiredCounts[requiredType] = requiredCount;
            }

            // Commit changes immediately to capture checkbox toggle
            availableModulesTable.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (availableModulesTable.IsCurrentCellDirty &&
                    availableModulesTable.CurrentCell is DataGridViewCheckBoxCell &&
                    availableModulesTable.CurrentCell.OwningColumn.Name == "select")
                {
                    availableModulesTable.CommitEdit(DataGridViewDataErrorContexts.Commit);
                }
            };

            // Handle validation once value changed
            availableModulesTable.CellValueChanged += (s, e) =>
            {
                if (e.ColumnIndex == availableModulesTable.Columns["select"].Index)
                {
                    var row = availableModulesTable.Rows[e.RowIndex];
                    string moduleType = row.Cells["moduleTypeId"]?.Value?.ToString();
                    bool isSelected = Convert.ToBoolean(row.Cells["select"]?.Value ?? false);

                    if (isSelected)
                    {
                        // Count how many of this moduleType are already selected
                        int alreadySelected = availableModulesTable.Rows
                            .Cast<DataGridViewRow>()
                            .Count(r => !r.IsNewRow &&
                                        Convert.ToBoolean(r.Cells["select"]?.Value ?? false) &&
                                        r.Cells["moduleTypeId"]?.Value?.ToString() == moduleType);

                        // If module type is not required
                        if (!requiredCounts.ContainsKey(moduleType))
                        {
                            MessageBox.Show($"{moduleType} is not a required module type for this project.",
                                "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            row.Cells["select"].Value = false;
                        }
                        // If selection exceeds the limit
                        else if (alreadySelected > requiredCounts[moduleType])
                        {
                            MessageBox.Show($"Too many {moduleType} modules selected. Max allowed: {requiredCounts[moduleType]}.",
                                "Exceeded Limit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            row.Cells["select"].Value = false;
                        }
                    }
                }
            };
        }

        #endregion
    }
}
