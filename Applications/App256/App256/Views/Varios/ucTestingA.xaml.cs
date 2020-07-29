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
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Bdl256; 
using Wpf256;

namespace App256
{
    public partial class ucTestingA : Wpf256.bcChildWindow
    {
       public ucTestingA()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string FilePath = ucFile.Text.ToString();
                string FileName = System.IO.Path.GetFileName(FilePath);
                byte[] Document = File.ReadAllBytes(FilePath);
                bdFiles oDal = new bdFiles();
                int FileID=oDal.UpdData(FileName, Document);
                IdFile.Text = FileID.ToString();

                Edl256.FullObservableCollection<Edl256.dgFile> Files = new Edl256.FullObservableCollection<Edl256.dgFile>();
                Edl256.dgFile obj = new Edl256.dgFile();
                obj.Name = System.IO.Path.GetFileNameWithoutExtension(FilePath);
                obj.FileName = System.IO.Path.GetFileName(FilePath);
                obj.Extension = System.IO.Path.GetExtension(FilePath).Replace(".", "").ToLower();
                obj.DataBinary = Document;
                obj.FilePath = Document.ToString();
                Files.Add(obj);
                Brl256.brFiles oBrl = new Brl256.brFiles();
                oBrl.UpdFiles(Files, "MC");

                MessageBox.Show("ARCHIVO " + FileName +" GRABADO EN LA BASE DE DATOS");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnOpen_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int FileID = Convert.ToInt32(IdFile.Text.ToString());
                bdFiles oDal = new bdFiles();
                DataTable dt = oDal.GetData(FileID);
                string Folder = ucFolder.Text.ToString();
                DataRow dr = dt.Rows[0];
                string FileName = dr["FileName"].ToString();
                byte[] Document = (byte[])dr["Document"];
                File.WriteAllBytes("C:\\Archivos\\"+FileName, Document);
                MessageBox.Show("ARCHIVO " + FileName + " GUARDADO EN " + Environment.NewLine + Folder);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnToto_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Edl256.FullObservableCollection<Edl256.dgFile> Files = new Edl256.FullObservableCollection<Edl256.dgFile>();
                Brl256.brFiles oBrl = new Brl256.brFiles();
                oBrl.GetFiles(Files, 0, 0, "MC");
                string Folder = ucFolder.Text.ToString();
                string FileName = Files[Files.Count - 1].Name + "." + Files[Files.Count-1].Extension;
                byte[] Document = Files[Files.Count - 1].DataBinary;
                File.WriteAllBytes("C:\\Archivos\\" + FileName, Document);
                MessageBox.Show("ARCHIVO " + FileName + " GUARDADO EN " + Environment.NewLine + Folder);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }

    public class bdFiles
    {
        #region GetData
        public DataTable GetData(int FileID)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[tmp].[uspGetDocuments]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@FileID", SqlDbType.Int).Value = FileID;
                try
                {
                    oCon.Open();
                    SqlDataAdapter da = new SqlDataAdapter(oCmd);
                    da.Fill(dt);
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
            return dt;
        }
        #endregion

        #region UpdData
        public int UpdData(string FileName, byte[] Document)
        {
            int RetVal = 0;
            try
            {
                SqlConnection oCon = new SqlConnection(bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[tmp].[uspUpdDocuments]", oCon);
                oCmd.CommandTimeout = bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@FileName", SqlDbType.VarChar).Value = FileName;
                oCmd.Parameters.Add("@Document", SqlDbType.VarBinary).Value = Document;
                SqlParameter parRetVal = new SqlParameter("@Retval", SqlDbType.Int);
                parRetVal.Direction = ParameterDirection.Output;
                oCmd.Parameters.Add(parRetVal);
                try
                {
                    oCon.Open();
                    oCmd.ExecuteNonQuery();
                    RetVal = (int)parRetVal.Value;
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
            return RetVal;
        }
        #endregion
    }
}