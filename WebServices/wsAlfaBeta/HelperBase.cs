using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace wsAlfaBeta
{
    public class HelperBase
    {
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
            DateTime Result = new DateTime(2000, 01, 01);
            try
            {
                if (!String.IsNullOrEmpty(Value.ToString()))
                    Result = (DateTime)(Value);
            }
            catch { }
            return Result;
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
            string RetVal = "";
            DateTime Date = new DateTime(2000, 01, 01);
            try
            {
                if (!String.IsNullOrEmpty(Value.ToString()))
                    Date = (DateTime)(Value);
            }
            catch { }
            RetVal = StrZero(Date.Day, 2) + "/" + StrZero(Date.Month, 2) + "/" + StrZero(Date.Year, 4).Substring(2, 2);
            if (RetVal == "01/01/00" || RetVal == "01/01/01")
                RetVal = "";
            return RetVal;
        }
        public static string ConvertToYYMM(object Value)
        {
            string RetVal = "";
            DateTime Date = new DateTime(2000, 01, 01);
            try
            {
                if (!String.IsNullOrEmpty(Value.ToString()))
                    Date = (DateTime)(Value);
            }
            catch { }
            RetVal = StrZero(Date.Year, 4).Substring(2, 2) + StrZero(Date.Month, 2);
            if (RetVal == "0100" || RetVal == "0101")
                RetVal = "";
            return RetVal;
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

        #region XmlSingleNodeToDataTable
        public static DataTable XmlSingleNodeToDataTable(string xmlData, DataTable dt=null)
        {
            bool CreateDataTable = dt == null ? true : false;
            if(CreateDataTable)
                dt = new DataTable();
            try
            {
                xmlData = "<registros>" + xmlData + "</registros>";
                XElement x = XElement.Parse(xmlData);
                XElement setup = (from p in x.Descendants() select p).First();
                if (CreateDataTable)
                {
                    foreach (XElement xe in setup.Descendants()) // build your DataTable
                        dt.Columns.Add(new DataColumn(xe.Name.ToString(), typeof(string))); // add columns to your dt
                }
                var all = from p in x.Descendants(setup.Name.ToString()) select p;
                foreach (XElement xe in all)
                {
                    DataRow dr = dt.NewRow();
                    foreach (XElement xe2 in xe.Descendants())
                    {
                        dr[xe2.Name.ToString()] = xe2.Value;
                    }
                    dt.Rows.Add(dr);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }
        #endregion

        #region DeserializeXMLFileToObject
        public static T DeserializeXMLFileToObject<T>(string XmlFilename)
        {
            T returnObject = default(T);
            if (string.IsNullOrEmpty(XmlFilename)) return default(T);

            try
            {
                StreamReader xmlStream = new StreamReader(XmlFilename);
                XmlSerializer serializer = new XmlSerializer(typeof(T));
                returnObject = (T)serializer.Deserialize(xmlStream);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return returnObject;
        }
        #endregion
    }
}
