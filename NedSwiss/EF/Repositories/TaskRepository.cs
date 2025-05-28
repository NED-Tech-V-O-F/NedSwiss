using NedSwiss.Core.Interfaces;
using NedSwiss.Core.Models;
using NedSwiss.EF.Data;
using Task = NedSwiss.Core.Models.Task;

namespace NedSwiss.EF.Repositories
{
    public class TaskRepository : BaseRepository<Task>, ITaskRepository
    {
        public TaskRepository(ApplicationDbContext context) : base(context) { }
    }
}
