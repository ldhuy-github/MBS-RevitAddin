namespace MBS.ui
{
    public partial class ConfirmationDialog : Form
    {
        public ConfirmationDialog()
        {
            InitializeComponent();
        }
        
        #region Confirm button event 
        private void Confirmbut_Click(object sender, EventArgs e)
        {
            // Call the POST API method here 
            // Example: PostSelectedModulesToAPI();

            DialogResult = DialogResult.OK;
            Close();
        }
        #endregion

        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
