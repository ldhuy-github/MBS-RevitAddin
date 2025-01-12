using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace MBS.ui
{
    public class APIMethod
    {
        /// <summary>
        /// This includes the API methods for fetching and posting data.
        /// 
        /// 
        /// Fetching data GET/available-modules
        /// POST/module-use
        /// </summary>
        /// 
        #region Check if CreationGUID exists in the database GET/project-exists
        public async Task<bool> ProjectExistsAsync(string creationGuid)
        {
            // Implement the logic to check if the project exists in the database
            // This is a placeholder implementation
            // Replace with actual API call
            //return await Task.FromResult(true);
            await Task.CompletedTask;
            return false;
        }
        #endregion

        #region Fetched existing project data GET/project-info
        public async Task<ProjectInfoModel> GetProjectDataAsync(string creationGuid)
        {
            // Implement the logic to fetch project data from the database
            // This is a placeholder implementation
            // Replace with actual API call
            return await Task.FromResult(new ProjectInfoModel
            {
                CreationGUID = creationGuid,
                ProjectStatus = "Status from DB",
                ProjectNumber = "Number from DB",
                ProjectName = "Name from DB",
                ProjectAddress = "Address from DB",
                ProjectStartDate = "2023/01/01",
                TotalCarbonCredits = 100.0,
                TotalCarbonLoads = 50.0
            });
        }
        #endregion

        #region Fetching data GET/available-modules
        public async Task<List<AvailableModule>> GetAvailableModuleAsync()
        {
            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync("http://localhost:8000/bim/available-modules/");
                response.EnsureSuccessStatusCode();
                string data = await response.Content.ReadAsStringAsync();

                // Deserialize JSON data into a list of AvailableModule
                return JsonConvert.DeserializeObject<List<AvailableModule>>(data) ?? new List<AvailableModule>();
            }
        }
        #endregion

        #region POST/module-use
        private static readonly HttpClient client = new HttpClient();

        public static async Task<bool> PostModuleUseAsync(List<string> module_id, DateTime installation_date, string location_id)
        {
            var postData = new PostModuleUse
            {
                module_id = module_id,
                installation_date = installation_date,
                location_id = location_id
            };

            //var json = JsonSerializer.Serialize(postData);
            //var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                //var response = await client.PostAsync("http://localhost:8000/bim/module-use/", content);
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return false;
            }

        }
        #endregion

        #region 3. Posting data: ModuleEnd
        //public static async Task<bool> PostModuleEndAsync(List<string> module_id, DateTime end_date)
        //{
        //    var postData = new PostModuleEnd
        //    {
        //        module_id = module_id,
        //        end_date = end_date
        //    };
        //    var json = JsonSerializer.Serialize(postData);
        //    var content = new StringContent(json, Encoding.UTF8, "application/json");
        //    try
        //    {
        //        var response = await client.PostAsync("http://localhost:8000/bim/module-end/", content);
        //        return true;
        //    }
        //    catch (Exception e)
        //    {
        //        Console.WriteLine(e.Message);
        //        return false;
        //    }
        //}
        #endregion
    }
}
