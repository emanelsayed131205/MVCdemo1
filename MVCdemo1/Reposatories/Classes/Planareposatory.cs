using Microsoft.EntityFrameworkCore;
using MVCdemo1.Context;
using MVCdemo1.Entities;
using MVCdemo1.Reposatories.Interfaces;

namespace MVCdemo1.Reposatories.Classes
{
    public class Planareposatory : IplanReposatory
    {
        private readonly GymDbContext dbContext;

        public Planareposatory(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Plans.AsNoTracking().ToListAsync();
        }
    }
}
