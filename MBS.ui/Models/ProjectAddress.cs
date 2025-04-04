using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MBS.ui
{
    public class ProjectAddress
    {
        public string AddressId { get; set; }
        public string Country { get; set; }
        public string ProvinceSpecialCity { get; set; }
        public string CityDistrictCounty { get; set; }
        public string Town { get; set; }
        public string Village { get; set; }
        public string StreetNameNumber { get; set; }
        public double Longitude { get; set; }
        public double Latitude { get; set; }
        
    }
}
