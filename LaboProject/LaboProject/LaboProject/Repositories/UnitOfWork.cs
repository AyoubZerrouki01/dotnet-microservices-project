using System;
using System.Threading.Tasks;
using LaboProject.EF;
using LaboProject.Models;
using LaboProject.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace LaboProject.UoW
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationContext _context;

        // Repos cache (lazy)
        private IBaseRepository<Laboratoire, long> _laboratoires;
        private IBaseRepository<Equipe, long> _equipes;

        // Transaction courante (optionnelle)
        private IDbContextTransaction _transaction;

        public UnitOfWork(ApplicationContext context)
        {
            _context = context;
        }

        public IBaseRepository<Laboratoire, long> Laboratoires
            => _laboratoires ??= new BaseRepository<Laboratoire, long>(_context);

        public IBaseRepository<Equipe, long> Equipes
            => _equipes ??= new BaseRepository<Equipe, long>(_context);

        public Task<int> SaveChangesAsync()
            => _context.SaveChangesAsync();

        public async Task BeginTransactionAsync()
        {
            if (_transaction is not null) return;
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitAsync()
        {
            if (_transaction is null) return;
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }

        public async Task RollbackAsync()
        {
            if (_transaction is null) return;
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }

        public async ValueTask DisposeAsync()
        {
            if (_transaction is not null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
            await _context.DisposeAsync();
        }
    }
}
