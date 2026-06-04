using Azure.Data.AppConfiguration;
using Azure.Identity;
using Azure.Storage.Blobs;
using BankDatabaseAccess.EntityModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankManagementSystem
{
    public partial class CustomerDashBoard : Form
    {
        private readonly PersonModel personModel;
        private readonly List<string> NavigationTrail = new List<string>();

        private readonly ConfigurationClient configurationClient;
        private readonly BlobContainerClient logContainerClient;

        public CustomerDashBoard(PersonModel customer)
        {
            personModel = customer;
            InitializeComponent();

            var appConfigEndpoint = Environment.GetEnvironmentVariable("APPCONFIG_ENDPOINT");
            if (string.IsNullOrWhiteSpace(appConfigEndpoint))
            {
                throw new InvalidOperationException("APPCONFIG_ENDPOINT environment variable is not configured.");
            }

            configurationClient = new ConfigurationClient(new Uri(appConfigEndpoint), new DefaultAzureCredential());

            var blobAccountUrl = Environment.GetEnvironmentVariable("BLOB_ACCOUNT_URL");
            var logContainerName = Environment.GetEnvironmentVariable("LOG_CONTAINER_NAME") ?? "logs";
            if (string.IsNullOrWhiteSpace(blobAccountUrl))
            {
                throw new InvalidOperationException("BLOB_ACCOUNT_URL environment variable is not configured.");
            }

            var blobServiceClient = new BlobServiceClient(new Uri(blobAccountUrl), new DefaultAzureCredential());
            logContainerClient = blobServiceClient.GetBlobContainerClient(logContainerName);
            logContainerClient.CreateIfNotExists();
        }

        private async void LogoutBtn_Click(object sender, EventArgs e)
        {
            await AppendLogoutLogAsync();

            Close();
            new LoginUI().Show();
        }

        private async Task AppendLogoutLogAsync()
        {
            var fileName = $"customer-{personModel?.Id ?? 0}-logout-{DateTimeOffset.UtcNow:yyyyMMdd}.log";
            var blobClient = logContainerClient.GetBlobClient(Path.Combine("customers", fileName));

            var logEntry = DateTimeOffset.UtcNow.ToString("o") + Environment.NewLine;
            using (var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(logEntry)))
            {
                await blobClient.UploadAsync(stream, overwrite: true);
            }
        }
    }
}
