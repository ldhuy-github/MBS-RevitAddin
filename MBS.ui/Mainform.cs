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

namespace MBS_Add_in
{
    public partial class Mainform : Form
    {
        public Mainform(List<AvailableModule> data)
        {
            InitializeComponent();
            LoadDataIntoGrid(data);

            // Handle the CellValueChanged and CurrentCellDirtyStateChanged events
            availableModuleTable.CellValueChanged += AvailableModuleTable_CellValueChanged;
            availableModuleTable.CurrentCellDirtyStateChanged += AvailableModuleTable_CurrentCellDirtyStateChanged;

            // Add sample data to moduleQuantity DataGridView
            ModuleHelper.AddSample(moduleQuantity);

            // Load selected data when the form is loaded
            SelectedDataStore.LoadSelectedModules(availableModuleTable, moduleQuantity);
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
                applyButton.Enabled = true; // Enable the Apply button on change
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }



        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }



        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void CL_SelectedIndexChanged(object sender, EventArgs e)
        {

        }



        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void Mainform_Load(object sender, EventArgs e)
        {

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
            UpdateNextButtonState();
            applyButton.Enabled = true; // Enable the Apply button on change
        }

        private void UpdateNextButtonState()
        {
            // Enable the Next button if at least one row is selected
            nextButton.Enabled = availableModuleTable.Rows.Cast<DataGridViewRow>().Any(row => Convert.ToBoolean(row.Cells["select"].Value));
        }

        private void nextButton_Click(object sender, EventArgs e)
        {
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
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage1;
        }

        private void applyButton_Click(object sender, EventArgs e)
        {
            // Save selected data to the static store
            SelectedDataStore.SaveSelectedModules(availableModuleTable);

            MessageBox.Show("Selected data has been saved temporarily.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

            applyButton.Enabled = false; // Disable the Apply button after saving
        }



        private void dataGridView1_CellContentClick_2(object sender, DataGridViewCellEventArgs e)
        {

        }



        private void CC_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_2(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
