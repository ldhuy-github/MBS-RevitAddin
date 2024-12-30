using Newtonsoft.Json;

namespace MBS.Services
{
    public class GetAvailableModule
    {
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
    }
}
