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
                int startDateRow = projectInfoTable.Rows.Add("Project Start Date", "Please input yyyy-mm-dd");
                int creditsRow = projectInfoTable.Rows.Add("Total Carbon Credits", projectInfoModel.TotalCarbonCredits.ToString());
                int loadsRow = projectInfoTable.Rows.Add("Total Carbon Loads", projectInfoModel.TotalCarbonLoads.ToString());

                // Define which rows in the Value column should be read-only
                var readOnlyValueRows = new List<int>
                {
                    guidRow,
                    statusRow,
                    projectIdRow,
                    nameRow,
                    addressRow,
                    creditsRow,
                    loadsRow
                };

                // Apply cell-level styling
                foreach (DataGridViewRow row in projectInfoTable.Rows)
                {
                    // Style Member column
                    var memberCell = row.Cells[0];
                    memberCell.ReadOnly = true;
                    memberCell.Style.BackColor = Color.White;
                    memberCell.ToolTipText = "Read-only";

                    // Style Value column
                    var valueCell = row.Cells[1];
                    int rowIndex = row.Index;

                    if (readOnlyValueRows.Contains(rowIndex))
                    {
                        valueCell.ReadOnly = true;
                        valueCell.Style.BackColor = SystemColors.Control;
                        valueCell.Style.ForeColor = Color.Gray;
                        valueCell.ToolTipText = "Read-only";
                    }
                    else
                    {
                        valueCell.ReadOnly = false;
                        valueCell.Style.BackColor = Color.White;
                        valueCell.Style.ForeColor = Color.Black;
                        valueCell.ToolTipText = "Editable";
                    }
                }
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
                endProjectInfoTable.Rows.Add("End Date/Disassembly Date", projectInfoModel.ProjectEndDate);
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
        public static bool IsValidDateFormat(DataGridView table, string labelName, out string errorMessage)
        {
            errorMessage = string.Empty;

            foreach (DataGridViewRow row in table.Rows)
            {
                if (row.Cells[0].Value?.ToString() == labelName)
                {
                    string input = row.Cells[1].Value?.ToString();

                    if (DateTime.TryParseExact(input, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out _))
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
                    errorMessage = "Some module selections are incomplete or incorrect. Please review the Module Quantity table.";
                    return false;
                }
            }

            return true;
        }

        #endregion
    }
}
