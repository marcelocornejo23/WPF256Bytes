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
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.Remoting.Metadata.W3cXsd2001;

namespace Brl256
{
    public class brHelper
    {
        #region GetCondition
        public static string GetCondition(Edl256.cmBaseINPC obj, string ExcludeColumns = "")
        {
            string Separator = "*!*";
            string Condition = "";
            Type type = obj.GetType();
            PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public |
                BindingFlags.NonPublic).Where(p => p.GetGetMethod(true) != null && p.GetSetMethod(true) != null).ToArray();
            foreach (PropertyInfo item in properties)
            {
                bool NotQuery = false;
                if (!string.IsNullOrEmpty(ExcludeColumns))
                {
                    var set = new HashSet<string>(
                        ExcludeColumns
                            .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                            .Select(s => s.Trim()),
                        StringComparer.OrdinalIgnoreCase);

                    NotQuery = set.Contains(item.Name);
                }

                if (!NotQuery)
                {
                    // se utiliza para salterar campos que no se usen 
                    // como parametro de las busquedas ej: cminvoices paytipoid
                    object[] attrs = item.GetCustomAttributes(true);
                    foreach (object attr in attrs)
                    {
                        Edl256.HelpAttribute helpAttr = attr as Edl256.HelpAttribute;
                        if (helpAttr != null && (helpAttr.HelpText == "NotQuery" || helpAttr.HelpText == "NotReset"))
                        {
                            NotQuery = true;
                            break;
                        }
                    }
                }

                if(NotQuery)
                {
                    int a = 0;
                }

                if (item.GetValue(obj) != null && !NotQuery)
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
                            if (item.Name == "StdID")
                            {
                                if (!String.IsNullOrEmpty(item.GetValue(obj).ToString()))
                                    Value = item.Name + "='" + item.GetValue(obj).ToString() + "'";
                            }
                            else
                            {
                                if (!String.IsNullOrWhiteSpace(item.GetValue(obj).ToString()))
                                    Value = "lower(" + item.Name + ") like '" + item.GetValue(obj).ToString().Trim().ToLower() + "%'";
                                break;
                            }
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
                                Value = item.Name + "=" + item.GetValue(obj).ToString().Replace(",", ".").Trim();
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
                    xmlText = xmlText.Replace("-03:00</", "</");
                    // <DocDate>2021-06-30T10:36:27.2745609-03:00</DocDate>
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
                    xmlText = xmlText.Replace("-03:00</", "</");
                    // <DocDate>2021-06-30T10:36:27.2745609-03:00</DocDate>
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
    public class ErrorEventArgs : EventArgs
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

    public class BarCodeHelper
    {
        #region AscChar
        public static int Asc(char src)
        {
            return (System.Text.Encoding.GetEncoding("iso-8859-1").GetBytes(src +
            "")[0]);
        }
        public static int Asc(string str)
        {
            char src = Convert.ToChar(str);
            return (System.Text.Encoding.GetEncoding("iso-8859-1").GetBytes(src +
            "")[0]);
        }

        public static char Chr(byte src)
        {
            return (System.Text.Encoding.GetEncoding("iso-8859-1").GetChars(new byte[]
            {src})[0]);
        }
        #endregion

        #region StringToInterleaved2of5
        private static string Interleaved2of5WithCheckDigit(string Data)
        {
            string RetVal = Data;
            // sumar el valor de los caracteres pares e impares
            int TotalPares = 0;
            int TotalImpares = 0;
            for (int i = 1; i < RetVal.Length + 1; i++)
            {
                if (i % 2 == 0)
                    TotalPares = TotalPares + Convert.ToInt32(RetVal.Substring(i - 1, 1));
                else
                    TotalImpares = TotalImpares + Convert.ToInt32(RetVal.Substring(i - 1, 1));
            }
            // multiplicar la suma de impares por tres
            TotalImpares = 3 * TotalImpares;
            // sumar pares e impares
            int Total = TotalPares + TotalImpares;
            // buscar el menor numero que sumado al total sea multiplo de 10
            int Digito = 10 - (Total % 10);
            Digito = Digito == 10 ? 0 : Digito;
            RetVal = RetVal + Digito.ToString();
            return RetVal;
        }
        public static string[] StringToInterleaved2of5(string Data)
        {
            string[] RetVal = new string[2];
            // si el dato es impar se asume que no contiene
            // el digito verificador y lo obtiene
            if (Data.Length % 2 != 0)
            {
                Data = Interleaved2of5WithCheckDigit(Data);
            }
            RetVal[0] = Data;
            string Result = "";
            string Start = Chr(40).ToString();
            string Stop = Chr(41).ToString();
            // convierto los pares a caracteres
            for (int i = 0; i < Data.Length; i++)
            {
                int par = Convert.ToInt16(Data.Substring(i, 2));
                if (par < 50)
                {
                    byte dat = (byte)(par + 48);
                    Result = Result + Chr(dat).ToString();
                }
                else
                {
                    byte dat = (byte)(par + 142);
                    Result = Result + Chr(dat).ToString();
                }
                i++;
            }
            RetVal[1] = Start + Result + Stop;
            return RetVal;
        }
        #endregion

        #region StringToEAN128B


        public static string StringToEAN128B(string Data)
        {
            string RetVal = Data;
            string Start = Chr(40 + 32).ToString();
            string Stop = Chr(41 + 32).ToString();
            int CheckSum = Asc(Start) - 32;
            int Long = Data.Length;
            for (int i = 0; i < Long - 1; i++)
            {
                int asc = Asc(RetVal.Substring(i, 1)) - 32;
                if (asc < 0 || asc > 99)
                {
                    RetVal = RetVal.Substring(i, 1) + Chr(32).ToString();
                    if (i < Data.Length - 1)
                        RetVal = RetVal + RetVal.Substring(i + 1, Data.Length - i);
                    asc = Asc(RetVal.Substring(i, 1)) - 32;
                }
                CheckSum = CheckSum + (asc * (i + 1));
            }
            byte rest = Convert.ToByte(CheckSum % 103 + 32);
            string Check = Chr(rest).ToString();
            RetVal = Start + RetVal + Check + Stop;
            return RetVal;
        }
        #endregion

        //    Function _StrTo128B(tcString)
        //    Local lcStart, lcStop, lcRet, lcCheck, ;
        //    lnLong, lnI, lnCheckSum, lnAsc
        //lcStart = Chr(104 + 32)
        //    lcStop = Chr(106 + 32)
        //    lnCheckSum = Asc(lcStart) - 32
        //    lcRet = tcString
        //    lnLong = Len(lcRet)
        //    For lnI = 1 To lnLong

        //        lnAsc = Asc(Subs(lcRet, lnI,1)) - 32
        //    	If Not Between(lnAsc,0,99)

        //            lcRet = Stuff(lcRet, lnI,1, Chr(32))
        //    		lnAsc = Asc(Subs(lcRet, lnI,1)) - 32
        //    	Endif
        //        lnCheckSum = lnCheckSum + (lnAsc * lnI)
        //    Endfor
        //    lcCheck = Chr(Mod(lnCheckSum, 103) + 32)
        //    lcRet = lcStart + lcRet + lcCheck + lcStop
        //    *--- Esto es para cambiar los espacios y caracteres invalidos
        //    lcRet = Strtran(lcRet, Chr(32), Chr(232))
        //    lcRet = Strtran(lcRet, Chr(127),Chr(192))
        //    lcRet = Strtran(lcRet, Chr(128),Chr(193))
        //    Return lcRet
        //    ENDFUNC
    }

    #region ImgString
    public class ImgString
    {
        public string ImageToBase64(Image image, System.Drawing.Imaging.ImageFormat format)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                // Convert Image to byte[]
                image.Save(ms, format);
                byte[] imageBytes = ms.ToArray();

                // Convert byte[] to Base64 String
                string base64String = Convert.ToBase64String(imageBytes);
                return base64String;
            }
        }

