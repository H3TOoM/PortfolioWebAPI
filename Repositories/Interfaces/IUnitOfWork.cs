using System;
using System.Threading.Tasks;
using PortfolioWebAPI.Entities;
using PortfolioWebAPI.Repositories.Interfaces;

namespace PortfolioWebAPI.Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Profile> Profiles { get; }
        IProjectRepository Projects { get; }
        IGenericRepository<Skill> Skills { get; }
        IGenericRepository<Experience> Experiences { get; }
        IGenericRepository<Education> Educations { get; }
        IGenericRepository<Message> Messages { get; }

        Task<int> SaveChangesAsync();
    }
}
