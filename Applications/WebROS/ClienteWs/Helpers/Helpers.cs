using System;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Xml;
using System.Xml.Serialization;
using WPF.MDI;

namespace ClienteWs
{
    public static class Helpers
    {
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

        #region XmlToString
        public static string XmlToString(XmlDocument myxml)
        {

            StringWriter sw = new StringWriter();
            XmlTextWriter tx = new XmlTextWriter(sw);
            myxml.WriteTo(tx);

            string str = sw.ToString();// 
            return str;
        }
        #endregion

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

        #region AbrirVentana
        public static Window AbrirVentana(UserControl uc, string Title)
        {
            Window win = new Window
            {
                Title = Title,
                Content = uc,
                Width = uc.Width + 13,
                Height = uc.Height + 40,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                WindowStyle = WindowStyle.SingleBorderWindow,
                ResizeMode = ResizeMode.NoResize
            };

            return win;
        }

        public static void AbrirVentana(UserControl uc, string Title, double padLeft)
        {
            MainWindow Men = (MainWindow)Application.Current.MainWindow.FindName("ucMainMenu");
            MdiContainer mdi = (MdiContainer)Men.FindName("Container");

            Window win = new Window
            {
                Title = Title,
                Content = uc,
                Width = uc.Width + 13,
                Height = uc.Height + 40,
                Margin = new Thickness(padLeft + 20, -20, 0, 0),
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                WindowStyle = WindowStyle.SingleBorderWindow,
                ResizeMode = ResizeMode.NoResize
            };
            win.ShowDialog();
        }

        public static Window AbrirVentana(UserControl uc, string Title, double width, double height)
        {
            Window win = new Window
            {
                Title = Title,
                Content = uc,
                Width = width + 13,
                Height = height + 40,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                WindowStyle = WindowStyle.SingleBorderWindow,
                ResizeMode = ResizeMode.NoResize
            };
            return win;
        }
        #endregion //AbrirVentana
    }
}