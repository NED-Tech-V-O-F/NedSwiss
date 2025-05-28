using NedSwiss.Core.Interfaces;
using NedSwiss.Core.Models;
using NedSwiss.EF.Data;

namespace NedSwiss.EF.Repositories
{
    public class CashFlowRepository : BaseRepository<CashFlow>, ICashFlowRepository
    {
        public CashFlowRepository(ApplicationDbContext context) : base(context) { }
    }
}
