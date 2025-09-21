using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Drawing;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Windows.Media.Imaging;
using System.Drawing.Imaging;

namespace Edl256
{
    public class Helper
    {
        #region DateFunction
        public static int DaysDiff(DateTime DateIni, DateTime DateEnd)
        {
            int RetVal = 0;
            TimeSpan tSpan = DateEnd - DateIni;
            RetVal = tSpan.Days;
            return RetVal;
        }
        public static string DateToYYYYMM(DateTime Date)
        {
            return StrZero(Date.Year, 4) + StrZero(Date.Month, 2);
        }
        public static DateTime FirstDayOfMonth(DateTime value)
        {
            return new DateTime(value.Year, value.Month, 1);
        }
        public static DateTime LastDayOfMonth(DateTime value)
        {
            return value.Date.AddDays(DateTime.DaysInMonth(value.Year, value.Month) - value.Day);
        }
        public static string GetMonthShortName(int Month)
        {
            string RetVal = "";
            switch (Month)
            {
                case 1:
                    RetVal = "ENE";
                    break;
                case 2:
                    RetVal = "FEB";
                    break;
                case 3:
                    RetVal = "MAR";
                    break;
                case 4:
                    RetVal = "ABR";
                    break;
                case 5:
                    RetVal = "MAY";
                    break;
                case 6:
                    RetVal = "JUN";
                    break;
                case 7:
                    RetVal = "JUL";
                    break;
                case 8:
                    RetVal = "AGO";
                    break;
                case 9:
                    RetVal = "SEP";
                    break;
                case 10:
                    RetVal = "OCT";
                    break;
                case 11:
                    RetVal = "NOV";
                    break;
                case 12:
                    RetVal = "DIC";
                    break;
            }
            return RetVal;
        }
        public static int GetMonthNumber(string Month)
        {
            int RetVal = 0;
            switch (Month)
            {
                case "ENE":
                    RetVal = 1;
                    break;
                case "FEB":
                    RetVal = 2;
                    break;
                case "MAR":
                    RetVal = 3;
                    break;
                case "ABR":
                    RetVal = 4;
                    break;
                case "MAY":
                    RetVal = 5;
                    break;
                case "JUN":
                    RetVal = 6;
                    break;
                case "JUL":
                    RetVal = 7;
                    break;
                case "AGO":
                    RetVal = 8;
                    break;
                case "SEP":
                    RetVal = 9;
                    break;
                case "OCT":
                    RetVal = 10;
                    break;
                case "NOV":
                    RetVal = 11;
                    break;
                case "DIC":
                    RetVal = 12;
                    break;
            }
            return RetVal;
        }
        #endregion

        #region StrZero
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
        public static string StrZero(long i, int Lenght)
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

        #region FormatString
        public static string FormatString(string str, int length, bool fillRight=true)
        {
            if (length == 0)
                return str;
            else
            {
                if (str == null)
                    str = string.Empty;

                // Recorta si es más largo
                if (str.Length > length)
                    return str.Substring(0, length);

                // Rellena si es más corto
                if (fillRight)
                    return str.PadRight(length, ' ');
                else
                    return str.PadLeft(length, ' ');
            }
        }
        #endregion

        #region OnlyLettersAndNumbers
        public static string OnlyLettersAndNumbers(string Char)
        {
            string Result = "";
            Char = Char.Trim();
            for (int j = 1; j <= Char.Length; j++)
            {
                string s = Char.Substring(j - 1, 1).ToUpper();
                if ((Encoding.ASCII.GetBytes(s)[0] >= 48 & Encoding.ASCII.GetBytes(s)[0] <= 57) ||
                    (Encoding.ASCII.GetBytes(s)[0] >= 65 & Encoding.ASCII.GetBytes(s)[0] <= 90))
                    Result = Result + Char.Substring(j - 1, 1);
            }
            return Result.ToUpper();
        }
        #endregion

        #region GetMes
        public static string GetMes(int Mes)
        {
            string RetVal = "";
            switch (Mes)
            {
                case 1:
                    RetVal = "ENE";
                    break;
                case 2:
                    RetVal = "FEB";
                    break;
                case 3:
                    RetVal = "MAR";
                    break;
                case 4:
                    RetVal = "ABR";
                    break;
                case 5:
                    RetVal = "MAY";
                    break;
                case 6:
                    RetVal = "JUN";
                    break;
                case 7:
                    RetVal = "JUL";
                    break;
                case 8:
                    RetVal = "AGO";
                    break;
                case 9:
                    RetVal = "SEP";
                    break;
                case 10:
                    RetVal = "OCT";
                    break;
                case 11:
                    RetVal = "NOV";
                    break;
                case 12:
                    RetVal = "DIC";
                    break;
            }
            return RetVal;
        }
        #endregion

