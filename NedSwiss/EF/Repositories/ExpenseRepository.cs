using NedSwiss.Core.Interfaces;
using NedSwiss.Core.Models;
using NedSwiss.EF.Data;

namespace NedSwiss.EF.Repositories
{
    public class ExpenseRepository : BaseRepository<Expense>, IExpenseRepository
    {
        public ExpenseRepository(ApplicationDbContext context) : base(context) { }
    }
}
