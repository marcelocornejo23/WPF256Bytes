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
using Microsoft.Office.Interop.Excel;
using Microsoft.Win32;
using System.Reflection;
using System.Windows;
using System.Windows.Input;
using System.Configuration;

namespace Bdl256
{
    public class bdHelper
    {
        #region SortDataTable
        public static System.Data.DataTable SortDataTable(System.Data.DataTable dt, string colOrder)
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
                || Environment.UserDomainName.ToUpper() == "WS01" || Environment.UserDomainName.ToUpper() == "WS02"
                || Environment.UserDomainName.ToUpper() == "DESKTOP-TBG0O6R")
            {
                string vpn = System.Configuration.ConfigurationManager.AppSettings["appprodvpn"].ToLower();
                if (System.Configuration.ConfigurationManager.AppSettings["appprodvpn"].ToLower() == "true"
                    && !String.IsNullOrEmpty(System.Configuration.ConfigurationManager.AppSettings["SQLconnvpn"]))
                {
                    if (System.Configuration.ConfigurationManager.AppSettings["apptesting"].ToLower() == "true")
                    {
                        sqlconstr = System.Configuration.ConfigurationManager.AppSettings["SQLtesting"];
                    }
                    else
                    {
                        sqlconstr = System.Configuration.ConfigurationManager.AppSettings["SQLconnvpn"];
                    }
                }
                else
                {
                    if (System.Configuration.ConfigurationManager.AppSettings["apptesting"].ToLower() == "true")
                    {
                        sqlconstr = System.Configuration.ConfigurationManager.AppSettings["SQLtesting"];
                    }
                    else
                    {
                        sqlconstr = System.Configuration.ConfigurationManager.AppSettings["SQLconstring"];
                    }
                }
            }
            else
            {
                sqlconstr = System.Configuration.ConfigurationManager.AppSettings["SQLconstring"];
            }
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
                || Environment.UserDomainName.ToUpper() == "WS01"
                || Environment.UserDomainName.ToUpper() == "WS02"
                || Environment.UserDomainName.ToUpper() == "DESKTOP-TBG0O6R")
            {
                string vpn = System.Configuration.ConfigurationManager.AppSettings["appprodvpn"].ToLower();
                if (System.Configuration.ConfigurationManager.AppSettings["appprodvpn"].ToLower() == "true"
                    && !String.IsNullOrEmpty(System.Configuration.ConfigurationManager.AppSettings["SQLSRVconnvpn"]))
                {
                    if (System.Configuration.ConfigurationManager.AppSettings["apptesting"].ToLower() == "true")
                    {
                        sqlconstr = System.Configuration.ConfigurationManager.AppSettings["SQLSRVtesting"];
                    }
                    else
                    {
                        sqlconstr = System.Configuration.ConfigurationManager.AppSettings["SQLSRVconnvpn"];
                    }
                }
                else
                {
                    if (System.Configuration.ConfigurationManager.AppSettings["apptesting"].ToLower() == "true")
                    {
                        sqlconstr = System.Configuration.ConfigurationManager.AppSettings["SQLSRVtesting"];
                    }
                    else
                    {
                        sqlconstr = System.Configuration.ConfigurationManager.AppSettings["SQLSRVconstring"];
                    }
                }
            }
            else
            {
                sqlconstr = System.Configuration.ConfigurationManager.AppSettings["SQLSRVconstring"];
            }
            return sqlconstr;
        }
        #endregion

        #region GetData
        public static System.Data.DataTable GetData(string SpName)
        {
            System.Data.DataTable dt = new System.Data.DataTable();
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
        public static System.Data.DataTable RepData(string SpName)
        {
            System.Data.DataTable dt = new System.Data.DataTable();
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

        #region DeserializeXMLToObject
        //enInvoice Invoice = Helper.DeserializeXMLToObject<enInvoice>(XmlInvoice);
        public static T DeserializeXMLToObject<T>(string Xml)
        {
            Type type = typeof(T);
            XmlSerializer xmlSerializer;
            byte[] byteArray = Encoding.UTF8.GetBytes(Xml);
            MemoryStream stream = new MemoryStream(byteArray);
            try
            {
                xmlSerializer = new XmlSerializer(type);
                T objectFromXml = (T)xmlSerializer.Deserialize(stream);
                return objectFromXml;
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }
        #endregion

        #region ObjectToDataTable
        public static System.Data.DataTable ObjectToDataTable(object o)
        {
            System.Data.DataTable dt = new System.Data.DataTable("OutputData");

            DataRow dr = dt.NewRow();
            dt.Rows.Add(dr);

            o.GetType().GetProperties().ToList().ForEach(f =>
            {
                try
                {
                    f.GetValue(o, null);
                    dt.Columns.Add(f.Name, f.PropertyType);
                    dt.Rows[0][f.Name] = f.GetValue(o, null);
                }
                catch { }
            });
            return dt;
        }
        #endregion

        #region XmlToDataTable
        public static System.Data.DataTable XmlToDataTable(string XMLString, string XMLNodePath = null, string Name = null)
        {
            System.Data.DataTable DT = new System.Data.DataTable(Name);
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(new StringReader(XMLString));
                XmlElement root = doc.DocumentElement;
                XmlNodeList elemList = root.GetElementsByTagName(root.LastChild.Name);
                int TempColumn = 0;
                foreach (XmlNode node in elemList.Item(0).ChildNodes)
                {
                    TempColumn++;
                    DataColumn dc = new DataColumn(node.Name, System.Type.GetType("System.String"));
                    if (DT.Columns.Contains(node.Name))
                    {
                        DT.Columns.Add(dc.ColumnName = dc.ColumnName + TempColumn.ToString());
                    }
                    else
                    {
                        DT.Columns.Add(dc);
                    }
                }
                int ColumnsCount = DT.Columns.Count;
                for (int i = 0; i < elemList.Count; i++)
                {
                    DataRow dr = DT.NewRow();
                    for (int j = 0; j < ColumnsCount; j++)
                    {
                        dr[j] = elemList.Item(i).ChildNodes[j].InnerText;
                    }
                    DT.Rows.Add(dr);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return DT;
        }
        #endregion

        #region XmlToString
        public static string XmlToString(XmlDocument myxml)
        {

            StringWriter sw = new StringWriter();
            XmlTextWriter tx = new XmlTextWriter(sw);
            myxml.WriteTo(tx);

            string str = sw.ToString();// 
            return str;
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
            if (Date.Year >= 2001)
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
            return StrZero(Date.Year > 1900 ? Date.Year : 1900, 4) + StrZero(Date.Month, 2) + StrZero(Date.Day, 2);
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
        public static System.Data.DataTable Read(string FileName, bool useFirstRowAsColumnName = false)
        {
            System.Data.DataTable dt = new System.Data.DataTable();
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
                    System.Data.DataTable dt = GetEmailConfing();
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
                throw new Exception("NO PUDO ENVIARSE EL EMAIL " + ex.Message);
            }
        }
        #endregion

        #region GetEmailConfig
        private static System.Data.DataTable GetEmailConfing()
        {
            System.Data.DataTable dt = new System.Data.DataTable();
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

    #region ExportToExcel
    public class ExportToExcel<T>
    {
        public List<T> dataToPrint;
        // Excel object references.
        public Microsoft.Office.Interop.Excel.Application excelApp = null;
        public Workbooks books = null;
        public Workbook book = null;
        public Sheets sheets = null;
        public Worksheet sheet = null;
        public Range range = null;
        private Font font = null;
        // Optional argument variable
        public object optionalValue = Missing.Value;
        public SaveFileDialog saveFileDialog = new SaveFileDialog();
        public bool imprimirEncabezado = true;

        // Si el header viene con datos quiere decir que con ellos cargo el encabezado
        // Para cargar los mismos 
        // List<object> objHeaders = new List<object>
        // objHeaders.Add("NombreEncabezado")
        // header = objHeaders.ToArray();
        public object[] header;

        /// Generate report and sub functions
        public void GenerateReport()
        {
            try
            {
                if (dataToPrint != null)
                {
                    if (dataToPrint.Count != 0)
                    {
                        CreateExcelRef();
                        FillSheet();
                        SaveReport();
                        OpenReport();
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error al generar el archivo.");
            }
            finally
            {
                ReleaseObject(sheet);
                ReleaseObject(sheets);
                ReleaseObject(book);
                ReleaseObject(books);
                ReleaseObject(excelApp);
            }
        }

        public void GenerateReport(string FileName)
        {
            try
            {
                if (dataToPrint != null)
                {
                    if (dataToPrint.Count != 0)
                    {
                        //CreateExcelRef();
                        //FillSheet();
                        SaveReport(FileName);
                    }
                }
            }
            catch (Exception)
            {
            }
            finally
            {
                ReleaseObject(sheet);
                ReleaseObject(sheets);
                ReleaseObject(book);
                ReleaseObject(books);
                ReleaseObject(excelApp);
            }
        }

        /// Guardar archivo Excel
        private void SaveReport()
        {
            DateTime hoy = DateTime.Now;
            saveFileDialog.Title = "Guardar Archivo";
            excelApp.DisplayAlerts = false;

            if (saveFileDialog.ShowDialog() == true)
            {
                if (saveFileDialog.SafeFileName.Contains(".xlsx"))
                {
                    book.SaveAs(saveFileDialog.FileName, XlFileFormat.xlWorkbookDefault);
                }
                else if (saveFileDialog.SafeFileName.Contains(".csv"))
                {
                    book.SaveAs(saveFileDialog.FileName, XlFileFormat.xlCSVWindows);
                }
                else
                {
                    book.SaveAs(saveFileDialog.FileName, XlFileFormat.xlWorkbookNormal);
                }
            }
        }

        public void SaveReport(string FileName)
        {
            try
            {
                if (FileName.Contains(".xlsx"))
                {
                    book.SaveAs(FileName, XlFileFormat.xlWorkbookDefault);
                }
                else if (FileName.Contains(".csv"))
                {
                    book.SaveAs(FileName, XlFileFormat.xlCSVWindows);
                }
                else
                {
                    book.SaveAs(FileName, XlFileFormat.xlWorkbookNormal);
                }

                book.Close(true);
            }
            catch (Exception)
            {
            }
            finally
            {
                ReleaseObject(sheet);
                ReleaseObject(sheets);
                ReleaseObject(book);
                ReleaseObject(books);
                ReleaseObject(excelApp);
            }
        }

        /// Make Microsoft Excel application visible
        private void OpenReport()
        {
            excelApp.Visible = true;
        }

        /// Populate the Excel sheet
        public void FillSheet()
        {
            if (imprimirEncabezado)
            {
                if (header != null)
                {
                    AddExcelRows("A1", 1, header.Length, header);
                    WriteData();
                }
                else
                {
                    header = CreateHeader();
                    WriteData(header);
                }
            }
            else
            {
                WriteData();
            }
        }

        /// Write data into the Excel sheet
        /// En este caso se utiliza el encabezado por defecto, con los campos de la clase
        private void WriteData(object[] header)
        {
            object[,] objData = new object[dataToPrint.Count, header.Length];

            for (int j = 0; j < dataToPrint.Count; j++)
            {
                var item = dataToPrint[j];
                for (int i = 0; i < header.Length; i++)
                {
                    var y = typeof(T).InvokeMember(header[i].ToString(), BindingFlags.GetProperty, null, item, null);
                    objData[j, i] = (y == null) ? "" : y.ToString();
                }
            }

            AddExcelRows("A2", dataToPrint.Count, header.Length, objData);
            AutoFitColumns("A1", dataToPrint.Count + 1, header.Length);
        }

        /// Write data into the Excel sheet
        /// En este caso se valida si el usuario creo un encabezado o si es sin encabezado
        private void WriteData()
        {
            //range.Columns.NumberFormat = "@";
            //sheet.Columns("H").NumberFormat = "@";
            //sheet.Columns("P").NumberFormat = "@";

            if (header != null)
            {
                PropertyInfo[] headerInfo = typeof(T).GetProperties();
                // Create an array for the headers and add it to the
                List<object> objHeaders = new List<object>();
                for (int n = 0; n < headerInfo.Length; n++)
                {
                    objHeaders.Add(headerInfo[n].Name);
                }
                header = objHeaders.ToArray();
                object[,] objData = new object[dataToPrint.Count, header.Length];
                for (int j = 0; j < dataToPrint.Count; j++)
                {
                    var item = dataToPrint[j];
                    for (int i = 0; i < header.Length; i++)
                    {
                        var y = typeof(T).InvokeMember(header[i].ToString(), BindingFlags.GetProperty, null, item, null);
                        objData[j, i] = (y == null) ? "" : y.ToString();
                    }
                }
                AddExcelRows("A2", dataToPrint.Count, header.Length, objData);
            }
            else
            {
                PropertyInfo[] headerInfo = typeof(T).GetProperties();
                // Create an array for the headers and add it to the
                List<object> objHeaders = new List<object>();
                for (int n = 0; n < headerInfo.Length; n++)
                {
                    objHeaders.Add(headerInfo[n].Name);
                }
                header = objHeaders.ToArray();
                object[,] objData = new object[dataToPrint.Count, header.Length];
                for (int j = 0; j < dataToPrint.Count; j++)
                {
                    var item = dataToPrint[j];
                    for (int i = 0; i < header.Length; i++)
                    {
                        var y = typeof(T).InvokeMember(header[i].ToString(), BindingFlags.GetProperty, null, item, null);
                        objData[j, i] = (y == null) ? "" : y.ToString();
                    }
                }
                AddExcelRows("A1", dataToPrint.Count, header.Length, objData);
            }
            AutoFitColumns("A1", dataToPrint.Count, header.Length);
        }

        /// Method to make columns auto fit according to data
        private void AutoFitColumns(string startRange, int rowCount, int colCount)
        {
            range = sheet.get_Range(startRange, optionalValue);
            range = range.get_Resize(rowCount, colCount);
            range.Columns.AutoFit();
        }

        /// Create header from the properties
        private object[] CreateHeader()
        {
            PropertyInfo[] headerInfo = typeof(T).GetProperties();
            // Create an array for the headers and add it to the
            // worksheet starting at cell A1.
            List<object> objHeaders = new List<object>();
            for (int n = 0; n < headerInfo.Length; n++)
            {
                objHeaders.Add(headerInfo[n].Name);
            }
            var headerToAdd = objHeaders.ToArray();
            AddExcelRows("A1", 1, headerToAdd.Length, headerToAdd);
            SetHeaderStyle();
            return headerToAdd;
        }

        /// Set Header style as bold
        private void SetHeaderStyle()
        {
            font = range.Font;
            font.Bold = true;
        }

        /// Method to add an excel rows
        private void AddExcelRows(string startRange, int rowCount, int colCount, object values)
        {
            range = sheet.get_Range(startRange, optionalValue);
            range = range.get_Resize(rowCount, colCount);
            //range.Columns["H:H"].NumberFormat = "@";
            //range.Columns["P:P"].NumberFormat = "@";
            range.Columns.NumberFormat = "@";
            range.set_Value(optionalValue, values);
        }

        /// Create Excel application parameters instances
        private void CreateExcelRef()
        {
            excelApp = new Microsoft.Office.Interop.Excel.Application();
            books = (Workbooks)excelApp.Workbooks;
            book = (Workbook)(books.Add(optionalValue));
            sheets = (Sheets)book.Worksheets;
            sheet = (Worksheet)(sheets.get_Item(1));
        }

        /// Release unused COM objects
        private void ReleaseObject(object obj)
        {
            try
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                obj = null;
            }
            catch (Exception ex)
            {
                obj = null;
                throw ex;
            }
            finally
            {
                GC.Collect();
            }
        }
    }
    #endregion

    #region ExcelADO
    public class ExcelADO<T>
    {
        public List<T> dataToPrint;

        public OleDbConnectionStringBuilder cb = new OleDbConnectionStringBuilder();

        public void Conexion(string FileName)
        {
            //Creamos la cadena de conexión con el fichero excel
            cb.DataSource = FileName;

            if (Path.GetExtension(FileName).ToUpper() == ".XLS")
            {
                cb.Provider = "Microsoft.Jet.OLEDB.4.0";
                cb.Add("Extended Properties", "Excel 8.0;HDR=YES;IMEX=0;");
            }
            else if (Path.GetExtension(FileName).ToUpper() == ".XLSX")
            {
                cb.Provider = "Microsoft.ACE.OLEDB.12.0";
                cb.Add("Extended Properties", "Excel 12.0 Xml;HDR=YES;IMEX=0;");
            }
        }

        public void Read(string file)
        {
            OleDbDataAdapter da = new OleDbDataAdapter();
            OleDbConnection conexion = new OleDbConnection();

            System.Data.DataTable dt = new System.Data.DataTable();

            string ext = Path.GetExtension(file).ToLower();
            if (ext.Trim() == ".xls")
            {
                conexion = new System.Data.OleDb.OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + file + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=2\"");
            }
            else if (ext.Trim() == ".xlsx")
            {
                conexion = new System.Data.OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + file + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"");
            }

            #region Buscar 1º Hoja Excel
            conexion.Open();
            string Sheet1 = "";
            System.Data.DataTable dtSchema = conexion.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
            foreach (DataRow item in dtSchema.Rows)
            {
                if (item["TABLE_NAME"].ToString().Contains("$"))//checks whether row contains '_xlnm#_filterDatabase' or sheet name(i.e. sheet name always ends with $ sign)
                {
                    Sheet1 = item["TABLE_NAME"].ToString();
                    break;
                }
            }

            da = new System.Data.OleDb.OleDbDataAdapter("SELECT * FROM [" + Sheet1 + "]", conexion);
            #endregion Buscar 1º Hoja Excel

            da.Fill(dt);
        }

        public void CreateSheet(string Hoja, object[] header)
        {
            using (OleDbConnection conn = new OleDbConnection(cb.ConnectionString))
            {
                //Abrimos la conexión
                conn.Open();

                //Creamos la ficha
                using (OleDbCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"CREATE TABLE [" + Hoja + "]" + "(" + header + ")";
                    cmd.ExecuteNonQuery();
                }

                //Cerramos la conexión
                conn.Close();
            }
        }

        public void InsertData(string Hoja, List<T> Coleccion)
        {
            using (OleDbConnection conn = new OleDbConnection(cb.ConnectionString))
            {
                //Abrimos la conexión
                conn.Open();

                //Creamos la ficha
                using (OleDbCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandType = CommandType.Text;
                    foreach (var item in Coleccion)
                    {
                        //cmd.CommandText = @"INSERT INTO [" + Hoja + "]" +
                        //    "VALUES (" + 
                        //     "   @IdCoche,
                        //        @Marca,
                        //        @Modelo,
                        //        @FxCompra,
                        //    )";
                        cmd.CommandText = @"INSERT INTO [Coches$]
                            (
                                IdCoche,
                                Marca,
                                Modelo,
                                FxCompra   
                            ) VALUES
                            (
                                @IdCoche,
                                @Marca,
                                @Modelo,
                                @FxCompra,
                            )";
                    }

                    cmd.Parameters.AddWithValue("@IdCoche", 1);
                    cmd.Parameters.AddWithValue("@Marca", "Ferrari");
                    cmd.Parameters.AddWithValue("@Modelo", "599 GTB");
                    cmd.Parameters.AddWithValue("@FxCompra", DateTime.Now);

                    cmd.ExecuteNonQuery();
                }


                //Cerramos la conexión
                conn.Close();
            }
        }
    }
    #endregion
}
