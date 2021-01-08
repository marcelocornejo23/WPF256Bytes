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
