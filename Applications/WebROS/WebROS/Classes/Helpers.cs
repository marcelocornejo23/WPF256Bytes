using System;
using System.Data;

namespace WebROS.Classes
{
    public static class Helpers
    {
        #region GetValueSafely
        public static object GetValueSafely<T>(DataRow dr, string col)
        {
            if (typeof(T) == typeof(int))
            {
                if (dr[col] != DBNull.Value)
                    return Convert.ToInt32(dr[col]);
                else
                    return 0;
            }
            else if (typeof(T) == typeof(double))
            {
                if (dr[col] != DBNull.Value)
                    return Convert.ToDouble(dr[col]);
                else
                    return 0;
            }
            else if (typeof(T) == typeof(decimal))
            {
                if (dr[col] != DBNull.Value)
                    return Convert.ToDecimal(dr[col]);
                else
                    return 0M;
            }
            else if (typeof(T) == typeof(float))
            {
                if (dr[col] != DBNull.Value)
                    return Convert.ToSingle(dr[col]);
                else
                    return 0;
            }
            else if (typeof(T) == typeof(string))
            {
                if (dr[col] != DBNull.Value)
                    return dr[col].ToString();
                else
                    return string.Empty;
            }
            else if (typeof(T) == typeof(byte))
            {
                if (dr[col] != DBNull.Value)
                    return Convert.ToByte(dr[col]);
                else
                    return 0;
            }
            else if (typeof(T) == typeof(DateTime))
            {
                if (dr[col] != DBNull.Value)
                    return Convert.ToDateTime(dr[col]);
                else
                    return DateTime.MinValue;
            }
            else if (typeof(T) == typeof(bool))
            {
                if (dr[col] != DBNull.Value)
                    return Convert.ToBoolean(dr[col]);
                else
                    return false;
            }
            else
                return null;
        }
        #endregion //GetValueSafely
    }
}