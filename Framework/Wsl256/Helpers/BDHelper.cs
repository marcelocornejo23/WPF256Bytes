using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace Wsl256.Helpers
{
    public class BDHelper
    {
        #region SetConnection
        private static string GetBDConnectionString()
        {
            string sqlconstr = "";
            if (Environment.UserDomainName.ToUpper() == System.Configuration.ConfigurationManager.AppSettings["testdomain"]
                || Environment.UserDomainName.ToUpper() == "WS01" || Environment.UserDomainName.ToUpper() == "WS02"
                || Environment.UserDomainName.ToUpper() == "PCMARSHALL")
                sqlconstr = System.Configuration.ConfigurationManager.AppSettings["SQLtesting"];
            else
                sqlconstr = System.Configuration.ConfigurationManager.AppSettings["SQLconstring"];
            return sqlconstr;
        }
        private static int GetBDCommandTimeout()
        {
            return Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["SQLtimeout"]);
        }
        #endregion

        #region GetData
        public static DataTable GetData(string Condition, string UserLog, string SpName)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(SpName, oCon);
                oCmd.CommandTimeout = GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@Condition", SqlDbType.VarChar).Value = Condition;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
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
        public static int UpdData(string XmlPath, string XmlEntity, string UserLog, string SpName)
        {
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(SpName, oCon);
                oCmd.CommandTimeout = GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlEntity", SqlDbType.NVarChar).Value = XmlEntity;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                SqlParameter parReturn = new SqlParameter("@Flag", SqlDbType.Int);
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

        #region ObjectToDataTable
        public static DataTable ObjectToDataTable(object o)
        {
            DataTable dt = new DataTable("OutputData");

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
    }

    public class Base
    {
        #region Generics
        public static string Space(int Lenght)
        {
            string result = "";
            for (int j = 1; j <= Lenght - result.Length; j++)
            {
                result = result + " ";
            }
            return result;
        }

        public static string RSpace(string c, int Lenght)
        {
            string result = c.ToString();
            result = result.Trim();
            if (result.Length >= Lenght)
                return result.Substring(0, Lenght);
            else
            {
                string space = "";
                for (int j = 1; j <= Lenght - result.Length; j++)
                {
                    space = space + " ";
                }
                return result + space;
            }
        }

        public static string LSpace(string c, int Lenght)
        {
            string result = c.ToString();
            result = result.Trim();
            if (result.Length >= Lenght)
                return result.Substring(0, Lenght);
            else
            {
                string space = "";
                for (int j = 1; j <= Lenght - result.Length; j++)
                {
                    space = space + " ";
                }
                return space + result;
            }
        }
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

        public static string DecimalFormat(decimal Value, int MaxLength, int DecLength)
        {
            string result = "";
            decimal ent = Math.Truncate(Value);
            decimal dec = Math.Truncate((Value - ent) * 100);
            int declength = dec.ToString().Length;
            string Ent = LSpace(ent.ToString().Trim(), MaxLength - DecLength);
            string Dec = declength > DecLength ? dec.ToString().Substring(0, DecLength) :
                dec.ToString().Trim() + StrZero(0, DecLength - declength);
            result = Ent + Dec;
            return result;
        }
        #endregion

        #region DateConverter
        public static string DateToDDMMYYHHMM(DateTime Date)
        {
            string dia = Date.ToShortDateString();
            dia = dia.Substring(0, 6) + dia.Substring(8, 2);
            string hora = Date.ToString("hh:mm");
            return dia + " " + hora;
        }

        public static string DateToYYYY(DateTime Date)
        {
            return StrZero(Date.Year, 4);
        }

        public static string DateToMM(DateTime Date)
        {
            return StrZero(Date.Month, 2);
        }

        public static string DateToDD(DateTime Date)
        {
            return StrZero(Date.Day, 2);
        }

        public static string DateToYYYYMM(DateTime Date)
        {
            return StrZero(Date.Year, 4) + StrZero(Date.Month, 2);
        }

        public static string DateToYYYYMMDD(DateTime Date)
        {
            return StrZero(Date.Year, 4) + StrZero(Date.Month, 2) + StrZero(Date.Day, 2);
        }
        public static string DateToDDMMYYYY(DateTime Date)
        {
            return StrZero(Date.Day, 2) + StrZero(Date.Month, 2) + StrZero(Date.Year, 4);
        }
        public static string DateToDDMMYYYY(object Value)
        {
            DateTime Date = new DateTime(2000, 01, 01);
            try
            {
                if (!String.IsNullOrEmpty(Value.ToString()))
                    Date = (DateTime)(Value);
            }
            catch { }
            return StrZero(Date.Day, 2) + StrZero(Date.Month, 2) + StrZero(Date.Year, 4);
        }
        public static string DateToTime(DateTime Date)
        {
            return StrZero(Date.Year, 4) + StrZero(Date.Month, 2) + StrZero(Date.Day, 2) +
                StrZero(Date.Hour, 2) + StrZero(Date.Minute, 2) +
                StrZero(Date.Second, 2) + StrZero(Date.Millisecond, 3);
        }
        public static string DateToANSI(DateTime Date)
        {
            return Date.ToString("yyyy-MM-dd HH:mm:ss.fff");
        }
        #endregion

        #region ConvertToDateTime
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
        #endregion

        #region ConvertToInt32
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
        #endregion

        #region ConvertToDouble
        public static double ConvertToDouble(string Value)
        {
            double Result = 0;
            try
            {
                if (!String.IsNullOrEmpty(Value))
                    Result = Convert.ToDouble(Value);
            }
            catch { }
            return Result;
        }
        #endregion

        #region ConvertDecimalToDouble
        public static double ConvertDecimalToDouble(decimal Value, int MaxLength, int DecLength)
        {
            double Result = 0;
            try
            {
                string result = "";
                decimal ent = Math.Truncate(Value);
                decimal dec = Math.Truncate((Value - ent) * 100);
                int declength = dec.ToString().Length;
                string Ent = LSpace(ent.ToString().Trim(), MaxLength - DecLength);
                string Dec = declength > DecLength ? dec.ToString().Substring(0, DecLength) :
                    dec.ToString().Trim() + StrZero(0, DecLength - declength);
                result = Ent + "." + Dec;
                if (!String.IsNullOrEmpty(result))
                    Result = Convert.ToDouble(Value);
            }
            catch { }
            return Result;
        }
        #endregion

        #region ConvertToLong
        public static long ConvertToLong(string Value)
        {
            long Result = 0;
            try
            {
                if (!String.IsNullOrEmpty(Value))
                    Result = Convert.ToInt64(Value);
            }
            catch { }
            return Result;
        }
        #endregion
    }
    public class BDAfip
    {
        #region GetTicket
        public Afip.enLoginTicket GetTicket(string Service, string UserLog)
        {
            Afip.enLoginTicket enTA = new Afip.enLoginTicket();
            try
            {
                string SpName = "[wsl].[uspGetTicket]";
                DataTable dt = BDHelper.GetData(Service, UserLog, SpName);
                if(dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    enTA.Service= dr["Service"].ToString().Trim();
                    enTA.GenDate= Base.ConvertToDateTime(dr["GenDate"]);
                    enTA.DueDate = Base.ConvertToDateTime(dr["DueDate"]);
                    enTA.Sign = dr["Sign"].ToString().Trim();
                    enTA.Token = dr["Token"].ToString().Trim();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return enTA;
        }
        #endregion

        #region UpdTicket
        public int UpdTicket(Afip.enLoginTicket oEntity, string UserLog)
        {
            int Flag = -1;
            try
            {
                string SpName = "[wsl].[uspUpdTicket]";
                string XmlEntity = BDHelper.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                Flag = BDHelper.UpdData(XmlPath, XmlEntity, UserLog, SpName);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion
    }
}
