using Azure.Identity;
using Azure.Messaging.ServiceBus;
using BankDatabaseAccess.DatabaseOperation;
using System;
using System.Windows.Forms;

namespace BankManagementSystem.EmployeeDashboardForms
{
    public partial class CustomerInfo : Form
    {
        private readonly ServiceBusClient serviceBusClient;
        private readonly ServiceBusSender auditSender;

        public CustomerInfo()
        {
            InitializeComponent();

            var serviceBusNamespace = Environment.GetEnvironmentVariable("SERVICEBUS_NAMESPACE");
            if (string.IsNullOrWhiteSpace(serviceBusNamespace))
            {
                throw new InvalidOperationException("SERVICEBUS_NAMESPACE environment variable is not configured.");
            }

            serviceBusClient = new ServiceBusClient(serviceBusNamespace, new DefaultAzureCredential());
            auditSender = serviceBusClient.CreateSender("customer-info");

            SendViewedMessageAsync();
        }

        private async void SendViewedMessageAsync()
        {
            var message = new ServiceBusMessage("viewed");
            await auditSender.SendMessageAsync(message);
        }
    }
}
