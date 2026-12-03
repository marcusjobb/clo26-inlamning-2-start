using Recept.Models;

namespace Recept.Services
    //Observer som meddelas när en kategori används i veckoplanen
{
    public interface ILimitObserver
    {
        //Returnerar en varning som visas, eller null om ingen varning behövs
        string? OnCategoryUsed(Category category, int count, int limit, DateOnly monday);
    }
}

