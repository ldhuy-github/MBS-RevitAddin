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

namespace MBS_Add_in
{
    public partial class Mainform : Form
    {
        public Mainform(List<AvailableModule> data)
        {
            InitializeComponent();
            LoadDataIntoGrid(data);
            // Set the form's border style to FixedDialog
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            // Disable the maximize box
            this.MaximizeBox = false;
        }

        private void LoadDataIntoGrid(List<AvailableModule> data)
        {
            if (data == null) return;
            // dataGridView1.DataSource = data;

            // Clear existing rows 
            availableModuleTable.Rows.Clear();

            // Set the alignment for each column to left
            foreach (DataGridViewColumn column in availableModuleTable.Columns)
            {
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            // Map data to DataGridView rows 
            foreach (var item in data)
            {
                availableModuleTable.Rows.Add(
                    item.module_id,
                    item.module_type_id,
                    item.production_year,
                    item.production_date,
                    item.status,
                    item.location_id,
                    item.last_update,
                    item.last_updated_by,
                    item.installation_date,
                    item.disassembly_date,
                    item.use_period,
                    item.carbon_credits,
                    item.carbon_loads
                );
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void CL_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Logo_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void Mainform_Load(object sender, EventArgs e)
        {

        }
    }
}
