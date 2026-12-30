using SubscriptionTracker.Models;

namespace SubscriptionTracker.Forms
{
    /// <summary>
    /// Modální dialog pro přidání nového nebo úpravu existujícího předplatného.
    /// </summary>
    public partial class SubscriptionDialog : Form
    {
        private const string AddTitle = "Přidat předplatné";
        private const string EditTitle = "Upravit předplatné";
        private const string DefaultSelectedCategory = "Streamování";

        public Subscription Subscription { get; }

        public SubscriptionDialog(Subscription? existing = null, IEnumerable<string>? availableCategories = null)
        {
            InitializeComponent();

            PopulateCategories(availableCategories);

            if (existing is not null)
            {
                Text = EditTitle;
                Subscription = existing.Clone();
                LoadSubscriptionToControls(Subscription);
            }
            else
            {
                Text = AddTitle;
                Subscription = new Subscription();
                SetDefaultControlValues();
            }
        }

        private void PopulateCategories(IEnumerable<string>? availableCategories)
        {
            string[] categories = Subscription.DefaultCategories
                .Concat(availableCategories ?? [])
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct(StringComparer.CurrentCultureIgnoreCase)
                .OrderBy(c => c, StringComparer.CurrentCultureIgnoreCase)
                .ToArray();

            cmbCategory.Items.AddRange(categories);
        }

        private void LoadSubscriptionToControls(Subscription subscription)
        {
            txtName.Text = subscription.Name;
            cmbCategory.Text = subscription.Category;
            numPrice.Value = Math.Clamp(subscription.MonthlyPrice, numPrice.Minimum, numPrice.Maximum);
            dtpNextPayment.Value = subscription.NextPaymentDate.Date;
            txtNote.Text = subscription.Note;
        }

        private void SetDefaultControlValues()
        {
            cmbCategory.SelectedItem = DefaultSelectedCategory;
            if (cmbCategory.SelectedIndex < 0 && cmbCategory.Items.Count > 0)
            {
                cmbCategory.SelectedIndex = 0;
            }

            dtpNextPayment.Value = DateTime.Today.AddMonths(1);
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs())
            {
                return;
            }

            ApplyControlsToSubscription();
            DialogResult = DialogResult.OK;
            Close();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show(
                    "Zadejte prosím název předplatného.",
                    "Chybějící název",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            return true;
        }

        private void ApplyControlsToSubscription()
        {
            string category = cmbCategory.Text.Trim();

            Subscription.Name = txtName.Text.Trim();
            Subscription.Category = string.IsNullOrWhiteSpace(category)
                ? Subscription.DefaultCategory
                : category;
            Subscription.MonthlyPrice = numPrice.Value;
            Subscription.NextPaymentDate = dtpNextPayment.Value.Date;
            Subscription.Note = txtNote.Text.Trim();
        }
    }
}
