using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore_SuperFinal.Models
{
    public class Consumable
    {
        public int ConsumableID { get; set; }

        [Required]
        public string? Name { get; set; }
        public int QuantityOnHand { get; set; }
        public int ReorderLevel { get; set; } // When to request more
        public DateTime DateAdded { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;

        public int? WardID { get; set; }
        public Ward? Ward { get; set; }

        public ICollection<ConsumableRequest> ConsumableRequests { get; set; } = new List<ConsumableRequest>();
        public ICollection<ConsumableStockHistory> ConsumableStockHistories { get; set; } = new List<ConsumableStockHistory>();
    }

    public class ConsumableRequest
    {
        public int ConsumableRequestId { get; set; }
        public int ConsumableId { get; set; }
        public Consumable? Consumable { get; set; }
        public int? WardID { get; set; }
        public Ward? Ward { get; set; }

        public int RequestedQuantity { get; set; }
        public DateTime RequestDate { get; set; } = DateTime.Now;
        public bool IsReceived { get; set; } = false;
        public DateTime? DateReceived { get; set; }

        public string? RequestedById { get; set; }
    }

    public class ConsumableStockHistory
    {
        internal string? User;

        public int ConsumableStockHistoryId { get; set; }
        public int ConsumableId { get; set; }
        public DateTime ChangeDate { get; set; } = DateTime.Now;
        public int PreviousQuantityOnHand { get; set; }
        public int NewQuantityOnHand { get; set; }
        public string Notes { get; set; } = "";

        public Consumable? Consumable { get; set; }
    }

    public class ConsumableDashboardViewModel
    {
        public int TotalConsumables { get; set; }
        public List<Consumable> LowStockItems { get; set; } = new();
        public List<Consumable>? ConsumablesToTakeStock { get; set; }

    }
}
