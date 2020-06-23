using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Input;
using System.Data;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using System.Threading;
using System.Reflection;
using System.Windows.Controls;
using System.Text.RegularExpressions;

namespace Wpf256
{
    public class BaseHelper
    {
        #region Generics
        public static string ToTitleCase(string str)
        {
            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(str.ToLower());
        }
        public static string AccountFormat(string AccountID, string AccountName)
        {
            string RetVal = AccountName;
            int zeros = 0;
            for (int i = 0; i < AccountID.Length; i++)
            {
                if ((Convert.ToChar(AccountID[i])) == '0')
                    zeros++;
            }
            zeros = 6 - zeros;
            if (zeros < 6)
            {
                for (int i = 0; i < zeros; i++)
                {
                    RetVal = " │ " + RetVal;
                }
            }
            return RetVal;
        }

        public static string AccountFormat(string AccountID, string AccountName, bool Entries)
        {
            string RetVal = AccountName;
            int zeros = 1;
            for (int i = 0; i < AccountID.Length; i++)
            {
                if ((Convert.ToChar(AccountID[i])) == '0')
                    zeros++;
            }
            zeros = 7 - zeros;
            if (zeros < 7)
            {
                for (int i = 0; i < zeros; i++)
                {
                    RetVal = " │ " + RetVal;
                }
            }
            return RetVal.TrimEnd() + (Entries ? "" : ".");
        }
        public static string FindNameFromResource(object resourceItem)
        {

            foreach (ResourceDictionary dictionary in bcApplication.Current.Resources.MergedDictionaries)
            {
                foreach (object key in dictionary.Keys)
                {
                    if (dictionary[key] == resourceItem)
                    {
                        return key.ToString();
                    }
                }
            }
            return null;
        }

        public static string UpperCaseFirstLettter(string s)
        {
            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(s.ToLower());
        }
        public static string UpperCaseFirst(string s)
        {
            char[] a = s.ToCharArray();
            a[0] = char.ToUpper(a[0]);
            return new string(a);
        }
        public static Boolean IsNumeric(string stringToTest)
        {
            return Regex.IsMatch(stringToTest, @"^\d+$");
        }

        public static string BoolToString(bool Value)
        {
            return Value ? "X" : " ";
        }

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

        public static string CSpace(string c, int Lenght)
        {
            string result = c.ToString();
            result = result.Trim();
            if (result.Length >= Lenght)
                return result.Substring(0, Lenght);
            else
            {
                string spacel = "";
                string spacer = "";
                int lengthl = (Lenght - result.Length) / 2;
                for (int j = 1; j <= lengthl; j++)
                {
                    spacel = spacel + " ";
                }
                int lengthr = Lenght - result.Length - lengthl;
                for (int j = 1; j <= lengthr; j++)
                {
                    spacer = spacer + " ";
                }
                return spacel + result + spacer;
            }
        }
        public static string StrZero(int i, int Lenght, bool EmptyIsZero = false)
        {
            string result = i.ToString();
            result = result.Trim();
            if (result.Length >= Lenght)
                return result.Substring(0, Lenght);
            else
            {
                string character = "0";
                if (EmptyIsZero & i == 0)
                {
                    character = " ";
                    result = " ";
                }
                string zeros = "";
                for (int j = 1; j <= Lenght - result.Length; j++)
                {
                    zeros = zeros + character;
                }
                return zeros + result;
            }
        }

        public static string StrZero(Int64 i, int Lenght, bool EmptyIsZero = false)
        {
            string result = i.ToString();
            result = result.Trim();
            if (result.Length >= Lenght)
                return result.Substring(0, Lenght);
            else
            {
                string character = "0";
                if (EmptyIsZero & i == 0)
                {
                    character = " ";
                    result = " ";
                }
                string zeros = "";
                for (int j = 1; j <= Lenght - result.Length; j++)
                {
                    zeros = zeros + character;
                }
                return zeros + result;
            }
        }

        public static string DecimalFormat(decimal Value, int MaxLength, int DecLength)
        {
            string result = "";
            string point = DecLength == 0 ? "" : ".";
            MaxLength = DecLength == 0 ? MaxLength : MaxLength - 1;
            decimal ent = Math.Truncate(Value);
            int pot = Convert.ToInt32(Math.Pow(10, DecLength));
            int dec = Convert.ToInt32((Value - ent) * pot);
            dec = dec < 0 ? dec * -1 : dec;
            string Ent = LSpace(ent.ToString().Trim(), MaxLength - DecLength);
            string Dec = DecLength == 0 ? "" : StrZero(dec, DecLength);
            result = Ent + point + Dec;
            return result;
        }

        public static int Asc(string s)
        {
            return Encoding.ASCII.GetBytes(s)[0];
        }

