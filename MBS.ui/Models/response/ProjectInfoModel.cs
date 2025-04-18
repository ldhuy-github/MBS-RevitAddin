using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBS.ui
{
    public class ProjectInfoModel
    {        
        //Project Information properties 
        public string CreationGUID { get; set; }
        public string ProjectStatus { get; set; }
        public string ProjectID { get; set; }
        public string ProjectName { get; set; }
        public string LocationID { get; set; }
        public string ProjectStartDate { get; set; }
        public double TotalCarbonCredits { get; set; }
        public double TotalCarbonLoads { get; set; }
        //public double 
        public string ProjectEndDate { get; set; }
        public string DestinationLocationID { get; set; }
        public double? DistributedCarbonCredits { get; set; }
        public double? DistributedCarbonLoads { get; set; }

        // Property to store a list of module types
        public List<ModuleType> ModuleTypes { get; set; } = new List<ModuleType>();
    }

}
