using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Configuration;
using System.IO;
using System.Net.Mail;
using System.Runtime.InteropServices;
using Outlook = Microsoft.Office.Interop.Outlook;

namespace wsAlfaBeta
{
    public class HelperEmail
    {
        public static void Send(string ToAddress, string Subject, string Body, List<string> Attachments = null)
        {
            if (System.Configuration.ConfigurationManager.AppSettings["EmailOutlook"] == "true")
                SendWithOutlook(ToAddress, Subject, Body, Attachments);
            else
                SendWithoutOutlook(ToAddress, Subject, Body, Attachments);
        }

        #region SendWithoutOutlook
        public static void SendWithoutOutlook(string ToAddress, string Subject, string Body, List<string> Attachments = null,
            string SMTPHost = null, string FromAddress = null,
            string CredentialUser = null, string CredentialPass = null, string CredentialDomain = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(SMTPHost))
                    SMTPHost = System.Configuration.ConfigurationManager.AppSettings["EmailSMTPHost"];
                if (string.IsNullOrWhiteSpace(SMTPHost))
                    throw new Exception("NO SE ESPECIFICO EL SERVIDOR SMTP");
                if (string.IsNullOrWhiteSpace(FromAddress))
                    FromAddress = System.Configuration.ConfigurationManager.AppSettings["EmailFromAddress"];
                if (string.IsNullOrWhiteSpace(FromAddress))
                    throw new Exception("NO SE DEFINIO LA DIRECCION DESDE DONDE SE ENVIA EL CORREO");
                if (string.IsNullOrWhiteSpace(CredentialUser))
                    CredentialUser = System.Configuration.ConfigurationManager.AppSettings["EmailCredentialUser"];
                if (string.IsNullOrWhiteSpace(CredentialUser))
                    throw new Exception("NO SE ESPECIFICO EL USUARIO DEL SERVIDOR SMTP");
                if (string.IsNullOrWhiteSpace(CredentialPass))
                    CredentialPass = System.Configuration.ConfigurationManager.AppSettings["EmailCredentialPass"];
                if (string.IsNullOrWhiteSpace(CredentialDomain))
                    CredentialDomain = System.Configuration.ConfigurationManager.AppSettings["EmailCredentialDomain"];
                if (string.IsNullOrWhiteSpace(CredentialUser))
                    throw new Exception("NO SE ESPECIFICO EL PASSWORD DEL SERVIDOR SMTP");

                MailMessage objeto_mail = new MailMessage();
                SmtpClient client = new SmtpClient();
                client.Port = 25;
                client.Host = SMTPHost;
                client.Timeout = 10000;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = false;
                client.EnableSsl = true;
                if (string.IsNullOrWhiteSpace(CredentialDomain))
                    client.Credentials = new System.Net.NetworkCredential(CredentialUser, CredentialPass);
                else
                    client.Credentials = new System.Net.NetworkCredential(CredentialUser, CredentialPass, CredentialDomain);
                objeto_mail.From = new MailAddress(FromAddress);
                if (!string.IsNullOrWhiteSpace(ToAddress))
                {
                    string[] arrAddTos = ToAddress.Split(new char[] { ';', ',' });
                    foreach (string strAddr in arrAddTos)
                    {
                        if (!string.IsNullOrWhiteSpace(strAddr) &&
                            strAddr.IndexOf('@') != -1)
                        {
                            objeto_mail.To.Add(new MailAddress(strAddr.Trim()));
                        }
                        else
                            throw new Exception("Direccion Erronea: " + ToAddress);
                    }
                }

