using Common;
using MBS.Services;
using MBS_Add_in;

namespace MBS.ui
{
    public class UIService : IUIService
    {
        public async void ShowUI()
        {
            try
            {
                // Fetch data using GetAvaliableModule 
                GetAvailableModule _getAvailableModule = new GetAvailableModule();
                List<AvailableModule> data = await _getAvailableModule.GetAvailableModuleAsync();

                // Show Form1
                Mainform form = new Mainform(data);
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
