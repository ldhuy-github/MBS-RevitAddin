
namespace MBS.ui
{
    public static class SelectedDataStore
    {
        public static List<string> SelectedModuleIds { get; set; } = new List<string>();
        public static Dictionary<string, int> ModuleTypeCounts { get; set; } = new Dictionary<string, int>();
        public static double TotalCarbonCredits { get; set; } = 0;
        public static double TotalCarbonLoads { get; set; } = 0;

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
                    string moduleId = row.Cells["module_id"].Value.ToString();
                    string moduleTypeId = row.Cells["module_type_id"].Value.ToString();
                    SelectedModuleIds.Add(moduleId);

                    if (ModuleTypeCounts.ContainsKey(moduleTypeId))
                    {
                        ModuleTypeCounts[moduleTypeId]++;
                    }
                    else
                    {
                        ModuleTypeCounts[moduleTypeId] = 1;
                    }

                    if (row.Cells["carbon_credits"].Value != null)
                    {
                        TotalCarbonCredits += Convert.ToDouble(row.Cells["carbon_credits"].Value);
                    }
                    if (row.Cells["carbon_loads"].Value != null)
                    {
                        TotalCarbonLoads += Convert.ToDouble(row.Cells["carbon_loads"].Value);
                    }
                }
            }
        }

        public static void LoadSelectedModules(DataGridView availableModuleTable, DataGridView moduleQuantity, Label carbonCreditsLabel, Label carbonLoadsLabel)
        {            
            foreach (DataGridViewRow row in availableModuleTable.Rows)
            {
                if (SelectedModuleIds.Contains(row.Cells["module_id"].Value.ToString()))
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

            carbonCreditsLabel.Text = $"{TotalCarbonCredits}";
            carbonLoadsLabel.Text = $"{TotalCarbonLoads}";
        }

        public static void Clear()
        {
            SelectedModuleIds.Clear();
            ModuleTypeCounts.Clear();
            TotalCarbonCredits = 0;
            TotalCarbonLoads = 0;
        }
    }
}
