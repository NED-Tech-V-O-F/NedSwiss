using NedSwiss.Core.Enums;
using System.Collections.Generic;

namespace NedSwiss.Core.Models
{
    public class Client
    {
        public int Id { get; set; }        // "NS-0001"
        public string Name { get; set; }
        public string Business { get; set; }
        public Recommendation Recommendation { get; set; }
        public string Services { get; set; }
        public string Contact { get; set; }
        public string? Address { get; set; }

        public string? Notes { get; set; }
        public Category Category { get; set; }
        public string LastContact { get; set; }
        public ContactType ContactType { get; set; }
        public DateTime CreatedAt { get; set; }

        public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
    }
}
