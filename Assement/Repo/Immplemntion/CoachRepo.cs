using Assement.Database_Connection;
using Assement.Models;
using Assement.Repo.Genric_Repo;
using Assement.Repo.IRepo;
using Microsoft.EntityFrameworkCore;

namespace Assement.Repo.Immplemntion
{
    public class CoachRepo : GenricRepo<Coach>, ICoach
    {
        public CoachRepo(AppDbContext db) : base(db)
        {
        }

        public async Task<List<Coach>> GetCoach()
        {
            return await db.coaches.Include(x => x.Team).Where(x => x.Team != null).ToListAsync();
        }

        public async Task<Coach> GetCoach(int id)
        {
            return await db.coaches.Include(x => x.Team).ThenInclude(p => p.Player).Where(x => x.Team != null).FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
