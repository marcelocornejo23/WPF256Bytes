using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Data.OleDb;
using System.Net.Mail;
using System.Runtime.InteropServices;
using Outlook = Microsoft.Office.Interop.Outlook;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Bdl256
{
    public class bdHelper
    {
        #region SortDataTable
        public DataTable SortDataTable(DataTable dt, string colOrder)
        {
            DataView dv = dt.DefaultView;
            dv.Sort = colOrder;
            dt = dv.ToTable();
            return dt;
        }
        #endregion

        #region SetConnection
        public static string GetBDConnectionString()
        {
            string sqlconstr = "";
            if (Environment.UserDomainName.ToUpper() == System.Configuration.ConfigurationManager.AppSettings["testdomain"]
                                || Environment.UserDomainName.ToUpper() == "PCMARSHALL")
                sqlconstr = System.Configuration.ConfigurationManager.AppSettings["SQLtesting"];
            else
                sqlconstr = System.Configuration.ConfigurationManager.AppSettings["SQLconstring"];
            return sqlconstr;
        }
        public static int GetBDCommandTimeout()
        {
            return Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["SQLtimeout"]);
        }
        #endregion

        #region SetSRVConnection
        public static string GetSRVBDConnectionString()
        {
            string sqlconstr = "";
            if (Environment.UserDomainName.ToUpper() == System.Configuration.ConfigurationManager.AppSettings["testdomain"]
                                || Environment.UserDomainName.ToUpper() == "PCMARSHALL")
                sqlconstr = System.Configuration.ConfigurationManager.AppSettings["SQLSRVtesting"];
            else
                sqlconstr = System.Configuration.ConfigurationManager.AppSettings["SQLSRVconstring"];
            return sqlconstr;
        }
        #endregion

        #region GetData
        public static DataTable GetData(string SpName)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(SpName, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                try
                {
                    oCon.Open();
                    SqlDataAdapter da = new SqlDataAdapter(oCmd);
                    da.Fill(dt);
                }
                catch (Exception exCmd)
                {
                    throw exCmd;
                }
                finally
                {
                    if (oCmd != null)
                        oCmd = null;
                    if (oCon != null)
                        oCon.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }
        #endregion

        #region UpdData
        public static int UpdData(string XmlEntity, string UserLog, string SpName)
        {
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(SpName, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlEntity", SqlDbType.NVarChar).Value = XmlEntity;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                SqlParameter parReturn = new SqlParameter("@Flag", SqlDbType.Int, 4);
                parReturn.Direction = ParameterDirection.ReturnValue;
                oCmd.Parameters.Add(parReturn);
                try
                {
                    oCon.Open();
                    oCmd.ExecuteNonQuery();
                    Flag = (int)parReturn.Value;
                }
                catch (Exception exCmd)
                {
                    throw exCmd;
                }
                finally
                {
                    if (oCmd != null)
                        oCmd = null;
                    if (oCon != null)
                        oCon.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion

        #region RepData
        public static DataTable RepData(string SpName)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(SpName, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                try
                {
                    oCon.Open();
                    SqlDataAdapter da = new SqlDataAdapter(oCmd);
                    da.Fill(dt);
                }
                catch (Exception exCmd)
                {
                    throw exCmd;
                }
                finally
                {
                    if (oCmd != null)
                        oCmd = null;
                    if (oCon != null)
                        oCon.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }
        #endregion

        #region UpdCollections
        public static int UpdCollections(string XmlEntities, string UserLog, string SpName)
        {
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(SpName, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlEntities", SqlDbType.NVarChar).Value = XmlEntities;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                SqlParameter parReturn = new SqlParameter("@Flag", SqlDbType.Int, 4);
                parReturn.Direction = ParameterDirection.ReturnValue;
                oCmd.Parameters.Add(parReturn);
                try
                {
                    oCon.Open();
                    oCmd.ExecuteNonQuery();
                    Flag = (int)parReturn.Value;
                }
                catch (Exception exCmd)
                {
                    throw exCmd;
                }
                finally
                {
                    if (oCmd != null)
                        oCmd = null;
                    if (oCon != null)
                        oCon.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion

        #region SerializeObjectToXML
        public static string SerializeObjectToXML(object obj)
        {
            try
            {
                string xmlText;
                Type objectType = obj.GetType();
                XmlSerializer xmlSerializer = new XmlSerializer(objectType);
                MemoryStream memoryStream = new MemoryStream();
                using (XmlTextWriter xmlTextWriter =
                    new XmlTextWriter(memoryStream, Encoding.UTF8) { Formatting = System.Xml.Formatting.Indented })
                {
                    xmlSerializer.Serialize(xmlTextWriter, obj);
                    memoryStream = (MemoryStream)xmlTextWriter.BaseStream;
                    xmlText = new UTF8Encoding().GetString(memoryStream.ToArray());
                    memoryStream.Dispose();
                    xmlText = xmlText.Replace("utf-8", "ISO-8859-1");
                    return xmlText;
                }
            }
            catch (Exception e)
            {
                System.Diagnostics.Debug.Write(e.ToString());
                return null;
            }
        }
        #endregion
    }

    public class fnHelper
    {
        #region ConvertToInteger
        public static Int32 ConvertToInt32(string Value)
        {
            Int32 Result = 0;
            try
            {
                if (!String.IsNullOrEmpty(Value))
                    Result = Convert.ToInt32(Value);
            }
            catch { }
            return Result;
        }

        public static Int32 ConvertToInt32(object Value)
        {
            Int32 Result = 0;
            try
            {
                if (!String.IsNullOrEmpty(Value.ToString()))
                    Result = Convert.ToInt32(Value);
            }
            catch { }
            return Result;
        }

        public static Int16 ConvertToInt16(object Value)
        {
            Int16 Result = 0;
            try
            {
                if (!String.IsNullOrEmpty(Value.ToString()))
                    Result = Convert.ToInt16(Value);
            }
            catch { }
            return Result;
        }

        public static Int64 ConvertToInt64(object Value)
        {
            Int64 Result = 0;
            try
            {
                if (!String.IsNullOrEmpty(Value.ToString()))
                    Result = Convert.ToInt64(Value);
            }
            catch { }
            return Result;
        }
        public static Int64 ConvertToInt64(string Value)
        {
            Int64 Result = 0;
            try
            {
                if (!String.IsNullOrEmpty(Value))
                    Result = Convert.ToInt64(Value);
            }
            catch { }
            return Result;
        }
        #endregion

        #region ConvertToDecimal
        public static Decimal ConvertToDecimal(string Value)
        {
            Decimal Result = 0;
            try
            {
                if (!String.IsNullOrEmpty(Value))
                    Result = Convert.ToDecimal(Value.ToString());
            }
            catch { }
            return Result;
        }

        public static Decimal ConvertToDecimal(object Value)
        {
            Decimal Result = (decimal)0;
            try
            {
                string value = Value.ToString();
                value = value.Replace("$", "");
                if (!String.IsNullOrEmpty(value))
                    Result = Convert.ToDecimal(value);
            }
            catch { }
            return Result;
        }
        #endregion

        #region ConverToBoolean
        public static bool? ConvertToBoolean(object Value)
        {
            bool? Result = null;
            try
            {
                if (!String.IsNullOrEmpty(Value.ToString()))
                    Result = Convert.ToBoolean(Value);
            }
            catch { }
            return Result;
        }

        public static bool ConvertToBool(object Value)
        {
            bool Result = false;
            try
            {
                if (!String.IsNullOrEmpty(Value.ToString()))
                    Result = Convert.ToBoolean(Value);
            }
            catch { }
            return Result;
        }
        #endregion

        #region ConvertToDateTime
        public static int DaysDiff(DateTime DateIni, DateTime DateEnd)
        {
            int RetVal = 0;
            TimeSpan tSpan = DateEnd - DateIni;
            RetVal = tSpan.Days;
            return RetVal;
        }
        public static DateTime ConvertToDateTime(object Value)
        {
            DateTime Result = new DateTime(2001, 01, 01);
            try
            {
                if (!String.IsNullOrEmpty(Value.ToString()))
                    Result = (DateTime)(Value);
            }
            catch { }
            return Result;
        }
        public static DateTime ConvertToYYYYMMDDDateTime(string Value)
        {
            DateTime Result = new DateTime(2001, 01, 01);
            try
            {
                int yy = Convert.ToInt32(Value.Substring(0, 4));
                int mm = Convert.ToInt32(Value.Substring(4, 2));
                int dd = Convert.ToInt32(Value.Substring(6, 2));
                Result = new DateTime(yy, mm, dd);
            }
            catch { }
            return Result;
        }
        public static string ConvertToYYMM(object Value)
        {
            DateTime Date = new DateTime(2000, 01, 01);
            try
            {
                if (!String.IsNullOrEmpty(Value.ToString()))
                    Date = (DateTime)(Value);
            }
            catch { }
            return StrZero(Date.Year, 4).Substring(2, 2) + StrZero(Date.Month, 2);
        }

        public static string ConvertToDD_MM_YYYY(object Value)
        {
            DateTime Date = new DateTime(2000, 01, 01);
            try
            {
                if (!String.IsNullOrEmpty(Value.ToString()))
                    Date = (DateTime)(Value);
            }
            catch { }
            return StrZero(Date.Day, 2) + "/" + StrZero(Date.Month, 2) + "/" + StrZero(Date.Year, 4);
        }
        public static string ConvertToDD_MM_YY(object Value)
        {
            DateTime Date = new DateTime(2000, 01, 01);
            try
            {
                if (!String.IsNullOrEmpty(Value.ToString()))
                    Date = (DateTime)(Value);
            }
            catch { }
            return StrZero(Date.Day, 2) + "/" + StrZero(Date.Month, 2) + "/" + StrZero(Date.Year, 4).Substring(2, 2);
        }

        public static string ConvertToYYYY_MM_DD(object Value)
        {
            DateTime Date = new DateTime(2000, 01, 01);
            try
            {
                if (!String.IsNullOrEmpty(Value.ToString()))
                    Date = (DateTime)(Value);
            }
            catch { }
            return StrZero(Date.Year, 4) + "-" + StrZero(Date.Month, 2) + "-" + StrZero(Date.Day, 2);
        }

        public static string DateToMM_DD_YYYY(DateTime Date)
        {
            string retval = "";
            if (Date.Year > 2001)
                retval = StrZero(Date.Month, 2) + "/" + StrZero(Date.Day, 2) + "/" + StrZero(Date.Year, 4);
            return retval;
        }
        #endregion

        #region Generics
        public static string StrZero(int i, int Lenght)
        {
            string result = i.ToString();
            result = result.Trim();
            if (result.Length >= Lenght)
                return result.Substring(0, Lenght);
            else
            {
                string zeros = "";
                for (int j = 1; j <= Lenght - result.Length; j++)
                {
                    zeros = zeros + "0";
                }
                return zeros + result;
            }
        }
        public static string DateToYYYYMMDD(DateTime Date)
        {
            return StrZero(Date.Year, 4) + StrZero(Date.Month, 2) + StrZero(Date.Day, 2);
        }
        public static string DateToYYMM(DateTime Date)
        {
            return StrZero(Date.Year, 4).Substring(2, 2) + StrZero(Date.Month, 2);
        }
        public static string DateToANSI(DateTime Date)
        {
            return Date.ToString("yyyy-MM-dd HH:mm:ss.fff");
        }
        public static int CharCount(string Value, string Search)
        {
            int RetVal = 0;
            for (int i = 1; i <= Value.Length - 1; i++)
            {
                if (Value.Substring(i, 1) == Search)
                {
                    RetVal++;
                }
            }
            return RetVal;
        }
        #endregion
    }

    public class ExcelHelper
    {
        #region ExeclToDataTable
        public static DataTable Read(string FileName, bool useFirstRowAsColumnName = false)
        {
            DataTable dt = new DataTable();
            Microsoft.Office.Interop.Excel.Application xlApp;
            Microsoft.Office.Interop.Excel.Workbook xlWorkBook;
            Microsoft.Office.Interop.Excel.Worksheet xlWorkSheet;
            Microsoft.Office.Interop.Excel.Range range;
            var misValue = Type.Missing;
            xlApp = new Microsoft.Office.Interop.Excel.Application();
            xlWorkBook = xlApp.Workbooks.Open(FileName, misValue, misValue,
            misValue, misValue, misValue, misValue, misValue, misValue,
            misValue, misValue, misValue, misValue, misValue, misValue);

            // seleccion de la hoja de calculo

            // get_item() devuelve object y numera las hojas a partir de 1
            xlWorkSheet = (Microsoft.Office.Interop.Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);



            try
            {
                //seleccion rango activo
                range = xlWorkSheet.UsedRange;
                object[,] values = (object[,])range.Value2;
                int rowCount = range.Rows.Count;
                int colCount = range.Columns.Count;
                for (int col = 1; col <= colCount; col++)
                {
                    dt.Columns.Add("COL" + col.ToString());
                }
                for (int row = 2; row <= rowCount; row++)
                {
                    var arr = new object[colCount];
                    for (row = useFirstRowAsColumnName ? 1 : 0; row < rowCount; row++)
                    {
                        for (int col = 1; col <= colCount; col++)
                            arr[col - 1] = values[row + 1, col];
                        dt.Rows.Add(arr);
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                xlWorkBook.Close();
                xlApp.Quit();
                releaseObject(xlWorkSheet);
                releaseObject(xlWorkBook);
                releaseObject(xlApp);
            }
            return dt;
        }
        #endregion

        #region releaseObject
        public static void releaseObject(object obj)
        {
            try
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                obj = null;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                obj = null;
                GC.Collect();
            }
        }
        #endregion

        #region ReadExcel
        //public static DataTable ReadExcel(string FileName)
        //{
        //    IExcelDataReader excelReader;
        //    FileStream stream = File.Open(FileName, FileMode.Open, FileAccess.Read);
        //    if (FileName.EndsWith(".xlsx"))
        //        excelReader = ExcelReaderFactory.CreateOpenXmlReader(stream);
        //    else
        //        excelReader = ExcelReaderFactory.CreateBinaryReader(stream);
        //    excelReader.IsFirstRowAsColumnNames = true;
        //    DataSet result = excelReader.AsDataSet();
        //    return result.Tables[0];
        //}
        #endregion
    }

    public class EmailHelper
    {
        public static void Send(string ToAddress, string Subject, string Body, string Priority = "N", List<string> Attachments = null)
        {
            try
            {
                if (System.Configuration.ConfigurationManager.AppSettings["EmailOutlook"] == "true")
                    SendWithOutlook(ToAddress, Subject, Body, Priority, Attachments);
                else
                    SendWithoutOutlook(ToAddress, Subject, Body, Priority, Attachments);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #region SendWithoutOutlook
        public static void SendWithoutOutlook(string ToAddress, string Subject, string Body,
            string Priority, List<string> Attachments = null,
            string SMTPHost = null, string FromAddress = null,
            string CredentialUser = null, string CredentialPass = null, string CredentialDomain = null)
        {
            try
            {
                bool EnableSSL = false;
                if (string.IsNullOrWhiteSpace(SMTPHost))
                {
                    DataTable dt = GetEmailConfing();
                    DataRow dr = dt.Rows[0];
                    SMTPHost = dr["EmailSMTPHost"].ToString().Trim();
                    FromAddress = dr["EmailFromAddress"].ToString().Trim();
                    CredentialUser = dr["EmailCredentialUser"].ToString().Trim();
                    CredentialPass = dr["EmailCredentialPassword"].ToString().Trim();
                    CredentialDomain = dr["EmailCredentialDomain"].ToString().Trim();
                    EnableSSL = true;
                }
                if (string.IsNullOrWhiteSpace(CredentialUser))
                    throw new Exception("NO SE CONFIGURO CORRECTAMENTE EL SERVIDOR SMTP");

                MailMessage objeto_mail = new MailMessage();
                SmtpClient client = new SmtpClient();
                client.Port = 25;
                client.Host = SMTPHost;
                client.Timeout = 10000;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = false;
                client.EnableSsl = EnableSSL;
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
                switch (Priority)
                {
                    case "H":
                        objeto_mail.Priority = MailPriority.High;
                        break;
                    case "N":
                        objeto_mail.Priority = MailPriority.Normal;
                        break;
                    case "L":
                        objeto_mail.Priority = MailPriority.Low;
                        break;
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
        public static void SendWithOutlook(string ToAddress, string Subject, string Body,
            string Priority, List<string> Attachments = null,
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

        #region GetEmailConfig
        private static DataTable GetEmailConfing()
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection();
                if (System.Configuration.ConfigurationManager.AppSettings["EmailSRV"] == "true")
                    oCon.ConnectionString = Bdl256.bdHelper.GetSRVBDConnectionString();
                else
                    oCon.ConnectionString = Bdl256.bdHelper.GetBDConnectionString();
                SqlCommand oCmd = new SqlCommand("[dbo].[uspGetEmailConfig]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                try
                {
                    oCon.Open();
                    SqlDataAdapter da = new SqlDataAdapter(oCmd);
                    da.Fill(dt);
                }
                catch (Exception exCmd)
                {
                    throw exCmd;
                }
                finally
                {
                    if (oCmd != null)
                        oCmd = null;
                    if (oCon != null)
                        oCon.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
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
