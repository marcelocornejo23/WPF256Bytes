using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WslAfipLogin
{
    public class BaseHelper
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
        public static DateTime ConvertYYYYMMDDToDateTime(string Value)
        {
            DateTime Result = new DateTime(2001, 01, 01);
            try
            {
                if (!String.IsNullOrEmpty(Value.ToString()))
                {
                    if (Value.Length == 8)
                    {
                        int year = ConvertToInt32(Value.Substring(0, 4));
                        int month = ConvertToInt32(Value.Substring(4, 2));
                        int day = ConvertToInt32(Value.Substring(6, 2));
                        Result = new DateTime(year, month, day);
                    }
                }
            }
            catch { }
            return Result;
        }
        public static DateTime ConvertYYYYMMDDendToDateTime(string Value)
        {
            DateTime Result = new DateTime(2099, 12, 31);
            try
            {
                if (!String.IsNullOrEmpty(Value.ToString()))
                {
                    if (Value.Length == 8)
                    {
                        int year = ConvertToInt32(Value.Substring(0, 4));
                        int month = ConvertToInt32(Value.Substring(4, 2));
                        int day = ConvertToInt32(Value.Substring(6, 2));
                        Result = new DateTime(year, month, day);
                    }
                }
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
    }
}
