using NedSwiss.Core.Interfaces;
using NedSwiss.Core.Models;
using NedSwiss.EF.Data;

namespace NedSwiss.EF.Repositories
{
    public class SupplierRepository : BaseRepository<Supplier>, ISupplierRepository
    {
        public SupplierRepository(ApplicationDbContext context) : base(context) { }
    }
}
