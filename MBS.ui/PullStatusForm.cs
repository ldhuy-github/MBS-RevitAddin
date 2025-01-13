using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MBS.ui.Helpers.PullStatusForm;

namespace MBS.ui
{
    public partial class PullStatusForm : Form
    {
        public ProjectInfoModel ProjectInfo { get; private set; }

        public PullStatusForm(ProjectInfoModel projectInfo, bool enableTextBoxes)
        {
            InitializeComponent();
            ProjectInfo = projectInfo;

            // Set initial values for text boxes
            textBox1.Text = projectInfo.CreationGUID;
            textBox2.Text = projectInfo.ProjectStatus;
            textBox3.Text = projectInfo.ProjectNumber;
            textBox4.Text = projectInfo.ProjectName;
            textBox5.Text = projectInfo.ProjectAddress;
            textBox6.Text = projectInfo.ProjectStartDate;

            // Enable or disable text boxes based on the parameter
            textBox3.Enabled = enableTextBoxes;
            textBox4.Enabled = enableTextBoxes;
            textBox5.Enabled = enableTextBoxes;
            textBox6.Enabled = enableTextBoxes;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e) // OK button
        {
            // Validate the start date format
            if (!PullStatusFormHelper.ValidateStartDate(textBox6))
            {
                return; // Exit if validation fails
            }

            // Set the ProjectInfo properties to the values of the text boxes
            ProjectInfo.CreationGUID = textBox1.Text;
            ProjectInfo.ProjectStatus = textBox2.Text;
            ProjectInfo.ProjectNumber = textBox3.Text;
            ProjectInfo.ProjectName = textBox4.Text;
            ProjectInfo.ProjectAddress = textBox5.Text;
            ProjectInfo.ProjectStartDate = textBox6.Text;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void button1_Click(object sender, EventArgs e) // Cancel button
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
