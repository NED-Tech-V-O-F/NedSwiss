namespace NedSwiss.Core.Models
{
    public class CashFlow
    {
        public int Id { get; set; }
        public string Date { get; set; }
        public string Description { get; set; }
        public double CashIn { get; set; }
        public double CashOut { get; set; }
        public string Notes { get; set; }
    }
}
