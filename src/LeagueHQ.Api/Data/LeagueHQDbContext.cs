using Microsoft.EntityFrameworkCore;

namespace LeagueHQ.Api.Data;
public class LeagueHQDbContext : DbContext
{
    public LeagueHQDbContext(DbContextOptions<LeagueHQDbContext> options) : base(options)
    {

    }
}