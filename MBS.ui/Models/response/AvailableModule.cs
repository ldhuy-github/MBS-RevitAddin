namespace MBS.ui
{
    public class AvailableModule
    {
        public string moduleId { get; set; }
        public string moduleTypeId { get; set; }
        public int productionYear { get; set; }
        public DateTime productionDate { get; set; }
        public string status { get; set; }
        public string currentLocationId { get; set; }
        public string useCycle { get; set; }
        public DateTime lastUpdateTimestamp { get; set; }
        public string lastUpdatedBy { get; set; }
        public DateTime? installationDate { get; set; }
        public DateTime? disassemblyDate { get; set; }
        public DateTime? usePeriod { get; set; }
        public double? carbonCredits { get; set; }
        public double? carbonLoads { get; set; }
        public double? carbonProductionLast { get; set; }
        public double? carbonDisposalLast { get; set; }
    }
}
