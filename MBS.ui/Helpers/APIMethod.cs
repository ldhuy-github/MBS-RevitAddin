using System.Text;
//using System.Text.Json;
//using JsonSerializer = System.Text.Json.JsonSerializer;
using JsonSerializer = Newtonsoft.Json.JsonSerializer;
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
                string requestUrl = $"http://localhost:8080/revit/project-exists-info?creation-guid={creationGuid}";
                HttpResponseMessage response = await client.GetAsync(requestUrl);

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show($"API request failed: {response.StatusCode}\nURL: {requestUrl}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }

                // Read and deserialize response
                string responseBody = await response.Content.ReadAsStringAsync();
                // Deserialize using Newtonsoft
                var projectList = JsonConvert.DeserializeObject<List<ProjectInfoModel>>(responseBody);


                // Return null if no project is found
                if (projectList == null || projectList.Count == 0)
                {
                    Console.WriteLine("No matching project found.");
                    return null;
                }

                // ✅ Get the first project in the list
                var projectData = projectList.First();

                // Map API data to ProjectInfoModel
                //return projectData;
                return new ProjectInfoModel
                {
                    ProjectStatus = projectData.ProjectStatus,
                    ProjectID = projectData.ProjectID,
                    ProjectName = projectData.ProjectName,
                    LocationID = projectData.LocationID,
                    ProjectStartDate = projectData.ProjectStartDate,
                    SelectedModuleIds = projectData.SelectedModuleIds,
                    TotalCarbonCredits = projectData.TotalCarbonCredits,
                    TotalCarbonLoads = projectData.TotalCarbonLoads,
                    ProjectEndDate = projectData.ProjectEndDate,
                    DistributedCarbonCredits = projectData.DistributedCarbonCredits,
                    DistributedCarbonLoads = projectData.DistributedCarbonLoads,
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
                    HttpResponseMessage response = await client.GetAsync("http://localhost:8080/revit/get-available-modules");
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

        #region POST /revit/project-new
        public async Task<bool> CreateNewProjectAsync(ProjectInfoModel project)
        {
            try
            {
                var body = new
                {
                    creationGuid = project.CreationGUID,
                    projectName = project.ProjectName,
                    locationId = project.LocationID
                };

                var json = JsonConvert.SerializeObject(body);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync("http://localhost:8080/revit/create-project", content);

                string responseContent = await response.Content.ReadAsStringAsync(); // ← log this

                //if (!response.IsSuccessStatusCode)
                //{
                //    System.Windows.Forms.MessageBox.Show($"API Error: {response.StatusCode}\n\n{responseContent}", "API Response");
                //}

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Exception: {ex.Message}", "Exception Thrown");
                return false;
            }
        }

        #endregion

        #region PATCH /revit/module-use
        private static readonly HttpClient client = new HttpClient();

        public static async Task<bool> ModuleUseAsync(
            List<string> selectedModuleIds,
            ProjectInfoModel projectInfoModel)
        {
            if (selectedModuleIds == null || selectedModuleIds.Count == 0)
            {
                MessageBox.Show("No modules selected.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            var payload = new
            {
                selectedModuleIds = selectedModuleIds,
                projectId = projectInfoModel.ProjectID,
                installationDate = projectInfoModel.ProjectStartDate.ToString(),
                TotalCarbonCredits = projectInfoModel.TotalCarbonCredits,
                TotalCarbonLoads = projectInfoModel.TotalCarbonLoads
            };

            

            var json = JsonConvert.SerializeObject(payload);

            //MessageBox.Show(json, "Payload Preview", MessageBoxButtons.OK, MessageBoxIcon.Information); // check request body - comment later
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await client.PatchAsync("http://localhost:8080/revit/module-use", content);

                if (response.IsSuccessStatusCode)
                {
                    //MessageBox.Show("Modules successfully marked as IN_USE.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
                else
                {
                    var errorMsg = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"API Error: {response.StatusCode}\n{errorMsg}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection error: {ex.Message}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        #endregion

        #region POST /revit/module-end
        public static async Task<bool> ModuleUseEndAsync(ProjectInfoModel projectInfoModel, List<string> lastCycleModuleIds)
        {
            if (string.IsNullOrEmpty(projectInfoModel.ProjectID) || projectInfoModel.ProjectEndDate == null)
            {
                MessageBox.Show("Project ID or End Date is missing.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            var payload = new
            {
                projectId = projectInfoModel.ProjectID,
                projectEndDate = projectInfoModel.ProjectEndDate,
                //destinationLocationId = projectInfoModel.DestinationLocationID,
                lastCycle = lastCycleModuleIds,
                distributedCarbonCredits = projectInfoModel.DistributedCarbonCredits,
                distributedCarbonLoads = projectInfoModel.DistributedCarbonLoads,
            };

            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await client.PatchAsync("http://localhost:8080/revit/module-use-end", content);

                if (response.IsSuccessStatusCode)
                {
                    string responseMessage = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Module use ended successfully:\n{responseMessage}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
                else
                {
                    var errorMsg = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"API Error: {response.StatusCode}\n{errorMsg}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection error: {ex.Message}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        #endregion
    }
}
