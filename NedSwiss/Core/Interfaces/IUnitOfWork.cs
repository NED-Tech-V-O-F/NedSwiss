using Microsoft.EntityFrameworkCore.Storage;
using System.Threading.Tasks;

namespace NedSwiss.Core.Interfaces
{
    public interface IUnitOfWork
    {
        IEmployeeRepository Employees { get; }
        IClientRepository Clients { get; }
        ISupplierRepository Suppliers { get; }
        ICashFlowRepository CashFlows { get; }
        IExpenseRepository Expenses { get; }
        IRevenueRepository Revenues { get; }
        ITaskRepository Tasks { get; }

        Task<int> CompleteAsync();
        Task RollbackAsync();
        Task CommitAsync();
        Task<IDbContextTransaction> BeginTransactionAsync();
    }
}
