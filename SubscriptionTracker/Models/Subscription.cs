namespace SubscriptionTracker.Models
{
    /// <summary>
    /// Reprezentuje jedno předplatné včetně jeho údajů a doménových operací.
    /// </summary>
    public class Subscription
    {
        public const int MonthsPerYear = 12;
        public const int PaymentWarningDays = 7;
        public const string DefaultCategory = "Ostatní";

        private static readonly string[] DefaultCategoryList =
        [
            "Streamování",
            "Hudba",
            "Software",
            "Hry",
            "Cloud",
            "Zpravodajství",
            "Fitness",
            DefaultCategory
        ];

        /// <summary>
        /// Výchozí nabídka kategorií pro nová předplatná.
        /// </summary>
        public static IReadOnlyList<string> DefaultCategories => DefaultCategoryList;

        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = string.Empty;

        public string Category { get; set; } = DefaultCategory;

        public decimal MonthlyPrice { get; set; }

        public DateTime NextPaymentDate { get; set; } = DateTime.Today.AddMonths(1);

        public string Note { get; set; } = string.Empty;

        /// <summary>
        /// Vypočítá roční náklady předplatného na základě měsíční ceny.
        /// </summary>
        public decimal GetAnnualPrice() => MonthlyPrice * MonthsPerYear;

        /// <summary>
        /// Vrátí počet dnů zbývajících do další platby (záporná hodnota znamená prodlení).
        /// </summary>
        public int GetDaysUntilNextPayment(DateTime referenceDate)
        {
            return (NextPaymentDate.Date - referenceDate.Date).Days;
        }

        /// <summary>
        /// Určí, zda je předplatné po termínu platby.
        /// </summary>
        public bool IsOverdue(DateTime referenceDate) => GetDaysUntilNextPayment(referenceDate) < 0;

        /// <summary>
        /// Určí, zda termín platby nastane během varovného intervalu.
        /// </summary>
        public bool IsDueSoon(DateTime referenceDate)
        {
            int daysRemaining = GetDaysUntilNextPayment(referenceDate);
            return daysRemaining >= 0 && daysRemaining <= PaymentWarningDays;
        }

        /// <summary>
        /// Posune datum další platby o jeden měsíc dopředu.
        /// </summary>
        public void AdvancePaymentByOneMonth()
        {
            NextPaymentDate = NextPaymentDate.Date.AddMonths(1);
        }

        /// <summary>
        /// Aktualizuje údaje předplatného podle předaného objektu.
        /// </summary>
        public void UpdateFrom(Subscription updated)
        {
            ArgumentNullException.ThrowIfNull(updated);

            Name = updated.Name;
            Category = updated.Category;
            MonthlyPrice = updated.MonthlyPrice;
            NextPaymentDate = updated.NextPaymentDate.Date;
            Note = updated.Note;
        }

        /// <summary>
        /// Vytvoří kopii předplatného pro bezpečnou editaci v dialogu.
        /// </summary>
        public Subscription Clone()
        {
            return new Subscription
            {
                Id = Id,
                Name = Name,
                Category = Category,
                MonthlyPrice = MonthlyPrice,
                NextPaymentDate = NextPaymentDate,
                Note = Note
            };
        }
    }
}
