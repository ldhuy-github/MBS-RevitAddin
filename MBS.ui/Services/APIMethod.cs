using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace MBS.ui
{
    internal class APIMethod
    {
        /// <summary>
        /// This includes the API methods for fetching and posting data.
        /// 1. Fetching data
        /// 2. Posting data: ModuleUse
        /// </summary>
        /// 

        #region 1. Fetching data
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

        #region 2. Posting data: ModuleUse
        private static readonly HttpClient client = new HttpClient();

        public static async Task<bool> PostSelectedModuleAsync(List<string> module_id, DateTime installation_date, string location_id)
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
