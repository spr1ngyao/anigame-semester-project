using AniGame.Models;
using AniGame.ORM;

namespace AniGame.Repositories;

public class CardRepository : Repository<Card>
{
    public CardRepository(IOrmContext orm)
        : base(orm, "Cards")
    {
    }
}