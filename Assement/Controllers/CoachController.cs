using Assement.Models;
using Assement.Repo.IRepo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Assement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoachController : ControllerBase
    {
        readonly ICoach _coach;

        public CoachController(ICoach coach)
        {
            _coach = coach;
        }
        [HttpGet("coches")]
        public async Task<IActionResult> Get()
        {
                var coach = await _coach.GetCoach();
                if (coach == null || !coach.Any()) return NotFound("Error :Not Found");
                var result = coach.GroupBy(x => x.Specailiztion).
                           Select(x => new
                           {
                               Name = x.Key,
                               Coache = x.Select(c => new
                               {
                                   CoachName = c.Name,
                                   CoachExp = c.ExperenceYear,
                                   Coachspecailiztio = c.Specailiztion,
                                   team = new
                                   {
                                       TeamName = c.Team.Name,
                                       TeamCity = c.Team.City,
                                   }

                               }),

                           }).ToList();
                return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            
                var coach = await _coach.GetCoach(id);
                if (coach == null) return NotFound("Error : Not Found");
                var result = new
                {
                    CoachName = coach.Name,
                    Specailiztion = coach.Specailiztion,
                    ExperenceYear = coach.ExperenceYear,
                    Team = new
                    {
                        TeamName = coach.Team.Name,
                        TeamCity = coach.Team.City,
                    },
                    TotalNumberOfPlayers = coach.Team.Player.Count(),
                };
                return Ok(result);
        }
    }
}
