using SubscriptionTracker.Data;
using SubscriptionTracker.Forms;
using SubscriptionTracker.Services;

namespace SubscriptionTracker
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();

            ISubscriptionRepository repository = new JsonSubscriptionRepository();
            SubscriptionManager manager = new(repository);

            Application.Run(new MainForm(manager));
        }
    }
}
