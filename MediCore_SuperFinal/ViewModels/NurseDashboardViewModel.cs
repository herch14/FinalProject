namespace MediCore_SuperFinal.ViewModels
{
    public class NurseDashboardViewModel
    {
        public List<QuickAction> Actions { get; set; } = new();
        public List<RecentInstruction> RecentInstructions { get; set; } = new();

        // KPI Metrics
        public int PatientsTreatedToday { get; set; }
        public int PatientsWaiting { get; set; }
        public int NoShows { get; set; }
        public double AvgTreatmentTime { get; set; }
        public double AvgWaitingTime { get; set; }

        // Chart Data
        public List<int> PatientsTreatedPerHour { get; set; } = new();
        public List<int> PatientsTreatedPerBranch { get; set; } = new();
        public List<int> PatientsTreatedPerDepartment { get; set; } = new();
        public List<string> HourLabels { get; set; } = new();

        
      

        // Branch summary
        public List<BranchSummary> BranchSummaries { get; set; } = new();
        public List<NurseEvent> CalendarEvents { get; set; } = new();
    }

    public class QuickAction
    {
        public string Name { get; set; }
        public string Icon { get; set; }
        public string Url { get; set; }
    }

    public class RecentInstruction
    {
        public string PatientName { get; set; }
        public string Instruction { get; set; }
        public DateTime DateGiven { get; set; }
    }

    public class BranchSummary
    {
        public string BranchId { get; set; }
        public int Queue { get; set; }
        public double AvgWait { get; set; }
        public double AvgTreatment { get; set; }
        public int CountersOpen { get; set; }
    }
    public class NurseEvent
    {
        public int Id { get; set; }                // optional
        public string Title { get; set; } = "";    // text shown in calendar
        public DateTime EventDate { get; set; }    // date-only (time OK too)
        public string? Description { get; set; }   // optional extra details
        public string? Urgency { get; set; }       // optional e.g. "High","Medium","Low"
        public string? Link { get; set; }          // optional link to patient/details
    }
}
