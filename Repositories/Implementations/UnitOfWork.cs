using System;
using System.Threading.Tasks;
using PortfolioWebAPI.Data;
using PortfolioWebAPI.Entities;
using PortfolioWebAPI.Repositories.Interfaces;
using PortfolioWebAPI.Repositories.Implementations;

namespace PortfolioWebAPI.Repositories.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IGenericRepository<Profile>? _profileRepository;
        private IProjectRepository? _projectRepository;
        private IGenericRepository<Skill>? _skillRepository;
        private IGenericRepository<Experience>? _experienceRepository;
        private IGenericRepository<Education>? _educationRepository;
        private IGenericRepository<Message>? _messageRepository;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public IGenericRepository<Profile> Profiles =>
            _profileRepository ??= new GenericRepository<Profile>(_context);

        public IProjectRepository Projects =>
            _projectRepository ??= new ProjectRepository(_context);

        public IGenericRepository<Skill> Skills =>
            _skillRepository ??= new GenericRepository<Skill>(_context);

        public IGenericRepository<Experience> Experiences =>
            _experienceRepository ??= new GenericRepository<Experience>(_context);

        public IGenericRepository<Education> Educations =>
            _educationRepository ??= new GenericRepository<Education>(_context);

        public IGenericRepository<Message> Messages =>
            _messageRepository ??= new GenericRepository<Message>(_context);

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
