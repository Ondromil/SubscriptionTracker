using SubscriptionTracker.Data;
using SubscriptionTracker.Models;

namespace SubscriptionTracker.Services
{
    /// <summary>
    /// Aplikační vrstva spravující kolekci předplatných, filtrování, statistiky a ukládání.
    /// </summary>
    public class SubscriptionManager
    {
        public const string AllCategoriesOption = "Všechny kategorie";

        private readonly ISubscriptionRepository _repository;
        private readonly List<Subscription> _subscriptions = [];

        public IReadOnlyList<Subscription> Subscriptions => _subscriptions.AsReadOnly();

        public SubscriptionManager(ISubscriptionRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        /// <summary>
        /// Načte předplatná z úložiště do paměti.
        /// </summary>
        public void Load()
        {
            List<Subscription> loadedItems = _repository.LoadAll();
            _subscriptions.Clear();
            _subscriptions.AddRange(loadedItems);
        }

        /// <summary>
        /// Uloží aktuální seznam předplatných do úložiště.
        /// </summary>
        public void Save()
        {
            _repository.SaveAll(_subscriptions);
        }

        /// <summary>
        /// Přidá nové předplatné a uloží změnu.
        /// </summary>
        public void Add(Subscription subscription)
        {
            ArgumentNullException.ThrowIfNull(subscription);

            _subscriptions.Add(subscription);
            Save();
        }

        /// <summary>
        /// Aktualizuje existující předplatné podle jeho identifikátoru a uloží změnu.
        /// </summary>
        public bool Update(Subscription updated)
        {
            ArgumentNullException.ThrowIfNull(updated);

            Subscription? existing = FindById(updated.Id);
            if (existing is null)
            {
                return false;
            }

            existing.UpdateFrom(updated);
            Save();
            return true;
        }

        /// <summary>
        /// Odstraní předplatné podle jeho identifikátoru a uloží změnu.
        /// </summary>
        public bool Remove(Guid id)
        {
            Subscription? existing = FindById(id);
            if (existing is null)
            {
                return false;
            }

            _subscriptions.Remove(existing);
            Save();
            return true;
        }

        /// <summary>
        /// Označí předplatné jako zaplacené (posune termín o měsíc) a uloží změnu.
        /// </summary>
        public bool MarkAsPaid(Guid id)
        {
            Subscription? existing = FindById(id);
            if (existing is null)
            {
                return false;
            }

            existing.AdvancePaymentByOneMonth();
            Save();
            return true;
        }

        /// <summary>
        /// Vrátí předplatná filtrovaná podle kategorie a hledaného textu, seřazená podle termínu platby.
        /// </summary>
        public IReadOnlyList<Subscription> GetFiltered(string? category, string? searchText)
        {
            IEnumerable<Subscription> query = _subscriptions;

            if (!string.IsNullOrWhiteSpace(category) &&
                !string.Equals(category, AllCategoriesOption, StringComparison.CurrentCultureIgnoreCase))
            {
                query = query.Where(s =>
                    string.Equals(s.Category, category, StringComparison.CurrentCultureIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string trimmedSearch = searchText.Trim();
                query = query.Where(s =>
                    s.Name.Contains(trimmedSearch, StringComparison.CurrentCultureIgnoreCase) ||
                    s.Note.Contains(trimmedSearch, StringComparison.CurrentCultureIgnoreCase));
            }

            return query
                .OrderBy(s => s.NextPaymentDate)
                .ThenBy(s => s.Name, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }

        /// <summary>
        /// Vrátí seřazený seznam všech dostupných kategorií (výchozích i uživatelských).
        /// </summary>
        public IReadOnlyList<string> GetAvailableCategories()
        {
            return Subscription.DefaultCategories
                .Concat(_subscriptions.Select(s => s.Category))
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct(StringComparer.CurrentCultureIgnoreCase)
                .OrderBy(c => c, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }

        /// <summary>
        /// Vypočítá souhrnné statistiky pro dashboard ze všech uložených předplatných.
        /// </summary>
        public DashboardSummary GetDashboardSummary(DateTime referenceDate)
        {
            int totalCount = _subscriptions.Count;
            decimal totalMonthlyPrice = _subscriptions.Sum(s => s.MonthlyPrice);
            decimal totalAnnualPrice = _subscriptions.Sum(s => s.GetAnnualPrice());

            Subscription? nearestPayment = _subscriptions
                .OrderBy(s => s.NextPaymentDate)
                .ThenBy(s => s.Name, StringComparer.CurrentCultureIgnoreCase)
                .FirstOrDefault();

            int? daysUntilNearest = nearestPayment?.GetDaysUntilNextPayment(referenceDate);

            return new DashboardSummary(
                totalCount,
                totalMonthlyPrice,
                totalAnnualPrice,
                nearestPayment,
                daysUntilNearest);
        }

        private Subscription? FindById(Guid id)
        {
            return _subscriptions.FirstOrDefault(s => s.Id == id);
        }
    }
}
