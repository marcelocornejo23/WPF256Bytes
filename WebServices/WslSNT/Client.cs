using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Security.Tokens;
using System.Net;
using Microsoft.Web.Services3.Security.Tokens;
using System.Net.Security;
using WslSNT.WebReference;

namespace WslSNT
{
    public class Client
    {
        #region Constructor
        private WebReference.IWebService client;
        private string WsUrl = "";
        private string WsUser = "";
        private string WsPass = "";
        private string User = "";
        private string Pass = "";
        public Client(string WsUrl, string WsUser, string WsPass, string User, string Pass)
        {
            try
            {
                this.WsUrl = WsUrl;
                this.WsUser = WsUser;
                this.WsPass = WsPass;
                this.User = User;
                this.Pass = Pass;
                SetClient();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region SetClient
        private void SetClient()
        {
            client = new WebReference.IWebService();
            client.Url = this.WsUrl;
            UsernameToken token = new UsernameToken(this.WsUser, this.WsPass, PasswordOption.SendPlainText);
            //ws.SetClientCredential<UsernameToken>(token);
            //ws.SetPolicy(new Helpers.UsernameTokenPolicy());
            ServicePointManager.ServerCertificateValidationCallback += new RemoteCertificateValidationCallback(ValidateServerCertificate);
        }
        private bool ValidateServerCertificate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }
        #endregion
    }
}
