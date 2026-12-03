using Recept.Models;

namespace Recept.Services
{
    //varnar när en kategori når 80% eller 100% av sin veckogräns
    public class LimitWarningObserver : ILimitObserver
    {
        private const int WarningPercent = 80;
        private const int FullWarningPercent = 100;

        private readonly IWarningRepository _warnings;

        public LimitWarningObserver(IWarningRepository warnings)
        {
            _warnings = warnings;
        }
        public string? OnCategoryUsed(Category category, int count, int limit, DateOnly monday)
        {
            //Om gränsen är 0 eller mindre finns inget att räkna procent på och inget attt varna för
            if (limit <= 0)
            {
                return null;
            }

            int percent = count * FullWarningPercent / limit;
            
            if (percent >= FullWarningPercent)
            {
                return $"{category.Name} har nått gränsen ({limit} gånger den här veckan).";
            }
            //80% varningen visas endast en gång per katoegori och vecka
            if (percent >= WarningPercent && !_warnings.HasBeenWarned(category.Id, monday))
            {
                _warnings.MarkAsWarned(category.Id, monday);
                return $"{category.Name} är på {WarningPercent} % av gränsen";
            }

            return null;
        }
    }
}

