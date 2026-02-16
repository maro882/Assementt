using Assement.Models;
using Assement.Repo.Genric_Repo;

namespace Assement.Repo.IRepo
{
    public interface ICoach :IGenricRepo<Coach>
    {
        Task<List<Coach>> GetCoach();
        Task<Coach> GetCoach(int id);
    }
}
