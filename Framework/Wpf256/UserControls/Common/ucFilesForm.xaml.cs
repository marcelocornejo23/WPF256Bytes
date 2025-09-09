using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static QRCoder.PayloadGenerator.SwissQrCode;
using Path = System.IO.Path;

namespace Wpf256
{
    public partial class ucFilesForm : UserControl
    {
        bool SendEmail = false;
        public Edl256.edPermission _oPermission;
        public string ParentFormID;
        public double _FormHeight = 53;
        public double _ContainerHeight;
        public Edl256.cmAttachmentFile oAttachmentFile = new Edl256.cmAttachmentFile();
        public List<Edl256.edFileType> oFileTypes = new List<Edl256.edFileType>();
        public ucFilesForm()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
            ParentIDChanged += OnParentIDChanged;
        }

        #region OnUnloaded
        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Brl256.brFiles oBrl = new Brl256.brFiles();
                oBrl.ActFiles(oAttachmentFile.Files, bcApplication._UserLog);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
        }
        #endregion

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            ucFolder.Text = "C:\\Archivos";
            DataContext = oAttachmentFile;
            FileTypeID.oFileTypes = oFileTypes;
            FileTypeID.UpdList();
            if (oFileTypes.Count == 1)
            {
                oAttachmentFile.FileTypeID = oFileTypes[0].FileTypeID;
                FileTypeID.IsEnabled = false;
            }
            dtgParent.ItemsSource = oAttachmentFile.Files;
            dtgParent.FormAction = Wpf256.Forms.Action.Insert;
            btnSave.IsEnabled = ParentID == 0 ? false : true;
            ResizeGridHeight();
        }
        #endregion

        #region ResizeGridHeight
        double MinHeight = 80;
        double MaxHeight = 400;
        double RowHeight = 20;
        private void ResizeGridHeight()
        {
            double GridHeight = (oAttachmentFile.Files.Count + 1) * RowHeight;
            if (GridHeight < MinHeight)
                GridHeight = MinHeight;
            else
            { 
                if(GridHeight > MaxHeight)  
                    GridHeight= MaxHeight;
            }
            dtgParent.Height = GridHeight;  
        }
        #endregion

        #region ParentIDChanged
        public event EventHandler ParentIDChanged;

        private int _parentid;
        public int ParentID
        {
            get { return _parentid; }
            set
            {
                if (value != _parentid)
                {
                    _parentid = value;
                    if (ParentIDChanged != null)
                    {
                        ParentIDChanged(this, new EventArgs());
                    }
                }
            }
        }
        private void OnParentIDChanged(object sender, EventArgs e)
        {
            try
            {
                Brl256.brFiles oBrl = new Brl256.brFiles();
                oBrl.GetFiles(oAttachmentFile.Files, oAttachmentFile.MenuID, ParentID, bcApplication._UserLog);
                int dtgHeight = (oAttachmentFile.Files.Count + 3) * 20;
                dtgParent.Height = dtgHeight < 80 ? 80 : dtgHeight;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region btnAttach
        private void btnAttach_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (oAttachmentFile.FileTypeID == 0)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning("DEBE ESPECIFICAR EL TIPO DE ARCHIVO QUE DESEA ADJUNTAR");
                }
                else
                {
                    if (String.IsNullOrEmpty(FileTypeID.oEntity.Name))
                    {
                        FileTypeID.oEntity.Name = FileTypeID.DisplayValue.ToString();
                    }
                    string filePath = ucFile.Text.ToString();
                    if (String.IsNullOrEmpty(filePath) || filePath == "Archivo")
                    {
                        Wpf256.CustomControls.TaskDialog.ShowWarning("DEBE SELECCIONAR EL ARCHIVO QUE DESEA ADJUNTAR");
                    }
                    else
                    {
                        if (ucFile.FileAttachments.Count == 0)
                        {
                            ucFile.FileAttachments.Add(new Edl256.enFileAttachment()
                            {
                                File = Path.GetFileName(filePath),
                                dataBinary = File.ReadAllBytes(filePath)
                            });
                        }
                        string MsgErr = "";
                        for (int i = 0; i < ucFile.FileAttachments.Count; i++)
                        {
                            filePath = ucFile.FileAttachments[i].File;
                            try
                            {
                                if (ucFile.FileAttachments[i].dataBinary != null)
                                    filePath = ucFile.Text;
                                else
                                    ucFile.FileAttachments[i].dataBinary = File.ReadAllBytes(filePath);
                                string name = System.IO.Path.GetFileNameWithoutExtension(filePath);
                                string fileName = System.IO.Path.GetFileName(filePath);
                                string extension = System.IO.Path.GetExtension(filePath).Replace(".", "").ToLower();
                                string fileTypeName = FileTypeID.oEntity.Name;
                                oAttachmentFile.Files.Add(new Edl256.dgFile()
                                {
                                    FilePath = filePath,
                                    CreDate = DateTime.Now,
                                    CreUser = bcApplication._UserLog,
                                    MenuID = oAttachmentFile.MenuID,
                                    ParentID = this.ParentID,
                                    FileTypeID = oAttachmentFile.FileTypeID,
                                    FileTypeName = fileTypeName,
                                    Name = name,
                                    Extension = extension,
                                    FileName = fileName,
                                    DataBinary = ucFile.FileAttachments[i].dataBinary,
                                    DeleteAfterSave = oAttachmentFile.DeleteAfterSave
                                });
                            }
                            catch
                            {
                                MsgErr += MsgErr.Length > 0 ? Environment.NewLine : "" + filePath;
                            }
                        }
                        if (!String.IsNullOrEmpty(MsgErr))
                        {
                            Wpf256.CustomControls.TaskDialog.ShowWarning("NO SE PUDIERON ADJUNTAR LOS SIGUIENTES ARCHIVOS", MsgErr);
                        }
                        ucFile.FileAttachments.Clear();
                        ucFile.Text = "Archivo";
                    }
                    ResizeGridHeight();
                }
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
        }
        #endregion

        #region btnSave
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool process = true;
                int deletefiles = 0;
                foreach (Edl256.dgFile obj in oAttachmentFile.Files)
                {
                    if (obj.FlagDelete)
                        deletefiles++;
                }
                if (deletefiles > 0)
                {
                    if (Wpf256.CustomControls.TaskDialog.ShowNoYes("CONFIRMA LA ELIMINACION " + (deletefiles == 1 ? "DEL ARCHIVO MARCADO EN ROJO" : "DE LOS ARCHIVOS MARCADOS EN ROJO")) == MessageBoxResult.No)
                    {
                        process = false;
                    }
                }
                if (process)
                {
                    Brl256.brFiles oBrl = new Brl256.brFiles();
                    oBrl.UpdFiles(oAttachmentFile.Files, bcApplication._UserLog);
                    oBrl = null;
                    while (oAttachmentFile.Files.Where(x => x.FlagDelete).ToList().Count > 0)
                    {
                        for (int i = 0; i < oAttachmentFile.Files.Count; i++)
                        {
                            if (oAttachmentFile.Files[i].FlagDelete)
                            {
                                oAttachmentFile.Files.RemoveAt(i);
                            }
                        }
                    }
                    Wpf256.CustomControls.TaskDialog.Show("SE ACTUALIZARON LOS ARCHIVOS EN LA BASE DE DATOS");
                }
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
        }
        #endregion

        #region ExtractFile
        private void ExtractFile(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dtgParent.SelectedIndex >= 0)
                {
                    Edl256.dgFile obj = (Edl256.dgFile)dtgParent.Items[dtgParent.SelectedIndex];
                    if (obj.FileID == 0)
                    {
                        Wpf256.CustomControls.TaskDialog.ShowWarning("ESTE ARCHIVO AUN NO HA SIDO GUARDADO EN LA BASE DE DATOS");
                    }
                    else
                    {
                        string FolderName = ucFolder.Text;
                        if (FolderName.Length == 0 || FolderName == "Carpeta")
                        {
                            Wpf256.CustomControls.TaskDialog.ShowWarning("NO HA SIDO SELECCIONADA LA CARPETA DONDE SE EXTRAERA EL ARCHIVO");
                        }
                        else
                        {
                            Wpf256.FilesHelper.ExtractFile(FolderName, obj.FileName, obj.DataBinary);
                            Wpf256.CustomControls.TaskDialog.Show("SE EXTRAJO EL ARCHIVO " + obj.FileName + Environment.NewLine + "EN LA CARPETA " + FolderName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
        }
        #endregion

        #region OpenFile
        private void OpenFile(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dtgParent.SelectedIndex >= 0)
                {
                    Edl256.dgFile obj = (Edl256.dgFile)dtgParent.Items[dtgParent.SelectedIndex];
                    if (obj.FileID == 0)
                    {
                        Wpf256.CustomControls.TaskDialog.ShowWarning("ESTE ARCHIVO AUN NO HA SIDO GUARDADO EN LA BASE DE DATOS");
                    }
                    else
                    {
                        string FolderName = ucFolder.Text;
                        if (FolderName.Length == 0 || FolderName == "Carpeta")
                        {
                            Wpf256.CustomControls.TaskDialog.ShowWarning("NO HA SIDO SELECCIONADA LA CARPETA DONDE SE EXTRAERA EL ARCHIVO");
                        }
                        else
                        {
                            string FilePath = FolderName + "\\" + obj.FileName;
                            if (!System.IO.File.Exists(FilePath))
                            {
                                Wpf256.FilesHelper.ExtractFile(FolderName, obj.FileName, obj.DataBinary);
                            }
                            if (!System.IO.File.Exists(FilePath))
                            {
                                Wpf256.CustomControls.TaskDialog.ShowWarning("NO PUDO ENCONTRARSE EL ARCHIVO QUE DESEA ABRIR");
                            }
                            else
                                System.Diagnostics.Process.Start(FilePath);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
        }
        #endregion

        #region dtgParent_SelectionChanged
        private void dtgParent_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dtgParent.SelectedIndex >= 0)
            {
                Edl256.dgFile obj = (Edl256.dgFile)dtgParent.Items[dtgParent.SelectedIndex];
                dtgParent.Columns[1].IsReadOnly = obj.FileID == 0 ? false : true;
                DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgParent, dtgParent.SelectedIndex);
                DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgParent, row, 1);
                if (cell != null)
                    cell.IsTabStop = obj.FileID == 0 ? true : false;
            }
        }
        #endregion

        #region dtgParent_DataGridRowDelete
        private void dtgParent_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            if (_oPermission.IsEnabledD)
            {
                if (oAttachmentFile.Files[dtgParent.SelectedIndex].FileID == 0)
                    oAttachmentFile.Files.RemoveAt(dtgParent.SelectedIndex);
                else
                    oAttachmentFile.Files[dtgParent.SelectedIndex].FlagDelete = !oAttachmentFile.Files[dtgParent.SelectedIndex].FlagDelete;
            }
            else
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("USTED NO TIENE AUTORIZACION PARA ELIMINAR ARCHIVOS");
            }
        }
        #endregion

        #region dtgParent_MouseClick
        private void dtgParent_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            dtgParent_MouseClick(e, false);
        }

        private void dtgParent_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            dtgParent_MouseClick(e, true);
        }

        private void dtgParent_MouseClick(MouseButtonEventArgs e, bool Enabled)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                int IndexCol = columnHeader.DisplayIndex;
                if (IndexCol == 7)
                {
                    SendEmail = !SendEmail;
                    foreach (Edl256.dgFile item in oAttachmentFile.Files)
                    {
                        item.SendEmail = SendEmail;
                    }
                }
                else
                {
                    foreach (Edl256.dgFile item in oAttachmentFile.Files)
                    {
                        switch (IndexCol)
                        {
                            case 1:
                                item.SendEmail = Enabled;
                                break;
                        }
                    }
                }

            }
        }
        #endregion

        #region CheckBox_Events
        private void CheckBox_Events(object sender, RoutedEventArgs e)
        {
            if (this.DataContext != null)
            {
            }
        }
        #endregion
    }
}
