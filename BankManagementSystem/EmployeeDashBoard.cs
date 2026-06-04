using BankDatabaseAccess.EntityModel;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankManagementSystem
{
    public partial class EmployeeDashBoard : Form
    {
        private readonly PersonModel personModel;
        private readonly IPublicClientApplication publicClientApp;

        public EmployeeDashBoard(PersonModel personModel)
        {
            this.personModel = personModel;
            InitializeComponent();

            var clientId = Environment.GetEnvironmentVariable("AZUREAD_CLIENT_ID");
            var tenantId = Environment.GetEnvironmentVariable("AZUREAD_TENANT_ID");
            if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(tenantId))
            {
                throw new InvalidOperationException("Azure AD configuration is missing. Ensure AZUREAD_CLIENT_ID and AZUREAD_TENANT_ID are set.");
            }

            publicClientApp = PublicClientApplicationBuilder
                .Create(clientId)
                .WithAuthority(AzureCloudInstance.AzurePublic, tenantId)
                .WithDefaultRedirectUri()
                .Build();
        }

        private void DashBoard_Shown(object sender, EventArgs e)
        {
            HomeBtn.PerformClick();
        }

        private void LogoutBtn_Click(object sender, EventArgs e)
        {
            Close();
            new LoginUI().Show();
        }

        private async Task<string> AcquireTokenAsync(IEnumerable<string> scopes)
        {
            var accounts = await publicClientApp.GetAccountsAsync();
            try
            {
                var result = await publicClientApp.AcquireTokenSilent(scopes, accounts.FirstOrDefault()).ExecuteAsync();
                return result.AccessToken;
            }
            catch (MsalUiRequiredException)
            {
                var result = await publicClientApp.AcquireTokenInteractive(scopes).ExecuteAsync();
                return result.AccessToken;
            }
        }
    }
}
