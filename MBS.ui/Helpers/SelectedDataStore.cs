
namespace MBS.ui
{
    public static class SelectedDataStore
    {
        public static List<string> SelectedModuleIds { get; set; } = new List<string>();
        public static Dictionary<string, int> ModuleTypeCounts { get; set; } = new Dictionary<string, int>();
        public static double TotalCarbonCredits { get; set; } = 0;
        public static double TotalCarbonLoads { get; set; } = 0;

        #region Save selected modules
        public static void SaveSelectedModules(DataGridView data)
        {
            SelectedModuleIds.Clear();
            ModuleTypeCounts.Clear();
            TotalCarbonCredits = 0;
            TotalCarbonLoads = 0;

            foreach (DataGridViewRow row in data.Rows)
            {
                if (Convert.ToBoolean(row.Cells["select"].Value))
                {
                    string moduleId = row.Cells["moduleId"].Value.ToString();
                    string moduleTypeId = row.Cells["moduleTypeId"].Value.ToString();
                    SelectedModuleIds.Add(moduleId);

                    if (ModuleTypeCounts.ContainsKey(moduleTypeId))
                    {
                        ModuleTypeCounts[moduleTypeId]++;
                    }
                    else
                    {
                        ModuleTypeCounts[moduleTypeId] = 1;
                    }

                    if (row.Cells["carbonCredits"].Value != null)
                    {
                        TotalCarbonCredits += Convert.ToDouble(row.Cells["carbonCredits"].Value);
                    }
                    if (row.Cells["carbonLoads"].Value != null)
                    {
                        TotalCarbonLoads += Convert.ToDouble(row.Cells["carbonLoads"].Value);
                    }
                }
            }
        }
        #endregion

        #region Load selected modules
        public static void LoadSelectedModules(DataGridView availableModuleTable, DataGridView moduleQuantity)
        {            
            foreach (DataGridViewRow row in availableModuleTable.Rows)
            {
                if (SelectedModuleIds.Contains(row.Cells["moduleId"].Value.ToString()))
                {
                    row.Cells["select"].Value = true;
                }
                else
                {
                    row.Cells["select"].Value = false;
                }
            }

            foreach (DataGridViewRow row in moduleQuantity.Rows)
            {
                string moduleTypeId = row.Cells["moduleType"].Value.ToString();
                if (ModuleTypeCounts.ContainsKey(moduleTypeId))
                {
                    row.Cells["selected"].Value = ModuleTypeCounts[moduleTypeId];
                }
                else
                {
                    row.Cells["selected"].Value = 0;
                }
            }

            
        }
        #endregion

        public static void Clear()
        {
            SelectedModuleIds.Clear();
            ModuleTypeCounts.Clear();
            TotalCarbonCredits = 0;
            TotalCarbonLoads = 0;
        }
    }
}
