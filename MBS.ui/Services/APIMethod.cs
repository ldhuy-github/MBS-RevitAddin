using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Autodesk.Revit.UI;
using Newtonsoft.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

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
        #region Check if CreationGUID exists in the database GET /revit/project-exists
        public async Task<bool> ProjectExistsAsync(string creationGuid)
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync($"http://localhost:8000/bim/project-exists/{creationGuid}"); // replace real API endpoint
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<bool>(responseBody);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"API is not created. An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        #endregion

        #region Fetched existing project data GET /revit/project-info
        public async Task<ProjectInfoModel> GetProjectDataAsync(string creationGuid)
        {
            // Implement the logic to fetch project data from the database
             
            return await Task.FromResult(new ProjectInfoModel
            {
                CreationGUID = creationGuid,
                ProjectStatus = "Status from DB",
                ProjectNumber = "Number from DB",
                ProjectName = "Name from DB",
                ProjectAddress = "Address from DB",
                ProjectStartDate = "2023/01/01",
                //TotalCarbonCredits = 100.0,
                //TotalCarbonLoads = 50.0
            });
        
        }
        #endregion

        #region Get ModuleType data GET/revit/module-types
        public async Task<List<ModuleType>> GetModuleTypesAsync()
        {
            // Implement the logic to fetch module types from the database
            // This is a placeholder implementation
            try
            {
                HttpResponseMessage response = await client.GetAsync("http://localhost:8000/bim/module-types/"); // replace real API endpoint
                response.EnsureSuccessStatusCode();
                string data = await response.Content.ReadAsStringAsync();

                // Deserialize JSON data into a list of ModuleType
                return JsonConvert.DeserializeObject<List<ModuleType>>(data) ?? new List<ModuleType>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"API cannot connect. An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<ModuleType> // this is temporary return value
                {
                    new ModuleType { ModuleTypeID = "T001", CreationGUID = "354975ed-61bb-4a79-b294-95fffe641277" },
                    new ModuleType { ModuleTypeID = "T002", CreationGUID = "8f88f67b-bd9b-49e9-8c01-b078b7262dc9" },
                    new ModuleType { ModuleTypeID = "T003", CreationGUID = "bba9fa8e-6dc0-417c-ac7c-b1fcfde527d6" },
                    new ModuleType { ModuleTypeID = "T004", CreationGUID = "418aa612-3ca0-47cb-9e24-1621da4e61a3" },
                    new ModuleType { ModuleTypeID = "T011", CreationGUID = "df33fcd2-d431-4248-b0c1-3b984b62077e" },
                    new ModuleType { ModuleTypeID = "T012", CreationGUID = "2eeabb0b-6c92-40b2-bf40-eabb158bfe51" },
                    new ModuleType { ModuleTypeID = "T021", CreationGUID = "e616b312-7958-4d42-a0e6-bdc817ff48f8" },
                    new ModuleType { ModuleTypeID = "T022", CreationGUID = "6702e440-7b96-4957-993e-d225d2ac6124" },
                    new ModuleType { ModuleTypeID = "T023", CreationGUID = "fef2a6f6-cdcc-438c-8459-9a0179ec94e9" },
                    new ModuleType { ModuleTypeID = "T031", CreationGUID = "7be5842e-1f5f-42e0-99e7-9d38537aea7a" },
                };
            }
        }

        #endregion

        #region Fetching data GET /revit/available-modules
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

        #region POST /revit/module-use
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

        #region POST /revit/module-end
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
