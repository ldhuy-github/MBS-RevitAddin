using System;
using System.Windows.Forms;
using Autodesk.Revit.DB;

namespace MBS.ui
{
    public static class NewEndProjectPanelHelper
    {
        public static bool ValidateStartDate(DataGridView projectInfoTable)
        {
            foreach (DataGridViewRow row in projectInfoTable.Rows)
            {
                if (row.Cells["Member"].Value.ToString() == "Start Date/Installation Date")
                {
                    string startDateValue = row.Cells["Value"].Value?.ToString();

                    if (string.IsNullOrEmpty(startDateValue))
                    {
                        MessageBox.Show("Please input the Start Date/Installation Date.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    // Validate the input format
                    if (!DateTime.TryParseExact(startDateValue, "yyyy/MM/dd", null, System.Globalization.DateTimeStyles.None, out _))
                    {
                        MessageBox.Show("Please input the Start Date/Installation Date in the format yyyy/MM/dd.", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
            }
            return true;
        }

        public static bool ValidateEndDate(DataGridView endProjectInfoTable)
        {
            foreach (DataGridViewRow row in endProjectInfoTable.Rows)
            {
                if (row.Cells["Column1"].Value.ToString() == "End Date/Disassembly Date")
                {
                    string endDateValue = row.Cells["Column2"].Value?.ToString();

                    if (string.IsNullOrEmpty(endDateValue))
                    {
                        MessageBox.Show("Please input the End Date/Disassembly Date.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    // Validate the input format
                    if (!DateTime.TryParseExact(endDateValue, "yyyy/MM/dd", null, System.Globalization.DateTimeStyles.None, out _))
                    {
                        MessageBox.Show("Please input the End Date/Disassembly Date in the format yyyy/MM/dd.", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
            }
            return true;
        }

        public static void InitializeNewProjectInfoTable(DataGridView projectInfoTable, Document doc, string creationGuid)
        {
            try
            {
                // Get the project information list
                var projectInfoList = ProjectInfoModel.GetNewProjectInformationList();

                // Retrieve the "Project Name" parameter from the Revit document
                string projectName = string.Empty;
                //Parameter projectNameParam = doc.ProjectInformation.LookupParameter("Project Name");
                Parameter projectNameParam = doc.ProjectInformation.get_Parameter(BuiltInParameter.PROJECT_NAME);
                if (projectNameParam != null)
                {
                    projectName = projectNameParam.AsString();
                }

                // "Project Address" 
                string projectAddress = string.Empty;
                Parameter projectAddressParam = doc.ProjectInformation.get_Parameter(BuiltInParameter.PROJECT_ADDRESS);

                string test = string.Empty;
                Parameter testParam = doc.ProjectInformation.LookupParameter("Project GUID");
                if (testParam != null)
                {
                    test = testParam.AsString();
                }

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

                    // Set creationGuid to the "Building ID" row
                    if (info.Member == "Building ID")
                    {
                        projectInfoTable.Rows[rowIndex].Cells["Value"].Value = test;
                    }

                    // Set creationGuid to the "Building GUID" row
                    if (info.Member == "Building GUID")
                    {
                        projectInfoTable.Rows[rowIndex].Cells["Value"].Value = creationGuid;
                    }

                    // Set projectName to the "Building Name" row
                    if (info.Member == "Building Name")
                    {
                        projectInfoTable.Rows[rowIndex].Cells["Value"].Value = projectName;
                    }

                    if (info.Member == "Location")
                    {
                        projectInfoTable.Rows[rowIndex].Cells["Value"].Value = projectAddressParam.AsString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing New Project Info Table: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void InitializeEndProjectInfoTable(DataGridView endProjectInfoTable, Document doc)
        {
            try
            {
                var endProjectInfoList = ProjectInfoModel.GetEndProjectInformationList();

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
    }
}
