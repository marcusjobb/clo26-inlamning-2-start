namespace Recept.Services
{//Kommer ihåg vilka 80% varningar som redan visats
    public interface IWarningRepository
    {
        bool HasBeenWarned(int categoryId, DateOnly monday);
            void MarkAsWarned(int categoryId, DateOnly monday);
    }
}
