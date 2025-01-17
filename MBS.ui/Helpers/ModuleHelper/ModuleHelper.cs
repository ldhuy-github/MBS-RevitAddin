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
        /// 5. Check and update the check cell based on Inmodel and selected columns.        
        /// </summary>

        #region 1. Populate moduleQuantity DataGridView with RevitLinkType data
        /// <summary>
        /// .
        /// </summary>
        /// <param name="dtgv"></param>
        public static void PopulateModuleQuantity(DataGridView dtgv, Document doc) // change to PopulateModuleQuantityByCreationGUID below
        {
            // Clear existing rows
            dtgv.Rows.Clear();

            // Dictionary to store unique GetRootID and their instance counts
            Dictionary<string, int> linkTypeCounts = new Dictionary<string, int>();

            // Define the GUID of the shared parameter "Module Type ID"
            Guid moduleTypeIdGuid = new Guid("e3ff57f7-98ea-430f-9fda-32e9d71196e5"); // -> Set shared parameter's GUID

            // Retrieve all RevitLinkType elements in the document
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            ICollection<Element> linkTypes = collector.OfClass(typeof(RevitLinkType)).ToElements();

            // Iterate through each RevitLinkType element
            foreach (RevitLinkType linkType in linkTypes)
            {
                // Retrieve the value of the shared parameter "Module Type ID"
                Parameter moduleTypeIdParam = linkType.get_Parameter(moduleTypeIdGuid);
                if (moduleTypeIdParam != null && moduleTypeIdParam.StorageType == StorageType.String)
                {
                    string moduleTypeId = moduleTypeIdParam.AsString();

                    // Only consider those with a non-null value
                    if (!string.IsNullOrEmpty(moduleTypeId))
                    {
                        // Count the number of instances of this RevitLinkType
                        int instanceCount = new FilteredElementCollector(doc)
                            .OfClass(typeof(RevitLinkInstance))
                            .Cast<RevitLinkInstance>()
                            .Count(instance => instance.GetTypeId() == linkType.Id);

                        // Add to dictionary
                        if (!linkTypeCounts.ContainsKey(moduleTypeId))
                        {
                            linkTypeCounts[moduleTypeId] = instanceCount;
                        }
                    }
                }
            }

            // Populate the DataGridView with the unique GetRootID and instance counts
            foreach (var entry in linkTypeCounts)
            {
                dtgv.Rows.Add(entry.Key, entry.Value);
            }
        }

        // test new method to assign Module Type of Linked Models based on their CreationGUID
        public static void PopulateModuleQuantityByCreationGUID(DataGridView dtgv, Document doc, List<ModuleType> moduleTypes)
        {
            // Clear existing rows
            dtgv.Rows.Clear();

            // Dictionary to store unique CreationGUID and their instance counts
            Dictionary<string, int> linkTypeCounts = new Dictionary<string, int>();

            // Retrieve all RevitLinkInstance elements in the document
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            ICollection<Element> linkInstances = collector.OfClass(typeof(RevitLinkInstance)).ToElements();

            // Iterate through each RevitLinkInstance element
            foreach (RevitLinkInstance linkInstance in linkInstances)
            {
                // Get the linked document
                Document linkedDoc = linkInstance.GetLinkDocument();
                if (linkedDoc != null)
                {
                    // Get the CreationGUID of the linked document
                    string creationGUID = linkedDoc.CreationGUID.ToString();

                    // Find the corresponding ModuleTypeID from the moduleTypes list
                    var moduleType = moduleTypes.FirstOrDefault(m => m.CreationGUID == creationGUID);
                    if (moduleType != null)
                    {
                        string moduleTypeId = moduleType.ModuleTypeID;

                        // Count the number of instances of this RevitLinkInstance
                        if (linkTypeCounts.ContainsKey(moduleTypeId))
                        {
                            linkTypeCounts[moduleTypeId]++;
                        }
                        else
                        {
                            linkTypeCounts[moduleTypeId] = 1;
                        }
                    }

                    //// Count the number of instances of this RevitLinkInstance
                    //if (linkTypeCounts.ContainsKey(creationGUID))
                    //{
                    //    linkTypeCounts[creationGUID]++;
                    //}
                    //else
                    //{
                    //    linkTypeCounts[creationGUID] = 1;
                    //}
                }
            }

            // Populate the DataGridView with the unique ModuleTypeID and instance counts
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



        #region 4. Update carbon credits and loads 
        public static void UpdateCarbonCreditsAndLoads(DataGridView availableModuleTable, DataGridView projectInfoTable)
        {
            double totalCarbonCredits = 0;
            double totalCarbonLoads = 0;

            foreach (DataGridViewRow row in availableModuleTable.Rows)
            {
                if (Convert.ToBoolean(row.Cells["select"].Value))
                {
                    totalCarbonCredits += Convert.ToDouble(row.Cells["carbon_credits"].Value);
                    totalCarbonLoads += Convert.ToDouble(row.Cells["carbon_loads"].Value);
                }
            }

            // Update the "Total Carbon Credits" and "Total Carbon Loads" rows
            foreach (DataGridViewRow row in projectInfoTable.Rows)
            {
                if (row.Cells["Member"].Value.ToString() == "Total Carbon Credits")
                {
                    row.Cells["Value"].Value = totalCarbonCredits.ToString();
                }
                else if (row.Cells["Member"].Value.ToString() == "Total Carbon Loads")
                {
                    row.Cells["Value"].Value = totalCarbonLoads.ToString();
                }
            }
        }
        #endregion

        #region 5. Check and update the check cell based on Inmodel and selected columns -> Reset Check Column if Data is reload.
        public static void CheckAndUpdateCells(DataGridView dtgv)
        {
            foreach (DataGridViewRow row in dtgv.Rows)
            {
                int inModelCount = Convert.ToInt32(row.Cells["Inmodel"].Value);
                int selectedCount = Convert.ToInt32(row.Cells["selected"].Value);
                DataGridViewCell checkCell = row.Cells["check"];

                if (inModelCount > selectedCount)
                {
                    checkCell.Value = $"Select {inModelCount - selectedCount} more";
                    checkCell.Style.BackColor = System.Drawing.Color.White;
                }
                else if (inModelCount == selectedCount)
                {
                    checkCell.Value = "OK";
                    checkCell.Style.BackColor = System.Drawing.Color.LightGreen; // Comfortable green color
                }
                else
                {
                    checkCell.Value = "Error";
                    checkCell.Style.BackColor = System.Drawing.Color.LightCoral; // Comfortable red color
                }
            }
        }

        public static void ResetCheckColumn(DataGridView dtgv)
        {
            foreach (DataGridViewRow row in dtgv.Rows)
            {
                DataGridViewCell checkCell = row.Cells["check"];
                checkCell.Value = string.Empty;
                checkCell.Style.BackColor = System.Drawing.Color.White;
            }
        }
        #endregion

        #region 6. Load fetched data from API
        public static void LoadInitialData(DataGridView availableModuleTable, DataGridView moduleQuantity, List<AvailableModule> fetchedData)
        {
            if (fetchedData != null)
            {
                LoadDataIntoGrid(availableModuleTable, fetchedData);
            }
            else
            {
                SelectedDataStore.LoadSelectedModules(availableModuleTable, moduleQuantity);
            }
        }

        public static void LoadDataIntoGrid(DataGridView availableModuleTable, List<AvailableModule> data)
        {
            if (data == null) return;

            //Clear existing rows
            availableModuleTable.Rows.Clear();

            // Map data to availableModuleTable DataGridView
            foreach (var item in data)
            {
                availableModuleTable.Rows.Add(
                    item.module_id,
                    item.module_type_id,
                    item.production_year.ToString("yyyy-MM-dd"),
                    item.production_date.ToString("yyyy-MM-dd"),
                    item.status,
                    item.location_id,
                    item.last_update.ToString("yyyy-MM-dd HH:mm:ss"),
                    item.last_updated_by,
                    item.installation_date?.ToString("yyyy-MM-dd"),
                    item.disassembly_date?.ToString("yyyy-MM-dd"),
                    item.use_period?.ToString("yyyy-MM-dd"),
                    item.carbon_credits,
                    item.carbon_loads,
                    false // Assuming 'Select' is a checkbox column, initialize it to false
                );
            }
        }

        public static async Task<List<AvailableModule>> LoadData(DataGridView availableModuleTable, DataGridView moduleQuantity, ProgressBar progressBar)
        {
            try
            {
                progressBar.Visible = true; // Show the ProgressBar
                APIMethod apiMethod = new APIMethod();
                List<AvailableModule> fetchedData = await apiMethod.GetAvailableModuleAsync();
                LoadDataIntoGrid(availableModuleTable, fetchedData);
                UpdateModuleTypeCount(availableModuleTable, moduleQuantity); // Update the selected column
                ResetCheckColumn(moduleQuantity); // Reset the Check column
                return fetchedData;
            }
            catch
            {
                MessageBox.Show("Error fetching data", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
            finally
            {
                progressBar.Visible = false; // Hide the ProgressBar
            }
        }
        #endregion

        #region 7. selectedModuleTable for displaying those modules that are selected
        public static void DisplaySelectedItems(DataGridView availableModuleTable, DataGridView selectedModuleTable)
        {
            // Clear existing rows in the selectedModuleTable
            selectedModuleTable.Rows.Clear();

            // Add selected rows from availableModuleTable to selectedModuleTable
            foreach (DataGridViewRow row in availableModuleTable.Rows)
            {
                if (Convert.ToBoolean(row.Cells["select"].Value))
                {
                    selectedModuleTable.Rows.Add(
                        row.Cells["module_id"].Value,
                        row.Cells["module_type_id"].Value,
                        row.Cells["production_year"].Value,
                        row.Cells["production_date"].Value,
                        row.Cells["status"].Value,
                        row.Cells["location_id"].Value,
                        row.Cells["last_update"].Value,
                        row.Cells["last_updated_by"].Value,
                        row.Cells["installation_date"].Value,
                        row.Cells["disassembly_date"].Value,
                        row.Cells["use_period"].Value,
                        row.Cells["carbon_credits"].Value,
                        row.Cells["carbon_loads"].Value
                    );
                }
            }
        }
        #endregion
    }
}
