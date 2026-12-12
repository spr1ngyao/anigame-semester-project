using AniGame.Models;
using AniGame.ORM;

namespace AniGame.Repositories;

public class SeriesRepository : Repository<Series>
{
    public SeriesRepository(IOrmContext orm)
        : base(orm, "Series")
    {
    }
}