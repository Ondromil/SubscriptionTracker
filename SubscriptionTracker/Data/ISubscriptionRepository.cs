using SubscriptionTracker.Models;

namespace SubscriptionTracker.Data
{
    /// <summary>
    /// Rozhraní pro ukládání a načítání předplatných z trvalého úložiště.
    /// </summary>
    public interface ISubscriptionRepository
    {
        /// <summary>
        /// Načte všechna uložená předplatná.
        /// </summary>
        List<Subscription> LoadAll();

        /// <summary>
        /// Uloží zadanou kolekci předplatných.
        /// </summary>
        void SaveAll(IEnumerable<Subscription> subscriptions);
    }
}