        public Image Base64ToImage(string base64String)
        {
            // Convert Base64 String to byte[]
            byte[] imageBytes = Convert.FromBase64String(base64String);
            MemoryStream ms = new MemoryStream(imageBytes, 0,
              imageBytes.Length);

            // Convert byte[] to Image
            ms.Write(imageBytes, 0, imageBytes.Length);
            Image image = Image.FromStream(ms, true);
            return image;
        }

        public string SoapHexBinary(string path)
        {
            string shb = new SoapHexBinary(File.ReadAllBytes(path)).ToString();
            return shb;
        }

        public static byte[] StringToByteArray(string hexString)
        {
            return Enumerable.Range(0, hexString.Length)
                 .Where(x => x % 2 == 0)
                 .Select(x => Convert.ToByte(hexString.Substring(x, 2), 16))
                 .ToArray();
        }

        public static byte[] ImageToByteArray(Image image, ImageFormat format)
        {
            using (var ms = new MemoryStream())
            {
                image.Save(ms, format);
                return ms.ToArray();
            }
        }

        public Bitmap ByteArrayToImage(byte[] blob)
        {
            MemoryStream mStream = new MemoryStream();
            byte[] pData = blob;
            mStream.Write(pData, 0, Convert.ToInt32(pData.Length));
            Bitmap bm = new Bitmap(mStream, false);
            mStream.Dispose();
            return bm;
        }
    }
    #endregion
}
