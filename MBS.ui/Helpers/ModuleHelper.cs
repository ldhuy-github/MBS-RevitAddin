using Autodesk.Revit.DB;

namespace MBS.ui
{
    internal class ModuleHelper
    {
        /// <summary>
        /// This class contains helper methods for displaying data in the DataGridView.
        /// 1. Populate moduleQuantity DataGridView with RevitLinkType data.
        /// 2. Update module type count.
        /// 3. Refresh fetched data.
        /// 4. Update carbon credits and loads.
        /// </summary>

        #region 1. Populate moduleQuantity DataGridView with RevitLinkType data
        /// <summary>
        /// .
        /// </summary>
        /// <param name="dtgv"></param>
        public static void PopulateModuleQuantity(DataGridView dtgv, Document doc)
        {
            // Clear existing rows
            dtgv.Rows.Clear();

            // Dictionary to store unique GetRootID and their instance counts
            Dictionary<string, int> linkTypeCounts = new Dictionary<string, int>();

            // Retrieve all RevitLinkType elements in the document
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            ICollection<Element> linkTypes = collector.OfClass(typeof(RevitLinkType)).ToElements();

            // Iterate through each RevitLinkType element
            foreach (RevitLinkType linkType in linkTypes)
            {
                string rootId = linkType.GetRootId().ToString();

                // Count the number of instances of this RevitLinkType
                int instanceCount = new FilteredElementCollector(doc)
                    .OfClass(typeof(RevitLinkInstance))
                    .Cast<RevitLinkInstance>()
                    .Count(instance => instance.GetTypeId() == linkType.Id);

                // Add to dictionary
                if (!linkTypeCounts.ContainsKey(rootId))
                {
                    linkTypeCounts[rootId] = instanceCount;
                }
            }

            // Populate the DataGridView with the unique GetRootID and instance counts
            foreach (var entry in linkTypeCounts)
            {
                dtgv.Rows.Add(entry.Key, entry.Value);
            }
        }
        #endregion

        #region 2. Update module type count
        public static void UpdateModuleTypeCount(DataGridView selecting, DataGridView current)
        {
            // Dictionary to count modules by type
            Dictionary<string, int> moduleTypeCounts = new Dictionary<string, int>();

            // Count selected modules by type 
            foreach (DataGridViewRow row in selecting.Rows)
            {
                if (Convert.ToBoolean(row.Cells["select"].Value))
                {
                    string moduleType = row.Cells["module_type_id"].Value.ToString();
                    if (moduleTypeCounts.ContainsKey(moduleType))
                    {
                        moduleTypeCounts[moduleType]++;
                    }
                    else
                    {
                        moduleTypeCounts.Add(moduleType, 1);
                    }
                }
            }

            // Update the count in the selected column of moduleQuantity DataGridView
            foreach (DataGridViewRow row in current.Rows)
            {
                string moduleType = row.Cells["moduleType"].Value.ToString();
                if (moduleTypeCounts.ContainsKey(moduleType))
                {
                    row.Cells["selected"].Value = moduleTypeCounts[moduleType];
                }
                else
                {
                    row.Cells["selected"].Value = 0;
                }
            }
        }
        #endregion

        #region 3. Refresh fetched data 
        public static async Task<List<AvailableModule>> RefreshData()
        {
            try
            {
                // Fetch data using GetAvaliableModule 
                APIMethod _getAvailableModule = new APIMethod();
                List<AvailableModule> data = await _getAvailableModule.GetAvailableModuleAsync();
                return data;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<AvailableModule>();
            }


        }
        #endregion

        #region 4. Update carbon credits and loads 
        public static void UpdateCarbonCreditsAndLoads(DataGridView selecting, Label carbonCreditsLabel, Label carbonLoadsLabel)
        {
            double totalCarbonCredits = 0;
            double totalCarbonLoads = 0;

            // Calculate total carbon credits and loads from selected modules 
            foreach (DataGridViewRow row in selecting.Rows)
            {
                if (Convert.ToBoolean(row.Cells["select"].Value))
                {
                    if (row.Cells["carbon_credits"].Value != null)
                    {
                        totalCarbonCredits += Convert.ToDouble(row.Cells["carbon_credits"].Value);
                    }
                    if (row.Cells["carbon_loads"].Value != null)
                    {
                        totalCarbonLoads += Convert.ToDouble(row.Cells["carbon_loads"].Value);
                    }
                }
            }

            // Update the labels
            // Update the labels
            carbonCreditsLabel.Text = $"{totalCarbonCredits}";
            carbonLoadsLabel.Text = $"{totalCarbonLoads}";
            
        }
        #endregion
    }
}
