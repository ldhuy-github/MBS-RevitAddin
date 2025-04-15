using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBS.ui.Models
{
    public class ModuleUseRequest
    {
        public List<string> selectedModuleIds { get; set; }
        public string projectId { get; set; }
        public string installationDate { get; set; } // Use yyyy-MM-dd
    }

}
