namespace MediCore_SuperFinal.Models
{
    public class ConsumableHistoryGroupViewModel
    {
        public string ConsumableName { get; set; } = "";
        public List<ConsumableHistoryViewModel> History { get; set; } = new();
    }

}
