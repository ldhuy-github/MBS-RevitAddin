namespace MBS.ui
{
    public static class SelectedDataStore
    {
        #region delete later
        public static List<string> SelectedModuleIds { get; set; } = new List<string>();
        public static Dictionary<string, int> ModuleTypeCounts { get; set; } = new Dictionary<string, int>();
        public static double TotalCarbonCredits { get; set; } = 0;
        public static double TotalCarbonLoads { get; set; } = 0;
        #endregion

        // Store selections per project
        private static Dictionary<string, List<string>> ProjectSelectedModuleIds = new();
        private static Dictionary<string, Dictionary<string, int>> ProjectModuleTypeCounts = new();
        private static Dictionary<string, double> ProjectTotalCarbonCredits = new();
        private static Dictionary<string, double> ProjectTotalCarbonLoads = new();

        #region Save selected modules


        public static void SaveSelectedModules(string creationGUID, DataGridView data)
        {
            ProjectSelectedModuleIds[creationGUID] = new List<string>();
            ProjectModuleTypeCounts[creationGUID] = new Dictionary<string, int>();
            ProjectTotalCarbonCredits[creationGUID] = 0;
            ProjectTotalCarbonLoads[creationGUID] = 0;

            foreach (DataGridViewRow row in data.Rows)
            {
                if (Convert.ToBoolean(row.Cells["select"].Value))
                {
                    string moduleId = row.Cells["moduleId"].Value.ToString();
                    string moduleTypeId = row.Cells["moduleTypeId"].Value.ToString();
                    ProjectSelectedModuleIds[creationGUID].Add(moduleId);

                    if (ProjectModuleTypeCounts[creationGUID].ContainsKey(moduleTypeId))
                    {
                        ProjectModuleTypeCounts[creationGUID][moduleTypeId]++;
                    }
                    else
                    {
                        ProjectModuleTypeCounts[creationGUID][moduleTypeId] = 1;
                    }

                    if (row.Cells["carbonCredits"].Value != null)
                    {
                        ProjectTotalCarbonCredits[creationGUID] += Convert.ToDouble(row.Cells["carbonCredits"].Value);
                    }
                    if (row.Cells["carbonLoads"].Value != null)
                    {
                        ProjectTotalCarbonLoads[creationGUID] += Convert.ToDouble(row.Cells["carbonLoads"].Value);
                    }
                }
            }
        }
        #endregion

        #region Load selected modules
        public static void LoadSelectedModules(string creationGUID, DataGridView availableModuleTable, DataGridView moduleQuantity)
        {
            if (!ProjectSelectedModuleIds.ContainsKey(creationGUID))
            {
                // No saved data for this project
                return;
            }

            foreach (DataGridViewRow row in availableModuleTable.Rows)
            {
                if (ProjectSelectedModuleIds[creationGUID].Contains(row.Cells["moduleId"].Value.ToString()))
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
                if (ProjectModuleTypeCounts[creationGUID].ContainsKey(moduleTypeId))
                {
                    row.Cells["selected"].Value = ProjectModuleTypeCounts[creationGUID][moduleTypeId];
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
