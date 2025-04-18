namespace MBS.ui.Models
{
    public class SelectedModule
    {
        public string moduleId { get; set; }
        public string moduleTypeId { get; set; }
        public string productionDate { get; set; }
        public string projectId { get; set; }
        public int useCycle { get; set; }
        public bool lastCycle { get; set; }
        public double? carbonCredits { get; set; }
        public double? carbonLoads { get; set; }
        public double? carbonProductionLast { get; set; }
        public double? carbonDisposalLast { get; set; }
    }

}
