using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PortfolioWebAPI.Data;
using PortfolioWebAPI.Entities;
using PortfolioWebAPI.Repositories.Interfaces;

namespace PortfolioWebAPI.Repositories.Implementations
{
    public class ProjectRepository : GenericRepository<Project>, IProjectRepository
    {
        public ProjectRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Project>> GetFeaturedAsync()
        {
            return await _dbSet.Where(p => p.Featured).ToListAsync();
        }

        public async Task<IEnumerable<Project>> GetByProfileIdAsync(int profileId)
        {
            return await _dbSet.Where(p => p.ProfileId == profileId).ToListAsync();
        }
    }
}
