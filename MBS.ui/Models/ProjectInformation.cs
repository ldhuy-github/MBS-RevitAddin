using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBS.ui
{
    public class ProjectInformation
    {
        public string Member { get; set; }
        public string Value { get; set; }

        public static List<ProjectInformation> GetNewProjectInformationList()
        {
            return new List<ProjectInformation>
            {
                new ProjectInformation { Member = "Building ID", Value = string.Empty },
                new ProjectInformation { Member = "Building GUID", Value = string.Empty },
                new ProjectInformation { Member = "Building Name", Value = string.Empty },
                new ProjectInformation { Member = "Building Status", Value = "This will get from DB API triggered by Pull Status button" },
                new ProjectInformation { Member = "Location", Value = string.Empty },
                new ProjectInformation { Member = "Start Date/Installation Date", Value = string.Empty },
                new ProjectInformation { Member = "Total Carbon Credits", Value = string.Empty },
                new ProjectInformation { Member = "Total Carbon Loads", Value = string.Empty },

            };
        }

        public static List<ProjectInformation> GetEndProjectInformationList()
        {
            return new List<ProjectInformation>
            {
                new ProjectInformation { Member = "End Date/Disassembly Date", Value = string.Empty },
                new ProjectInformation { Member = "Storage ID", Value = string.Empty },
                new ProjectInformation { Member = "Storage Location", Value = string.Empty },
                new ProjectInformation { Member = "Impacts beyond current system boudnary", Value = string.Empty },
            };
        }
    }
}
