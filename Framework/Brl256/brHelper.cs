using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using System.ComponentModel;

namespace Brl256
{
    public class brHelper
    {
        #region GetCondition
        public static string GetCondition(Edl256.cmBaseINPC obj)
        {
            string Separator = "*!*";
            string Condition = "";
            Type type = obj.GetType();
            PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public |
                BindingFlags.NonPublic).Where(p => p.GetGetMethod(true) != null && p.GetSetMethod(true) != null).ToArray();
            foreach (PropertyInfo item in properties)
            {
                // se utiliza para salterar campos que no se usen 
                // como parametro de las busquedas ej: cminvoices paytipoid
                bool NoQuery = false;
                object[] attrs = item.GetCustomAttributes(true);
                foreach (object attr in attrs)
                {
                    Edl256.HelpAttribute helpAttr = attr as Edl256.HelpAttribute;
                    if (helpAttr != null && helpAttr.HelpText=="NoQuery")
                    {
                        NoQuery = true;
                        break;
                    }
                }
                ///////////////////////////////////////////////////////

                if (item.GetValue(obj) != null && !NoQuery)
                {
                    string Value = "";
                    string Type = "";
                    if (item.PropertyType.FullName.Contains("System.Nullable"))
                    {
                        if (item.PropertyType.FullName.Contains("System.String"))
                            Type = "System.String";
                        else
                        {
                            if (item.PropertyType.FullName.Contains("System.Int32"))
                                Type = "System.Int32";
                            else
                            {
                                if (item.PropertyType.FullName.Contains("System.Decimal"))
                                    Type = "System.Decimal";
                                else
                                {
                                    if (item.PropertyType.FullName.Contains("System.DateTime"))
                                        Type = "System.DateTime";
                                    else
                                    {
                                        if (item.PropertyType.FullName.Contains("System.Boolean"))
                                            Type = "System.Boolean";
                                        else
                                        {
                                            if (item.PropertyType.FullName.Contains("System.Int16"))
                                                Type = "System.Int16";
                                            else
                                            {
                                                if (item.PropertyType.FullName.Contains("System.Int64"))
                                                    Type = "System.Int64";
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        Type = item.PropertyType.FullName;
                    }
                    switch (Type)
                    {
                        case "System.String":
                            if (!String.IsNullOrWhiteSpace(item.GetValue(obj).ToString()))
                                //Value = item.Name + " like '" + item.GetValue(obj).ToString().Trim() + "%'";
                                Value = "lower(" + item.Name + ") like '" + item.GetValue(obj).ToString().Trim().ToLower() + "%'";
                            break;
                        case "System.Boolean":
                            if ((bool)item.GetValue(obj))
                                Value = item.Name + "=1";
                            else
                                Value = item.Name + "=0";
                            break;
                        case "System.Int16":
                            if ((Int16)item.GetValue(obj) != 0)
                                Value = item.Name + "=" + item.GetValue(obj).ToString().Trim();
                            break;
                        case "System.Int32":
                            if ((Int32)item.GetValue(obj) != 0)
                                Value = item.Name + "=" + item.GetValue(obj).ToString().Trim();
                            break;
                        case "System.Int64":
                            if ((Int64)item.GetValue(obj) != 0)
                                Value = item.Name + "=" + item.GetValue(obj).ToString().Trim();
                            break;
                        case "System.Decimal":
                            if ((decimal)item.GetValue(obj) != 0)
                                Value = item.Name + "=" + item.GetValue(obj).ToString().Trim();
                            break;
                        case "System.DateTime":
                            if ((DateTime)item.GetValue(obj) > new DateTime(2001, 01, 01))
                            {
                                DateTime dtini = (DateTime)item.GetValue(obj);
                                DateTime dtend = dtini.AddDays(1);
                                Value = item.Name + ">='" + dtini.ToString("yyyyMMdd") + "' and " +
                                    item.Name + "<'" + dtend.ToString("yyyyMMdd") + "'";
                            }
                            break;
                    }
                    if (Value.Length != 0)
                        Condition = Condition + Separator + Value;
                }
            }
            string OtherCondition = obj.ChildrenQueryCondition();
            if (OtherCondition != "")
            {
                Condition = Condition + Separator + OtherCondition;
            }
            if (Condition.Length != 0)
                Condition = Condition.Substring(3).Replace(Separator, " and ");
            return Condition;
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

        #region SerializeINPCToXML
        public static string SerializeINPCToXML(Edl256.cmBaseINPC obj)
        {
            try
            {
                Type objectType = obj.GetType();
                Edl256.cmBaseINPC objSave = (Edl256.cmBaseINPC)Activator.CreateInstance(objectType);
                objSave = ObjectExtensions.Copy(obj);
                objSave.RemoveInvalidItems();
                objSave.ItemsList();
                string xmlText;
                XmlSerializer xmlSerializer = new XmlSerializer(objectType);
                MemoryStream memoryStream = new MemoryStream();
                using (XmlTextWriter xmlTextWriter =
                    new XmlTextWriter(memoryStream, Encoding.UTF8) { Formatting = System.Xml.Formatting.Indented })
                {
                    xmlSerializer.Serialize(xmlTextWriter, objSave);
                    memoryStream = (MemoryStream)xmlTextWriter.BaseStream;
                    xmlText = new UTF8Encoding().GetString(memoryStream.ToArray());
                    memoryStream.Dispose();
                    xmlText = xmlText.Replace("utf-8", "ISO-8859-1");
                }
                return xmlText;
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
    }

    public static class ObjectExtensions
    {
        private static readonly MethodInfo CloneMethod = typeof(Object).GetMethod("MemberwiseClone", BindingFlags.NonPublic | BindingFlags.Instance);

        public static bool IsPrimitive(this Type type)
        {
            if (type == typeof(String)) return true;
            return (type.IsValueType & type.IsPrimitive);
        }

        #region Copy
        public static Object Copy(this Object originalObject)
        {
            return InternalCopy(originalObject, new Dictionary<Object, Object>(new ReferenceEqualityComparer()));
        }
        private static Object InternalCopy(Object originalObject, IDictionary<Object, Object> visited)
        {
            if (originalObject == null) return null;
            var typeToReflect = originalObject.GetType();
            if (IsPrimitive(typeToReflect)) return originalObject;
            if (visited.ContainsKey(originalObject)) return visited[originalObject];
            if (typeof(Delegate).IsAssignableFrom(typeToReflect)) return null;
            var cloneObject = CloneMethod.Invoke(originalObject, null);
            if (typeToReflect.IsArray)
            {
                var arrayType = typeToReflect.GetElementType();
                if (IsPrimitive(arrayType) == false)
                {
                    Array clonedArray = (Array)cloneObject;
                    clonedArray.ForEach((array, indices) => array.SetValue(InternalCopy(clonedArray.GetValue(indices), visited), indices));
                }

            }
            visited.Add(originalObject, cloneObject);
            CopyFields(originalObject, visited, cloneObject, typeToReflect);
            RecursiveCopyBaseTypePrivateFields(originalObject, visited, cloneObject, typeToReflect);
            return cloneObject;
        }

        private static void RecursiveCopyBaseTypePrivateFields(object originalObject, IDictionary<object, object> visited, object cloneObject, Type typeToReflect)
        {
            if (typeToReflect.BaseType != null)
            {
                RecursiveCopyBaseTypePrivateFields(originalObject, visited, cloneObject, typeToReflect.BaseType);
                CopyFields(originalObject, visited, cloneObject, typeToReflect.BaseType, BindingFlags.Instance | BindingFlags.NonPublic, info => info.IsPrivate);
            }
        }

        private static void CopyFields(object originalObject, IDictionary<object, object> visited, object cloneObject, Type typeToReflect, BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.FlattenHierarchy, Func<FieldInfo, bool> filter = null)
        {
            foreach (FieldInfo fieldInfo in typeToReflect.GetFields(bindingFlags))
            {
                if (filter != null && filter(fieldInfo) == false) continue;
                if (IsPrimitive(fieldInfo.FieldType)) continue;
                var originalFieldValue = fieldInfo.GetValue(originalObject);
                var clonedFieldValue = InternalCopy(originalFieldValue, visited);
                fieldInfo.SetValue(cloneObject, clonedFieldValue);
            }
        }
        public static T Copy<T>(this T original)
        {
            return (T)Copy((Object)original);
        }
        #endregion
    }

    #region ArrayExtensions
    public class ReferenceEqualityComparer : EqualityComparer<Object>
    {
        public override bool Equals(object x, object y)
        {
            return ReferenceEquals(x, y);
        }
        public override int GetHashCode(object obj)
        {
            if (obj == null) return 0;
            return obj.GetHashCode();
        }
    }


    public static class ArrayExtensions
    {
        public static void ForEach(this Array array, Action<Array, int[]> action)
        {
            if (array.LongLength == 0) return;
            ArrayTraverse walker = new ArrayTraverse(array);
            do action(array, walker.Position);
            while (walker.Step());
        }
    }

    internal class ArrayTraverse
    {
        public int[] Position;
        private int[] maxLengths;

        public ArrayTraverse(Array array)
        {
            maxLengths = new int[array.Rank];
            for (int i = 0; i < array.Rank; ++i)
            {
                maxLengths[i] = array.GetLength(i) - 1;
            }
            Position = new int[array.Rank];
        }

        public bool Step()
        {
            for (int i = 0; i < Position.Length; ++i)
            {
                if (Position[i] < maxLengths[i])
                {
                    Position[i]++;
                    for (int j = 0; j < i; j++)
                    {
                        Position[j] = 0;
                    }
                    return true;
                }
            }
            return false;
        }
    }
    #endregion

    #region ErrorEventArgs
    public class ErrorEventArgs: EventArgs
    {
        public ErrorEventArgs(string message)
        {
            this.Message = message;
        }
        public string Message { get; set; }
        public ErrorEventArgs(Exception ex)
        {
            this.Ex = ex;
        }
        public Exception Ex { get; set; }
    }
    #endregion
}