        #region GS1Code
        public static string GS1Code(string LabelCode, int SerieLength = 0, int BatchLength = 0)
        {
            /// 01077953830004352109227282, 0, 0
            /// 0107790375000097171807101116071110BPUK21BPUK001634, 0, 4
            /// 01077912345678901012341711111121123411101010, 4, 4
            /// 4147798168090003211234567
            string Result = "";
            try
            {
                string GS1Code = LabelCode;
                int i = 0;
                while (true)
                {
                    i++;
                    if (i == 200)
                    {
                        Result = "";
                        break;
                    }
                    string PartCode = GS1Part(GS1Code, SerieLength, BatchLength);
                    if (PartCode.Length == 0)
                        break;
                    Result = Result + (Result.Length != 0 ? " " : "") + PartCode;
                    GS1Code = GS1Code.Substring(PartCode.Length - 3, GS1Code.Length - (PartCode.Length - 3));
                }
            }
            catch { }
            return Result;
        }

        public static string TraceCode(string LabelCode, int SerieLength = 0, int BatchLength = 0)
        {
            string Result = "";
            try
            {
                string gs1Code = GS1Code(LabelCode, SerieLength, BatchLength);
                if (!String.IsNullOrEmpty(gs1Code))
                {
                    string Serie = gs1Code.Substring(gs1Code.IndexOf("(21)") + 5, SerieLength);
                    Result = LabelCode.Substring(0, 16) + "21" + Serie;
                }
            }
            catch { }
            return Result;
        }
        private static string GS1Part(string PartCode, int SerieLength, int BatchLength)
        {
            string Result = "";
            if (!String.IsNullOrEmpty(PartCode))
            {
                try
                {
                    switch (PartCode.Substring(0, 2))
                    {
                        case "01":  // serie gtin
                            Result = "(" + PartCode.Substring(0, 2) + ") " + PartCode.Substring(2, 14);
                            break;
                        case "02":  // pack gtin
                            Result = "(" + PartCode.Substring(0, 2) + ") " + PartCode.Substring(2, 14);
                            break;
                        case "41":  // serie gln
                            Result = "(" + PartCode.Substring(0, 3) + ") " + PartCode.Substring(3, 13);
                            break;
                        case "11":  // fecha de produccion
                            Result = "(" + PartCode.Substring(0, 2) + ") " + PartCode.Substring(2, 6);
                            break;
                        case "17":  // fecha de vencimiento
                            Result = "(" + PartCode.Substring(0, 2) + ") " + PartCode.Substring(2, 6);
                            break;
                        case "21":  // numero de serie
                            Result = "(" + PartCode.Substring(0, 2) + ") " + PartCode.Substring(2, (SerieLength != 0 ? SerieLength : PartCode.Length - 2));
                            break;
                        case "10":  // numero de lote
                            Result = "(" + PartCode.Substring(0, 2) + ") " + PartCode.Substring(2, (BatchLength != 0 ? BatchLength : PartCode.Length - 2));
                            break;
                    }
                }
                catch { }
            }
            return Result;
        }
        #endregion

        #region GS1CodeSeparators
        public static string GS1CodeSeparators(string TraceCode, int Separator1 = 0, int Separator2 = 0)
        {
            /// 01077953830004352109227282, 0, 0
            /// 0107790375000097171807101116071110BPUK21BPUK001634, 38, 0
            /// 01077912345678901012341711111121123411101010, 22, 36
            /// 4147798168090003211234567
            string Result = "";
            try
            {
                string GS1Code = TraceCode;
                if (Separator1 != 0 & TraceCode.Length > Separator1)
                {
                    GS1Code = TraceCode.Substring(0, Separator1) + "*";
                    if (Separator2 != 0 & TraceCode.Length > Separator2)
                        GS1Code = GS1Code + TraceCode.Substring(Separator1, Separator2 - Separator1) + "*" +
                            TraceCode.Substring(Separator2, TraceCode.Length - Separator2);
                    else
                        GS1Code = GS1Code +
                            TraceCode.Substring(Separator1, TraceCode.Length - Separator1);
                }
                GS1Code = GS1Code + "*";
                int i = 0;
                while (true)
                {
                    i++;
                    if (i == 200)
                    {
                        Result = "";
                        break;
                    }
                    string PartCode = GS1PartSeparators(GS1Code);
                    if (PartCode.Length == 0)
                        break;
                    Result = Result + (Result.Length != 0 ? " " : "") + PartCode.Replace("*", "");
                    GS1Code = GS1Code.Substring(PartCode.Length - 3, GS1Code.Length - (PartCode.Length - 3));
                }
            }
            catch { }
            return Result;
        }

