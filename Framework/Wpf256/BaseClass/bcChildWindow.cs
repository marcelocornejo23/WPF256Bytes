using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Wpf256
{
    /// <summary>
    /// Clase Base de las Ventanas que se abren desde el Menu
    /// </summary>
    public class bcChildWindow : UserControl
    {
        public CancellationTokenSource _cts;
        public int MenuID = 0;
        public string FormID = "";
        public double SChange = 1;
        public bool IsReSize = true;
        public string Title = "";
        public Edl256.FullObservableCollection<Edl256.dgFile> _oFiles = new Edl256.FullObservableCollection<Edl256.dgFile>();
        public List<Edl256.edFileType> _oFileTypes = new List<Edl256.edFileType>();

        #region SetPermissions
        public Edl256.edPermission _oPermission;

        /// <summary>
        /// Busca en la coleccion de permisos de la aplicacion el que
        /// corresponde a esta ventana y los guarda en la propiedad
        /// -oPermission
        /// </summary>
        void SetPermissions()
        {
            foreach (Edl256.edPermission oPermission in bcApplication._oPermissions)
            {
                if (oPermission.MenuID == MenuID)
                {
                    _oPermission = oPermission;
                    break;
                }
            }
            _oFileTypes.Clear();
            foreach (Edl256.edFileTypeMe oFileTypeMe in bcApplication._oFileTypesMe)
            {
                if (oFileTypeMe.MenuID == MenuID)
                {
                    _oFileTypes.Add(new Edl256.edFileType() { FileTypeID = oFileTypeMe.FileTypeID, Name = oFileTypeMe.Name });
                }
            }
        }
        #endregion

        #region Properties
        /// <summary>
        /// Se utiliza para cambiar el valor de background de acuerdo a si 
        /// el registro se encuentra activo o desactivado
        /// </summary>
        public static DependencyProperty cntItemActiveProperty =
            DependencyProperty.Register("cntItemActive", typeof(bool), typeof(bcChildWindow), new UIPropertyMetadata(true));
        public bool cntItemActive
        {
            get { return (bool)base.GetValue(cntItemActiveProperty); }
            set { SetValue(cntItemActiveProperty, value); }
        }
        public static DependencyProperty cntItemEnableProperty =
            DependencyProperty.Register("cntItemEnable", typeof(bool), typeof(bcChildWindow), new UIPropertyMetadata(true));
        public bool cntItemEnable
        {
            get { return (bool)base.GetValue(cntItemEnableProperty); }
            set { SetValue(cntItemEnableProperty, value); }
        }
        public static DependencyProperty cntItemFinalizeProperty =
            DependencyProperty.Register("cntItemFinalize", typeof(bool), typeof(bcChildWindow), new UIPropertyMetadata(false));
        public bool cntItemFinalize
        {
            get { return (bool)base.GetValue(cntItemFinalizeProperty); }
            set { SetValue(cntItemFinalizeProperty, value); }
        }
        public static DependencyProperty cntItemWithHoldProperty =
            DependencyProperty.Register("cntItemWithHold", typeof(bool), typeof(bcChildWindow), new UIPropertyMetadata(false));
        public bool cntItemWithHold
        {
            get { return (bool)base.GetValue(cntItemWithHoldProperty); }
            set { SetValue(cntItemWithHoldProperty, value); }
        }
        #endregion

        #region Close
        public void Close()
        {
            UserControl ucParentContainer = ControlsHelper.FindParentUserControl(this);
            var Con = (Wpf256.MdiContainer)ucParentContainer.FindName("cntMain");
            if (Con != null)
            {
                for (int i = 0; i < Con.Children.Count; i++)
                {
                    Wpf256.MdiChild mdiChild = Con.Children[i];
                    if (mdiChild is MdiForm)
                    {
                        if (mdiChild.FormID == FormID)
                        {
                            mdiChild.Close();
                        }
                    }
                }
            }
        }
        #endregion

        #region Events
        /// <summary>
        /// Carga los permisos de la ventana
        /// Suma un formulario mas abierto en la aplicacion
        /// </summary>
        public void ucLoaded(object sender, RoutedEventArgs e)
        {
            SetPermissions();
            ++bcApplication._OpenForms;
            Unloaded += ucUnLoaded;
            this.Width = double.NaN;    //hace que el formulario tenga propiedad height AUTO
            this.Height = double.NaN;   //hace que el formulario tenga propiedad width AUTO
            HelpToolBarCommand.SetKeyBindings(this);
        }
  
        /// <summary>
        /// Resta un formulario menos abierto en la aplicacion
        /// </summary>
        public void ucUnLoaded(object sender, RoutedEventArgs e)
        {
            --bcApplication._OpenForms;
        }
        #endregion

        #region UpdFilesAttachments
        public void UpdFilesAttachments(int ParentID)
        {
            try
            {
                if (_oFiles.Count > 0)
                {
                    _oFiles.Select(x => x.MenuID = MenuID).ToList();
                    _oFiles.Select(x => x.ParentID = ParentID).ToList();
                    _oFiles.Where(x => x.FileTypeID == 0).Select(x => x.FileTypeID = _oFileTypes[0].FileTypeID).ToList();
                    Brl256.brFiles oBrl = new Brl256.brFiles();
                    oBrl.UpdFiles(_oFiles, bcApplication._UserLog);
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException("SE PRODUJO UN ERROR EN EL PROCESO DE GRABACION DE LOS ARCHIVOS ADJUNTOS EN LA BASE DE DATOS", exCmd);
            }
        }
        #endregion

        #region GetFilesAttachments
        public Edl256.FullObservableCollection<Edl256.dgFile> GetFilesAttachments(int ParentID)
        {
            return _oFiles;
        }
        #endregion
    }
}
