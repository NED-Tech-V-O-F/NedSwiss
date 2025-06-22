using Microsoft.EntityFrameworkCore.Storage;
using NedSwiss.Core.Interfaces;
using NedSwiss.EF.Data;
using System.Threading.Tasks;

namespace NedSwiss.EF.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction _transaction;

        public IEmployeeRepository Employees { get; }
        public IClientRepository Clients { get; }
        public ISupplierRepository Suppliers { get; }
        public ICashFlowRepository CashFlows { get; }
        public IExpenseRepository Expenses { get; }
        public IRevenueRepository Revenues { get; }
        public ITaskRepository Tasks { get; }


        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Employees = new EmployeeRepository(context);
            Clients = new ClientRepository(context);
            Suppliers = new SupplierRepository(context);
            CashFlows = new CashFlowRepository(context);
            Expenses = new ExpenseRepository(context);
            Revenues = new RevenueRepository(context);
            Tasks = new TaskRepository(context);
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
            return _transaction;
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task RollbackAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task CommitAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }
}