        private static string GS1PartSeparators(string PartCode)
        {
            string Result = "";
            try
            {
                switch (PartCode.Substring(0, 2))
                {
                    case "01":  // serie gtin
                        Result = "(" + PartCode.Substring(0, 2) + ") " + PartCode.Substring(2, 14);
                        break;
                    case "02":  // pack gtin
                        Result = "(" + PartCode.Substring(0, 2) + ") " + PartCode.Substring(2, 14);
                        break;
                    case "41":  // serie gln
                        Result = "(" + PartCode.Substring(0, 3) + ") " + PartCode.Substring(3, 13);
                        break;
                    case "11":  // fecha de produccion
                        Result = "(" + PartCode.Substring(0, 2) + ") " + PartCode.Substring(2, 6);
                        break;
                    case "17":  // fecha de vencimiento
                        Result = "(" + PartCode.Substring(0, 2) + ") " + PartCode.Substring(2, 6);
                        break;
                    case "21":  // numero de serie
                        Result = "(" + PartCode.Substring(0, 2) + ") " + PartCode.Substring(2, PartCode.IndexOf("*") - 1);
                        break;
                    case "10":  // numero de lote
                        Result = "(" + PartCode.Substring(0, 2) + ") " + PartCode.Substring(2, PartCode.IndexOf("*") - 1);
                        break;
                }
            }
            catch { }
            return Result;
        }
        #endregion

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
                if (Value != null)
                {
                    if (!String.IsNullOrEmpty(Value.ToString()))
                        Result = Convert.ToInt32(Value);
                }
            }
            catch { }
            return Result;
        }

        public static Int16 ConvertToInt16(object Value)
        {
            Int16 Result = 0;
            try
            {
                if (Value != null)
                {
                    if (!String.IsNullOrEmpty(Value.ToString()))
                        Result = Convert.ToInt16(Value);
                }
            }
            catch { }
            return Result;
        }

        public static Int64 ConvertToInt64(object Value)
        {
            Int64 Result = 0;
            try
            {
                if (Value != null)
                {
                    if (!String.IsNullOrEmpty(Value.ToString()))
                        Result = Convert.ToInt64(Value);
                }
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
                if (Value != null)
                    Result = Convert.ToBoolean(Value);
            }
            catch { }
            return Result;
        }
        #endregion

        #region ConvertDate
        public static string DateToYYMM(DateTime Date)
        {
            string retval = "";
            if (Date.Year >= 2001)
                retval = StrZero(Date.Year, 4).Substring(2, 2) + StrZero(Date.Month, 2);
            return retval;
        }
        public static string DateToDDMMYY(DateTime Date)
        {
            string retval = "";
            if (Date.Year >= 2001)
                retval = StrZero(Date.Day, 2) + StrZero(Date.Month, 2) + StrZero(Date.Year, 4).Substring(2, 2);
            return retval;
        }
        public static string DateToDDMMYYYY(DateTime Date)
        {
            string retval = "";
            if (Date.Year >= 2001)
                retval = StrZero(Date.Day, 2) + StrZero(Date.Month, 2) + StrZero(Date.Year, 4);
            return retval;
        }
        public static string DateToYYYYMMDD(DateTime Date)
        {
            string retval = "";
            if (Date.Year >= 2001)
                retval = StrZero(Date.Year, 4) + StrZero(Date.Month, 2) + StrZero(Date.Day, 2);
            return retval;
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

        public static string DateToMM_YY(DateTime Date)
        {
            string retval = "";
            if (Date != null && Date.Year > 2001)
                retval = StrZero(Date.Month, 2) + "/" + StrZero(Date.Year, 4).Substring(2, 2);
            return retval;
        }
        public static string DateToMM_YYYY(DateTime Date)
        {
            string retval = "";
            if (Date != null && Date.Year > 2001)
                retval = StrZero(Date.Month, 2) + "/" + StrZero(Date.Year, 4);
            return retval;
        }
        public static string DateToDD_MM_YY(DateTime Date)
        {
            string retval = "";
            if (Date != null && Date.Year > 2001)
                retval = StrZero(Date.Day, 2) + "/" + StrZero(Date.Month, 2) + "/" + StrZero(Date.Year, 4).Substring(2, 2);
            return retval;
        }
        public static string DateToDD_MM_YYYY(DateTime Date)
        {
            string retval = "";
            if (Date != null && Date.Year >= 2001)
                retval = StrZero(Date.Day, 2) + "/" + StrZero(Date.Month, 2) + "/" + StrZero(Date.Year, 4);
            return retval;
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
        public static string ConvertToDD_MM_YYYY(object Value)
        {
            string RetVal = "";
            DateTime Date = new DateTime(2000, 01, 01);
            try
            {
                if (!String.IsNullOrEmpty(Value.ToString()))
                    Date = (DateTime)(Value);
            }
            catch { }
            RetVal = StrZero(Date.Day, 2) + "/" + StrZero(Date.Month, 2) + "/" + StrZero(Date.Year, 4);
            if (RetVal == "01/01/0000" || RetVal == "01/01/0001")
                RetVal = "";
            return RetVal;
        }
        public static string ConvertToYY_MM_DD(object Value)
        {
            string RetVal = "";
            DateTime Date = new DateTime(2000, 01, 01);
            try
            {
                if (!String.IsNullOrEmpty(Value.ToString()))
                    Date = (DateTime)(Value);
            }
            catch { }
            RetVal = StrZero(Date.Year, 4).Substring(2, 2) + "/" + StrZero(Date.Month, 2) + "/" + StrZero(Date.Day, 2);
            if (RetVal == "01/01/00" || RetVal == "01/01/01")
                RetVal = "";
            return RetVal;
        }
        public static string DateToHH_MM_SS(DateTime Date)
        {
            string retval = "";
            if (Date != null && Date.Year > 2001)
                retval = StrZero(Date.Hour, 2) + ":" + StrZero(Date.Minute, 2) + ":" + StrZero(Date.Second, 2);
            return retval;
        }
        public static string DateToDD_MM_YY_HH_MM(DateTime Date)
        {
            string retval = "";
            if (Date != null && Date.Year > 2001)
                retval = StrZero(Date.Day, 2) + "/" + StrZero(Date.Month, 2) + "/" + StrZero(Date.Year, 4).Substring(2, 2) + " " +
                    StrZero(Date.Hour, 2) + ":" + StrZero(Date.Minute, 2);
            return retval;
        }
        public static string DateToDD_MM_YY_HH_MM_SS(DateTime Date)
        {
            string retval = "";
            if (Date != null && Date.Year > 2001)
                retval = StrZero(Date.Day, 2) + "/" + StrZero(Date.Month, 2) + "/" + StrZero(Date.Year, 4).Substring(2, 2) + " " +
                    StrZero(Date.Hour, 2) + ":" + StrZero(Date.Minute, 2) + ":" + StrZero(Date.Second, 2);
            return retval;
        }
        public static string DateToYYYY_MM_DD(DateTime Date)
        {
            string retval = "";
            if (Date.Year >= 2001)
                retval = StrZero(Date.Year, 4) + "/" + StrZero(Date.Month, 2) + "/" + StrZero(Date.Day, 2);
            return retval;
        }
        #endregion

        #region Calculate
        public static bool IsDivisble(int x, int n)
        {
            bool Result = false;
            if (x > 0 & n > 0)
            {
                Result = (x % n) == 0;
            }
            return Result;
        }

        public static bool IsDivisbleAndApproximate(int x, int y, int n)
        {
            bool Result = false;
            if (x > 0 & y > 0 & n > 0)
            {
                Result = (x % n) == 0;
                if (Result)
                {
                    if (x > y)
                        Result = (x / n) - (y / n) <= 1 ? true : false;
                    else
                        Result = (y / n) - (x / n) <= 1 ? true : false;
                }
            }
            return Result;
        }

        public static int CalculateApproximate(int x, int n, bool add, bool nozero)
        {
            int Result = 0;
            if (x > 0 & n > 0)
            {
                if ((x % n) == 0)
                {
                    Result = x;
                }
                else
                {
                    int d = x / n;
                    if (add)
                    {
                        Result = (d + 1) * n;
                    }
                    else
                    {
                        Result = d * n;
                    }
                }
            }
            return Result = Result == 0 & nozero & x > 0 ? n : Result;
        }
        #endregion

        #region IsNumeric
        public static Boolean IsNumeric(string stringToTest)
        {
            return Regex.IsMatch(stringToTest, @"^\d+$");
        }
        #endregion

        #region FileDelete
        public static void DeleteFile(string FilePath)
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    File.Delete(FilePath);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region IsValidEmail
        public static bool IsValidEmail(string Email)
        {
            string strRegex = @"^([a-zA-Z0-9_\-\.]+)@((\[[0-9]{1,3}" +
                  @"\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([a-zA-Z0-9\-]+\" +
                  @".)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$";
            Regex re = new Regex(strRegex);
            if (re.IsMatch(Email))
                return (true);
            else
                return (false);
        }
        #endregion

        #region DocCopies
        public static string[] GetDocCopiesNames(int maxCopies, int difCopies, int posCopies)
        {
            string[] RetVal = new string[2];
            RetVal[0] = "";
            RetVal[1] = "";
            string ejemplar = "";
            for (int i = 1; i <= maxCopies; i++)
            {
                switch (i)
                {
                    case 1:
                        ejemplar = "ORIGINAL";
                        break;
                    case 2:
                        ejemplar = "DUPLICADO";
                        break;
                    case 3:
                        ejemplar = "TRIPLICADO";
                        break;
                    case 4:
                        ejemplar = "CUADRUPLICADO";
                        break;
                    case 5:
                        ejemplar = "QUINTUPLICADO";
                        break;
                    case 6:
                        ejemplar = "SEXTUPLICADO";
                        break;
                    case 7:
                        ejemplar = "SEPTUPLICADO";
                        break;
                }
                RetVal[0] += ejemplar + "/";
                if (i != difCopies & i != posCopies)
                {
                    RetVal[1] += ejemplar + "/";
                }
            }
            if (RetVal[0] != "") RetVal[0] = RetVal[0].Substring(0, RetVal[0].Length - 1);
            if (RetVal[1] != "") RetVal[1] = RetVal[1].Substring(0, RetVal[1].Length - 1);
            return RetVal;
        }
        public static int GetDocCopiesNumber(string Ejemplar)
        {
            int RetVal = 0;
            switch (Ejemplar)
            {
                case "ORIGINAL":
                    RetVal = 1;
                    break;
                case "DUPLICADO":
                    RetVal = 2;
                    break;
                case "TRIPLICADO":
                    RetVal = 3;
                    break;
                case "CUADRUPLICADO":
                    RetVal = 4;
                    break;
                case "QUINTUPLICADO":
                    RetVal = 5;
                    break;
                case "SEXTUPLICADO":
                    RetVal = 6;
                    break;
                case "SEPTUPLICADO":
                    RetVal = 7;
                    break;
            }
            return RetVal;
        }
        public static string GetDocCopiesString(string Copies)
        {
            string RetVal = "";
            List<string> stringList = Copies.Split('/').ToList();
            foreach (string str in stringList)
            {
                int i = GetDocCopiesNumber(str);
                RetVal += i.ToString();
            }
            return RetVal;
        }
        #endregion

        #region ConvertBase64
        public static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return System.Convert.ToBase64String(plainTextBytes);
        }
        public static string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }
        #endregion

        #region GetSaleType
        public static string GetSaleType(int HTypeID, bool Eticos = true)
        {
            string RetVal = "";
            switch (HTypeID)
            {
                case 1:
                    RetVal = Eticos ? "E" : "";
                    break;
                case 2:
                    RetVal = "H";
                    break;
                case 3:
                    RetVal = "I";
                    break;
                case 4:
                    RetVal = "F";
                    break;
                case 5:
                    RetVal = "X";
                    break;
                case 6:
                    RetVal = "S";
                    break;
                case 7:
                    RetVal = "V";
                    break;
                case 8:
                    RetVal = "Z";
                    break;
            }
            return RetVal;
        }
        #endregion

        #region GetSimilar
        public static string GetSimilar(int HTypeID, bool PriceUnq, int ProductID,
            int DrugID, string DosageComp, int MUnitID, string Power,
            decimal ReplCost = 0)
        {
            string RetVal = "";
            RetVal = ProductID.ToString();

            //DESACTIVE LA APLICACION DE PRECIOS SIMILARES EL 25/09/24

            ////ETICOS GENERALES, ETICOS ESPECIALES, SEVORANE
            //if (HTypeID == 1 || HTypeID == 5 || HTypeID == 6 || PriceUnq)
            //    RetVal = ProductID.ToString();
            //else
            //    RetVal = DrugID.ToString() + "*" +
            //        (string.IsNullOrEmpty(DosageComp) ? "" : DosageComp.ToString()) + "*" +
            //        MUnitID.ToString() + "*" +
            //        Power + ReplCost.ToString() + "*";

            return RetVal;
        }
        #endregion

        #region GetDocLet
        public static string GetDocLet(int EmpresaIvaID, int TaxGroupID, int IvaID)
        {
            string RetVal = "";
            if (TaxGroupID == 1)
            {
                switch (EmpresaIvaID)
                {
                    case 1:
                        if (IvaID == 1 || IvaID == 2)
                            RetVal = "A";
                        else
                            RetVal = "C";
                        break;
                    default:
                        RetVal = "C";
                        break;
                }
            }
            else
            {
                switch (IvaID)
                {
                    case 1:
                        if (EmpresaIvaID == 1)
                            RetVal = "A";
                        else
                            RetVal = "B";
                        break;
                    default:
                        RetVal = "C";
                        break;
                }
            }
            return RetVal;
        }
        #endregion

        #region GetDrogPriceByDiscs
        public static decimal GetDrogPriceByDiscs(decimal UnitPrice, decimal Disc1, decimal Disc2, int DecPrice)
        {
            decimal RetVal = UnitPrice - Math.Round(UnitPrice * Disc1 / 100, DecPrice);
            RetVal = RetVal - Math.Round(RetVal * Disc2 / 100, DecPrice);
            return RetVal;
        }
        #endregion

        #region GetDrogPriceByPUtil
        public static decimal GetDrogPriceByPUtil(decimal UnitPCost, decimal PUtil, int DecPrice)
        {
            decimal RetVal = UnitPCost + Math.Round(UnitPCost * PUtil / 100, DecPrice);
            return RetVal;
        }
        #endregion
    }

    public class InpcHelper
    {
        #region ResetProperty
        public static void ResetProperty(INotifyPropertyChanged obj, string PropertyName)
        {
            if (obj != null)
            {
                Type type = obj.GetType();
                PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public |
                    BindingFlags.NonPublic).Where(p => p.GetGetMethod(true) != null && p.GetSetMethod(true) != null).ToArray();
                foreach (PropertyInfo item in properties)
                {
                    if (item.Name.ToLower() == PropertyName.ToLower())
                    {
                        switch (item.PropertyType.FullName)
                        {
                            case "System.String":
                                item.SetValue(obj, "");
                                break;
                            case "System.Boolean":
                                item.SetValue(obj, false);
                                break;
                            case "System.Decimal":
                                item.SetValue(obj, (decimal)0);
                                break;
                            case "System.Int16":
                                item.SetValue(obj, 0);
                                break;
                            case "System.Int32":
                                item.SetValue(obj, 0);
                                break;
                            case "System.Int64":
                                item.SetValue(obj, 0);
                                break;
                            case "System.DateTime":
                                item.SetValue(obj, new DateTime(2001, 01, 01));
                                break;
                            default:
                                item.SetValue(obj, null);
                                break;
                        }
                        break;
                    }
                }
            }
        }
        #endregion

        #region ResetProperties
        public static void ResetProperties(INotifyPropertyChanged obj)
        {
            Type type = obj.GetType();

            Edl256.cmBaseINPC obl = (Edl256.cmBaseINPC)obj;
            if (obl != null) obl.ResetList();

            PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public |
                BindingFlags.NonPublic).Where(p => p.GetGetMethod(true) != null && p.GetSetMethod(true) != null).ToArray();
            foreach (PropertyInfo item in properties)
            {
                // se utiliza para salterar campos que no deben resetearse
                // se setean y son readonly ej: DocTyp en cmDocs
                bool NotReset = false;
                object[] attrs = item.GetCustomAttributes(true);
                foreach (object attr in attrs)
                {
                    Edl256.HelpAttribute helpAttr = attr as Edl256.HelpAttribute;
                    if (helpAttr != null && helpAttr.HelpText == "NotReset")
                    {
                        NotReset = true;
                        break;
                    }
                }
                ///////////////////////////////////////////////////////
                if (!NotReset)
                {
                    switch (item.PropertyType.FullName)
                    {
                        case "System.String":
                            item.SetValue(obj, "");
                            break;
                        case "System.Boolean":
                            item.SetValue(obj, false);
                            break;
                        case "System.Decimal":
                            item.SetValue(obj, (decimal)0);
                            break;
                        case "System.Int16":
                            item.SetValue(obj, 0);
                            break;
                        case "System.Int32":
                            item.SetValue(obj, 0);
                            break;
                        case "System.Int64":
                            item.SetValue(obj, 0);
                            break;
                        case "System.DateTime":
                            item.SetValue(obj, new DateTime(2001, 01, 01));
                            break;
                        default:
                            item.SetValue(obj, null);
                            break;
                    }
                }
            }
        }
        #endregion

        #region NotDuplicateProperties
        public static void NotDuplicateProperties(INotifyPropertyChanged obj)
        {
            Type type = obj.GetType();

            Edl256.cmBaseINPC obl = (Edl256.cmBaseINPC)obj;
            if (obl != null) obl.DuplicateList();

            PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public |
                BindingFlags.NonPublic).Where(p => p.GetGetMethod(true) != null && p.GetSetMethod(true) != null).ToArray();
            foreach (PropertyInfo item in properties)
            {
                // se utiliza para salterar campos que no deben resetearse
                // se setean y son readonly ej: DocTyp en cmDocs
                bool NotDuplicate = false;
                object[] attrs = item.GetCustomAttributes(true);
                foreach (object attr in attrs)
                {
                    Edl256.HelpAttribute helpAttr = attr as Edl256.HelpAttribute;
                    if (helpAttr != null && (helpAttr.HelpText == "NotDuplicate" || helpAttr.HelpText == "PrimaryKey"))
                    {
                        NotDuplicate = true;
                        break;
                    }
                }
                ///////////////////////////////////////////////////////
                if (NotDuplicate)
                {
                    switch (item.PropertyType.FullName)
                    {
                        case "System.String":
                            item.SetValue(obj, "");
                            break;
                        case "System.Boolean":
                            item.SetValue(obj, false);
                            break;
                        case "System.Decimal":
                            item.SetValue(obj, (decimal)0);
                            break;
                        case "System.Int16":
                            item.SetValue(obj, 0);
                            break;
                        case "System.Int32":
                            item.SetValue(obj, 0);
                            break;
                        case "System.Int64":
                            item.SetValue(obj, 0);
                            break;
                        case "System.DateTime":
                            item.SetValue(obj, new DateTime(2001, 01, 01));
                            break;
                        default:
                            item.SetValue(obj, null);
                            break;
                    }
                }
                if (item.Name == "Active") item.SetValue(obj, true);
            }
        }
        #endregion

        #region GetPropertyInfo
        public static PropertyInfo GetPropertyInfo(INotifyPropertyChanged obj, string propertyname)
        {
            PropertyInfo RetVal = null;
            try
            {
                Type type = obj.GetType();
                RetVal = type.GetProperties(BindingFlags.Instance | BindingFlags.Public |
                                BindingFlags.NonPublic).Where(p => p.GetGetMethod(true) != null && p.GetSetMethod(true) != null).Where(x => x.Name.ToLower() == propertyname).First();
            }
            catch { }
            return RetVal;
        }
        #endregion

        #region GetCustomAttibutePropertyInfo
        public static PropertyInfo GetCustomAttributePropertyInfo(INotifyPropertyChanged obj, string HelpText)
        {
            PropertyInfo RetVal = null;
            try
            {
                PropertyInfo[] properties = obj.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public |
                    BindingFlags.NonPublic).Where(p => p.GetGetMethod(true) != null && p.GetSetMethod(true) != null &&
                    p.GetCustomAttributes(typeof(HelpAttribute), true).Length > 0).ToArray();
                foreach (PropertyInfo prop in properties)
                {
                    object[] attrs = prop.GetCustomAttributes(true);
                    foreach (object attr in attrs)
                    {
                        HelpAttribute helpAttr = attr as HelpAttribute;
                        if (helpAttr != null)
                        {
                            if (HelpText == helpAttr.HelpText)
                            {
                                RetVal = prop;
                                break;
                            }
                        }
                    }
                }
            }
            catch { }
            return RetVal;
        }
        #endregion

        #region GetValuePrimaryKey
        public static int GetValuePrimaryKey(INotifyPropertyChanged obj)
        {
            int Value = 0;
            PropertyInfo PrimaryKey = GetCustomAttributePropertyInfo(obj, "PrimaryKey");
            if (PrimaryKey != null)
            {
                if (PrimaryKey.GetValue(obj) != null)
                    Value = (int)PrimaryKey.GetValue(obj);
            }
            return Value;
        }
        #endregion

        #region CopyObject
        public static void CopyObject(INotifyPropertyChanged objSource, INotifyPropertyChanged objTarget)
        {
            Edl256.cmBaseINPC obl = (Edl256.cmBaseINPC)objTarget;
            if (obl != null) obl.ResetList();
            var propInfo = objSource.GetType().GetProperties();
            foreach (var item in propInfo)
            {
                // tuve que excluir la propiedad item porque si duplico un registro 
                // me da un error "ambiguos match found"
                if (item.CanWrite && item.Name != "Item")
                {
                    objTarget.GetType().GetProperty(item.Name).SetValue(objTarget, item.GetValue(objSource, null), null);
                }
            }
        }
        #endregion

        #region CopyObjINot
        public static void CopyObjINot(INotifyPropertyChanged objSource, INotifyPropertyChanged objTarget)
        {
            Edl256.cmBaseINot obl = (Edl256.cmBaseINot)objTarget;
            var propInfo = objSource.GetType().GetProperties();
            foreach (var item in propInfo)
            {
                // tuve que excluir la propiedad item porque si duplico un registro 
                // me da un error "ambiguos match found"
                if (item.CanWrite && item.Name != "Item")
                {
                    objTarget.GetType().GetProperty(item.Name).SetValue(objTarget, item.GetValue(objSource, null), null);
                }
            }
        }
        #endregion

        #region SetProperty
        public static void SetProperty(INotifyPropertyChanged obj, string PropertyName, string Value)
        {
            Type type = obj.GetType();
            PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public |
                BindingFlags.NonPublic).Where(p => p.GetGetMethod(true) != null && p.GetSetMethod(true) != null).ToArray();
            foreach (PropertyInfo item in properties)
            {
                if (item.Name.ToLower() == PropertyName.ToLower())
                {
                    item.SetValue(obj, Value);
                    break;
                }
            }
        }
        public static void SetProperty(INotifyPropertyChanged obj, string PropertyName, bool Value)
        {
            Type type = obj.GetType();
            PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public |
                BindingFlags.NonPublic).Where(p => p.GetGetMethod(true) != null && p.GetSetMethod(true) != null).ToArray();
            foreach (PropertyInfo item in properties)
            {
                if (item.Name.ToLower() == PropertyName.ToLower())
                {
                    item.SetValue(obj, Value);
                    break;
                }
            }
        }
        public static void SetProperty(INotifyPropertyChanged obj, string PropertyName, int Value)
        {
            Type type = obj.GetType();
            PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public |
                BindingFlags.NonPublic).Where(p => p.GetGetMethod(true) != null && p.GetSetMethod(true) != null).ToArray();
            foreach (PropertyInfo item in properties)
            {
                if (item.Name.ToLower() == PropertyName.ToLower())
                {
                    item.SetValue(obj, Value);
                    break;
                }
            }
        }
        public static void SetProperty(INotifyPropertyChanged obj, string PropertyName, double Value)
        {
            Type type = obj.GetType();
            PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public |
                BindingFlags.NonPublic).Where(p => p.GetGetMethod(true) != null && p.GetSetMethod(true) != null).ToArray();
            foreach (PropertyInfo item in properties)
            {
                if (item.Name.ToLower() == PropertyName.ToLower())
                {
                    item.SetValue(obj, Value);
                    break;
                }
            }
        }
        public static void SetProperty(INotifyPropertyChanged obj, string PropertyName, DateTime Value)
        {
            Type type = obj.GetType();
            PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public |
                BindingFlags.NonPublic).Where(p => p.GetGetMethod(true) != null && p.GetSetMethod(true) != null).ToArray();
            foreach (PropertyInfo item in properties)
            {
                if (item.Name.ToLower() == PropertyName.ToLower())
                {
                    item.SetValue(obj, Value);
                    break;
                }
            }
        }
        #endregion

        #region ValidEmptyProperty
        public static bool ValidEmptyProperty(INotifyPropertyChanged obj, string PropertyName)
        {
            bool Result = false;
            if (obj != null)
            {
                Type type = obj.GetType();
                PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public |
                    BindingFlags.NonPublic).Where(p => p.GetGetMethod(true) != null && p.GetSetMethod(true) != null).ToArray();
                foreach (PropertyInfo item in properties)
                {
                    if (item.Name.ToLower() == PropertyName.ToLower())
                    {
                        switch (item.PropertyType.FullName)
                        {
                            case "System.String":
                                string valstr = (string)item.GetValue(obj);
                                Result = string.IsNullOrEmpty(valstr);
                                break;
                            case "System.Decimal":
                                decimal valdec = (decimal)item.GetValue(obj);
                                if (valdec == 0) Result = true;
                                break;
                            case "System.Int16":
                                Int16 valint16 = (Int16)item.GetValue(obj);
                                if (valint16 == 0) Result = true;
                                break;
                            case "System.Int32":
                                Int32 valint32 = (Int32)item.GetValue(obj);
                                if (valint32 == 0) Result = true;
                                break;
                            case "System.Int64":
                                Int64 valint64 = (Int64)item.GetValue(obj);
                                if (valint64 == 0) Result = true;
                                break;
                            case "System.DateTime":
                                DateTime valDT = (DateTime)item.GetValue(obj);
                                if (valDT == new DateTime(2001, 01, 01)) Result = true;
                                break;
                        }
                        break;
                    }
                }
            }
            else Result = true;
            return Result;
        }
        #endregion

        #region GetValueProperty
        public static string GetValueProperty(INotifyPropertyChanged obj, string PropertyName)
        {
            string Value = "";
            if (obj != null)
            {
                Type type = obj.GetType();
                PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public |
                    BindingFlags.NonPublic).Where(p => p.GetGetMethod(true) != null && p.GetSetMethod(true) != null).ToArray();
                foreach (PropertyInfo item in properties)
                {
                    if (item.Name.ToLower() == PropertyName.ToLower())
                    {
                        if (item.GetValue(obj) != null)
                            Value = item.GetValue(obj).ToString();
                        break;
                    }
                }
            }
            return Value;
        }

        public static string GetValueProperty(INotifyPropertyChanged obj, string PropertyName, bool IncludeReadOnly)
        {
            string Value = "";
            if (obj != null)
            {
                Type type = obj.GetType();
                PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public |
                    BindingFlags.NonPublic).Where(p => p.GetGetMethod(true) != null).ToArray();
                foreach (PropertyInfo item in properties)
                {
                    if (item.Name.ToLower() == PropertyName.ToLower())
                    {
                        if (item.GetValue(obj) != null)
                            Value = item.GetValue(obj).ToString();
                        break;
                    }
                }
            }
            return Value;
        }

        public static bool GetValuePropertyBool(INotifyPropertyChanged obj, string PropertyName)
        {
            bool Value = false;
            if (obj != null)
            {
                Type type = obj.GetType();
                PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public |
                    BindingFlags.NonPublic).Where(p => p.GetGetMethod(true) != null).ToArray();
                //BindingFlags.NonPublic).Where(p => p.GetGetMethod(true) != null && p.GetSetMethod(true) != null).ToArray();
                foreach (PropertyInfo item in properties)
                {
                    if (item.Name.ToLower() == PropertyName.ToLower())
                    {
                        if (item.GetValue(obj) != null)
                            Value = (bool)item.GetValue(obj);
                        break;
                    }
                }
            }
            return Value;
        }
        public static int GetValuePropertyInt(INotifyPropertyChanged obj, string PropertyName)
        {
            int Value = 0;
            if (obj != null)
            {
                Type type = obj.GetType();
                PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public |
                    BindingFlags.NonPublic).Where(p => p.GetGetMethod(true) != null && p.GetSetMethod(true) != null).ToArray();
                foreach (PropertyInfo item in properties)
                {
                    if (item.Name.ToLower() == PropertyName.ToLower())
                    {
                        if (item.GetValue(obj) != null)
                            Value = (int)item.GetValue(obj);
                        break;
                    }
                }
            }
            return Value;
        }
        public static double GetValuePropertyDouble(INotifyPropertyChanged obj, string PropertyName)
        {
            double Value = 0;
            if (obj != null)
            {
                Type type = obj.GetType();
                PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public |
                    BindingFlags.NonPublic).Where(p => p.GetGetMethod(true) != null && p.GetSetMethod(true) != null).ToArray();
                foreach (PropertyInfo item in properties)
                {
                    if (item.Name.ToLower() == PropertyName.ToLower())
                    {
                        if (item.GetValue(obj) != null)
                            Value = (double)item.GetValue(obj);
                        break;
                    }
                }
            }
            return Value;
        }
        public static DateTime GetValuePropertyDateTime(INotifyPropertyChanged obj, string PropertyName)
        {
            DateTime Value = new DateTime(2001, 01, 01);
            if (obj != null)
            {
                Type type = obj.GetType();
                PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public |
                    BindingFlags.NonPublic).Where(p => p.GetGetMethod(true) != null && p.GetSetMethod(true) != null).ToArray();
                foreach (PropertyInfo item in properties)
                {
                    if (item.Name.ToLower() == PropertyName.ToLower())
                    {
                        if (item.GetValue(obj) != null)
                            Value = (DateTime)item.GetValue(obj);
                        break;
                    }
                }
            }
            return Value;
        }
        #endregion

        #region TypeHelper
        public static class TypeHelper
        {
            public static object GetPropertyValue(object obj, string name)
            {
                return obj == null ? null : obj.GetType()
                                               .GetProperty(name)
                                               .GetValue(obj, null);
            }
        }
        #endregion

        #region GetNewObject
        //var objNew = Edl256.InpcHelper.GetNewObject(dgRow.Item.GetType());
        public static object GetNewObject(Type t)
        {
            try
            {
                return t.GetConstructor(new Type[] { }).Invoke(new object[] { });
            }
            catch
            {
                return null;
            }
        }
        #endregion

        #region ResetObject
        public static Edl256.dgRow ResetObject(Edl256.dgRow obj)
        {
            var objNew = GetNewObject(obj.GetType());
            return (Edl256.dgRow)objNew;
        }
        #endregion
    }

    #region HelpAttribute
    public class HelpAttribute : Attribute
    {
        public string HelpText { get; set; }
    }
    #endregion

    #region TypeHelper
    public static class TypeHelper
    {
        public static object GetPropertyValue(object obj, string name)
        {
            return obj == null ? null : obj.GetType()
                                           .GetProperty(name)
                                           .GetValue(obj, null);
        }
    }
    #endregion
}
