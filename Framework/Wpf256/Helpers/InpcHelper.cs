using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Wpf256
{
    public class InpcHelper
    {
        //#region ResetProperty
        //public static void ResetProperty(INotifyPropertyChanged obj, string PropertyName)
        //{
        //    if (obj != null)
        //    {
        //        Type type = obj.GetType();
        //        PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public |
        //            BindingFlags.NonPublic).Where(p => p.GetGetMethod(true) != null && p.GetSetMethod(true) != null).ToArray();
        //        foreach (PropertyInfo item in properties)
        //        {
        //            if (item.Name.ToLower() == PropertyName.ToLower())
        //            {
        //                // se utiliza para salterar campos que no deben resetearse
        //                // se setean y son readonly ej: DocTyp en cmDocs
        //                bool NotReset = false;
        //                object[] attrs = item.GetCustomAttributes(true);
        //                foreach (object attr in attrs)
        //                {
        //                    Edl256.HelpAttribute helpAttr = attr as Edl256.HelpAttribute;
        //                    if (helpAttr != null && helpAttr.HelpText == "NotReset")
        //                    {
        //                        NotReset = true;
        //                        break;
        //                    }
        //                }
        //                ///////////////////////////////////////////////////////
        //                if (!NotReset)
        //                {
        //                    switch (item.PropertyType.FullName)
        //                    {
        //                        case "System.String":
        //                            item.SetValue(obj, "");
        //                            break;
        //                        case "System.Boolean":
        //                            item.SetValue(obj, false);
        //                            break;
        //                        case "System.Decimal":
        //                            item.SetValue(obj, (decimal)0);
        //                            break;
        //                        case "System.Int16":
        //                            item.SetValue(obj, 0);
        //                            break;
        //                        case "System.Int32":
        //                            item.SetValue(obj, 0);
        //                            break;
        //                        case "System.Int64":
        //                            item.SetValue(obj, 0);
        //                            break;
        //                        case "System.DateTime":
        //                            item.SetValue(obj, new DateTime(2001, 01, 01));
        //                            break;
        //                        default:
        //                            item.SetValue(obj, null);
        //                            break;
        //                    }
        //                }
        //                break;
        //            }
        //        }
        //    }
        //}
        //#endregion

        //#region ResetProperties
        //public static void ResetProperties(INotifyPropertyChanged obj)
        //{
        //    Type type = obj.GetType();

        //    Edl256.cmBaseINPC obl = (Edl256.cmBaseINPC)obj;
        //    if (obl != null) obl.ResetList();

        //    PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public |
        //        BindingFlags.NonPublic).Where(p => p.GetGetMethod(true) != null && p.GetSetMethod(true) != null).ToArray();

        //    foreach (PropertyInfo item in properties)
        //    {
        //        // se utiliza para salterar campos que no deben resetearse
        //        // se setean y son readonly ej: DocTyp en cmDocs
        //        bool NotReset = false;
        //        object[] attrs = item.GetCustomAttributes(true);
        //        foreach (object attr in attrs)
        //        {
        //            Edl256.HelpAttribute helpAttr = attr as Edl256.HelpAttribute;
        //            if (helpAttr != null && helpAttr.HelpText == "NotReset")
        //            {
        //                NotReset = true;
        //                break;
        //            }
        //        }
        //        ///////////////////////////////////////////////////////
        //        if (!NotReset)
        //        {
        //            switch (item.PropertyType.FullName)
        //            {
        //                case "System.String":
        //                    item.SetValue(obj, "");
        //                    break;
        //                case "System.Boolean":
        //                    item.SetValue(obj, false);
        //                    break;
        //                case "System.Decimal":
        //                    item.SetValue(obj, (decimal)0);
        //                    break;
        //                case "System.Int16":
        //                    item.SetValue(obj, 0);
        //                    break;
        //                case "System.Int32":
        //                    item.SetValue(obj, 0);
        //                    break;
        //                case "System.Int64":
        //                    item.SetValue(obj, 0);
        //                    break;
        //                case "System.DateTime":
        //                    item.SetValue(obj, new DateTime(2001, 01, 01));
        //                    break;
        //                default:
        //                    item.SetValue(obj, null);
        //                    break;
        //            }
        //        }
        //    }
        //}
        //#endregion

        #region CopyObject
        public static void CopyObject(INotifyPropertyChanged objSource, INotifyPropertyChanged objTarget)
        {
            Edl256.cmBaseINPC obl = (Edl256.cmBaseINPC)objTarget;
            if (obl != null) obl.ResetList();
            var propInfo = objSource.GetType().GetProperties();
            foreach (var item in propInfo)
            {
                if (item.CanWrite)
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

        #region SortObj
        public static List<Edl256.cmBaseINPC> SortObj(List<Edl256.cmBaseINPC> obj, string Order)
        {
            if (Order.Length != 0)
            {
                try
                {
                    Order = Order + ",";
                    Order = Order.Replace(" Desc", " desc");
                    Order = Order.Replace(" DESC", " desc");
                    int Fields = 0;
                    char coma = ',';
                    foreach (char c in Order)
                    {
                        if (c == coma)
                            ++Fields;
                    }
                    string[,] OrdFields = new string[Fields, 2];
                    for (int i = 0; i < OrdFields.GetLength(0); i++)
                    {
                        string Field = Order.Substring(0, Order.IndexOf(",")).Trim();
                        if (!Field.ToLower().Contains(" desc"))
                        {
                            OrdFields[i, 0] = Order.Substring(0, Order.IndexOf(",")).Trim();
                            OrdFields[i, 1] = "asc";
                        }
                        else
                        {
                            OrdFields[i, 0] = Order.Substring(0, Order.IndexOf(",")).Trim().Replace(" desc", "");
                            OrdFields[i, 1] = "desc";
                        }
                        Order = Order.Substring(Order.IndexOf(",") + 1);
                    }
                    switch (Fields)
                    {
                        case 1:
                            #region Fields=1
                            if (OrdFields[0, 1] != "desc")
                                obj = obj.OrderBy(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0])).ToList();
                            else
                                obj = obj.OrderByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0])).ToList();
                            break;
                        #endregion
                        case 2:
                            #region Fields=2
                            if (OrdFields[0, 1] != "desc")
                            {
                                if (OrdFields[1, 1] != "desc")
                                    obj = obj.OrderBy(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                        .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                        .ToList();
                                else
                                    obj = obj.OrderBy(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                        .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                        .ToList();
                            }
                            else
                            {
                                if (OrdFields[1, 1] != "desc")
                                    obj = obj.OrderByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                        .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                        .ToList();
                                else
                                    obj = obj.OrderByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                        .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                        .ToList();
                            }
                            break;
                        #endregion
                        case 3:
                            #region Fields=3
                            if (OrdFields[0, 1] != "desc")
                            {
                                if (OrdFields[1, 1] != "desc")
                                {
                                    if (OrdFields[2, 1] != "desc")
                                        obj = obj.OrderBy(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                            .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                            .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                            .ToList();
                                    else
                                        obj = obj.OrderBy(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                            .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                            .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                            .ToList();
                                }
                                else
                                {
                                    if (OrdFields[2, 1] != "desc")
                                        obj = obj.OrderBy(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                            .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                            .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                            .ToList();
                                    else
                                        obj = obj.OrderBy(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                            .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                            .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                            .ToList();
                                }
                            }
                            else
                            {
                                if (OrdFields[1, 1] != "desc")
                                {
                                    if (OrdFields[2, 1] != "desc")
                                        obj = obj.OrderByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                            .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                            .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                            .ToList();
                                    else
                                        obj = obj.OrderByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                            .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                            .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                            .ToList();
                                }
                                else
                                {
                                    if (OrdFields[2, 1] != "desc")
                                        obj = obj.OrderByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                            .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                            .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                            .ToList();
                                    else
                                        obj = obj.OrderByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                            .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                            .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                            .ToList();
                                }
                            }
                            break;
                        #endregion
                        case 4:
                            #region Fields=4
                            if (OrdFields[0, 1] != "desc")
                            {
                                if (OrdFields[1, 1] != "desc")
                                {
                                    if (OrdFields[2, 1] != "desc")
                                    {
                                        if (OrdFields[3, 1] != "desc")
                                            obj = obj.OrderBy(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[3, 0]))
                                                .ToList();
                                        else
                                            obj = obj.OrderBy(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[3, 0]))
                                                .ToList();
                                    }
                                    else
                                    {
                                        if (OrdFields[3, 1] != "desc")
                                            obj = obj.OrderBy(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[3, 0]))
                                                .ToList();
                                        else
                                            obj = obj.OrderBy(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[3, 0]))
                                                .ToList();
                                    }
                                }
                                else
                                {
                                    if (OrdFields[2, 1] != "desc")
                                    {
                                        if (OrdFields[3, 1] != "desc")
                                            obj = obj.OrderBy(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[3, 0]))
                                                .ToList();
                                        else
                                            obj = obj.OrderBy(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[3, 0]))
                                                .ToList();
                                    }
                                    else
                                    {
                                        if (OrdFields[3, 1] != "desc")
                                            obj = obj.OrderBy(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[3, 0]))
                                                .ToList();
                                        else
                                            obj = obj.OrderBy(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[3, 0]))
                                                .ToList();
                                    }
                                }
                            }
                            else
                            {
                                if (OrdFields[1, 1] != "desc")
                                {
                                    if (OrdFields[2, 1] != "desc")
                                    {
                                        if (OrdFields[3, 1] != "desc")
                                            obj = obj.OrderByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[3, 0]))
                                                .ToList();
                                        else
                                            obj = obj.OrderByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[3, 0]))
                                                .ToList();
                                    }
                                    else
                                    {
                                        if (OrdFields[3, 1] != "desc")
                                            obj = obj.OrderByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[3, 0]))
                                                .ToList();
                                        else
                                            obj = obj.OrderByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[3, 0]))
                                                .ToList();
                                    }
                                }
                                else
                                {
                                    if (OrdFields[2, 1] != "desc")
                                    {
                                        if (OrdFields[3, 1] != "desc")
                                            obj = obj.OrderByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[3, 0]))
                                                .ToList();
                                        else
                                            obj = obj.OrderByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[3, 0]))
                                                .ToList();
                                    }
                                    else
                                    {
                                        if (OrdFields[3, 1] != "desc")
                                            obj = obj.OrderByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                                .ThenBy(x => TypeHelper.GetPropertyValue(x, OrdFields[3, 0]))
                                                .ToList();
                                        else
                                            obj = obj.OrderByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[1, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[2, 0]))
                                                .ThenByDescending(x => TypeHelper.GetPropertyValue(x, OrdFields[3, 0]))
                                                .ToList();
                                    }
                                }
                            }
                            #endregion
                            break;
                        default:
                            obj = obj.OrderBy(x => TypeHelper.GetPropertyValue(x, OrdFields[0, 0])).ToList();
                            break;
                    }
                }
                catch
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning("LA CONSULTA NO PUDO ORDENARSE");
                }
            }
            return obj;
        }
        #endregion
    }
}
