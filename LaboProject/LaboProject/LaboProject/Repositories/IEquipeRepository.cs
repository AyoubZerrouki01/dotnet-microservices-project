using LaboProject.EF;
using LaboProject.Models;

namespace LaboProject.Repositories
{
    // Interface spécifique pour Equipe
    public interface IEquipeRepository : IBaseRepository<Equipe, long> { }

    // Implémentation spécifique pour Equipe
    public class EquipeRepository : BaseRepository<Equipe, long>, IEquipeRepository
    {
        public EquipeRepository(ApplicationContext context) : base(context) { }
    }
}
