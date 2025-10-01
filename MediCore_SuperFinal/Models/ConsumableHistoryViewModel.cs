namespace MediCore_SuperFinal.Models
{
    public class ConsumableHistoryViewModel
    {
        public string ActionType { get; set; } = ""; // Created, Requested, Received, Adjusted
        public int ConsumableId { get; set; }
        public string ConsumableName { get; set; } = "";
        public int? Quantity { get; set; }
        public string Notes { get; set; } = "";
        public string DoneBy { get; set; } = "System";
        public DateTime ActionDate { get; set; } = DateTime.Now;
        
    }
    public class ConsumableStockHistoryViewModel
    {
        public List<ConsumableStockHistory> StockHistories { get; set; } = new();
        public List<ConsumableRequest> Requests { get; set; } = new();

        // Filters
        public string Filter { get; set; } = "All"; // Month, Year, All
        public int? WardId { get; set; }

        // Stats
        public Dictionary<string, int> RequestsPerWard { get; set; } = new();
        public Dictionary<string, int> TopConsumables { get; set; } = new();
    }

}
