using System.Globalization;
using System.Text.Json;
using SubscriptionTracker.Models;
using SubscriptionTracker.Services;

namespace SubscriptionTracker.Forms
{
    /// <summary>
    /// Hlavní okno aplikace Správce předplatných s dashboardem, filtrováním a tabulkou.
    /// </summary>
    public partial class MainForm : Form
    {
        private const string CurrencyFormat = "#,##0.## Kč";
        private const string DateFormat = "dd. MM. yyyy";
        private const string ColumnName = "colName";
        private const string ColumnCategory = "colCategory";
        private const string ColumnPrice = "colPrice";
        private const string ColumnNextPayment = "colNextPayment";
        private const string ColumnStatus = "colStatus";
        private const string ColumnNote = "colNote";

        private static readonly CultureInfo CzechCulture = CultureInfo.GetCultureInfo("cs-CZ");
        private static readonly Color AccentNormalColor = Color.FromArgb(37, 99, 235);
        private static readonly Color AccentWarningColor = Color.FromArgb(217, 119, 6);
        private static readonly Color AccentDangerColor = Color.FromArgb(220, 38, 38);
        private static readonly Color RowWarningBackColor = Color.FromArgb(254, 243, 199);
        private static readonly Color RowDangerBackColor = Color.FromArgb(254, 226, 226);

        private readonly SubscriptionManager _manager;
        private bool _isUpdatingCategoryFilter;

        public MainForm(SubscriptionManager manager)
        {
            _manager = manager ?? throw new ArgumentNullException(nameof(manager));

            InitializeComponent();
            ConfigureGridColumns();
            LoadInitialData();
        }

        private void ConfigureGridColumns()
        {
            dgvSubscriptions.AutoGenerateColumns = false;
            dgvSubscriptions.Columns.Clear();

            dgvSubscriptions.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = ColumnName,
                HeaderText = "Název",
                FillWeight = 24
            });

