//using Common;

//namespace MBS.ui
//{
//    public class UIService : IUIService
//    {
//        public async void ShowUI()
//        {
//            Mainform form = null;
//            try
//            {
//                // Fetch data using GetAvaliableModule 
//                APIMethod _getAvailableModule = new APIMethod();
//                List<AvailableModule> data = await _getAvailableModule.GetAvailableModuleAsync();

//                // Show Form1
//                form = new Mainform(data);
                
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error fetching data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

//                // Show Mainform without data
//                form = new Mainform(new List<AvailableModule>());
//            }
//            finally
//            {
//                form?.ShowDialog();
//            }
//        }
//    }
//}
