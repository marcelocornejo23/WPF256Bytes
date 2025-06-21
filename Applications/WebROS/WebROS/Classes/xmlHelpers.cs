using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace WebROS.Classes
{
    public static class xmlHelpers
    {
        #region SerializeObjectToCleanXML
        public static string SerializeObjectToCleanXML(object value)
        {
            var emptyNamespaces = new XmlSerializerNamespaces(new[] { XmlQualifiedName.Empty });
            var serializer = new XmlSerializer(value.GetType());
            var settings = new XmlWriterSettings();
            settings.Indent = true;
            settings.OmitXmlDeclaration = true;

            using (var stream = new StringWriter())
            using (var writer = XmlWriter.Create(stream, settings))
            {
                serializer.Serialize(writer, value, emptyNamespaces);
                return stream.ToString();
            }
        }
        #endregion //SerializeObjectToCleanXML

        #region SerializeXML
        public static string SerializeXML(object obj)
        {
            XmlSerializer xsSubmit = new XmlSerializer(obj.GetType());
            using (var sww = new StringWriter())
            {
                using (XmlTextWriter writer = new XmlTextWriter(sww) { Formatting = Formatting.Indented })
                {
                    xsSubmit.Serialize(writer, obj);
                    return sww.ToString();
                }
            }
        }
        #endregion //SerializeXML

        #region SerializeObjectToXML
        public static string SerializeObjectToXML(object obj)
        {
            try
            {
                string xmlText;
                Type objectType = obj.GetType();
                XmlSerializer xmlSerializer = new XmlSerializer(objectType);
                MemoryStream memoryStream = new MemoryStream();
                using (XmlTextWriter xmlTextWriter = new XmlTextWriter(memoryStream, Encoding.UTF8) { Formatting = Formatting.Indented })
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

        #region DeserializeXMLToObject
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

        #region RemoveXmlns
        public static string RemoveXmlns(string xml)
        {
            //Prepare a reader
            StringReader stringReader = new StringReader(xml);
            XmlTextReader xmlReader = new XmlTextReader(stringReader);
            xmlReader.Namespaces = false; //A trick to handle special xmlns attributes as regular
                                          //Build DOM
            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.Load(xmlReader);
            //Do the job
            xmlDocument.DocumentElement.RemoveAttribute("xmlns");
            //Prepare a writer
            StringWriter stringWriter = new StringWriter();
            XmlTextWriter xmlWriter = new XmlTextWriter(stringWriter);
            //Optional: Make an output nice ;)
            xmlWriter.Formatting = Formatting.Indented;
            xmlWriter.IndentChar = ' ';
            xmlWriter.Indentation = 2;
            //Build output
            xmlDocument.Save(xmlWriter);
            string RetVal = stringWriter.ToString();
            if (RetVal.Contains("<?xml"))
            {
                RetVal = RetVal.Substring(RetVal.IndexOf("<", 2), RetVal.Length - RetVal.IndexOf("<", 2));
            }
            return RetVal;
        }
        #endregion
    }
}