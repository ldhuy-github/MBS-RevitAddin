using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBS.ui
{
    public class ProjectInfoModel
    {
        public string Member { get; set; }
        public string Value { get; set; }

        public static List<ProjectInfoModel> GetNewProjectInformationList()
        {
            return new List<ProjectInfoModel>
            {
                new ProjectInfoModel { Member = "Building ID", Value = string.Empty },
                new ProjectInfoModel { Member = "Building GUID", Value = string.Empty },
                new ProjectInfoModel { Member = "Building Name", Value = string.Empty },
                new ProjectInfoModel { Member = "Building Status", Value = "This will get from DB API triggered by Pull Status button" },
                new ProjectInfoModel { Member = "Location", Value = string.Empty },
                new ProjectInfoModel { Member = "Start Date/Installation Date", Value = string.Empty },
                new ProjectInfoModel { Member = "Total Carbon Credits", Value = string.Empty },
                new ProjectInfoModel { Member = "Total Carbon Loads", Value = string.Empty },

            };
        }

        public static List<ProjectInfoModel> GetEndProjectInformationList()
        {
            return new List<ProjectInfoModel>
            {
                new ProjectInfoModel { Member = "End Date/Disassembly Date", Value = string.Empty },
                new ProjectInfoModel { Member = "Storage ID", Value = string.Empty },
                new ProjectInfoModel { Member = "Storage Location", Value = string.Empty },
                new ProjectInfoModel { Member = "Impacts beyond current system boudnary", Value = string.Empty },
            };
        }
    }
}
