using MBS;
using System.Collections.Generic;


namespace MBS.ui
{
    public static class SelectedDataStore
    {
        public static List<string> SelectedModuleIds { get; set; } = new List<string>();
        public static Dictionary<string, int> ModuleTypeCounts { get; set; } = new Dictionary<string, int>();

        public static void SaveSelectedModules(DataGridView data)
        {
            SelectedModuleIds.Clear();
            ModuleTypeCounts.Clear();   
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
                }
            }
        }

        public static void LoadSelectedModules(DataGridView availableModuleTable, DataGridView moduleQuantity)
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
        }
    }
}
