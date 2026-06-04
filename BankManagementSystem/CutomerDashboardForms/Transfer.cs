using Azure.Identity;
using Azure.Messaging.ServiceBus;
using Azure.Storage.Blobs;
using BankDatabaseAccess.DatabaseOperation;
using BankDatabaseAccess.EntityModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankManagementSystem.Dashboard_Forms
{
    public partial class Tansfer : Form
    {
        private readonly PersonModel sender;
        private readonly PersonModel receiver = new CustomerModel();

        private readonly ServiceBusClient serviceBusClient;
        private readonly ServiceBusSender auditSender;
        private readonly BlobContainerClient logContainerClient;

        public Tansfer(PersonModel customer)
        {
            sender = customer;
            InitializeComponent();

            var serviceBusNamespace = Environment.GetEnvironmentVariable("SERVICEBUS_NAMESPACE");
            if (string.IsNullOrWhiteSpace(serviceBusNamespace))
            {
                throw new InvalidOperationException("SERVICEBUS_NAMESPACE environment variable is not configured.");
            }

            serviceBusClient = new ServiceBusClient(serviceBusNamespace, new DefaultAzureCredential());
            auditSender = serviceBusClient.CreateSender("transfer");

            var blobAccountUrl = Environment.GetEnvironmentVariable("BLOB_ACCOUNT_URL");
            var logContainerName = Environment.GetEnvironmentVariable("LOG_CONTAINER_NAME") ?? "logs";
            if (string.IsNullOrWhiteSpace(blobAccountUrl))
            {
                throw new InvalidOperationException("BLOB_ACCOUNT_URL environment variable is not configured.");
            }

            logContainerClient = new BlobContainerClient(new Uri(blobAccountUrl), new DefaultAzureCredential())
                .GetParentBlobServiceClient()
                .GetBlobContainerClient(logContainerName);

            logContainerClient.CreateIfNotExists();
        }

        private async void TransferBtn_Click(object senderObj, EventArgs e)
        {
            await SendAuditMessageAsync();
            await WriteTransferLogAsync();
        }

        private async Task SendAuditMessageAsync()
        {
            var messageBody = $"transfer:{DateTimeOffset.UtcNow:o}";
            var message = new ServiceBusMessage(messageBody);
            await auditSender.SendMessageAsync(message);
        }

        private async Task WriteTransferLogAsync()
        {
            var fileName = $"transfer-{DateTimeOffset.UtcNow:yyyyMMddHHmmssfff}.txt";
            var blobClient = logContainerClient.GetBlobClient(Path.Combine("transfers", fileName));
            using (var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(DateTimeOffset.UtcNow.ToString("o"))))
            {
                await blobClient.UploadAsync(stream, overwrite: true);
            }
        }
    }
}
