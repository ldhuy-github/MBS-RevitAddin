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
    public partial class ProjectInformationForm : Form
    {
        public ProjectInfoModel ProjectInfo { get; set; }
        private Dictionary<TextBox, string> placeholderMap = new Dictionary<TextBox, string>();
        private readonly string creationGuid;
        private readonly APIMethod apiMethod = new APIMethod();
        private bool isNewProject = false;

        public ProjectInformationForm(ProjectInfoModel projectInfo)
        {
            InitializeComponent();
            ProjectInfo = projectInfo;
            
            this.creationGuid = projectInfo.CreationGUID;

            // Set initial values for text boxes
            textBox1.Text = projectInfo.CreationGUID;
            textBox2.Text = projectInfo.ProjectStatus;
            textBox3.Text = projectInfo.ProjectID;
            
            // Set placeholder map
            placeholderMap[textBox4] = "Enter project name...";
            placeholderMap[textBox5] = "For example, L001";

            // Assign placeholder and hook up events
            foreach (var pair in placeholderMap)
            {
                SetPlaceholder(pair.Key, pair.Value);
                pair.Key.Enter += RemovePlaceholder;
                pair.Key.Leave += AddPlaceholderIfEmpty;
            }

            Load += ProjectInformationForm_Load;
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private async void button2_Click(object sender, EventArgs e) // OK Button
        {
            ProjectInfo.ProjectName = textBox4.Text;
            ProjectInfo.LocationID = textBox5.Text;

            if (isNewProject)
            {
                try
                {
                    var result = await apiMethod.CreateNewProjectAsync(ProjectInfo);
                    if (!result)
                    {
                        MessageBox.Show("❗ Failed to create project. Please check your input and try again.",
                            "API Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"❗ Error during project creation: {ex.Message}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            DialogResult = DialogResult.OK;
            Close();
        }


        private void button1_Click(object sender, EventArgs e) // Cancel button
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void PullStatusForm_Load(object sender, EventArgs e)
        {

        }

        private void SetPlaceholder(TextBox textBox, string placeholder)
        {
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                textBox.Text = placeholder;
                textBox.ForeColor = Color.Gray;
            }
        }

        private void RemovePlaceholder(object sender, EventArgs e)
        {
            if (sender is TextBox textBox && placeholderMap.TryGetValue(textBox, out string placeholder))
            {
                if (textBox.Text == placeholder)
                {
                    textBox.Text = "";
                    textBox.ForeColor = Color.Black;
                }
            }
        }

        private void AddPlaceholderIfEmpty(object sender, EventArgs e)
        {
            if (sender is TextBox textBox && placeholderMap.TryGetValue(textBox, out string placeholder))
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = placeholder;
                    textBox.ForeColor = Color.Gray;
                }
            }
        }
        private async void ProjectInformationForm_Load(object sender, EventArgs e)
        {
            try
            {
                var fetchedData = await apiMethod.GetProjectDataAsync(creationGuid);
                //MessageBox.Show($"{fetchedData.ProjectName}", "Test", MessageBoxButtons.OK);
                if (fetchedData != null)
                {
                    ProjectInfo = fetchedData;
                    ProjectInfo.CreationGUID = creationGuid;
                    isNewProject = false;

                    //textBox1.Text = creationGuid;
                    textBox1.Text = ProjectInfo.CreationGUID;
                    textBox2.Text = ProjectInfo.ProjectStatus;
                    textBox3.Text = ProjectInfo.ProjectID;
                    textBox4.Text = ProjectInfo.ProjectName;
                    textBox5.Text = ProjectInfo.LocationID;

                    // Disable editable fields
                    textBox4.ReadOnly = true;
                    textBox5.ReadOnly = true;
                }
                else
                {
                    // New project
                    isNewProject = true;
                    ProjectInfo.CreationGUID = creationGuid;
                    ProjectInfo.ProjectStatus = "NOT_EXISTED";
                    ProjectInfo.ProjectID = "Automatically assigned later";

                    textBox1.Text = ProjectInfo.CreationGUID;
                    textBox2.Text = ProjectInfo.ProjectStatus;
                    textBox3.Text = ProjectInfo.ProjectID;

                    // Editable fields remain enabled
                    textBox4.ReadOnly = false;
                    textBox5.ReadOnly = false;

                    //MessageBox.Show("Project's CreationGUID does not exist in the database.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Failed to connect to the API.\n\nError: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
