using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Win32.TaskScheduler;

namespace App256
{
    public partial class ucTesting9 : Wpf256.bcChildWindow
    {

        public ucTesting9()
        {
            DataContext = new App256.cmTesting8();
            InitializeComponent();
        }

        #region btnTask
        private void btnTask_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (TaskService ts = new TaskService())
                {
                    // Create a new task definition and assign properties
                    TaskDefinition td = ts.NewTask();
                    td.RegistrationInfo.Description = "TASK TESTING";

                    // Create a trigger that will fire the task at this time every other day

                    td.Triggers.Add(new DailyTrigger { DaysInterval = 2 });

                    // Create an action that will launch Notepad whenever the trigger fires
                    td.Actions.Add(new ExecAction("notepad.exe", "c:\\test.log", null));

                    // Register the task in the root folder
                    ts.RootFolder.RegisterTaskDefinition(@"Test", td);

                    // Remove the task we just created
                    ts.RootFolder.DeleteTask("Test");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion

        #region btnCOT
        private void btnCOT_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                XmlDocument DocCollection = new XmlDocument();
                DocCollection.Load("C:\\256Bytes\\Applications\\App256\\zCOT\\TB_30698255141_000000_20190820_000002.xml");
                string XmlDoc = XmlToString(DocCollection);

                //AHORA TE BUSCO CODIGO PARA RECORRER LOS NODOS Y LLENAR ESTA CLASE


                Comprobante Comprobante = new Comprobante();
                Comprobante.cuitEmpresa = "30698255141";
                Comprobante.numeroComprobante = "93622673";
                Comprobante.codigoIntegridad = "6fea810ba23f6975d4c6e78d51642c99";
                Comprobante.nombreArchivo = "TB_30698255141_000000_20190820_000008.txt";
                Comprobante.Remitos.Add(new ComprobanteRemito() {
                    numeroUnico= "0910000501341587",
                    procesado="NO"
                });
                Comprobante.Remitos.Add(new ComprobanteRemito()
                {
                    numeroUnico = "0910000501341588",
                    procesado = "SI",
                    cot="123456"
                });
                Comprobante.Errores.Add(new ComprobanteRemitoErrores() {
                    numeroUnico = "0910000501341587",
                    codigo="17",
                    descripcion= "El remito ya fue procesado con anterioridad."
                });
                Comprobante.Errores.Add(new ComprobanteRemitoErrores()
                {
                    numeroUnico = "0910000501341587",
                    codigo = "22",
                    descripcion = "Otro Error"
                });

                string XmlCollection = SerializeObjectToXML(Comprobante);
                string XmlPathComprobante = "Comprobante"; 
                string XmlPathRemitos = "Comprobante/Remitos/ComprobanteRemito";
                string XmlPathErrores = "Comprobante/Errores/ComprobanteRemitoErrores";

                AddComprobantes(XmlCollection, XmlPathComprobante, XmlPathRemitos, XmlPathErrores);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion

        #region XmlToString
        private static string XmlToString(XmlDocument myxml)
        {
            StringWriter sw = new StringWriter();
            XmlTextWriter tx = new XmlTextWriter(sw);
            myxml.WriteTo(tx);
            string str = sw.ToString();// 
            return str;
        }
        #endregion

        #region SerializeObjectToXML
        private static string SerializeObjectToXML(object obj)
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

        #region AddComprobantes
        private static void AddComprobantes(string XmlCollection, string XmlPathComprobante, 
            string XmlPathRemitos, string XmlPathErrores)
        {
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[cot].[uspAddComprobantes]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlCollection", SqlDbType.NVarChar).Value = XmlCollection;
                oCmd.Parameters.Add("@XmlPathComprobante", SqlDbType.VarChar).Value = XmlPathComprobante;
                oCmd.Parameters.Add("@XmlPathRemitos", SqlDbType.VarChar).Value = XmlPathRemitos;
                oCmd.Parameters.Add("@XmlPathErrores", SqlDbType.VarChar).Value = XmlPathErrores;
                try
                {
                    oCon.Open();
                    oCmd.ExecuteNonQuery();
                }
                catch (Exception exCmd)
                {
                    throw exCmd;
                }
                finally
                {
                    if (oCmd != null)
                        oCmd = null;
                    if (oCon != null)
                        oCon.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}


#region ComprobanteErrores
public class ComprobanteRemitoErrores
{
    public string numeroUnico { get; set; }
    public string codigo { get; set; }
    public string descripcion { get; set; }
}
#endregion

#region ComprobanteRemito
public class ComprobanteRemito
{
    public string numeroUnico { get; set; }
    public string procesado { get; set; }
    public string cot { get; set; }
}
#endregion

#region Comprobante
public class Comprobante
{
    public string cuitEmpresa { get; set; }
    public string numeroComprobante { get; set; }
    public string nombreArchivo { get; set; }
    public string codigoIntegridad { get; set; }

    public List<ComprobanteRemito> Remitos = new List<ComprobanteRemito>();
    public List<ComprobanteRemitoErrores> Errores = new List<ComprobanteRemitoErrores>();
}
#endregion
