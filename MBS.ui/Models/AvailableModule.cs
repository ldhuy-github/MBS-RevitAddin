namespace MBS.ui
{
    public class AvailableModule
    {
        public string module_id { get; set; }
        public string module_type_id { get; set; }
        public DateTime production_year { get; set; }
        public DateTime production_date { get; set; }
        public string status { get; set; }
        public string location_id { get; set; }
        public DateTime last_update { get; set; }
        public string last_updated_by { get; set; }
        public DateTime? installation_date { get; set; }
        public DateTime? disassembly_date { get; set; }
        public DateTime? use_period { get; set; }
        public double? carbon_credits { get; set; }
        public double? carbon_loads { get; set; }
    }
}
