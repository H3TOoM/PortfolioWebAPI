using System.Collections.Generic;
using System.Threading.Tasks;
using PortfolioWebAPI.Entities;

namespace PortfolioWebAPI.Repositories.Interfaces
{
    public interface IProjectRepository : IGenericRepository<Project>
    {
        Task<IEnumerable<Project>> GetFeaturedAsync();
        Task<IEnumerable<Project>> GetByProfileIdAsync(int profileId);
    }
}
