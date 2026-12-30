namespace SubscriptionTracker.Models
{
    /// <summary>
    /// Souhrnné statistiky pro zobrazení v dashboardu aplikace.
    /// </summary>
    public class DashboardSummary
    {
        public int TotalCount { get; }

        public decimal TotalMonthlyPrice { get; }

        public decimal TotalAnnualPrice { get; }

        public Subscription? NearestPayment { get; }

        public int? DaysUntilNearestPayment { get; }

        public DashboardSummary(
            int totalCount,
            decimal totalMonthlyPrice,
            decimal totalAnnualPrice,
            Subscription? nearestPayment,
            int? daysUntilNearestPayment)
        {
            TotalCount = totalCount;
            TotalMonthlyPrice = totalMonthlyPrice;
            TotalAnnualPrice = totalAnnualPrice;
            NearestPayment = nearestPayment;
            DaysUntilNearestPayment = daysUntilNearestPayment;
        }
    }
}
