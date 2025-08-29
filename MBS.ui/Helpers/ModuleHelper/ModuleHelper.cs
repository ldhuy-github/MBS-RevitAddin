using Autodesk.Revit.DB;
using MBS.ui.Models;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;
using Color = System.Drawing.Color;
using System.Text.Json;

namespace MBS.ui
{
    internal class ModuleHelper
    {
        /// <summary>
        /// This class contains helper methods for displaying data in the DataGridView.
        /// 1. Populate moduleQuantity DataGridView with RevitLinkType data.
        /// 2. Update module type count.
        /// 
        /// 4. Update carbon credits and loads.
        /// 5. Check and update the check cell based on Inmodel and selected columns.  
        /// 6. Load fetched data from API
        /// 7. Filter function for dtgv
        /// 8. Fetch selected modules from IN_USE or COMPLETED project
        /// </summary>

        #region 1. Populate moduleQuantity DataGridView with RevitLinkType data
        /// <summary>
        /// .
        /// </summary>
        /// <param name="dtgv"></param>
        public static void PopulateModuleQuantityByCreationGUID(DataGridView dtgv, Document doc) //, List<ModuleType> moduleTypes)
        {
            // Clear existing rows
            dtgv.Rows.Clear();

            // ✅ Initialize API access
            APIMethod apiMethod = new APIMethod();

            // ✅ Fetch module types synchronously from the async API
            List<ModuleType> moduleTypes = Task.Run(() => apiMethod.GetModuleTypesAsync()).Result;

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
                    string moduleType = row.Cells["moduleTypeId"].Value.ToString();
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
        //public static void UpdateCarbonCreditsAndLoads(DataGridView dtgv, DataGridView projectInfoTable)
        //{
        //    double totalCarbonCredits = 0;
        //    double totalCarbonLoads = 0;

        //    foreach (DataGridViewRow row in dtgv.Rows)
        //    {
        //        if (Convert.ToBoolean(row.Cells["select"].Value))
        //        {
        //            totalCarbonCredits += Convert.ToDouble(row.Cells["carbonCredits"].Value);
        //            totalCarbonLoads += Convert.ToDouble(row.Cells["carbonLoads"].Value);
        //        }
        //    }

        //    // Update the "Total Carbon Credits" and "Total Carbon Loads" rows
        //    foreach (DataGridViewRow row in projectInfoTable.Rows)
        //    {
        //        if (row.Cells["Member"].Value.ToString() == "Carbon Savings (Credits) from reusing modules")
        //        {
        //            row.Cells["Value"].Value = totalCarbonCredits.ToString();
        //        }
        //        else if (row.Cells["Member"].Value.ToString() == "Carbon Savings (Loads) from reusing modules")
        //        {
        //            row.Cells["Value"].Value = totalCarbonLoads.ToString();
        //        }
        //    }
        //}

        public static (double totalCarbonCredits, double totalCarbonLoads) UpdateCarbonCreditsAndLoads(
            DataGridView dtgv,
            DataGridView projectInfoTable)
        {
            double totalCarbonCredits = 0;
            double totalCarbonLoads = 0;

            foreach (DataGridViewRow row in dtgv.Rows)
            {
                if (Convert.ToBoolean(row.Cells["select"].Value))
                {
                    totalCarbonCredits += Convert.ToDouble(row.Cells["carbonCredits"].Value);
                    totalCarbonLoads += Convert.ToDouble(row.Cells["carbonLoads"].Value);
                }
            }

            // Update the "Total Carbon Credits" and "Total Carbon Loads" rows visually
            foreach (DataGridViewRow row in projectInfoTable.Rows)
            {
                if (row.Cells["Member"].Value.ToString() == "Carbon Savings (Credits) from reusing modules")
                {
                    row.Cells["Value"].Value = totalCarbonCredits.ToString();
                }
                else if (row.Cells["Member"].Value.ToString() == "Carbon Savings (Loads) from reusing modules")
                {
                    row.Cells["Value"].Value = totalCarbonLoads.ToString();
                }
            }

            return (totalCarbonCredits, totalCarbonLoads);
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
        public static void LoadInitialData(string creationGUID, DataGridView dtgv, DataGridView moduleQuantity, List<AvailableModule> fetchedData)
        {
            if (fetchedData != null)
            {
                LoadDataIntoGrid(dtgv, fetchedData);
            }
            else
            {
                SelectedDataStore.LoadSelectedModules(creationGUID, dtgv, moduleQuantity);
            }
        }

        public static void LoadDataIntoGrid(DataGridView dtgv, List<AvailableModule> data)
        {
            if (data == null) return;

            //Clear existing rows
            dtgv.Rows.Clear();

            // Map data to dtgv DataGridView
            foreach (var item in data)
            {
                dtgv.Rows.Add(
                    
                    item.moduleId,
                    item.moduleTypeId,                    
                    item.productionDate.ToString("yyyy-MM-dd"),
                    item.status,
                    item.currentLocationId,
                    item.useCycle,

                    


                    item.carbonCredits,
                    item.carbonLoads,
                    item.carbonProductionLast,
                    item.carbonDisposalLast,
                    false // Assuming 'Select' is a checkbox column, initialize it to false
                );
            }
        }

        private static string lastLoadedTimestamp = "";

        public static async Task<List<AvailableModule>> LoadData(
            DataGridView dtgv,
            DataGridView moduleQuantity,
            ProgressBar progressBar,
            Label timestampLabel)
        {
            try
            {
                progressBar.Visible = true;

                APIMethod apiMethod = new APIMethod();
                List<AvailableModule> fetchedData = await apiMethod.GetAvailableModuleAsync();

                LoadDataIntoGrid(dtgv, fetchedData);
                UpdateModuleTypeCount(dtgv, moduleQuantity);
                ResetCheckColumn(moduleQuantity);

                // Save and display the timestamp
                lastLoadedTimestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                timestampLabel.Text = $"Last loaded: {lastLoadedTimestamp}";

                return fetchedData;
            }
            catch
            {
                MessageBox.Show("Error fetching data", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                timestampLabel.Text = "Last load failed";
                return null;
            }
            finally
            {
                progressBar.Visible = false;
            }
        }

        // Add a method to access the stored timestamp
        public static string GetLastLoadedTimestamp()
        {
            return lastLoadedTimestamp;
        }
        #endregion

        #region 7. Filter function for dtgv
        public static void ShowFilterMenu(
        DataGridView dataGridView,
        int colIndex,
        HashSet<string> filterableColumns,
        Dictionary<string, string> activeFilters)
        {
            string columnName = dataGridView.Columns[colIndex].Name;

            if (!filterableColumns.Contains(columnName)) return;

            // Get unique values
            var uniqueValues = new HashSet<string>();
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                if (!row.IsNewRow)
                {
                    var val = row.Cells[colIndex].Value?.ToString() ?? "(Empty)";
                    uniqueValues.Add(val);
                }
            }

            // Create filter menu
            ContextMenuStrip filterMenu = new ContextMenuStrip();
            foreach (var val in uniqueValues.OrderBy(v => v))
            {
                var item = new ToolStripMenuItem(val);
                item.Checked = activeFilters.ContainsKey(columnName) && activeFilters[columnName] == val;
                item.Click += (s, args) =>
                {
                    foreach (DataGridViewRow row in dataGridView.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            string cellVal = row.Cells[colIndex].Value?.ToString() ?? "(Empty)";
                            row.Visible = (cellVal == val);
                        }
                    }

                    activeFilters[columnName] = val;
                    dataGridView.Columns[columnName].HeaderCell.Style.Font = new Font(dataGridView.Font, FontStyle.Bold);
                    dataGridView.Columns[columnName].HeaderCell.Style.ForeColor = Color.Blue;
                };
                filterMenu.Items.Add(item);
            }

            // Clear filter option
            filterMenu.Items.Add(new ToolStripSeparator());
            var clearItem = new ToolStripMenuItem("Clear Filter");
            clearItem.Click += (s, args) =>
            {
                foreach (DataGridViewRow row in dataGridView.Rows)
                {
                    row.Visible = true;
                }

                if (activeFilters.ContainsKey(columnName))
                {
                    activeFilters.Remove(columnName);
                    dataGridView.Columns[columnName].HeaderCell.Style.Font = dataGridView.Font;
                    dataGridView.Columns[columnName].HeaderCell.Style.ForeColor = Color.Black;
                }
            };
            filterMenu.Items.Add(clearItem);

            // Show menu
            var mousePos = dataGridView.PointToClient(Cursor.Position);
            filterMenu.Show(dataGridView, mousePos);
        }
        #endregion

        #region 8. Fetch selected modules from IN_USE or COMPLETED project
        public static async Task<List<SelectedModule>?> GetSelectedModulesAsync(string projectId)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string requestUrl = $"http://localhost:8080/revit/get-selected-modules?projectId={projectId}";
                    HttpResponseMessage response = await client.GetAsync(requestUrl);

                    if (response.IsSuccessStatusCode)
                    {

                        string json = await response.Content.ReadAsStringAsync();
                        var options = new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        };
                        
                        return JsonSerializer.Deserialize<List<SelectedModule>>(json, options);
                    }
                    else
                    {
                        MessageBox.Show("Failed to fetch selected modules.", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static Dictionary<string, int> CountModulesByType(List<SelectedModule> modules)
        {
            return modules
                .GroupBy(m => m.moduleTypeId)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        #endregion
    }
}

