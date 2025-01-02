namespace MBS.ui
{
    internal class ModuleHelper
    {
        

        /// <summary>
        /// This helpers for testing sample in moduleQuantity DataGridView.
        /// </summary>
        /// <param name="dtgv"></param>
        public static void AddSample(DataGridView dtgv)
        {
            // Clear existing rows
            dtgv.Rows.Clear();

            // Add rows with "T001" and "T002"
            dtgv.Rows.Add("T001");
            dtgv.Rows.Add("T002");
            dtgv.Rows.Add("T003");
            dtgv.Rows.Add("T004");
        }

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
    }
}
