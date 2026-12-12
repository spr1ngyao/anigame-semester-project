using AniGame.Models;
using AniGame.ORM;

namespace AniGame.Repositories;

public class ElementRepository : Repository<Element>
{
    public ElementRepository(IOrmContext orm)
        : base(orm, "Elements")
    {
    }
}