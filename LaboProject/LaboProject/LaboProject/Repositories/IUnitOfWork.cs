using System;
using System.Threading.Tasks;
using LaboProject.Repositories;

namespace LaboProject.UoW
{
    using LaboProject.EF;
    using LaboProject.Repositories;
    using LaboProject.Models; // Pour l'entité Equipe
    using Microsoft.EntityFrameworkCore;
	public interface IUnitOfWork : IAsyncDisposable
	{
		// Expose tes repos typés
		IBaseRepository<LaboProject.Models.Laboratoire, long> Laboratoires { get; }
		IBaseRepository<LaboProject.Models.Equipe, long> Equipes { get; }

		// Persistance explicite (utile si tu retires SaveChanges des repos)
		Task<int> SaveChangesAsync();

		// (Optionnel) Gestion transactionnelle
		Task BeginTransactionAsync();
		Task CommitAsync();
		Task RollbackAsync();
	}
}
