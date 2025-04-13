using System;

namespace MBS.ui.Helpers.PullStatusForm
{
    public static class ProjectInfoFormHelper
    {
        public static bool ValidateStartDate(TextBox textBox)
        {
            string startDateValue = textBox.Text;

            if (string.IsNullOrEmpty(startDateValue))
            {
                //MessageBox.Show("Please input the Start Date/Installation Date.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //return false;
                return true;
            }

            // Validate the input format
            if (!DateTime.TryParseExact(startDateValue, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out _))
            {
                MessageBox.Show("Please input the Start Date/Installation Date in the format yyyy-MM-dd.", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        public static bool ValidateEndDate(DataGridView endProjectInfoTable)
        {
            foreach (DataGridViewRow row in endProjectInfoTable.Rows)
            {
                if (row.Cells["Column1"].Value.ToString() == "End Date/Disassembly Date")
                {
                    string endDateValue = row.Cells["Column2"].Value?.ToString();

                    if (string.IsNullOrEmpty(endDateValue))
                    {
                        MessageBox.Show("Please input the End Date/Disassembly Date.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    // Validate the input format
                    if (!DateTime.TryParseExact(endDateValue, "yyyy/MM/dd", null, System.Globalization.DateTimeStyles.None, out _))
                    {
                        MessageBox.Show("Please input the End Date/Disassembly Date in the format yyyy/MM/dd.", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
            }
            return true;
        }

        

    }
}