            dgvSubscriptions.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = ColumnCategory,
                HeaderText = "Kategorie",
                FillWeight = 16
            });

            dgvSubscriptions.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = ColumnPrice,
                HeaderText = "Měsíční cena",
                FillWeight = 15
            });

            dgvSubscriptions.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = ColumnNextPayment,
                HeaderText = "Další platba",
                FillWeight = 14
            });

            dgvSubscriptions.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = ColumnStatus,
                HeaderText = "Stav",
                FillWeight = 16
            });

            dgvSubscriptions.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = ColumnNote,
                HeaderText = "Poznámka",
                FillWeight = 25
            });
        }

        private void LoadInitialData()
        {
            ExecuteStorageOperation(_manager.Load, "Nepodařilo se načíst uložená předplatná.");
            RefreshAllViews();
        }

        private void RefreshAllViews()
        {
            RefreshCategoryFilter();
            RefreshTable();
            RefreshDashboard();
            UpdateActionButtonsState();
        }

        private void RefreshCategoryFilter()
        {
            _isUpdatingCategoryFilter = true;
            try
            {
                string selectedCategory = cmbCategoryFilter.SelectedItem as string
                    ?? SubscriptionManager.AllCategoriesOption;

                cmbCategoryFilter.Items.Clear();
                cmbCategoryFilter.Items.Add(SubscriptionManager.AllCategoriesOption);

                foreach (string category in _manager.GetAvailableCategories())
                {
                    cmbCategoryFilter.Items.Add(category);
                }

                int existingIndex = cmbCategoryFilter.Items.IndexOf(selectedCategory);
                cmbCategoryFilter.SelectedIndex = existingIndex >= 0 ? existingIndex : 0;
            }
            finally
            {
                _isUpdatingCategoryFilter = false;
            }
        }

        private void RefreshTable()
        {
            Guid? previouslySelectedId = GetSelectedSubscription()?.Id;
            string? selectedCategory = cmbCategoryFilter.SelectedItem as string;
            IReadOnlyList<Subscription> filtered = _manager.GetFiltered(selectedCategory, txtSearch.Text);
            DateTime today = DateTime.Today;

            dgvSubscriptions.Rows.Clear();

            foreach (Subscription subscription in filtered)
            {
                int rowIndex = dgvSubscriptions.Rows.Add(
                    subscription.Name,
                    subscription.Category,
                    FormatCurrency(subscription.MonthlyPrice),
                    subscription.NextPaymentDate.ToString(DateFormat, CzechCulture),
                    FormatPaymentStatus(subscription, today),
                    subscription.Note);

                DataGridViewRow row = dgvSubscriptions.Rows[rowIndex];
                row.Tag = subscription;
                ApplyRowHighlight(row, subscription, today);
            }

            RestoreSelection(previouslySelectedId);
            UpdateFilterStatusLabel(filtered.Count, _manager.Subscriptions.Count);
        }

        private void RefreshDashboard()
        {
            DateTime today = DateTime.Today;
            DashboardSummary summary = _manager.GetDashboardSummary(today);

            lblCountValue.Text = summary.TotalCount.ToString(CzechCulture);
            lblCountSubtitle.Text = FormatSubscriptionCountLabel(summary.TotalCount);

            lblMonthlyCostValue.Text = FormatCurrency(summary.TotalMonthlyPrice);
            lblMonthlyCostSubtitle.Text = $"{FormatCurrency(summary.TotalAnnualPrice)} / rok";

            UpdateNearestPaymentCard(summary);
        }

        private void UpdateNearestPaymentCard(DashboardSummary summary)
        {
            if (summary.NearestPayment is null || summary.DaysUntilNearestPayment is null)
            {
                lblNextPaymentValue.Text = "Žádné platby";
                lblNextPaymentSubtitle.Text = "Přidejte první předplatné";
                SetNearestPaymentAccent(AccentNormalColor);
                return;
            }

            Subscription nearest = summary.NearestPayment;
            int daysRemaining = summary.DaysUntilNearestPayment.Value;

            lblNextPaymentValue.Text = nearest.Name;
            lblNextPaymentSubtitle.Text =
                $"{nearest.NextPaymentDate.ToString(DateFormat, CzechCulture)} ({FormatRelativeDays(daysRemaining)})";

            Color accentColor = daysRemaining < 0
                ? AccentDangerColor
                : daysRemaining <= Subscription.PaymentWarningDays
                    ? AccentWarningColor
                    : AccentNormalColor;

            SetNearestPaymentAccent(accentColor);
        }

        private void SetNearestPaymentAccent(Color accentColor)
        {
            pnlCardNextPaymentAccent.BackColor = accentColor;
            lblNextPaymentSubtitle.ForeColor = accentColor;
        }

        private static void ApplyRowHighlight(DataGridViewRow row, Subscription subscription, DateTime today)
        {
            if (subscription.IsOverdue(today))
            {
                row.DefaultCellStyle.BackColor = RowDangerBackColor;
            }
            else if (subscription.IsDueSoon(today))
            {
                row.DefaultCellStyle.BackColor = RowWarningBackColor;
            }
        }

        private void RestoreSelection(Guid? subscriptionId)
        {
            if (subscriptionId is null)
            {
                dgvSubscriptions.ClearSelection();
                return;
            }

            foreach (DataGridViewRow row in dgvSubscriptions.Rows)
            {
                if (row.Tag is Subscription item && item.Id == subscriptionId.Value)
                {
                    row.Selected = true;
                    return;
                }
            }

            dgvSubscriptions.ClearSelection();
        }

        private void UpdateFilterStatusLabel(int visibleCount, int totalCount)
        {
            lblFilterSummary.Text = visibleCount == totalCount
                ? $"Zobrazeno celkem: {totalCount}"
                : $"Zobrazeno {visibleCount} z {totalCount}";
        }

        private void UpdateActionButtonsState()
        {
            bool hasSelection = GetSelectedSubscription() is not null;
            btnEdit.Enabled = hasSelection;
            btnMarkPaid.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
        }

        private Subscription? GetSelectedSubscription()
        {
            if (dgvSubscriptions.SelectedRows.Count == 0)
            {
                return null;
            }

            return dgvSubscriptions.SelectedRows[0].Tag as Subscription;
        }

        private void ExecuteStorageOperation(Action operation, string errorTitle)
        {
            try
            {
                operation();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                MessageBox.Show(
                    $"{errorTitle}\n\nDetail chyby: {ex.Message}",
                    "Chyba při práci se souborem",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using SubscriptionDialog dialog = new(availableCategories: _manager.GetAvailableCategories());
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            ExecuteStorageOperation(
                () => _manager.Add(dialog.Subscription),
                "Nepodařilo se uložit nové předplatné.");
            RefreshAllViews();
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            EditSelectedSubscription();
        }

        private void EditSelectedSubscription()
        {
            Subscription? selected = GetSelectedSubscription();
            if (selected is null)
            {
                return;
            }

            using SubscriptionDialog dialog = new(selected, _manager.GetAvailableCategories());
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            ExecuteStorageOperation(
                () => _manager.Update(dialog.Subscription),
                "Nepodařilo se uložit změny předplatného.");
            RefreshAllViews();
        }

        private void BtnMarkPaid_Click(object? sender, EventArgs e)
        {
            Subscription? selected = GetSelectedSubscription();
            if (selected is null)
            {
                return;
            }

            ExecuteStorageOperation(
                () => _manager.MarkAsPaid(selected.Id),
                "Nepodařilo se aktualizovat termín platby.");
            RefreshAllViews();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            DeleteSelectedSubscription();
        }

        private void DeleteSelectedSubscription()
        {
            Subscription? selected = GetSelectedSubscription();
            if (selected is null)
            {
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                $"Opravdu chcete odstranit předplatné \"{selected.Name}\"?",
                "Potvrzení smazání",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            ExecuteStorageOperation(
                () => _manager.Remove(selected.Id),
                "Nepodařilo se odstranit předplatné.");
            RefreshAllViews();
        }

        private void CmbCategoryFilter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isUpdatingCategoryFilter)
            {
                return;
            }

            RefreshTable();
            UpdateActionButtonsState();
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            RefreshTable();
            UpdateActionButtonsState();
        }

        private void DgvSubscriptions_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateActionButtonsState();
        }

        private void DgvSubscriptions_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditSelectedSubscription();
            }
        }

        private void DgvSubscriptions_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                DeleteSelectedSubscription();
                e.Handled = true;
            }
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            ExecuteStorageOperation(_manager.Save, "Nepodařilo se uložit data při ukončení aplikace.");
        }

        private static string FormatCurrency(decimal amount)
        {
            return amount.ToString(CurrencyFormat, CzechCulture);
        }

        private static string FormatPaymentStatus(Subscription subscription, DateTime today)
        {
            return FormatRelativeDays(subscription.GetDaysUntilNextPayment(today));
        }

        private static string FormatRelativeDays(int days)
        {
            if (days == 0)
            {
                return "Dnes";
            }

            if (days < 0)
            {
                int overdueDays = Math.Abs(days);
                return $"Po termínu ({overdueDays} {FormatDaysUnit(overdueDays)})";
            }

            return $"Za {days} {FormatDaysUnit(days)}";
        }

        private static string FormatDaysUnit(int count)
        {
            return count switch
            {
                1 => "den",
                >= 2 and <= 4 => "dny",
                _ => "dní"
            };
        }

        private static string FormatSubscriptionCountLabel(int count)
        {
            return count switch
            {
                1 => "aktivní předplatné",
                >= 2 and <= 4 => "aktivní předplatná",
                _ => "aktivních předplatných"
            };
        }

        private void tlpDashboard_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