        public static char Chr(int c)
        {
            return Convert.ToChar(c);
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

        #region DateConverter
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

        #region Image
        public static ImageSource GetImageSourceFromResource(string psAssemblyName, string psResourceName)
        {
            ImageSource img;
            try
            {
                Uri oUri = new Uri("pack://application:,,,/" + psAssemblyName + ";component" + psResourceName, UriKind.RelativeOrAbsolute);
                img = BitmapFrame.Create(oUri);
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return img;
        }

        public static byte[] StringToByteArray(string hexString)
        {
            return Enumerable.Range(0, hexString.Length)
                 .Where(x => x % 2 == 0)
                 .Select(x => Convert.ToByte(hexString.Substring(x, 2), 16))
                 .ToArray();
        }
        #endregion

        #region CSharp
        public class ContainsSwitch
        {
            List<ContainsSwitch> actionList = new List<ContainsSwitch>();
            public string Value { get; set; }
            public Action Action { get; set; }
            public bool SingleCaseExecution { get; set; }
            public void Perform(string target)
            {
                foreach (ContainsSwitch act in actionList)
                {
                    if (target.Contains(act.Value))
                    {
                        act.Action();
                        if (SingleCaseExecution)
                            break;
                    }
                }
            }
            public void AddCase(string value, Action act)
            {
                actionList.Add(new ContainsSwitch() { Action = act, Value = value });
            }
        }
        #endregion

        #region GetFrameworkElementValue
        public static string GetFrameworkElementValue(FrameworkElement fe)
        {
            string Result = null;
            if (fe.GetType().ToString().Contains("ContentPresenter"))
            {
                foreach (TextBlock txt in ControlsHelper.FindVisualChildren<TextBlock>(fe))
                {
                    Result = txt.Text.ToString().Trim();
                    break;
                }
                if (Result == null)
                {
                    foreach (TextBox txt in ControlsHelper.FindVisualChildren<TextBox>(fe))
                    {
                        Result = txt.Text.ToString().Trim();
                        break;
                    }
                }
            }
            else
            {
                if (fe.GetType().ToString().Contains("TextBox"))
                    Result = ((TextBox)fe).Text.Trim();
                else
                {
                    if (fe.GetType().ToString().Contains("TextBlock"))
                        Result = ((TextBlock)fe).Text.Trim();
                }
            }
            return String.IsNullOrWhiteSpace(Result) ? "" : Result;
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
                if (!String.IsNullOrEmpty(Value.ToString()))
                    Result = Convert.ToInt32(Value);
            }
            catch { }
            return Result;
        }

        public static Int32 ConvertToInt32(FrameworkElement fe)
        {
            string Value = GetFrameworkElementValue(fe);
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

        public static Int16 ConvertToInt16(FrameworkElement fe)
        {
            string Value = GetFrameworkElementValue(fe);
            Int16 Result = 0;
            try
            {
                if (!String.IsNullOrEmpty(Value.ToString()))
                    Result = Convert.ToInt16(Value);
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

        public static Int64 ConvertToInt64(FrameworkElement fe)
        {
            string Value = GetFrameworkElementValue(fe);
            Int64 Result = 0;
            try
            {
                if (!String.IsNullOrEmpty(Value.ToString()))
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
                if (!String.IsNullOrEmpty(Value.ToString()))
                    Result = Convert.ToDecimal(Value);
            }
            catch { }
            return Result;
        }

        public static Decimal ConvertToDecimal(FrameworkElement fe)
        {
            string Value = GetFrameworkElementValue(fe);
            Value = Value.Replace(".", ",");
            Value = Value.Replace("$", "");
            Decimal Result = (decimal)0;
            try
            {
                if (!String.IsNullOrEmpty(Value.ToString()))
                    Result = Convert.ToDecimal(Value);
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

        public static bool ConvertToBool(FrameworkElement fe)
        {
            string Value = GetFrameworkElementValue(fe);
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

        #region ConvertToColor
        public static System.Drawing.Color ConvertSolidColorBrushToDrawingColor(System.Windows.Media.SolidColorBrush oBrush)
        {
            return System.Drawing.Color.FromArgb(oBrush.Color.A,
                                              oBrush.Color.R,
                                              oBrush.Color.G,
                                              oBrush.Color.B);
        }
        public static System.Drawing.Color ConvertMediaBrushToDrawingColor(System.Windows.Media.Brush oBrush)
        {
            return ConvertSolidColorBrushToDrawingColor((System.Windows.Media.SolidColorBrush)oBrush);
        }
        #endregion

        #region GS1Code
        public static string GS1Code(string TraceCode, int Separator1 = 0, int Separator2 = 0)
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
                    string PartCode = GS1Part(GS1Code);
                    if (PartCode.Length == 0)
                        break;
                    Result = Result + (Result.Length != 0 ? " " : "") + PartCode.Replace("*", "");
                    GS1Code = GS1Code.Substring(PartCode.Length - 3, GS1Code.Length - (PartCode.Length - 3));
                }
            }
            catch { }
            return Result;
        }

        private static string GS1Part(string PartCode)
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


        public static string xGS1Code(string TraceCode, int Separator1 = 0, int Separator2 = 0)
        {
            string Result = "";
            if (TraceCode.Length > 18)
            {
                Result = "(" + TraceCode.Substring(0, 3) == "414" ? "414) " + TraceCode.Substring(3, 13) : TraceCode.Substring(0, 2) + ") " + TraceCode.Substring(2, 14);
                Result = Result + " (" + TraceCode.Substring(16, 2) + ") " + TraceCode.Substring(18, TraceCode.Length - 18);
            }
            return Result;
        }
        #endregion

        #region RemoveAcents
        public string RemoveAccents(string inputString)
        {
            Regex a = new Regex("[á|à|ä|â]", RegexOptions.Compiled);
            Regex e = new Regex("[é|è|ë|ê]", RegexOptions.Compiled);
            Regex i = new Regex("[í|ì|ï|î]", RegexOptions.Compiled);
            Regex o = new Regex("[ó|ò|ö|ô]", RegexOptions.Compiled);
            Regex u = new Regex("[ú|ù|ü|û]", RegexOptions.Compiled);
            Regex n = new Regex("[ñ|Ñ]", RegexOptions.Compiled);
            inputString = a.Replace(inputString, "a");
            inputString = e.Replace(inputString, "e");
            inputString = i.Replace(inputString, "i");
            inputString = o.Replace(inputString, "o");
            inputString = u.Replace(inputString, "u");
            inputString = n.Replace(inputString, "n");
            return inputString;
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
                int i = BaseHelper.GetDocCopiesNumber(str);
                RetVal += i.ToString();
            }
            return RetVal;
        }
        #endregion
    }
}

