using AniGame.Models;
using AniGame.ORM;

namespace AniGame.Repositories;

public class TalentRepository : Repository<Talent>
{
    public TalentRepository(IOrmContext orm)
        : base(orm, "Talents")
    {
    }
}