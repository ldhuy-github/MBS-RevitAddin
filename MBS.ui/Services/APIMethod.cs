using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;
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
        #region Fetched project information by GET /revit/project-exists-info
        public async Task<ProjectInfoModel> GetProjectDataAsync(string creationGuid)
        {
            try
            {
                // API Endpoint
                string requestUrl = $"http://localhost:8080/revit/project-exists-info?creation-guid={creationGuid}";
                HttpResponseMessage response = await client.GetAsync(requestUrl);

                // Check API response status
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show($"API request failed with status code: {response.StatusCode} | URL: {requestUrl}", "API request failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }

                // Read and deserialize response
                string responseBody = await response.Content.ReadAsStringAsync();
                var projectList = JsonSerializer.Deserialize<List<ProjectInfoModel>>(responseBody, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                // Return null if no project is found
                if (projectList == null || projectList.Count == 0)
                {
                    Console.WriteLine("No matching project found.");
                    return null;
                }

                // ✅ Get the first project in the list
                var projectData = projectList.First();

                // Map API data to ProjectInfoModel
                return new ProjectInfoModel
                {
                    ProjectStatus = projectData.ProjectStatus,
                    ProjectID = projectData.ProjectID,
                    ProjectName = projectData.ProjectName,
                    LocationID = projectData.LocationID,
                    ProjectStartDate = projectData.ProjectStartDate
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                return null;
            }
        }
        #endregion

        #region Get ModuleType data GET/revit/module-types
        public async Task<List<ModuleType>> GetModuleTypesAsync()
        {
            // Implement the logic to fetch module types from the database
            // This is a placeholder implementation
            try
            {
                HttpResponseMessage response = await client.GetAsync("http://localhost:8080/revit/module-types"); 
                response.EnsureSuccessStatusCode();
                string data = await response.Content.ReadAsStringAsync();

                // ✅ Deserialize API response
                var moduleTypes = JsonConvert.DeserializeObject<List<ModuleType>>(data);

                // ✅ Return parsed data or an empty list if null
                return moduleTypes ?? new List<ModuleType>();
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Failed to connect to API. Please check your network or API service.\n\nError: {ex.Message}",
                                "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // ✅ Return an empty list if API call fails
            return new List<ModuleType>();
        }

        #endregion

        #region Fetching data GET /revit/available-modules
        public async Task<List<AvailableModule>> GetAvailableModuleAsync()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync("http://localhost:8080/revit/module-by-status?status=AVAILABLE");
                    response.EnsureSuccessStatusCode();
                    string data = await response.Content.ReadAsStringAsync();

                    // Deserialize JSON to list of AvailableModule
                    var modules = JsonConvert.DeserializeObject<List<AvailableModule>>(data);

                    // Return the list or an empty list if deserialization returns null
                    return modules ?? new List<AvailableModule>();
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Failed to connect to the API.\n\n{ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error while fetching available modules:\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Return an empty list if anything fails
            return new List<AvailableModule>();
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
        //public static async Task<bool> PostModuleEndAsync(List<string> moduleId, DateTime end_date)
        //{
        //    var postData = new PostModuleEnd
        //    {
        //        moduleId = moduleId,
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
