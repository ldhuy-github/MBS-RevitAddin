using System;
using System.Windows.Forms;
using Autodesk.Revit.DB;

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

                // Add project information to the New Project table
                projectInfoTable.Rows.Add("Creation GUID", projectInfoModel.CreationGUID);
                projectInfoTable.Rows.Add("Project Status", projectInfoModel.ProjectStatus);
                projectInfoTable.Rows.Add("Project Number", projectInfoModel.ProjectNumber);
                projectInfoTable.Rows.Add("Project Name", projectInfoModel.ProjectName); 
                projectInfoTable.Rows.Add("Project Address", projectInfoModel.ProjectAddress);
                projectInfoTable.Rows.Add("Project Start Date", projectInfoModel.ProjectStartDate);
                // Add rows for Total Carbon Credits and Total Carbon Loads
                projectInfoTable.Rows.Add("Total Carbon Credits", projectInfoModel.TotalCarbonCredits.ToString());
                projectInfoTable.Rows.Add("Total Carbon Loads", projectInfoModel.TotalCarbonLoads.ToString());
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
    }
}
