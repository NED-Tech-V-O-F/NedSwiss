using NedSwiss.Core.Enums;

namespace NedSwiss.Core.DTOs
{
    public class SupplierDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Business { get; set; }
        public Recommendation Recommendation { get; set; }
        public string Services { get; set; }
        public string Contact { get; set; }
        public string? Address { get; set; }
        public string? Notes { get; set; }
        public Category Category { get; set; }
        public string? LastContact { get; set; }
        public ContactType ContactType { get; set; }
    }
}
