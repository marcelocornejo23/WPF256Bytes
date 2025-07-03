using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Wpf256.CustomControls
{
    /// <summary>
    /// Control Combobox de una sola columna
    /// </summary>
    public class ccLblComboBox : ccLblBase
    {
        #region Properties
        public static DependencyProperty cboSelectedValuePathProperty =
            DependencyProperty.Register("cboSelectedValuePath", typeof(string), typeof(ccLblComboBox), new UIPropertyMetadata("IdInt"));
        /// <summary>
        /// Establece por defecto el valor de SelectedValuePath
        /// </summary>
        public string cboSelectedValuePath
        {
            get { return (string)base.GetValue(cboSelectedValuePathProperty); }
            set { SetValue(cboSelectedValuePathProperty, value); }
        }
        public static DependencyProperty cboDisplayMemberPathProperty =
            DependencyProperty.Register("cboDisplayMemberPath", typeof(string), typeof(ccLblComboBox), new UIPropertyMetadata("Name"));
        /// <summary>
        /// Establece por defecto el valor de DisplayMemberPath
        /// </summary>
        public string cboDisplayMemberPath
        {
            get { return (string)base.GetValue(cboDisplayMemberPathProperty); }
            set { SetValue(cboDisplayMemberPathProperty, value); }
        }

        public static DependencyProperty cboEntityNameProperty =
            DependencyProperty.Register("cboEntityName", typeof(string), typeof(ccLblComboBox), new UIPropertyMetadata(""));
        public string cboEntityName
        {
            get { return (string)base.GetValue(cboEntityNameProperty); }
            set { SetValue(cboEntityNameProperty, value); }
        }

        public static DependencyProperty cboIsPreLoadedProperty =
            DependencyProperty.Register("cboIsPreLoaded", typeof(bool), typeof(ccLblComboBox), new PropertyMetadata(true));
        /// <summary>
        ///  Carga todos los elementos de la coleccion, recomendado para colecciones menores 1000 elementos
        ///  GetList se carga desde el evento Load o desde TargetUpdate 
        /// </summary>
        public bool cboIsPreLoaded
        {
            get { return (bool)GetValue(cboIsPreLoadedProperty); }
            set { SetValue(cboIsPreLoadedProperty, value); }
        }
        public static DependencyProperty cboIsReadOnlyProperty =
            DependencyProperty.Register("cboIsReadOnly", typeof(bool), typeof(ccLblComboBox), new PropertyMetadata(false));
        /// <summary>
        /// No se permite editar en el textbox, se utilizara en los combos de opciones predefinidas, por ej
        /// en las opciones de tipo de reporte, ordenado por, etc, tambien puede aplicarse a colecciones menores
        /// al no poder editar no se permiten busqueda por texto ingresado
        /// </summary>
        public bool cboIsReadOnly
        {
            get { return (bool)GetValue(cboIsReadOnlyProperty); }
            set { SetValue(cboIsReadOnlyProperty, value); }
        }
        public static DependencyProperty cboMaxItemsCollectionProperty =
            DependencyProperty.Register("cboMaxItemsCollection", typeof(int), typeof(ccLblComboBox), new PropertyMetadata(30));
        /// <summary>
        /// Es la cantidad maxima de elementos que se mostrararn en DropDown, esta seteado en 30
        /// si es una lista precargada IsPreLoaded=true y _Items.Count es menor o igual MaxItemsCollection no se 
        /// permitira que se borre la coleccion con dobleclick porque no tiene sentido vaciarla para recargarla ya
        /// que los elementos posibles fueron agregados en la carga inicial
        /// </summary>
        public int cboMaxItemsCollection
        {
            get { return (int)GetValue(cboMaxItemsCollectionProperty); }
            set { SetValue(cboMaxItemsCollectionProperty, value); }
        }
        public static DependencyProperty cboIsTargetUpdateEnabledProperty =
            DependencyProperty.Register("cboIsTargetUpdateEnabled", typeof(bool), typeof(ccLblComboBox), new UIPropertyMetadata(true));
        /// <summary>
        /// Habilita este evento, se utilizara en CRUD, no se utiliza en Reps, Proc, etc. Entonces desde aqui tambien se llamara a GetList
        /// </summary>
        public bool cboIsTargetUpdateEnabled
        {
            get { return (bool)base.GetValue(cboIsTargetUpdateEnabledProperty); }
            set { SetValue(cboIsTargetUpdateEnabledProperty, value); }
        }
        public static DependencyProperty cboIsTargetUpdateByIDProperty =
            DependencyProperty.Register("cboIsTargetUpdateByID", typeof(bool), typeof(ccLblComboBox), new UIPropertyMetadata(false));
        /// <summary>
        /// Si IsPreLoaded=false y IsTargetUpdateEnabled=true significa que la coleccion no esta 
        /// cargada, esto se utilizara en coleccioens grandes, luego el valor del control se actualizara obteniendo
        /// el dato desde la vista del registro principal que debera incluir estos valores, por ejemplo en la vista
        /// de CRUDProdSerials la vista incluye productname,detail,batchname,vtodate que alimentara los combos de
        /// productos y lotes respectivamente, de lo contrario si estos datos no estan en la vista se debera establecer
        /// IsTargetUpdateByID=true para que se busque por id el valor requerido, por lo tanto si es posible incluir
        /// estos valores en la vista nos ahorramos la busqueda por id
        /// </summary>
        public bool cboIsTargetUpdateByID
        {
            get { return (bool)base.GetValue(cboIsTargetUpdateByIDProperty); }
            set { SetValue(cboIsTargetUpdateByIDProperty, value); }
        }
        public static DependencyProperty cboIsEnterSearchProperty =
            DependencyProperty.Register("cboIsEnterSearch", typeof(bool), typeof(ccLblComboBox), new UIPropertyMetadata(false));
        /// <summary>
        /// Si se habilita esta opcion se evaluara si el valor tecleado es numerico, en tal caso 
        /// espera hasta la confirmacion por enter para iniciar la busqueda por el ide ingresado
        /// </summary>
        public bool cboIsEnterSearch
        {
            get { return (bool)base.GetValue(cboIsEnterSearchProperty); }
            set { SetValue(cboIsEnterSearchProperty, value); }
        }
        public static DependencyProperty cboIsNumericSearchProperty =
            DependencyProperty.Register("cboIsNumericSearch", typeof(bool), typeof(ccLblComboBox), new UIPropertyMetadata(false));
        /// <summary>
        /// Solo se lanzara la busqueda despues de presionar enter (ProdSerials)
        /// </summary>
        public bool cboIsNumericSearch
        {
            get { return (bool)base.GetValue(cboIsNumericSearchProperty); }
            set { SetValue(cboIsNumericSearchProperty, value); }
        }
        public static DependencyProperty cboActiveOnlyProperty =
            DependencyProperty.Register("cboActiveOnly", typeof(bool), typeof(ccLblComboBox), new UIPropertyMetadata(false));
        /// <summary>
        /// Solo carga en la coleccion elementos activos
        /// </summary>
        public bool cboActiveOnly
        {
            get { return (bool)base.GetValue(cboActiveOnlyProperty); }
            set { SetValue(cboActiveOnlyProperty, value); }
        }
        public static DependencyProperty cboIsDeviceKeyPressEnabledProperty =
            DependencyProperty.Register("cboIsDeviceKeyPressEnabled", typeof(bool), typeof(ccLblComboBox), new UIPropertyMetadata(false));
        /// <summary>
        /// Si su valor es true significa que se permite la edicion del textbox a traves de
        /// dispositivos tales como lectores de codigos de barras, de ser asi, se evaluara de acuerdo al tiempo 
        /// transcurrido entre caracteres tecleados si los mismos fueron ingresados manualmente o no, luego para los casos
        /// de ingresos manuales la busqueda se disparara por cada caracter ingresado a partir del minimo establecido
        /// en MinLengthToSearch, pero si se evaluo que el ingreso es automatico por medio de algun dispositivo solo se 
        /// disparara la busqueda luego de detectar el enter, de este modo cuando leamos una serie por su etiqueta a 
        /// traves de un lector de codigos de barras la busqueda se disparara solo despues de leer toda la etiqueta 
        /// </summary>
        public bool cboIsDeviceKeyPressEnabled
        {
            get { return (bool)base.GetValue(cboIsDeviceKeyPressEnabledProperty); }
            set { SetValue(cboIsDeviceKeyPressEnabledProperty, value); }
        }
        public static DependencyProperty cboMinLengthToSearchProperty =
            DependencyProperty.Register("cboMinLengthToSearch", typeof(int), typeof(ccLblComboBox), new UIPropertyMetadata(1));
        /// <summary>
        /// Establece la cantidad de caracteres que deberan ser tipeados para disparar la busqueda
        /// en al coleccion o en GetList a traves de TextSearch, para el caso de coleccioenes menoes ya precargadas 
        /// este valor sera cero, de lo contrario se utilizara para activar la actualizacion de la coleccion en casos
        /// como productos su valor sera 1, en lotes 2 y en series 17, evitando de este modo cargar colecciones grandes
        /// como podria darse si su valor fuera 1 y en la busqueda de series traeria todas las series que empiezan con 1
        /// </summary>
        public int cboMinLengthToSearch
        {
            get { return (int)base.GetValue(cboMinLengthToSearchProperty); }
            set { SetValue(cboMinLengthToSearchProperty, value); }
        }
        public static DependencyProperty cboDeviceKeyPressOnlyProperty =
            DependencyProperty.Register("cboDeviceKeyPressOnly", typeof(bool), typeof(ccLblComboBox), new UIPropertyMetadata(false));
        /// <summary>
        /// Solo permite ingreso de texto a traves de dispositivos impidiendo el tipeo manual
        /// </summary>
        public bool cboDeviceKeyPressOnly
        {
            get { return (bool)base.GetValue(cboDeviceKeyPressOnlyProperty); }
            set { SetValue(cboDeviceKeyPressOnlyProperty, value); }
        }
        public static DependencyProperty cboUnClassifiedIDProperty =
            DependencyProperty.Register("cboUnClassifiedID", typeof(int), typeof(ccLblComboBox), new UIPropertyMetadata(0));
        /// <summary>
        /// Permite agregar un elemento con un valor superior a los posibles de la coleccion para que
        /// al ser seleccionado puedan filtrarse los reportes para aquellas datos donde su valor es nulll
        /// por ej podria utilizarse para obtener todos los clientes que no tengan asignado el tipo de cliente
        /// </summary>
        public int cboUnClassifiedID
        {
            get { return (int)base.GetValue(cboUnClassifiedIDProperty); }
            set { SetValue(cboUnClassifiedIDProperty, value); }
        }
        public static DependencyProperty cboParameterProperty =
            DependencyProperty.Register("cboParameter", typeof(string), typeof(ccLblComboBox), new UIPropertyMetadata(""));
        /// <summary>
        /// Se utiliza para establecer un parametro de busqueda en la busqueda de algunas colecciones, por
        /// ej en CboPrinterTrays se obtienen las bandejas disponible para el tipo de formulario GENERAL
        /// </summary>
        public string cboParameter
        {
            get { return (string)base.GetValue(cboParameterProperty); }
            set { SetValue(cboParameterProperty, value); }
        }

        public static DependencyProperty cboStringCollectionProperty =
            DependencyProperty.Register("cboStringCollection", typeof(string), typeof(ccLblComboBox), new PropertyMetadata(""));
        /// <summary>
        /// Permite cargar la coleccion por un string con las elementos separados por coma
        /// </summary>
        public string cboStringCollection
        {
            get { return ((string)base.GetValue(cboStringCollectionProperty)); }
            set { SetValue(cboStringCollectionProperty, value); }
        }

        public static DependencyProperty cboIsEnabledDoubleClickClearTextProperty =
            DependencyProperty.Register("cboIsEnabledDoubleClickClearText", typeof(bool), typeof(ccLblComboBox), new PropertyMetadata(true));
        /// <summary>
        /// Permite limpiar el control con dobleclick, de este modo se asignara el valor
        /// cero al control, luego la coleccion se limpiara o no de acuerdo a lo descripto anteriormente
        /// </summary>
        public bool cboIsEnabledDoubleClickClearText
        {
            get { return (bool)GetValue(cboIsEnabledDoubleClickClearTextProperty); }
            set { SetValue(cboIsEnabledDoubleClickClearTextProperty, value); }
        }
        #endregion

        #region PropertyEvents
        private string _filter;
        public string Filter
        {
            get { return _filter; }
            set { _filter = value; }
        }
        #endregion

        #region RoutedEvents
        public virtual void GetList(object sender, RoutedEventArgs e) { }
        public virtual void UpdList(int EntityID) { }
        public virtual void UpdList(string EntityID) { }
        /// <summary>
        /// RoutedEventHandler ValueChanged
        /// </summary>
        public virtual void ValueChanged(object sender, RoutedEventArgs e) { }
        public static readonly RoutedEvent HandlerValueChangedEvent = EventManager.RegisterRoutedEvent("HandlerValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccLblComboBox));
        public event RoutedEventHandler HandlerValueChanged
        {
            add { AddHandler(HandlerValueChangedEvent, value); }
            remove { RemoveHandler(HandlerValueChangedEvent, value); }
        }
        #endregion

        #region OnApplyTemplate
        protected bool ApplyBaseTemplate = true;
        public override void OnApplyTemplate()
        {
            GotFocus += OnGotFocus;
            if (ApplyBaseTemplate)
                base.OnApplyTemplate();
            SetControl();
        }
        #endregion

        #region OnGotFocus
        protected void OnGotFocus(object sender, RoutedEventArgs e)
        {
            bcComboBox val = this.Template.FindName("cbo", this) as bcComboBox;
            if (val != null)
            {
                bcApplication.IsValFocus = true;
                val.IsValFocus = true;
                val.Focus();
            }
        }
        #endregion

        #region SetControl
        protected void SetControl()
        {
            bcComboBox val = this.Template.FindName("cbo", this) as bcComboBox;
            if (val != null)
            {
                val.cboSelectedValuePath = cboSelectedValuePath;
                val.cboDisplayMemberPath = cboDisplayMemberPath;
                val.cboEntityName = cboEntityName;
                val.IsPreLoaded = cboIsPreLoaded;
                val.StringCollection = cboStringCollection;
                val.IsEnabledDoubleClickClearText = cboIsEnabledDoubleClickClearText;
                val.IsReadOnly = cboIsReadOnly;
                val.MaxItemsCollection = cboMaxItemsCollection;
                val.IsTargetUpdateEnabled = cboIsTargetUpdateEnabled;
                val.IsTargetUpdateByID = cboIsTargetUpdateByID;
                val.UnClassifiedID = cboUnClassifiedID;
                val.IsDeviceKeyPressEnabled = cboIsDeviceKeyPressEnabled;
                val.DeviceKeyPressOnly = cboDeviceKeyPressOnly;
                val.MinLengthToSearch = cboMinLengthToSearch;
                val.ActiveOnly = cboActiveOnly;
                val.IsEnterSearch = cboIsEnterSearch;
                val.IsNumericSearch = cboIsNumericSearch;
                val.GetList += GetList;
                val.ValueChanged += ValueChanged;
                if (valBinding)
                {
                    /// se utiliza para poder usar la misma fuente de datos en mas de un cursor 
                    /// en el mismo formulario, ej: 1_Name, 2_Name, x_Name
                    string pathName = this.Name.Substring(1, 1) == "_" ? this.Name.Substring(2, this.Name.Length - 2) : this.Name;
                    Binding myBinding = new Binding();
                    myBinding.Path = new PropertyPath(pathName);
                    myBinding.Mode = BindingMode.TwoWay;
                    myBinding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
                    myBinding.NotifyOnTargetUpdated = true;
                    BindingOperations.SetBinding(val, ComboBox.SelectedValueProperty, myBinding);
                }
                val.IsEnabled = cntIsEnabled;
                val.FontSize = valFontSize;
                val.Height = cntHeight;
                val.Width = valWidth;
                val.OriginalWidth = val.Width;
                val.OriginalFont = val.FontSize;
                if (String.IsNullOrEmpty(cntTipNote))
                {
                    if (cboIsPreLoaded)
                    {
                        if (cboIsNumericSearch)
                        {
                            cntTipNote = "Las Búsquedas Pueden Realizarse Ingresando el Código Numerico Seguido de Enter" +
                                Environment.NewLine + "o Alfabéticamente Ingresando La Primer Letra del Nombre";
                        }
                        else
                        {
                            cntTipNote = "Las Búsquedas Pueden Realizarse Alfabéticamente Ingresando La Primer Letra del Nombre";
                        }
                    }
                    else
                    {
                        if (cboIsNumericSearch)
                        {
                            cntTipNote = "Las Búsquedas Pueden Realizarse Ingresando el Código Numerico Seguido de Enter" +
                                Environment.NewLine + "o Alfabéticamente en Forma Progresiva Ingresando Parte del Nombre";
                        }
                        else
                        {
                            cntTipNote = "Las Búsquedas Pueden Realizarse Alfabéticamente en Forma Progresiva Ingresando Parte del Nombre";
                        }
                    }
                }
            }
        }
        #endregion
    }

    /// <summary>
    /// Control tipo ListBox
    /// </summary>
    public class ccLblComboLis : ccLblComboBox
    {
        public int SelectedIndex = 0;
        public string SelectedValue = "";

        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            bcComboBox val = this.Template.FindName("cbo", this) as bcComboBox;
            if (val != null)
            {
                val.ValueChanged += Val_ValueChanged;
            }
        }
        #endregion

        #region val_ValueChanged
        private void Val_ValueChanged(object sender, RoutedEventArgs e)
        {
            bcComboBox val = this.Template.FindName("cbo", this) as bcComboBox;
            SelectedIndex = val.SelectedIndex;
            if (val.SelectedIndex != -1)
            {
                SelectedValue = val.SelectedValue.ToString();
                Edl256.edComboBox obj = (Edl256.edComboBox)val.Items[val.SelectedIndex];
                DisplayValue = obj.Name;
                RaiseEvent(new RoutedEventArgs(HandlerValueChangedEvent));
            }
        }
        #endregion

        #region StrLoaded
        public void StrLoaded(string[] list)
        {
            bcComboBox val = this.Template.FindName("cbo", this) as bcComboBox;
            if (val != null)
            {
                val.StrLoaded(list);
            }
        }
        #endregion
    }

    /// <summary>
    /// Control ComboBox de multiple columnas
    /// </summary>
    public class ccLblComboMul : ccLblComboBox
    {
        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            try
            {
                _lblVerticalHeight = cntHeight;
                _valHeight = cntHeight;
                _cntVerticalHeight = cntHeight + 5;

                ApplyBaseTemplate = false;
                base.OnApplyTemplate();
                Grid grd = this.Template.FindName("grd0", this) as Grid;
                if (cntVerticalOrientation)
                {
                    #region VerticalOrientation
                    _lblHeight = _lblVerticalHeight;
                    if (grd != null)
                    {
                        grd.Height = _cntVerticalHeight;
                        grd.Width = lblWidth + 5 + valWidth;
                        grd.HorizontalAlignment = HorizontalAlignment.Left;
                        if (cntMargin == new Thickness(-1, -1, -1, -1))
                            this.Margin = new Thickness(105 - lblWidth - 5, 0, 10, 0);
                        else
                            this.Margin = cntMargin;
                    }
                    ColumnDefinition col = this.Template.FindName("col00", this) as ColumnDefinition;
                    if (col != null)
                        col.Width = new GridLength(lblWidth + 5, GridUnitType.Star);
                    col = this.Template.FindName("col01", this) as ColumnDefinition;
                    if (col != null)
                        col.Width = new GridLength(valWidth, GridUnitType.Star);


                    grd = this.Template.FindName("grd1", this) as Grid;
                    if (grd != null)
                    {
                        grd.Height = _cntVerticalHeight;
                        grd.Width = lblWidth + 5 + valWidth;
                        grd.HorizontalAlignment = HorizontalAlignment.Left;
                        if (cntMargin == new Thickness(-1, -1, -1, -1))
                            this.Margin = new Thickness(105 - lblWidth - 5, 0, 10, 0);
                        else
                            this.Margin = cntMargin;
                    }

                    grd = this.Template.FindName("grd2", this) as Grid;
                    if (grd != null)
                    {
                        grd.Height = _cntVerticalHeight;
                        grd.Width = lblWidth + 5 + valWidth;
                        grd.HorizontalAlignment = HorizontalAlignment.Left;
                        if (cntMargin == new Thickness(-1, -1, -1, -1))
                            this.Margin = new Thickness(105 - lblWidth - 5, 0, 10, 0);
                        else
                            this.Margin = cntMargin;

                        col = this.Template.FindName("col20", this) as ColumnDefinition;
                        if (col != null)
                            col.Width = new GridLength(lbl3Width + 5, GridUnitType.Star);
                        col = this.Template.FindName("col22", this) as ColumnDefinition;
                        if (col != null)
                            col.Width = new GridLength(lbl4Width + 5, GridUnitType.Star);
                        col = this.Template.FindName("col21", this) as ColumnDefinition;
                        if (col != null)
                            col.Width = new GridLength(val3Width, GridUnitType.Star);
                        col = this.Template.FindName("col23", this) as ColumnDefinition;
                        if (col != null)
                            col.Width = new GridLength(val4Width, GridUnitType.Star);

                        col = this.Template.FindName("col40", this) as ColumnDefinition;
                        if (col != null)
                            col.Width = new GridLength(lbl4Width + 5, GridUnitType.Star);
                        col = this.Template.FindName("col41", this) as ColumnDefinition;
                        if (col != null)
                            col.Width = new GridLength(val4Width, GridUnitType.Star);
                    }

                    grd = this.Template.FindName("grd3", this) as Grid;
                    if (grd != null)
                    {
                        grd.Height = _cntVerticalHeight;
                        grd.Width = lblWidth + 5 + valWidth;
                        grd.HorizontalAlignment = HorizontalAlignment.Left;
                        if (cntMargin == new Thickness(-1, -1, -1, -1))
                            this.Margin = new Thickness(105 - lblWidth - 5, 0, 10, 0);
                        else
                            this.Margin = cntMargin;

                        col = this.Template.FindName("col30", this) as ColumnDefinition;
                        if (col != null)
                            col.Width = new GridLength(lbl5Width + 5, GridUnitType.Star);
                        col = this.Template.FindName("col32", this) as ColumnDefinition;
                        if (col != null)
                            col.Width = new GridLength(lbl6Width + 5, GridUnitType.Star);
                        col = this.Template.FindName("col31", this) as ColumnDefinition;
                        if (col != null)
                            col.Width = new GridLength(val5Width, GridUnitType.Star);
                        col = this.Template.FindName("col33", this) as ColumnDefinition;
                        if (col != null)
                            col.Width = new GridLength(val6Width, GridUnitType.Star);
                    }

                    grd = this.Template.FindName("grds", this) as Grid;
                    if (grd != null)
                    {
                        grd.Height = _cntVerticalHeight;
                        grd.Width = lblWidth + 5 + valWidth;
                        grd.HorizontalAlignment = HorizontalAlignment.Left;
                        if (cntMargin == new Thickness(-1, -1, -1, -1))
                            this.Margin = new Thickness(105 - lblWidth - 5, 0, 10, 0);
                        else
                            this.Margin = cntMargin;

                        col = this.Template.FindName("col20", this) as ColumnDefinition;
                        if (col != null)
                            col.Width = new GridLength(lbl2Width + 5, GridUnitType.Star);
                        col = this.Template.FindName("col21", this) as ColumnDefinition;
                        if (col != null)
                            col.Width = new GridLength(val2Width, GridUnitType.Star);
                        col = this.Template.FindName("col22", this) as ColumnDefinition;
                        if (col != null)
                            col.Width = new GridLength(lbl3Width + 5, GridUnitType.Star);
                        col = this.Template.FindName("col23", this) as ColumnDefinition;
                        if (col != null)
                            col.Width = new GridLength(val3Width, GridUnitType.Star);
                    }


                    col = this.Template.FindName("col10", this) as ColumnDefinition;
                    if (col != null)
                        col.Width = new GridLength(lbl1Width + 5, GridUnitType.Star);
                    col = this.Template.FindName("col12", this) as ColumnDefinition;
                    if (col != null)
                        col.Width = new GridLength(lbl2Width + 5, GridUnitType.Star);
                    col = this.Template.FindName("col14", this) as ColumnDefinition;
                    if (col != null)
                        col.Width = new GridLength(lbl3Width + 5, GridUnitType.Star);

                    double colWidth = 0;
                    if (lbl2Width != 0 || lblWidth + valWidth - lbl1Width < 0)
                        colWidth = val1Width;
                    else colWidth = lblWidth + valWidth - lbl1Width;
                    col = this.Template.FindName("col11", this) as ColumnDefinition;
                    if (col != null)
                        col.Width = new GridLength(colWidth, GridUnitType.Star);

                    if (lbl3Width != 0 || lblWidth + valWidth - lbl1Width - val1Width - lbl2Width < 0)
                        colWidth = val2Width;
                    else colWidth = lblWidth + valWidth - lbl1Width - val1Width - lbl2Width;
                    col = this.Template.FindName("col13", this) as ColumnDefinition;
                    if (col != null)
                        col.Width = new GridLength(colWidth, GridUnitType.Star);

                    if (lblWidth + valWidth - lbl1Width - val1Width - lbl2Width - val2Width - lbl3Width < 0)
                        colWidth = val3Width;
                    else colWidth = lblWidth + valWidth - lbl1Width - val1Width - lbl2Width - val2Width - lbl3Width;
                    col = this.Template.FindName("col15", this) as ColumnDefinition;
                    if (col != null)
                        col.Width = new GridLength(colWidth, GridUnitType.Star);
                    #endregion
                }
                else
                {
                    #region HorizontalOrientation
                    _lblHeight = _lblHorizontalHeight;
                    if (grd != null)
                    {
                        grd.Height = lbl1Width == 0 ? _cntHorizontalHeight : _cntVerticalHeight;
                        double lbl1Sep = 0;
                        if (lbl1Width != 0)
                            lbl1Sep = 5;
                        double lbl2Sep = 0;
                        if (lbl2Width != 0)
                            lbl2Sep = 5;
                        double lbl3Sep = 0;
                        if (lbl3Width != 0)
                            lbl3Sep = 5;
                        grd.Width = (lbl1Width == 0 ? 0 : lblWidth + 5) +
                            valWidth + lbl1Sep + lbl1Width + val1Width +
                            lbl2Sep + lbl2Width + val2Width + lbl3Sep + lbl3Width + val3Width;
                        grd.HorizontalAlignment = HorizontalAlignment.Left;
                        if (cntMargin == new Thickness(-1, -1, -1, -1))
                            this.Margin = new Thickness(105 - lblWidth - 5, 0, 10, 0);
                        else
                            this.Margin = cntMargin;
                        if (Key == null)
                        {
                            grd.Height = grd.Height - 15;
                        }
                    }
                    ColumnDefinition col = this.Template.FindName("col0", this) as ColumnDefinition;
                    if (col != null)
                        col.Width = new GridLength(lblWidth + 5, GridUnitType.Star);
                    col = this.Template.FindName("col1", this) as ColumnDefinition;
                    if (col != null)
                        col.Width = new GridLength(valWidth, GridUnitType.Star);

                    col = this.Template.FindName("col2", this) as ColumnDefinition;
                    if (col != null)
                        col.Width = new GridLength(lbl1Width + 5, GridUnitType.Star);
                    col = this.Template.FindName("col4", this) as ColumnDefinition;
                    if (col != null)
                        col.Width = new GridLength(lbl2Width + 5, GridUnitType.Star);
                    col = this.Template.FindName("col6", this) as ColumnDefinition;
                    if (col != null)
                        col.Width = new GridLength(lbl3Width + 5, GridUnitType.Star);

                    col = this.Template.FindName("col3", this) as ColumnDefinition;
                    if (col != null)
                        col.Width = new GridLength(val1Width, GridUnitType.Star);
                    col = this.Template.FindName("col5", this) as ColumnDefinition;
                    if (col != null)
                        col.Width = new GridLength(val2Width, GridUnitType.Star);
                    col = this.Template.FindName("col7", this) as ColumnDefinition;
                    if (col != null)
                        col.Width = new GridLength(val3Width, GridUnitType.Star);
                    #endregion
                }

                #region lbl
                bcTextBlock lbl = this.Template.FindName("lbl", this) as bcTextBlock;
                if (lbl != null)
                {
                    lbl.Height = _lblHeight;
                    lbl.Width = lblWidth != 0 ? lblWidth : valWidth;
                    if (lblTextAlignment == TextAlignment.Justify)
                        lbl.TextAlignment = TextAlignment.Right;
                    else
                        lbl.TextAlignment = lblTextAlignment;
                    lbl.FontSize = lblFontSize;
                    lbl.FontStyle = lblFontStyle;
                    lbl.Foreground = lblForeground;
                    lbl.Background = lblBackground;
                    lbl.IsEnabled = cntIsEnabled;
                    lbl.OriginalWidth = lbl.Width;
                    lbl.OriginalFont = lbl.FontSize;
                }
                RowDefinition row = this.Template.FindName("row1", this) as RowDefinition;
                if (row != null)
                    row.Height = new GridLength(_lblHeight, GridUnitType.Star);
                row = this.Template.FindName("row2", this) as RowDefinition;
                if (row != null)
                    row.Height = new GridLength(txtHeight, GridUnitType.Star);
                #endregion

                #region Val0
                bcComboMul val = this.Template.FindName("cbo", this) as bcComboMul;
                if (val != null)
                {
                    val.col0Header = col0Header;
                    val.col1Header = col1Header;
                    val.col2Header = col2Header;
                    val.col3Header = col3Header;
                    val.col4Header = col4Header;
                    val.col5Header = col5Header;
                    val.col6Header = col6Header;
                    val.col7Header = col7Header;
                    val.col0Width = col0Width;
                    val.col1Width = col1Width;
                    val.col2Width = col2Width;
                    val.col3Width = col3Width;
                    val.col4Width = col4Width;
                    val.col5Width = col5Width;
                    val.col6Width = col6Width;
                    val.col7Width = col7Width;
                    val.value0Path = value0Path;
                    val.value1Path = value1Path;
                    val.value2Path = value2Path;
                    val.value3Path = value3Path;
                    val.value4Path = value4Path;
                    val.value5Path = value5Path;
                    val.value6Path = value6Path;
                    val.value7Path = value7Path;
                    if (valBinding)
                    {
                        Binding myBinding = new Binding();
                        myBinding.Path = new PropertyPath(this.Name);
                        myBinding.Mode = BindingMode.TwoWay;
                        myBinding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
                        myBinding.NotifyOnTargetUpdated = true;
                        BindingOperations.SetBinding(val, ComboBox.SelectedValueProperty, myBinding);
                    }
                    val.IsEnabled = cntIsEnabled;
                    val.FontSize = valFontSize;
                    val.Height = _valHeight;
                    val.Width = valWidth;
                    val.OriginalWidth = val.Width;
                    val.OriginalFont = val.FontSize;
                    val.AddHandler(System.Windows.Controls.Primitives.TextBoxBase.TextChangedEvent,
                          new System.Windows.Controls.TextChangedEventHandler(cboTextChanged));
                }
                #endregion

                #region Val1
                lbl = this.Template.FindName("lbl1", this) as bcTextBlock;
                if (lbl != null)
                {
                    lbl.Height = _lblVerticalHeight;
                    lbl.Width = lbl1Width;
                    lbl.TextAlignment = TextAlignment.Right;
                    lbl.FontSize = lblFontSize;
                    lbl.FontStyle = lblFontStyle;
                    lbl.Foreground = lblForeground;
                    lbl.Background = lblBackground;
                    lbl.IsEnabled = false;
                    lbl.OriginalWidth = lbl.Width;
                    lbl.OriginalFont = lbl.FontSize;
                }
                Border bor = this.Template.FindName("bor1", this) as Border;
                if (bor != null)
                {
                    bor.Height = _lblVerticalHeight;
                    bor.Width = val1Width;
                }
                lbl = this.Template.FindName("val1", this) as bcTextBlock;
                if (lbl != null)
                {
                    lbl.Height = _lblVerticalHeight;
                    lbl.Width = val1Width;
                    lbl.HorizontalAlignment = val1HorizontalAlignment;
                    switch (val1HorizontalAlignment)
                    {
                        case HorizontalAlignment.Left:
                            lbl.TextAlignment = TextAlignment.Left;
                            lbl.Margin = new Thickness(3, 0, 0, 0);
                            break;
                        case HorizontalAlignment.Center:
                            lbl.TextAlignment = TextAlignment.Center;
                            break;
                        case HorizontalAlignment.Right:
                            lbl.TextAlignment = TextAlignment.Right;
                            lbl.Margin = new Thickness(0, 0, 3, 0);
                            break;
                    }
                    lbl.FontSize = lblFontSize;
                    lbl.Foreground = lblForeground;
                    lbl.IsEnabled = false;
                    lbl.OriginalWidth = lbl.Width;
                    lbl.OriginalFont = lbl.FontSize;
                }
                #endregion

                #region Val2
                lbl = this.Template.FindName("lbl2", this) as bcTextBlock;
                if (lbl != null)
                {
                    lbl.Height = _lblVerticalHeight;
                    lbl.Width = lbl2Width;
                    lbl.TextAlignment = TextAlignment.Right;
                    lbl.FontSize = lblFontSize;
                    lbl.FontStyle = lblFontStyle;
                    lbl.Foreground = lblForeground;
                    lbl.Background = lblBackground;
                    lbl.IsEnabled = false;
                    lbl.OriginalWidth = lbl.Width;
                    lbl.OriginalFont = lbl.FontSize;
                }
                bor = this.Template.FindName("bor2", this) as Border;
                if (bor != null)
                {
                    bor.Height = _lblVerticalHeight;
                    bor.Width = val2Width;
                }
                lbl = this.Template.FindName("val2", this) as bcTextBlock;
                if (lbl != null)
                {
                    lbl.Height = _lblVerticalHeight;
                    lbl.Width = val2Width;
                    lbl.HorizontalAlignment = val2HorizontalAlignment;
                    switch (val2HorizontalAlignment)
                    {
                        case HorizontalAlignment.Left:
                            lbl.TextAlignment = TextAlignment.Left;
                            lbl.Margin = new Thickness(3, 0, 0, 0);
                            break;
                        case HorizontalAlignment.Center:
                            lbl.TextAlignment = TextAlignment.Center;
                            break;
                        case HorizontalAlignment.Right:
                            lbl.TextAlignment = TextAlignment.Right;
                            lbl.Margin = new Thickness(0, 0, 3, 0);
                            break;
                    }
                    lbl.FontSize = lblFontSize;
                    lbl.Foreground = lblForeground;
                    lbl.IsEnabled = false;
                    lbl.OriginalWidth = lbl.Width;
                    lbl.OriginalFont = lbl.FontSize;
                }
                #endregion

                #region Val3
                lbl = this.Template.FindName("lbl3", this) as bcTextBlock;
                if (lbl != null)
                {
                    lbl.Height = _lblVerticalHeight;
                    lbl.Width = lbl3Width;
                    lbl.TextAlignment = TextAlignment.Right;
                    lbl.FontSize = lblFontSize;
                    lbl.FontStyle = lblFontStyle;
                    lbl.Foreground = lblForeground;
                    lbl.Background = lblBackground;
                    lbl.IsEnabled = false;
                    lbl.OriginalWidth = lbl.Width;
                    lbl.OriginalFont = lbl.FontSize;
                }
                bor = this.Template.FindName("bor3", this) as Border;
                if (bor != null)
                {
                    bor.Height = _lblVerticalHeight;
                    bor.Width = val3Width;
                }
                lbl = this.Template.FindName("val3", this) as bcTextBlock;
                if (lbl != null)
                {
                    lbl.Height = _lblVerticalHeight;
                    lbl.Width = val3Width;
                    lbl.HorizontalAlignment = val3HorizontalAlignment;
                    switch (val3HorizontalAlignment)
                    {
                        case HorizontalAlignment.Left:
                            lbl.TextAlignment = TextAlignment.Left;
                            lbl.Margin = new Thickness(3, 0, 0, 0);
                            break;
                        case HorizontalAlignment.Center:
                            lbl.TextAlignment = TextAlignment.Center;
                            break;
                        case HorizontalAlignment.Right:
                            lbl.TextAlignment = TextAlignment.Right;
                            lbl.Margin = new Thickness(0, 0, 3, 0);
                            break;
                    }
                    lbl.FontSize = lblFontSize;
                    lbl.Foreground = lblForeground;
                    lbl.IsEnabled = false;
                    lbl.OriginalWidth = lbl.Width;
                    lbl.OriginalFont = lbl.FontSize;
                }
                #endregion

                #region Val4
                lbl = this.Template.FindName("lbl4", this) as bcTextBlock;
                if (lbl != null)
                {
                    lbl.Height = _lblVerticalHeight;
                    lbl.Width = lbl4Width;
                    lbl.TextAlignment = TextAlignment.Right;
                    lbl.FontSize = lblFontSize;
                    lbl.FontStyle = lblFontStyle;
                    lbl.Foreground = lblForeground;
                    lbl.Background = lblBackground;
                    lbl.IsEnabled = false;
                    lbl.OriginalWidth = lbl.Width;
                    lbl.OriginalFont = lbl.FontSize;
                }
                bor = this.Template.FindName("bor4", this) as Border;
                if (bor != null)
                {
                    bor.Height = _lblVerticalHeight;
                    bor.Width = val4Width;
                }
                lbl = this.Template.FindName("val4", this) as bcTextBlock;
                if (lbl != null)
                {
                    lbl.Height = _lblVerticalHeight;
                    lbl.Width = val4Width;
                    lbl.HorizontalAlignment = val4HorizontalAlignment;
                    switch (val4HorizontalAlignment)
                    {
                        case HorizontalAlignment.Left:
                            lbl.TextAlignment = TextAlignment.Left;
                            lbl.Margin = new Thickness(3, 0, 0, 0);
                            break;
                        case HorizontalAlignment.Center:
                            lbl.TextAlignment = TextAlignment.Center;
                            break;
                        case HorizontalAlignment.Right:
                            lbl.TextAlignment = TextAlignment.Right;
                            lbl.Margin = new Thickness(0, 0, 3, 0);
                            break;
                    }
                    lbl.FontSize = lblFontSize;
                    lbl.Foreground = lblForeground;
                    lbl.IsEnabled = false;
                    lbl.OriginalWidth = lbl.Width;
                    lbl.OriginalFont = lbl.FontSize;
                }
                #endregion

                #region Val5
                lbl = this.Template.FindName("lbl5", this) as bcTextBlock;
                if (lbl != null)
                {
                    lbl.Height = _lblVerticalHeight;
                    lbl.Width = lbl5Width;
                    lbl.TextAlignment = TextAlignment.Right;
                    lbl.FontSize = lblFontSize;
                    lbl.FontStyle = lblFontStyle;
                    lbl.Foreground = lblForeground;
                    lbl.Background = lblBackground;
                    lbl.IsEnabled = false;
                    lbl.OriginalWidth = lbl.Width;
                    lbl.OriginalFont = lbl.FontSize;
                }
                bor = this.Template.FindName("bor5", this) as Border;
                if (bor != null)
                {
                    bor.Height = _lblVerticalHeight;
                    bor.Width = val5Width;
                }
                lbl = this.Template.FindName("val5", this) as bcTextBlock;
                if (lbl != null)
                {
                    lbl.Height = _lblVerticalHeight;
                    lbl.Width = val5Width;
                    lbl.HorizontalAlignment = val5HorizontalAlignment;
                    switch (val5HorizontalAlignment)
                    {
                        case HorizontalAlignment.Left:
                            lbl.TextAlignment = TextAlignment.Left;
                            lbl.Margin = new Thickness(3, 0, 0, 0);
                            break;
                        case HorizontalAlignment.Center:
                            lbl.TextAlignment = TextAlignment.Center;
                            break;
                        case HorizontalAlignment.Right:
                            lbl.TextAlignment = TextAlignment.Right;
                            lbl.Margin = new Thickness(0, 0, 3, 0);
                            break;
                    }
                    lbl.FontSize = lblFontSize;
                    lbl.Foreground = lblForeground;
                    lbl.IsEnabled = false;
                    lbl.OriginalWidth = lbl.Width;
                    lbl.OriginalFont = lbl.FontSize;
                }
                #endregion

                #region Val6
                lbl = this.Template.FindName("lbl6", this) as bcTextBlock;
                if (lbl != null)
                {
                    lbl.Height = _lblVerticalHeight;
                    lbl.Width = lbl6Width;
                    lbl.TextAlignment = TextAlignment.Right;
                    lbl.FontSize = lblFontSize;
                    lbl.FontStyle = lblFontStyle;
                    lbl.Foreground = lblForeground;
                    lbl.Background = lblBackground;
                    lbl.IsEnabled = false;
                    lbl.OriginalWidth = lbl.Width;
                    lbl.OriginalFont = lbl.FontSize;
                }
                bor = this.Template.FindName("bor6", this) as Border;
                if (bor != null)
                {
                    bor.Height = _lblVerticalHeight;
                    bor.Width = val6Width;
                }
                lbl = this.Template.FindName("val6", this) as bcTextBlock;
                if (lbl != null)
                {
                    lbl.Height = _lblVerticalHeight;
                    lbl.Width = val6Width;
                    lbl.HorizontalAlignment = val6HorizontalAlignment;
                    switch (val6HorizontalAlignment)
                    {
                        case HorizontalAlignment.Left:
                            lbl.TextAlignment = TextAlignment.Left;
                            lbl.Margin = new Thickness(3, 0, 0, 0);
                            break;
                        case HorizontalAlignment.Center:
                            lbl.TextAlignment = TextAlignment.Center;
                            break;
                        case HorizontalAlignment.Right:
                            lbl.TextAlignment = TextAlignment.Right;
                            lbl.Margin = new Thickness(0, 0, 3, 0);
                            break;
                    }
                    lbl.FontSize = lblFontSize;
                    lbl.Foreground = lblForeground;
                    lbl.IsEnabled = false;
                    lbl.OriginalWidth = lbl.Width;
                    lbl.OriginalFont = lbl.FontSize;
                }
                #endregion
            }
            catch (Exception ex)
            {
                CustomControls.TaskDialog.ShowException(ex);
            }
        }
        #endregion

        #region Constants
        double _cntVerticalHeight = 25;
        double _lblVerticalHeight = 20;
        double _valHeight = 20;
        double _cntHorizontalHeight = 35;
        double _lblHorizontalHeight = 15;
        double _lblHeight = 0;
        #endregion

        #region Key
        public static readonly DependencyProperty Key1Property = DependencyProperty.Register(
             "Key1",
             typeof(string),
             typeof(ccLblComboMul),
             new PropertyMetadata(default(string)));
        public string Key1
        {
            get { return (string)GetValue(Key1Property); }
            set { SetValue(Key1Property, value); }
        }
        public static readonly DependencyProperty Key2Property = DependencyProperty.Register(
             "Key2",
             typeof(string),
             typeof(ccLblComboMul),
             new PropertyMetadata(default(string)));
        public string Key2
        {
            get { return (string)GetValue(Key2Property); }
            set { SetValue(Key2Property, value); }
        }
        public static readonly DependencyProperty Key3Property = DependencyProperty.Register(
             "Key3",
             typeof(string),
             typeof(ccLblComboMul),
             new PropertyMetadata(default(string)));
        public string Key3
        {
            get { return (string)GetValue(Key3Property); }
            set { SetValue(Key3Property, value); }
        }
        public static readonly DependencyProperty Key4Property = DependencyProperty.Register(
             "Key4",
             typeof(string),
             typeof(ccLblComboMul),
             new PropertyMetadata(default(string)));
        public string Key4
        {
            get { return (string)GetValue(Key4Property); }
            set { SetValue(Key4Property, value); }
        }
        public static readonly DependencyProperty Key5Property = DependencyProperty.Register(
             "Key5",
             typeof(string),
             typeof(ccLblComboMul),
             new PropertyMetadata(default(string)));
        public string Key5
        {
            get { return (string)GetValue(Key5Property); }
            set { SetValue(Key5Property, value); }
        }
        public static readonly DependencyProperty Key6Property = DependencyProperty.Register(
             "Key6",
             typeof(string),
             typeof(ccLblComboMul),
             new PropertyMetadata(default(string)));
        public string Key6
        {
            get { return (string)GetValue(Key6Property); }
            set { SetValue(Key6Property, value); }
        }
        #endregion

        #region Val
        public static readonly DependencyProperty Val1Property = DependencyProperty.Register(
             "Val1",
             typeof(string),
             typeof(ccLblComboMul),
             new PropertyMetadata(default(string)));
        public string Val1
        {
            get { return (string)GetValue(Val1Property); }
            set { SetValue(Val1Property, value); }
        }
        public static readonly DependencyProperty Val2Property = DependencyProperty.Register(
             "Val2",
             typeof(string),
             typeof(ccLblComboMul),
             new PropertyMetadata(default(string)));
        public string Val2
        {
            get { return (string)GetValue(Val2Property); }
            set { SetValue(Val2Property, value); }
        }
        public static readonly DependencyProperty Val3Property = DependencyProperty.Register(
             "Val3",
             typeof(string),
             typeof(ccLblComboMul),
             new PropertyMetadata(default(string)));
        public string Val3
        {
            get { return (string)GetValue(Val3Property); }
            set { SetValue(Val3Property, value); }
        }
        public static readonly DependencyProperty Val4Property = DependencyProperty.Register(
             "Val4",
             typeof(string),
             typeof(ccLblComboMul),
             new PropertyMetadata(default(string)));
        public string Val4
        {
            get { return (string)GetValue(Val4Property); }
            set { SetValue(Val4Property, value); }
        }
        public static readonly DependencyProperty Val5Property = DependencyProperty.Register(
             "Val5",
             typeof(string),
             typeof(ccLblComboMul),
             new PropertyMetadata(default(string)));
        public string Val5
        {
            get { return (string)GetValue(Val5Property); }
            set { SetValue(Val5Property, value); }
        }
        public static readonly DependencyProperty Val6Property = DependencyProperty.Register(
             "Val6",
             typeof(string),
             typeof(ccLblComboMul),
             new PropertyMetadata(default(string)));
        public string Val6
        {
            get { return (string)GetValue(Val6Property); }
            set { SetValue(Val6Property, value); }
        }
        /// <summary>
        /// indica el orden en que se agregan multiplecolumnas al queryform
        /// </summary>
        public static readonly DependencyProperty ValQueryProperty = DependencyProperty.Register(
             "ValQuery",
             typeof(string),
             typeof(ccLblComboMul),
             new PropertyMetadata(default(string)));
        public string ValQuery
        {
            get { return (string)GetValue(ValQueryProperty); }
            set { SetValue(ValQueryProperty, value); }
        }
        #endregion

        #region valPath
        public static DependencyProperty val1PathProperty =
            DependencyProperty.Register("val1Path", typeof(string), typeof(ccLblComboMul));
        public string val1Path
        {
            get { return (string)base.GetValue(val1PathProperty); }
            set { SetValue(val1PathProperty, value); }
        }
        public static DependencyProperty val2PathProperty =
            DependencyProperty.Register("val2Path", typeof(string), typeof(ccLblComboMul));
        public string val2Path
        {
            get { return (string)base.GetValue(val2PathProperty); }
            set { SetValue(val2PathProperty, value); }
        }
        public static DependencyProperty val3PathProperty =
            DependencyProperty.Register("val3Path", typeof(string), typeof(ccLblComboMul));
        public string val3Path
        {
            get { return (string)base.GetValue(val3PathProperty); }
            set { SetValue(val3PathProperty, value); }
        }
        public static DependencyProperty val4PathProperty =
            DependencyProperty.Register("val4Path", typeof(string), typeof(ccLblComboMul));
        public string val4Path
        {
            get { return (string)base.GetValue(val4PathProperty); }
            set { SetValue(val4PathProperty, value); }
        }
        public static DependencyProperty val5PathProperty =
            DependencyProperty.Register("val5Path", typeof(string), typeof(ccLblComboMul));
        public string val5Path
        {
            get { return (string)base.GetValue(val5PathProperty); }
            set { SetValue(val5PathProperty, value); }
        }
        public static DependencyProperty val6PathProperty =
            DependencyProperty.Register("val6Path", typeof(string), typeof(ccLblComboMul));
        public string val6Path
        {
            get { return (string)base.GetValue(val6PathProperty); }
            set { SetValue(val6PathProperty, value); }
        }
        public static DependencyProperty val7PathProperty =
            DependencyProperty.Register("val7Path", typeof(string), typeof(ccLblComboMul));
        public string val7Path
        {
            get { return (string)base.GetValue(val7PathProperty); }
            set { SetValue(val7PathProperty, value); }
        }
        public static DependencyProperty flagPathProperty =
            DependencyProperty.Register("flagPath", typeof(string), typeof(ccLblComboMul));
        public string flagPath
        {
            get { return (string)base.GetValue(flagPathProperty); }
            set { SetValue(flagPathProperty, value); }
        }
        #endregion

        #region lblWidth
        public static DependencyProperty lbl1WidthProperty =
            DependencyProperty.Register("lbl1Width", typeof(double), typeof(ccLblComboMul), new UIPropertyMetadata(0.0));
        public double lbl1Width
        {
            get { return (double)base.GetValue(lbl1WidthProperty); }
            set { SetValue(lbl1WidthProperty, value); }
        }
        public static DependencyProperty lbl2WidthProperty =
            DependencyProperty.Register("lbl2Width", typeof(double), typeof(ccLblComboMul), new UIPropertyMetadata(0.0));
        public double lbl2Width
        {
            get { return (double)base.GetValue(lbl2WidthProperty); }
            set { SetValue(lbl2WidthProperty, value); }
        }
        public static DependencyProperty lbl3WidthProperty =
            DependencyProperty.Register("lbl3Width", typeof(double), typeof(ccLblComboMul), new UIPropertyMetadata(0.0));
        public double lbl3Width
        {
            get { return (double)base.GetValue(lbl3WidthProperty); }
            set { SetValue(lbl3WidthProperty, value); }
        }
        public static DependencyProperty lbl4WidthProperty =
            DependencyProperty.Register("lbl4Width", typeof(double), typeof(ccLblComboMul), new UIPropertyMetadata(0.0));
        public double lbl4Width
        {
            get { return (double)base.GetValue(lbl4WidthProperty); }
            set { SetValue(lbl4WidthProperty, value); }
        }
        public static DependencyProperty lbl5WidthProperty =
            DependencyProperty.Register("lbl5Width", typeof(double), typeof(ccLblComboMul), new UIPropertyMetadata(0.0));
        public double lbl5Width
        {
            get { return (double)base.GetValue(lbl5WidthProperty); }
            set { SetValue(lbl5WidthProperty, value); }
        }
        public static DependencyProperty lbl6WidthProperty =
            DependencyProperty.Register("lbl6Width", typeof(double), typeof(ccLblComboMul), new UIPropertyMetadata(0.0));
        public double lbl6Width
        {
            get { return (double)base.GetValue(lbl6WidthProperty); }
            set { SetValue(lbl6WidthProperty, value); }
        }
        public static DependencyProperty lbl7WidthProperty =
            DependencyProperty.Register("lbl7Width", typeof(double), typeof(ccLblComboMul), new UIPropertyMetadata(0.0));
        public double lbl7Width
        {
            get { return (double)base.GetValue(lbl7WidthProperty); }
            set { SetValue(lbl7WidthProperty, value); }
        }
        #endregion

        #region valWidth
        public static DependencyProperty val1WidthProperty =
            DependencyProperty.Register("val1Width", typeof(double), typeof(ccLblComboMul), new UIPropertyMetadata(0.0));
        public double val1Width
        {
            get { return (double)base.GetValue(val1WidthProperty); }
            set { SetValue(val1WidthProperty, value); }
        }
        public static DependencyProperty val2WidthProperty =
            DependencyProperty.Register("val2Width", typeof(double), typeof(ccLblComboMul), new UIPropertyMetadata(0.0));
        public double val2Width
        {
            get { return (double)base.GetValue(val2WidthProperty); }
            set { SetValue(val2WidthProperty, value); }
        }
        public static DependencyProperty val3WidthProperty =
            DependencyProperty.Register("val3Width", typeof(double), typeof(ccLblComboMul), new UIPropertyMetadata(0.0));
        public double val3Width
        {
            get { return (double)base.GetValue(val3WidthProperty); }
            set { SetValue(val3WidthProperty, value); }
        }
        public static DependencyProperty val4WidthProperty =
            DependencyProperty.Register("val4Width", typeof(double), typeof(ccLblComboMul), new UIPropertyMetadata(0.0));
        public double val4Width
        {
            get { return (double)base.GetValue(val4WidthProperty); }
            set { SetValue(val4WidthProperty, value); }
        }
        public static DependencyProperty val5WidthProperty =
            DependencyProperty.Register("val5Width", typeof(double), typeof(ccLblComboMul), new UIPropertyMetadata(0.0));
        public double val5Width
        {
            get { return (double)base.GetValue(val5WidthProperty); }
            set { SetValue(val5WidthProperty, value); }
        }
        public static DependencyProperty val6WidthProperty =
            DependencyProperty.Register("val6Width", typeof(double), typeof(ccLblComboMul), new UIPropertyMetadata(0.0));
        public double val6Width
        {
            get { return (double)base.GetValue(val6WidthProperty); }
            set { SetValue(val6WidthProperty, value); }
        }
        public static DependencyProperty val7WidthProperty =
            DependencyProperty.Register("val7Width", typeof(double), typeof(ccLblComboMul), new UIPropertyMetadata(0.0));
        public double val7Width
        {
            get { return (double)base.GetValue(val7WidthProperty); }
            set { SetValue(val7WidthProperty, value); }
        }
        #endregion

        #region valAlignment
        public static DependencyProperty val1HorizontalAlignmentProperty =
            DependencyProperty.Register("val1HorizontalAlignment", typeof(HorizontalAlignment), typeof(ccLblComboMul),
            new PropertyMetadata(HorizontalAlignment.Left));
        public HorizontalAlignment val1HorizontalAlignment
        {
            get { return (HorizontalAlignment)GetValue(val1HorizontalAlignmentProperty); }
            set { SetValue(val1HorizontalAlignmentProperty, value); }
        }
        public static DependencyProperty val2HorizontalAlignmentProperty =
            DependencyProperty.Register("val2HorizontalAlignment", typeof(HorizontalAlignment), typeof(ccLblComboMul),
            new PropertyMetadata(HorizontalAlignment.Left));
        public HorizontalAlignment val2HorizontalAlignment
        {
            get { return (HorizontalAlignment)GetValue(val2HorizontalAlignmentProperty); }
            set { SetValue(val2HorizontalAlignmentProperty, value); }
        }
        public static DependencyProperty val3HorizontalAlignmentProperty =
            DependencyProperty.Register("val3HorizontalAlignment", typeof(HorizontalAlignment), typeof(ccLblComboMul),
            new PropertyMetadata(HorizontalAlignment.Left));
        public HorizontalAlignment val3HorizontalAlignment
        {
            get { return (HorizontalAlignment)GetValue(val3HorizontalAlignmentProperty); }
            set { SetValue(val3HorizontalAlignmentProperty, value); }
        }
        public static DependencyProperty val4HorizontalAlignmentProperty =
            DependencyProperty.Register("val4HorizontalAlignment", typeof(HorizontalAlignment), typeof(ccLblComboMul),
            new PropertyMetadata(HorizontalAlignment.Left));
        public HorizontalAlignment val4HorizontalAlignment
        {
            get { return (HorizontalAlignment)GetValue(val4HorizontalAlignmentProperty); }
            set { SetValue(val4HorizontalAlignmentProperty, value); }
        }
        public static DependencyProperty val5HorizontalAlignmentProperty =
            DependencyProperty.Register("val5HorizontalAlignment", typeof(HorizontalAlignment), typeof(ccLblComboMul),
            new PropertyMetadata(HorizontalAlignment.Left));
        public HorizontalAlignment val5HorizontalAlignment
        {
            get { return (HorizontalAlignment)GetValue(val5HorizontalAlignmentProperty); }
            set { SetValue(val5HorizontalAlignmentProperty, value); }
        }
        public static DependencyProperty val6HorizontalAlignmentProperty =
            DependencyProperty.Register("val6HorizontalAlignment", typeof(HorizontalAlignment), typeof(ccLblComboMul),
            new PropertyMetadata(HorizontalAlignment.Left));
        public HorizontalAlignment val6HorizontalAlignment
        {
            get { return (HorizontalAlignment)GetValue(val6HorizontalAlignmentProperty); }
            set { SetValue(val6HorizontalAlignmentProperty, value); }
        }
        #endregion

        #region colHeader
        public static DependencyProperty col0HeaderProperty =
            DependencyProperty.Register("col0Header", typeof(string), typeof(ccLblComboMul), new PropertyMetadata(""));
        public string col0Header
        {
            get { return (string)base.GetValue(col0HeaderProperty); }
            set { SetValue(col0HeaderProperty, value); }
        }
        public static DependencyProperty col1HeaderProperty =
            DependencyProperty.Register("col1Header", typeof(string), typeof(ccLblComboMul), new PropertyMetadata(""));
        public string col1Header
        {
            get { return (string)base.GetValue(col1HeaderProperty); }
            set { SetValue(col1HeaderProperty, value); }
        }
        public static DependencyProperty col2HeaderProperty =
            DependencyProperty.Register("col2Header", typeof(string), typeof(ccLblComboMul), new PropertyMetadata(""));
        public string col2Header
        {
            get { return (string)base.GetValue(col2HeaderProperty); }
            set { SetValue(col2HeaderProperty, value); }
        }
        public static DependencyProperty col3HeaderProperty =
            DependencyProperty.Register("col3Header", typeof(string), typeof(ccLblComboMul), new PropertyMetadata(""));
        public string col3Header
        {
            get { return (string)base.GetValue(col3HeaderProperty); }
            set { SetValue(col3HeaderProperty, value); }
        }
        public static DependencyProperty col4HeaderProperty =
            DependencyProperty.Register("col4Header", typeof(string), typeof(ccLblComboMul), new PropertyMetadata(""));
        public string col4Header
        {
            get { return (string)base.GetValue(col4HeaderProperty); }
            set { SetValue(col4HeaderProperty, value); }
        }
        public static DependencyProperty col5HeaderProperty =
            DependencyProperty.Register("col5Header", typeof(string), typeof(ccLblComboMul), new PropertyMetadata(""));
        public string col5Header
        {
            get { return (string)base.GetValue(col5HeaderProperty); }
            set { SetValue(col5HeaderProperty, value); }
        }
        public static DependencyProperty col6HeaderProperty =
            DependencyProperty.Register("col6Header", typeof(string), typeof(ccLblComboMul), new PropertyMetadata(""));
        public string col6Header
        {
            get { return (string)base.GetValue(col6HeaderProperty); }
            set { SetValue(col6HeaderProperty, value); }
        }
        public static DependencyProperty col7HeaderProperty =
            DependencyProperty.Register("col7Header", typeof(string), typeof(ccLblComboMul), new PropertyMetadata(""));
        public string col7Header
        {
            get { return (string)base.GetValue(col7HeaderProperty); }
            set { SetValue(col7HeaderProperty, value); }
        }
        #endregion

        #region colWidth
        public static DependencyProperty col0WidthProperty =
            DependencyProperty.Register("col0Width", typeof(double), typeof(ccLblComboMul), new PropertyMetadata(0.0));
        public double col0Width
        {
            get { return (double)base.GetValue(col0WidthProperty); }
            set { SetValue(col0WidthProperty, value); }
        }
        public static DependencyProperty col1WidthProperty =
            DependencyProperty.Register("col1Width", typeof(double), typeof(ccLblComboMul), new PropertyMetadata(0.0));
        public double col1Width
        {
            get { return (double)base.GetValue(col1WidthProperty); }
            set { SetValue(col1WidthProperty, value); }
        }
        public static DependencyProperty col2WidthProperty =
            DependencyProperty.Register("col2Width", typeof(double), typeof(ccLblComboMul), new PropertyMetadata(0.0));
        public double col2Width
        {
            get { return (double)base.GetValue(col2WidthProperty); }
            set { SetValue(col2WidthProperty, value); }
        }
        public static DependencyProperty col3WidthProperty =
            DependencyProperty.Register("col3Width", typeof(double), typeof(ccLblComboMul), new PropertyMetadata(0.0));
        public double col3Width
        {
            get { return (double)base.GetValue(col3WidthProperty); }
            set { SetValue(col3WidthProperty, value); }
        }
        public static DependencyProperty col4WidthProperty =
            DependencyProperty.Register("col4Width", typeof(double), typeof(ccLblComboMul), new PropertyMetadata(0.0));
        public double col4Width
        {
            get { return (double)base.GetValue(col4WidthProperty); }
            set { SetValue(col4WidthProperty, value); }
        }
        public static DependencyProperty col5WidthProperty =
            DependencyProperty.Register("col5Width", typeof(double), typeof(ccLblComboMul), new PropertyMetadata(0.0));
        public double col5Width
        {
            get { return (double)base.GetValue(col5WidthProperty); }
            set { SetValue(col5WidthProperty, value); }
        }
        public static DependencyProperty col6WidthProperty =
            DependencyProperty.Register("col6Width", typeof(double), typeof(ccLblComboMul), new PropertyMetadata(0.0));
        public double col6Width
        {
            get { return (double)base.GetValue(col6WidthProperty); }
            set { SetValue(col6WidthProperty, value); }
        }
        public static DependencyProperty col7WidthProperty =
            DependencyProperty.Register("col7Width", typeof(double), typeof(ccLblComboMul), new PropertyMetadata(0.0));
        public double col7Width
        {
            get { return (double)base.GetValue(col7WidthProperty); }
            set { SetValue(col7WidthProperty, value); }
        }
        #endregion

        #region valuePath
        public static DependencyProperty value0PathProperty =
            DependencyProperty.Register("value0Path", typeof(string), typeof(ccLblComboMul), new PropertyMetadata(""));
        public string value0Path
        {
            get { return (string)base.GetValue(value0PathProperty); }
            set { SetValue(value0PathProperty, value); }
        }
        public static DependencyProperty value1PathProperty =
            DependencyProperty.Register("value1Path", typeof(string), typeof(ccLblComboMul), new PropertyMetadata(""));
        public string value1Path
        {
            get { return (string)base.GetValue(value1PathProperty); }
            set { SetValue(value1PathProperty, value); }
        }
        public static DependencyProperty value2PathProperty =
            DependencyProperty.Register("value2Path", typeof(string), typeof(ccLblComboMul), new PropertyMetadata(""));
        public string value2Path
        {
            get { return (string)base.GetValue(value2PathProperty); }
            set { SetValue(value2PathProperty, value); }
        }
        public static DependencyProperty value3PathProperty =
            DependencyProperty.Register("value3Path", typeof(string), typeof(ccLblComboMul), new PropertyMetadata(""));
        public string value3Path
        {
            get { return (string)base.GetValue(value3PathProperty); }
            set { SetValue(value3PathProperty, value); }
        }
        public static DependencyProperty value4PathProperty =
            DependencyProperty.Register("value4Path", typeof(string), typeof(ccLblComboMul), new PropertyMetadata(""));
        public string value4Path
        {
            get { return (string)base.GetValue(value4PathProperty); }
            set { SetValue(value4PathProperty, value); }
        }
        public static DependencyProperty value5PathProperty =
            DependencyProperty.Register("value5Path", typeof(string), typeof(ccLblComboMul), new PropertyMetadata(""));
        public string value5Path
        {
            get { return (string)base.GetValue(value5PathProperty); }
            set { SetValue(value5PathProperty, value); }
        }
        public static DependencyProperty value6PathProperty =
            DependencyProperty.Register("value6Path", typeof(string), typeof(ccLblComboMul), new PropertyMetadata(""));
        public string value6Path
        {
            get { return (string)base.GetValue(value6PathProperty); }
            set { SetValue(value6PathProperty, value); }
        }
        public static DependencyProperty value7PathProperty =
            DependencyProperty.Register("value7Path", typeof(string), typeof(ccLblComboMul), new PropertyMetadata(""));
        public string value7Path
        {
            get { return (string)base.GetValue(value7PathProperty); }
            set { SetValue(value7PathProperty, value); }
        }
        #endregion

        #region cboTextChanged
        private void cboTextChanged(object sender, TextChangedEventArgs e)
        {
            Val1 = "";
            Val2 = "";
            Val3 = "";
            Val4 = "";
            Val5 = "";
            Val6 = "";
            if (!String.IsNullOrWhiteSpace(((sender as ComboBox).Text)))
            {
                //MODIFICADO
                if ((sender as ComboBox).SelectedIndex >= (sender as bcComboBox).FirstItem)
                {
                    switch (val1Path)
                    {
                        case "ValStr0":
                            Val1 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr0.Trim() as string;
                            break;
                        case "ValStr1":
                            Val1 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr1.Trim() as string;
                            break;
                        case "ValStr2":
                            Val1 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr2.Trim() as string;
                            break;
                        case "ValStr3":
                            Val1 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr3.Trim() as string;
                            break;
                        case "ValStr4":
                            Val1 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr4.Trim() as string;
                            break;
                        case "ValStr5":
                            Val1 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr5.Trim() as string;
                            break;
                        case "ValStr6":
                            Val1 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr6.Trim() as string;
                            break;
                    }
                    switch (val2Path)
                    {
                        case "ValStr0":
                            Val2 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr0.Trim() as string;
                            break;
                        case "ValStr1":
                            Val2 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr1.Trim() as string;
                            break;
                        case "ValStr2":
                            Val2 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr2.Trim() as string;
                            break;
                        case "ValStr3":
                            Val2 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr3.Trim() as string;
                            break;
                        case "ValStr4":
                            Val2 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr4.Trim() as string;
                            break;
                        case "ValStr5":
                            Val2 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr5.Trim() as string;
                            break;
                        case "ValStr6":
                            Val2 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr6.Trim() as string;
                            break;
                    }
                    switch (val3Path)
                    {
                        case "ValStr0":
                            Val3 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr0.Trim() as string;
                            break;
                        case "ValStr1":
                            Val3 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr1.Trim() as string;
                            break;
                        case "ValStr2":
                            Val3 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr2.Trim() as string;
                            break;
                        case "ValStr3":
                            Val3 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr3.Trim() as string;
                            break;
                        case "ValStr4":
                            Val3 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr4.Trim() as string;
                            break;
                        case "ValStr5":
                            Val3 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr5.Trim() as string;
                            break;
                        case "ValStr6":
                            Val3 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr6.Trim() as string;
                            break;
                    }
                    switch (val4Path)
                    {
                        case "ValStr0":
                            Val4 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr0.Trim() as string;
                            break;
                        case "ValStr1":
                            Val4 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr1.Trim() as string;
                            break;
                        case "ValStr2":
                            Val4 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr2.Trim() as string;
                            break;
                        case "ValStr3":
                            Val4 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr3.Trim() as string;
                            break;
                        case "ValStr4":
                            Val4 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr4.Trim() as string;
                            break;
                        case "ValStr5":
                            Val4 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr5.Trim() as string;
                            break;
                        case "ValStr6":
                            Val4 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr6.Trim() as string;
                            break;
                    }
                    switch (val5Path)
                    {
                        case "ValStr0":
                            Val5 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr0.Trim() as string;
                            break;
                        case "ValStr1":
                            Val5 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr1.Trim() as string;
                            break;
                        case "ValStr2":
                            Val5 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr2.Trim() as string;
                            break;
                        case "ValStr3":
                            Val5 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr3.Trim() as string;
                            break;
                        case "ValStr4":
                            Val5 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr4.Trim() as string;
                            break;
                        case "ValStr5":
                            Val5 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr5.Trim() as string;
                            break;
                        case "ValStr6":
                            Val5 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr6.Trim() as string;
                            break;
                    }
                    switch (val6Path)
                    {
                        case "ValStr0":
                            Val6 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr0.Trim() as string;
                            break;
                        case "ValStr1":
                            Val6 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr1.Trim() as string;
                            break;
                        case "ValStr2":
                            Val6 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr2.Trim() as string;
                            break;
                        case "ValStr3":
                            Val6 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr3.Trim() as string;
                            break;
                        case "ValStr4":
                            Val6 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr4.Trim() as string;
                            break;
                        case "ValStr5":
                            Val6 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr5.Trim() as string;
                            break;
                        case "ValStr6":
                            Val6 = ((sender as ComboBox).SelectedItem as Edl256.edComboBox).ValStr6.Trim() as string;
                            break;
                    }
                }
            }
        }
        #endregion
    }
}

