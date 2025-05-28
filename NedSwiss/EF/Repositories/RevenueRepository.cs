using NedSwiss.Core.Interfaces;
using NedSwiss.Core.Models;
using NedSwiss.EF.Data;

namespace NedSwiss.EF.Repositories
{
    public class RevenueRepository : BaseRepository<Revenue>, IRevenueRepository
    {
        public RevenueRepository(ApplicationDbContext context) : base(context) { }
    }
}
