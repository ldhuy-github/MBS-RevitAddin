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
                    Width = 150,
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

                // Style helper for value cells
                DataGridViewCellStyle readOnlyCellStyle = new DataGridViewCellStyle
                {
                    //BackColor = SystemColors.Control,
                    ForeColor = Color.Gray,
                };
                DataGridViewCellStyle editableCellStyle = new DataGridViewCellStyle
                {
                    //BackColor = SystemColors.Control,
                    ForeColor = Color.Black,
                };

                // Add rows and store their indices
                AddGroupHeader(projectInfoTable, "Start Project Information");

                AddStyledRow(projectInfoTable, "Creation GUID", projectInfoModel.CreationGUID, false, readOnlyCellStyle);
                AddStyledRow(projectInfoTable, "Project Status", projectInfoModel.ProjectStatus, false, readOnlyCellStyle);
                AddStyledRow(projectInfoTable, "Project ID", projectInfoModel.ProjectID, false, readOnlyCellStyle);
                AddStyledRow(projectInfoTable, "Project Name", projectInfoModel.ProjectName, false, readOnlyCellStyle);
                AddStyledRow(projectInfoTable, "Location ID", projectInfoModel.LocationID, false, readOnlyCellStyle);

                // Handle start date logic
                AddProjectInfoRow(projectInfoTable, "Project Start Date", projectInfoModel.ProjectStartDate, "Please input yyyy-mm-dd", editableCellStyle, readOnlyCellStyle);
                //if (string.IsNullOrEmpty(projectInfoModel.ProjectStartDate))
                //{
                //    AddStyledRow(projectInfoTable, "Project Start Date", "Please input yyyy-mm-dd", true, editableCellStyle);
                    
                //}
                //else
                //{
                //    AddStyledRow(projectInfoTable, "Project Start Date", projectInfoModel.ProjectStartDate, false, readOnlyCellStyle);
                //}
                
                AddGroupHeader(projectInfoTable, "Environmental impacts in Modular Construction area");
                AddStyledRow(projectInfoTable, "Total Carbon Credits", projectInfoModel.TotalCarbonCredits.ToString(), false, readOnlyCellStyle);
                AddStyledRow(projectInfoTable, "Total Carbon Loads", projectInfoModel.TotalCarbonLoads.ToString(), false, readOnlyCellStyle);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing New Project Info Table: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    Width = 150,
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


                // Style helper for value cells
                DataGridViewCellStyle readOnlyCellStyle = new DataGridViewCellStyle
                {
                    //BackColor = SystemColors.Control,
                    ForeColor = Color.Gray,
                };
                DataGridViewCellStyle editableCellStyle = new DataGridViewCellStyle
                {
                    //BackColor = SystemColors.Control,
                    ForeColor = Color.Black,
                };
                // Add project information to the End Project table
                AddGroupHeader(endProjectInfoTable, "End Project Information");

                // Add value rows using a helper
                AddProjectInfoRow(endProjectInfoTable, "Project End Date", projectInfoModel.ProjectEndDate, "Please input yyyy-mm-dd", editableCellStyle, readOnlyCellStyle);
                AddProjectInfoRow(endProjectInfoTable, "Destination Location ID", projectInfoModel.DestinationLocationID, "Please input destination location ID", editableCellStyle, readOnlyCellStyle);

                AddGroupHeader(endProjectInfoTable, "Environmental impacts in Modular Construction area");

                AddProjectInfoRow(endProjectInfoTable, "Distributed carbon credits", projectInfoModel.DistributedCarbonCredits?.ToString(), "Please input carbon credits", editableCellStyle, readOnlyCellStyle);
                AddProjectInfoRow(endProjectInfoTable, "Distributed carbon loads", projectInfoModel.DistributedCarbonLoads?.ToString(), "Please input carbon loads", editableCellStyle, readOnlyCellStyle);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing End Project Info Table: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void AddGroupHeader(DataGridView dgv, string header)
        {
            int rowIndex = dgv.Rows.Add(header);
            var row = dgv.Rows[rowIndex];
            row.DefaultCellStyle.BackColor = Color.LightGray;
            row.DefaultCellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
            row.ReadOnly = true;
            row.Cells[0].Style.WrapMode = DataGridViewTriState.True;
            row.Cells[1].Value = ""; // Clear value cell

            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }

        private static void AddStyledRow(DataGridView dgv, string member, string value, bool valueCellEnabled, DataGridViewCellStyle? customStyle = null)
        {
            int rowIndex = dgv.Rows.Add(member, value);
            var row = dgv.Rows[rowIndex];

            // Always make the "Member" column read-only
            row.Cells[0].ReadOnly = true;

            // Set whether "Value" column is editable
            var valueCell = row.Cells[1];
            valueCell.ReadOnly = !valueCellEnabled;

            // Set style (use custom or default based on enabled state)
            if (customStyle != null)
            {
                valueCell.Style = customStyle;
            }
            else
            {
                valueCell.Style.BackColor = valueCellEnabled ? Color.White : Color.FromArgb(240, 240, 240);
                valueCell.Style.ForeColor = SystemColors.ControlText;
            }
        }

        /// <summary>
        /// Adds a row to the DataGridView depending on whether the value is null/empty or not.
        /// </summary>
        private static void AddProjectInfoRow(DataGridView table, string label, string? value, string placeholder, DataGridViewCellStyle editableStyle, DataGridViewCellStyle readOnlyStyle)
        {
            bool isEditable = string.IsNullOrEmpty(value);
            string displayValue = isEditable ? placeholder : value;
            DataGridViewRow row = new DataGridViewRow();
            row.CreateCells(table, label, displayValue);
            row.Cells[1].ReadOnly = !isEditable;
            row.Cells[1].Style = isEditable ? editableStyle : readOnlyStyle;
            table.Rows.Add(row);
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