                objeto_mail.Subject = Subject;
                objeto_mail.Body = Body;
                if (Attachments != null)
                {
                    foreach (string strPath in Attachments)
                    {
                        if (File.Exists(strPath))
                        {
                            objeto_mail.Attachments.Add(new Attachment(strPath));
                        }
                        else
                            throw new Exception("NO SE ENCONTRO EL ARCHIVO A ADJUNTAR: \"" + strPath + "\"");
                    }
                }
                client.Send(objeto_mail);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region SendWithOutlook
        public static void SendWithOutlook(string ToAddress, string Subject, string Body, List<string> Attachments = null,
            string FromAddress = null, string sCc = null, string sBcc = null, BodyType bodyType = BodyType.PlainText)
        {
            try
            {
                //Get Outlook COM objects
                Outlook.Application app = new Outlook.Application();
                Outlook.MailItem newMail = (Outlook.MailItem)app.CreateItem(Outlook.OlItemType.olMailItem);

                //Parse 'ToAddress'
                if (!string.IsNullOrWhiteSpace(ToAddress))
                {
                    string[] arrAddTos = ToAddress.Split(new char[] { ';', ',' });
                    foreach (string strAddr in arrAddTos)
                    {
                        if (!string.IsNullOrWhiteSpace(strAddr) &&
                            strAddr.IndexOf('@') != -1)
                        {
                            newMail.Recipients.Add(strAddr.Trim());
                        }
                        else
                            throw new Exception("Direccion Erronea: " + ToAddress);
                    }
                }
                else
                    throw new Exception("Debe Especificar una Direccion");

                //Parse 'sCc'
                if (!string.IsNullOrWhiteSpace(sCc))
                {
                    string[] arrAddTos = sCc.Split(new char[] { ';', ',' });
                    foreach (string strAddr in arrAddTos)
                    {
                        if (!string.IsNullOrWhiteSpace(strAddr) &&
                            strAddr.IndexOf('@') != -1)
                        {
                            newMail.Recipients.Add(strAddr.Trim());
                        }
                        else
                            throw new Exception("Direccion Erronea: " + sCc);
                    }
                }

                //Is BCC empty?
                if (!string.IsNullOrWhiteSpace(sBcc))
                {
                    newMail.BCC = sBcc.Trim();
                }

                //Resolve all recepients
                if (!newMail.Recipients.ResolveAll())
                {
                    throw new Exception("NO SE PUDIERON RESOLVER LAS DIRECCIONES: " + ToAddress + ";" + sCc);
                }


                //Set type of message
                switch (bodyType)
                {
                    case BodyType.HTML:
                        newMail.HTMLBody = Body;
                        break;
                    case BodyType.RTF:
                        newMail.RTFBody = Body;
                        break;
                    case BodyType.PlainText:
                        newMail.Body = Body;
                        break;
                    default:
                        throw new Exception("ERROR DE FORMATO EN: " + bodyType);
                }


                if (Attachments != null)
                {
                    //Add attachments
                    foreach (string strPath in Attachments)
                    {
                        if (File.Exists(strPath))
                        {
                            newMail.Attachments.Add(strPath);
                        }
                        else
                            throw new Exception("NO SE ENCONTRO EL ARCHIVO A ADJUNTAR: \"" + strPath + "\"");
                    }
                }

                //Add subject
                if (!string.IsNullOrWhiteSpace(Subject))
                    newMail.Subject = Subject;

                Outlook.Accounts accounts = app.Session.Accounts;
                Outlook.Account acc = null;

                //Look for our account in the Outlook
                foreach (Outlook.Account account in accounts)
                {
                    if (FromAddress == null || account.SmtpAddress.Equals(FromAddress, StringComparison.CurrentCultureIgnoreCase))
                    {
                        //Use it
                        acc = account;
                        break;
                    }
                }

                //Did we get the account
                if (acc != null)
                {
                    //Use this account to send the e-mail. 
                    newMail.SendUsingAccount = acc;

                    //And send it
                    ((Outlook._MailItem)newMail).Send();
                }
                else
                {
                    throw new Exception("NO ESTA CONFIGURADA ESTA CUENTA EN OUTLOOK : " + FromAddress);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("NO PUDO ENVIASE EL EMAIL " + ex.Message);
            }
        }
        #endregion
    }

    public enum BodyType
    {
        PlainText,
        RTF,
        HTML
    }
}
