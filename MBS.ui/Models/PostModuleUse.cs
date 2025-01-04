using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBS.ui
{
    public class PostModuleUse
    {
        public List<string> module_id { get; set; }
        public DateTime installation_date { get; set; }
        public string location_id { get; set; }
    }
}
