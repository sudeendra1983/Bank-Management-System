using Azure.Storage.Blobs;
using BankDatabaseAccess.DatabaseOperation;
using BankDatabaseAccess.EntityModel;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankManagementSystem.EmployeeDashboardForms
{
    public partial class Deposit : Form
    {
        public Deposit()
        {
            InitializeComponent();
        }

        private async void DepositBtn_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(AmountTextBox.Text, out var amount))
            {
                MessageBox.Show("Invalid amount.");
                return;
            }

            await CacheLastDepositAsync(amount);
        }

        private async Task CacheLastDepositAsync(decimal amount)
        {
            var blobAccountUrl = Environment.GetEnvironmentVariable("BLOB_ACCOUNT_URL");
            var cacheContainerName = Environment.GetEnvironmentVariable("CACHE_CONTAINER_NAME") ?? "cache";
            if (string.IsNullOrWhiteSpace(blobAccountUrl))
            {
                throw new InvalidOperationException("BLOB_ACCOUNT_URL environment variable is not configured.");
            }

            var blobServiceClient = new BlobServiceClient(new Uri(blobAccountUrl));
            var containerClient = blobServiceClient.GetBlobContainerClient(cacheContainerName);
            containerClient.CreateIfNotExists();

            var blobClient = containerClient.GetBlobClient(Path.Combine("deposits", "last.txt"));
            using (var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(amount.ToString()))){
                await blobClient.UploadAsync(stream, overwrite: true);
            }
        }
    }
}
