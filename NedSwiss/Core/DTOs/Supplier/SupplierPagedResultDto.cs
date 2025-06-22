using NedSwiss.Core.Models.ViewModels.Finance;
using System.Collections.Generic;

namespace NedSwiss.Core.DTOs
{
    public class SupplierPagedResultDto
    {
        public IEnumerable<SupplierDto> Suppliers { get; set; }
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
   
}
