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
using System.Windows.Controls.Primitives;
using System.Reflection;
using System.Globalization;

namespace Wpf256.CustomControls
{
    public class dgComboBox : ComboBox
    {
        #region Parameters
        /// <summary>
        /// Parameters
        /// </summary>
        /// -- cboSetDataGridColumnEdit, si se establece como true (ej prodgProductSerStyle) significa que el valor de este
        ///     control se utilizara para ejecutar el metodo SetDataGridColumnEdit del datagrid que a su vez llamara al 
        ///     evento DataGridColumnEditEvent y determinara si la propiedad readonly en el resto de las columnas del grid
        /// -- cboIsPreLoaded, carga todos los elementos de la coleccion, recomendado para colecciones menores 1000 elementos
        ///     GetList se carga desde el evento GotFocus una unica vez, de lo contrario se cargara en el evento KeyUp
        ///     cuando se detecte que debe actualizarce la busqueda, en el caso de Productos IsPreLoaded=false y la 
        ///     coleccion se volvera a cargar si cambia la primer letra ingresada
        /// -- cboStringCollection, permite cargar la coleccion por un string con las elementos separados por coma///     
        /// -- cboParentName, se utiliza para obtener el nombre del control desde el item padre, cuando se
        ///     consulta una factura, productname se obtiene desde la vista del detalle del comprobante
        ///     sin necesidad que el control tenga que hacer una busqueda en la bd, es similar a lo que
        ///     hace el evento targetupdate para las colecciones grandes como localidades, produtos, etc
        /// -- IsReadOnly no se permite editar en el textbox, se utilizara en los combos de opciones predefinidas, por ej
        ///     en las opciones de tipo de reporte, ordenado por, etc, tambien puede aplicarse a colecciones menores
        ///     al no poder editar no se permiten busqueda por texto ingresado
        /// -- cboIsEnabledDoubleClickClearText, permite limpiar el control con dobleclick, de este modo se asignara el valor
        ///     cero al control, luego la coleccion se limpiara o no de acuerdo a lo descripto anteriormente     
        /// -- cboMaxItemsCollections, es la cantidad maxima de elementos que se mostrararn en DropDown, esta seteado en 30
        ///     si es una lista precargada IsPreLoaded=true y _Items.Count es menor o igual MaxItemsCollection no se 
        ///     permitira que se borre la coleccion con dobleclick porque no tiene sentido vaciarla para recargarla ya
        ///     que los elementos posibles fueron agregados en la carga inicial
        /// -- cboMinLengthToSearch, establece la cantidad de caracteres que deberan ser tipeados para disparar la busqueda
        ///     en al coleccion o en GetList a traves de TextSearch, para el caso de coleccioenes menoes ya precargadas 
        ///     este valor sera cero, de lo contrario se utilizara para activar la actualizacion de la coleccion en casos
        ///     como productos su valor sera 1, en lotes 2 y en series 17, evitando de este modo cargar colecciones grandes
        ///     como podria darse si su valor fuera 1 y en la busqueda de series traeria todas las series que empiezan con 1
        /// -- cboIsDeviceKeyPressEnabled, si su valor es true significa que se permite la edicion del textbox a traves de
        ///     dispositivos tales como lectores de codigos de barras, de ser asi, se evaluara de acuerdo al tiempo 
        ///     transcurrido entre caracteres tecleados si los mismos fueron ingresados manualmente o no, luego para los casos
        ///     de ingresos manuales la busqueda se disparara por cada caracter ingresado a partir del minimo establecido
        ///     en MinLengthToSearch, pero si se evaluo que el ingreso es automatico por medio de algun dispositivo solo se 
        ///     disparara la busqueda luego de detectar el enter, de este modo cuando leamos una serie por su etiqueta a 
        ///     traves de un lector de codigos de barras la busqueda se disparara solo despues de leer toda la etiqueta 
        /// -- cboDeviceKeyPressOnly, solo permite ingreso de texto a traves de dispositivos impidiendo el tipeo manual
        /// -- cboIsEnterSearch, solo se lanzara la busqueda despues de presionar enter (ProdSerials)
        /// -- cboIsNumericSearch, si se habilita esta opcion se evaluara si el valor tecleado es numerico, en tal caso
        ///     espera hasta la confirmacion por enter para iniciar la busqueda por el ide ingresado
        #endregion

        #region Properties
        public static DependencyProperty cboAllowInactiveEditActionProperty =
            DependencyProperty.Register("cboAllowInactiveEditAction", typeof(bool), typeof(dgComboBox), new PropertyMetadata(false));
        public bool cboAllowInactiveEditAction
        {
            get { return (bool)GetValue(cboAllowInactiveEditActionProperty); }
            set { SetValue(cboAllowInactiveEditActionProperty, value); }
        }
        public static DependencyProperty cboActiveOnlyProperty =
            DependencyProperty.Register("cboActiveOnly", typeof(bool), typeof(dgComboBox), new PropertyMetadata(false));
        public bool cboActiveOnly
        {
            get { return (bool)GetValue(cboActiveOnlyProperty); }
            set { SetValue(cboActiveOnlyProperty, value); }
        }

        public static DependencyProperty dtgRowResetProperty =
            DependencyProperty.Register("dtgRowReset", typeof(bool), typeof(dgComboBox), new PropertyMetadata(false));
        public bool dtgRowReset
        {
            get { return (bool)GetValue(dtgRowResetProperty); }
            set { SetValue(dtgRowResetProperty, value); }
        }
        public static DependencyProperty cboAlternativeSecondSearchProperty =
            DependencyProperty.Register("cboAlternativeSecondSearch", typeof(bool), typeof(dgComboBox), new PropertyMetadata(true));
        public bool cboAlternativeSecondSearch
        {
            get { return (bool)GetValue(cboAlternativeSecondSearchProperty); }
            set { SetValue(cboAlternativeSecondSearchProperty, value); }
        }
        public static DependencyProperty cboPostSearchProperty =
            DependencyProperty.Register("cboPostSearch", typeof(bool), typeof(dgComboBox), new PropertyMetadata(false));
        public bool cboPostSearch
        {
            get { return (bool)GetValue(cboPostSearchProperty); }
            set { SetValue(cboPostSearchProperty, value); }
        }
        public static DependencyProperty cboSetDataGridColumnEditProperty =
            DependencyProperty.Register("cboSetDataGridColumnEdit", typeof(bool), typeof(dgComboBox), new PropertyMetadata(false));
        public bool cboSetDataGridColumnEdit
        {
            get { return (bool)GetValue(cboSetDataGridColumnEditProperty); }
            set { SetValue(cboSetDataGridColumnEditProperty, value); }
        }
        public static DependencyProperty cboIsPreLoadedProperty =
            DependencyProperty.Register("cboIsPreLoaded", typeof(bool), typeof(dgComboBox), new PropertyMetadata(true));
        public bool cboIsPreLoaded
        {
            get { return (bool)GetValue(cboIsPreLoadedProperty); }
            set { SetValue(cboIsPreLoadedProperty, value); }
        }
        public static DependencyProperty cboStringCollectionProperty =
            DependencyProperty.Register("cboStringCollection", typeof(string), typeof(dgComboBox), new PropertyMetadata(""));
        public string cboStringCollection
        {
            get { return ((string)base.GetValue(cboStringCollectionProperty)); }
            set { SetValue(cboStringCollectionProperty, value); }
        }
        public static DependencyProperty cboParentNameProperty =
            DependencyProperty.Register("cboParentName", typeof(string), typeof(dgComboBox), new UIPropertyMetadata(""));
        public string cboParentName
        {
            get { return (string)base.GetValue(cboParentNameProperty); }
            set { SetValue(cboParentNameProperty, value); }
        }
        public static DependencyProperty cboMaxItemsCollectionProperty =
            DependencyProperty.Register("cboMaxItemsCollection", typeof(int), typeof(dgComboBox), new PropertyMetadata(30));
        public int cboMaxItemsCollection
        {
            get { return (int)GetValue(cboMaxItemsCollectionProperty); }
            set { SetValue(cboMaxItemsCollectionProperty, value); }
        }
        public static DependencyProperty cboIsEnabledDoubleClickClearTextProperty =
            DependencyProperty.Register("cboIsEnabledDoubleClickClearText", typeof(bool), typeof(dgComboBox), new PropertyMetadata(true));
        public bool cboIsEnabledDoubleClickClearText
        {
            get { return (bool)GetValue(cboIsEnabledDoubleClickClearTextProperty); }
            set { SetValue(cboIsEnabledDoubleClickClearTextProperty, value); }
        }
        public static DependencyProperty cboMinLengthToSearchProperty =
            DependencyProperty.Register("cboMinLengthToSearch", typeof(int), typeof(dgComboBox), new UIPropertyMetadata(1));
        public int cboMinLengthToSearch
        {
            get { return (int)base.GetValue(cboMinLengthToSearchProperty); }
            set { SetValue(cboMinLengthToSearchProperty, value); }
        }
        public static DependencyProperty cboIsEnterSearchProperty =
            DependencyProperty.Register("cboIsEnterSearch", typeof(bool), typeof(dgComboBox), new UIPropertyMetadata(false));
        public bool cboIsEnterSearch
        {
            get { return (bool)base.GetValue(cboIsEnterSearchProperty); }
            set { SetValue(cboIsEnterSearchProperty, value); }
        }
        public static DependencyProperty cboIsNumericSearchProperty =
            DependencyProperty.Register("cboIsNumericSearch", typeof(bool), typeof(dgComboBox), new UIPropertyMetadata(false));
        public bool cboIsNumericSearch
        {
            get { return (bool)base.GetValue(cboIsNumericSearchProperty); }
            set { SetValue(cboIsNumericSearchProperty, value); }
        }
        public static DependencyProperty cboIsDeviceKeyPressEnabledProperty =
            DependencyProperty.Register("cboIsDeviceKeyPressEnabled", typeof(bool), typeof(dgComboBox), new UIPropertyMetadata(false));
        public bool cboIsDeviceKeyPressEnabled
        {
            get { return (bool)base.GetValue(cboIsDeviceKeyPressEnabledProperty); }
            set { SetValue(cboIsDeviceKeyPressEnabledProperty, value); }
        }
        public static DependencyProperty cboDeviceKeyPressOnlyProperty =
            DependencyProperty.Register("cboDeviceKeyPressOnly", typeof(bool), typeof(dgComboBox), new UIPropertyMetadata(false));
        public bool cboDeviceKeyPressOnly
        {
            get { return (bool)base.GetValue(cboDeviceKeyPressOnlyProperty); }
            set { SetValue(cboDeviceKeyPressOnlyProperty, value); }
        }
        public static DependencyProperty cboParameterProperty =
            DependencyProperty.Register("cboParameter", typeof(string), typeof(dgComboBox), new PropertyMetadata(""));
        public string cboParameter
        {
            get { return ((string)base.GetValue(cboParameterProperty)); }
            set { SetValue(cboParameterProperty, value); }
        }
        public static DependencyProperty cboSelectFirsItemProperty =
            DependencyProperty.Register("cboSelectFirsItem", typeof(bool), typeof(dgComboBox), new PropertyMetadata(false));
        public bool cboSelectFirsItem
        {
            get { return (bool)GetValue(cboSelectFirsItemProperty); }
            set { SetValue(cboSelectFirsItemProperty, value); }
        }
        public static DependencyProperty cboLoadAllProperty =
            DependencyProperty.Register("cboLoadAll", typeof(bool), typeof(dgComboBox), new PropertyMetadata(false));
        public bool cboLoadAll
        {
            get { return (bool)GetValue(cboLoadAllProperty); }
            set { SetValue(cboLoadAllProperty, value); }
        }
        #endregion

        #region Fields
        private bool IsDoubleClickEnabled = true;
        //se pone en falso si hago doble clik con drowopened=true para que se entienda
        //que el doble click solo se uso para seleccionar un item del combo y no para
        //borrar el renglon
        public bool AlternativeSearch;
        private bool AlternativePostSearch;
        private KeyEventArgs eKey;
        private Key LastKey;
        public int contador;
        protected bool ExecSelectionChanged = true;
        private bool InSearching = false;
        public cnChildForm ucParent;
        public int dgParentSelectedIndex;
        public Edl256.edComboBox oEntity;
        public bcDataGrid dgParent;
        public bool IsLoadData = false;
        public double OriginalWidth = 0;
        public double OriginalFont = 0;
        public int FirstItem = 0;
        double _dropdownitemheight = 20;

        public List<Edl256.edComboBox> _oItems = new List<Edl256.edComboBox>();
        private bool IsDropDownOpened = false;

        public bool DeviceKeyPressOnly = false;
        private DateTime IniTextChangeTime;
        private DateTime EndTextChangeTime;
        private bool EvaluateTextChange;
        private bool HumanKeyPress = true;

        private string TextEnterSearch = "";
        private bool EnterSearch = false;
        private bool SearchEnter = false;
        public string SearchText = "";
        public bool SearchByID = false;
        private bool SearchByNumeric = false;
        public bool SelectFirstFoundItemInDropDownList = true;
        public bool IsValFocus = false;
        private bool SearchError = false;
        public bool IsKeyBinding = false;

        private bool IsValueChanged = true;
        public string ValidMsg = "";
        public string AlertMsg = "";
        private int Index;
        private string SelectedId;
        #endregion

        public System.ComponentModel.BackgroundWorker RunProcess = new System.ComponentModel.BackgroundWorker();
        public dgComboBox()
        {
            IsEditable = true;
            IsTextSearchEnabled = false;
            StaysOpenOnEdit = true;
            MaxDropDownHeight = cboMaxItemsCollection * _dropdownitemheight;
            SizeChanged += OnSizeChanged;
            SelectionChanged += OnSelectionChanged;
            DropDownOpened += OnDropDownOpened;
            DropDownClosed += OnDropDownClosed;
            MouseDoubleClick += OnMouseDoubleClick;
            GotFocus += OnGotFocus;
            KeyUp += OnKeyUp;
            LostFocus += OnLostFocus;
            Loaded += OnLoaded;
            PreviewKeyDown += OnPreviewKeyDown;
            RunProcess.DoWork += new System.ComponentModel.DoWorkEventHandler(RunProcess_DoWork);
            RunProcess.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(RunProcess_RunWorkerCompleted);
        }

        #region RunProcess_DoWork
        public virtual void RunProcess_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e) { }
        #endregion

        #region RunProcess_RunWorkerCompleted
        public virtual void RunProcess_RunWorkerCompleted(object sender, System.ComponentModel.RunWorkerCompletedEventArgs e) { }
        #endregion

        #region OnPreviewKeyDown
        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            LastKey = e.Key;
            base.OnPreviewKeyDown(e);
        }
        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (ucParent == null)
            {
                ucParent = ControlsHelper.FindParentcnChildForm(this);
            }
            SearchByNumeric = false;
            try
            {
                if (!string.IsNullOrWhiteSpace(Text) & string.IsNullOrWhiteSpace(SearchText))
                {
                    if (((BaseHelper.IsNumeric(Text) & cboIsNumericSearch) || cboIsEnterSearch) & e.Key == Key.Enter)
                    {
                        SearchByEnter();
                    }
                }
            }
            catch { }
        }
        #endregion

        #region SearchByEnter
        public void SearchByEnter()
        {
            if (cboIsPreLoaded)
            {
                int IsFound = 0;
                int i = 0;
                int j = 0;
                foreach (Edl256.edComboBox oEntity in Items)
                {
                    if (oEntity.IsHeader != "true" & oEntity.IdInt == Wpf256.BaseHelper.ConvertToInt32(Text.ToString()))
                    {
                        IsFound++;
                        i = j;
                        if (SelectFirstFoundItemInDropDownList)
                            break;
                    }
                    j++;
                }
                SelectedIndex = IsFound == 1 ? i : -1;
                if (IsFound == 0) Text = "";
            }
            else
            {
                SearchText = Text.ToString().Trim();
                SearchByNumeric = true;
                SearchByID = false;
                IsDropDownOpen = false;
                _oItems.Clear();
                Items.Clear();
                ExecGetList();
                if (ValidMsg != "")
                {
                    if (ValidPassword)
                    {
                        ucParent = ControlsHelper.FindParentcnChildForm(this);
                        CustomControls.TaskDialog.ShowPassword(ucParent, ValidMsg);
                    }
                    else
                        CustomControls.TaskDialog.Show("NO SE OBTUVO UN ELEMENTO VALIDO", ValidMsg);
                    ValidMsg = "";
                }
                GetValueDisplayPath();
                EnterSearch = true;
                TextEnterSearch = Text.ToString().Trim();
                if (_oItems.Count == 0)
                {
                    Text = "";
                    SearchError = true;
                }
                else
                {
                    LoadItems(_oItems, false);
                    IsDropDownOpen = true;
                    if ((AlternativeSearch || AlternativePostSearch) & cboPostSearch & Items.Count == FirstItem + 1)
                    {
                        SelectedIndex = FirstItem;
                    }
                }
            }
        }
        #endregion

        #region LoadItems
        private void LoadItems(List<Edl256.edComboBox> oItems, bool ctrMaxItemsCollection)
        {
            Items.Clear();
            if (oItems.Count > 0)
            {
                AddHeader();
            }
            Index = -1;
            int i = FirstItem;
            foreach (Edl256.edComboBox oEntity in oItems)
            {
                if (oEntity.Active == true || !cboActiveOnly)
                {
                    oEntity.IsEnabled = !cboAllowInactiveEditAction &
                        ((dgParent.FormAction == Wpf256.Forms.Action.Insert ||
                        dgParent.FormAction == Wpf256.Forms.Action.Update)) ? oEntity.Active : true;
                    Index++;
                    if (ctrMaxItemsCollection & cboMaxItemsCollection != 0 & i > cboMaxItemsCollection)
                        break;
                    else
                        Items.Add(oEntity);
                    if (!String.IsNullOrEmpty(SelectedId))
                    {
                        if (oEntity.IdInt.ToString() == SelectedId || oEntity.IdStr == SelectedId)
                            Index = i;
                    }
                    i++;

                }
            }
            ctrMaxItemsCollection = true;
        }
        #endregion

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            contador = 0;
            GetValueDisplayPath();
            KeyBindingsHelper.AddKeyBinding(this, new WritedgComboBoxCommand());
            if (ucParent == null)
            {
                ucParent = ControlsHelper.FindParentcnChildForm(this);
            }
            if (dgParent == null)
            {
                dgParent = ControlsHelper.FindParentbcDataGrid(this);
            }
            MaxDropDownHeight = cboMaxItemsCollection * _dropdownitemheight;
            AddHandler(System.Windows.Controls.Primitives.TextBoxBase.TextChangedEvent,
                new System.Windows.Controls.TextChangedEventHandler(TextBoxBase_TextChanged));
        }
        #endregion

        #region GetValueDisplayPath
        private void GetValueDisplayPath()
        {
            SetValueDisplayPath();
            if (SelectedValuePath == "")
                SelectedValuePath = "IdInt";
            if (DisplayMemberPath == "")
                DisplayMemberPath = "Name";
        }
        #endregion

        #region TextBoxBase_TextChanged
        private void TextBoxBase_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (cboIsDeviceKeyPressEnabled)
            {
                HumanKeyPress = false;
                int Length = Text.Length;
                if (!EvaluateTextChange & Length >= 1)
                {
                    IniTextChangeTime = DateTime.Now;
                    EvaluateTextChange = true;
                }
                else
                {
                    if (Length >= 1)
                    {
                        EndTextChangeTime = DateTime.Now;
                        int MilliSeconds = (EndTextChangeTime - IniTextChangeTime).Milliseconds;
                        if (MilliSeconds >= bcApplication.MilliSecondHumanKeyPress)
                        {
                            //DEJO QUE SIEMPRE SEA FALSO PORQUE SINO NO ME LEE BIEN LAS SERIES
                            //HumanKeyPress = true;
                            EvaluateTextChange = false;
                        }
                    }
                }
                if (Length == 0)
                    EvaluateTextChange = false;
                if (DeviceKeyPressOnly & HumanKeyPress)
                {
                    CustomControls.TaskDialog.ShowWarning("INGRESO INVALIDO", "NO SE PERMITE CARGAR DATOS MANUALMENTE");
                    Text = "";
                }
            }
            else
            {
                //con esto solucione la falla que se observaba al cargar una droga ejemplo
                //ciproterona, si voy presionando lentamente c i p, despues de la tercer
                //letra el cursor se iba a la izquierda por lo tanto al escribir la r
                //en vez de quedar cipr quedaba rcip, con esta funcion mantengo siempre
                //el cursor a la derecha y la progresion de la escritura se hace correctamente
                var txt = (TextBox)this.Template.FindName("PART_EditableTextBox", this);
                if (txt != null)
                    txt.SelectionStart = txt.Text.Length;
            }
        }
        #endregion

        #region OnSelectionChanged
        private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // REVISAR //
            //lo utilizo para generar un evento por el cambio de valor de una propiedad
            //CurrentSelectedValue = SelectedValue;
            if (dgParent == null)
            {
                dgParent = ControlsHelper.FindParentbcDataGrid(this);
            }
            // solo aplico valuechanged si estoy fuera del scroll de la lista de opciones
            // de lo contrario actualizaria el renglon del grid cada vez que cambio de fila
            // y hace que se ponga muy lento, de este modo solo actualiza el renglon del 
            // grid luego de seleccionar un item, el cambio del valor actualizara el 
            // renglon del grid en el evento dropdownclosed
            if (ExecSelectionChanged & dgParent.cboExecSelectionChanged)
            {
                if (!IsDropDownOpen || cboIsPreLoaded)
                {
                    if (Items.Count > 0 & SelectedIndex >= 0)
                        oEntity = (Edl256.edComboBox)Items[SelectedIndex];
                    else
                        oEntity = new Edl256.edComboBox();
                    if (IsValueChanged)
                    {
                        if (SelectedIndex > -1)
                            ValueChanged();
                    }
                    IsValueChanged = true;
                }
                else
                {
                    // esto lo utilizo para evitar que pase al proximo control 
                    // cuando di enter y elegi un item del dropdown ver */*
                    // no estoy seguro si solo debo aplicarlo cuando cboSetDataGridColumnEdit=true
                    // tendria sentido que fuese asi porque valuechanged lo podria tomar en este
                    // evento aunque ya se pase de control, pero esto evita precisamente el
                    // pase de control para aplicar antes SetDataGridColumnEdit
                    if (cboMinLengthToSearch != 0 & cboSetDataGridColumnEdit)
                    {
                        dgParent.IsEnabledKeyEnterMoveFocus = false;
                    }
                }
            }
        }
        #endregion

        #region OnDropDownClosed
        private void OnDropDownClosed(object sender, EventArgs e)
        {
            if (LastKey != Key.Escape)
            {
                if (Items.Count > 0 & SelectedIndex >= 0)
                    oEntity = (Edl256.edComboBox)Items[SelectedIndex];
                else
                {
                    if (Items.Count == FirstItem + 1)
                        oEntity = (Edl256.edComboBox)Items[FirstItem];
                    else
                        oEntity = new Edl256.edComboBox();
                }
                if (cboMinLengthToSearch == 0 || dgParent.ExecGetPostList)
                {
                    if (SelectedIndex > -1)
                        ValueChanged();
                    IsValueChanged = false;
                    if (cboSetDataGridColumnEdit)
                    {
                        if (Items.Count > 0)
                            oEntity = (Edl256.edComboBox)Items[Items.Count - 1];
                        else
                            oEntity = new Edl256.edComboBox();
                        dgParent.SetDataGridColumnEdit(oEntity);
                        dgParent.IsEnabledKeyEnterMoveFocus = true;
                        if (dgParent.CurrentColumn != null)
                        {
                            if (dgParent.CurrentColumn.DisplayIndex == dgParent.FirstColumnEditable &
                                dgParent.CurrentColumn.DisplayIndex == dgParent.LastColumnEditable)
                            {
                                ControlsHelper.SendKey(Key.Enter);
                            }
                        }
                    }
                }
                else
                {
                    // aqui atrapo la salida del item seleccionado del dropdown
                    // luego de actualizar sus datos paso al proximo control */*
                    // no estoy seguro si solo debo aplicarlo cuando cboSetDataGridColumnEdit=true
                    if ((!dgParent.IsEnabledKeyEnterMoveFocus & (_oItems.Count > 1 || AlternativeSearch || AlternativePostSearch) & cboSetDataGridColumnEdit)
                             || (dgParent.IsEnabledKeyEnterMoveFocus & _oItems.Count > 1)
                             || (!dgParent.IsEnabledKeyEnterMoveFocus & _oItems.Count > 1 & cboIsEnterSearch))
                    {
                        if (SelectedIndex > -1)
                        {
                            if ((AlternativeSearch || AlternativePostSearch) & cboPostSearch)
                            {
                                ValueChanged();
                                GetPostList();
                            }
                            else
                            {
                                dgParent.IsEnabledKeyEnterMoveFocus = true;
                                ValueChanged();
                                dgParent.SetDataGridColumnEdit(oEntity);
                                if (eKey != null)
                                    dgParent.MoveFocusNavigation(eKey);
                            }
                        }
                    }
                }
                dgParent.cboExcludeItems.Clear();
            }
        }
        #endregion

        #region OnGotFocus
        private void OnGotFocus(object sender, RoutedEventArgs e)
        {
            //var txt = (TextBox)this.Template.FindName("PART_EditableTextBox", this);
            //if (txt != null)
            //{
            //    txt.CharacterCasing = CharacterCasing.Upper;
            //}

            InSearching = false;
            GetValueDisplayPath();
            IsDropDownOpen = false;
            if (ucParent == null)
            {
                ucParent = ControlsHelper.FindParentcnChildForm(this);
            }
            if (dgParent == null)
            {
                dgParent = ControlsHelper.FindParentbcDataGrid(this);
            }

            if (dgParent.ExecGetPostList)
            {
                GetPostList();
                return;
            }

            dgParent.cboExecSelectionChanged = true;
            dgParentSelectedIndex = dgParent.SelectedIndex;
            dgParent.IsEnabledKeyEnterMoveFocus = cboIsNumericSearch || cboIsEnterSearch ? false : true;
            SearchByID = false;
            SelectedId = "";
            if (SelectedValue != null) SelectedId = SelectedValue.ToString();

            #region Cargar Lista
            /// en el caso de listas precargadas las mismas se encontraran vacias si es
            /// la primera vez que se hace foco y si se vuelve al control desde una fila
            /// diferente
            if (_oItems.Count == 0)
            {
                if (cboIsPreLoaded)
                {
                    if (cboStringCollection.Length != 0)
                        StrLoaded(cboStringCollection.Split(','));
                    else
                    {
                        ExecGetList();
                        LoadItems(_oItems, true);
                    }
                }
                else
                {
                    /// en el caso de lista que no son precargadas se creara una sola lista con un unico
                    /// valor que se obtiene buscando con id, esto es necesario cuando volvemos al control
                    /// desde una fila diferente.
                    if (SelectedId != "" & SelectedId != "0")
                    {
                        //CORREGIR vuelve a la primer columna CUANDO SE CAMBIA DE FILA
                        IsValueChanged = false;
                        SearchByID = true;
                        SearchText = SelectedId;
                        ExecGetList();
                        if (_oItems.Count == 1)
                        {
                            Edl256.edComboBox oEntity = (Edl256.edComboBox)_oItems[0];
                            AddHeader();
                            Items.Add(oEntity);
                        }
                    }
                    else
                    {
                        #region Busqueda Automatica
                        if (cboMinLengthToSearch == 0)
                        {
                            SearchText = Text.ToString().Trim();
                            _oItems.Clear();
                            ExecGetList();
                            if (ValidMsg != "")
                            {
                                CustomControls.TaskDialog.Show("NO SE OBTUVO UN ELEMENTO VALIDO", ValidMsg);
                                ValidMsg = "";
                            }
                            GetValueDisplayPath();
                            EnterSearch = true;
                            TextEnterSearch = Text.ToString().Trim();
                            if (_oItems.Count == 0)
                            {
                                Text = "";
                                SearchError = true;
                                Items.Clear();
                            }
                            else
                            {
                                if (_oItems.Count > 0 & Items.Count == 0)
                                {
                                    //--ANULO ExecSelectionChanged false y true porque dgBatcth 
                                    //--con un solo item no ejecutaba valuechanged
                                    //ExecSelectionChanged = false;
                                    LoadItems(_oItems, false);
                                    if (SelectedIndex < 0)
                                        SelectedIndex = FirstItem;
                                    //ExecSelectionChanged = true;
                                    //-- ------------------------------------------------------
                                    // siempre elijo el primer item porque si le doy enter ya me carga el primero de la lista
                                    if (_oItems.Count == 1)
                                        ControlsHelper.SendKey(Key.Tab);
                                    else
                                        IsDropDownOpen = true;
                                }
                            }
                        }
                        #endregion
                    }
                }
            }
            #endregion

            #region seleccionar item
            //cuando se vuelve al control procediendo desde otra fila, el mismo debe recargar su
            //lista como hacen en el codigo anterior porque la misma se encuentra vacia
            //luego con el codigo siguiente se selecciona el item que corresponda y se evita
            //que displayvalue sea igual edl256.edcombobox
            if (IsReadOnly)
            {
                int j = -1;
                if (_oItems.Count > 0 & Items.Count == 0)
                {
                    LoadItems(_oItems, false);
                }
                if (!String.IsNullOrEmpty(SelectedId) & SelectedId != "0")
                {
                    for (int i = 0; i < _oItems.Count; i++)
                    {
                        if (_oItems[i].IdInt.ToString() == SelectedId || _oItems[i].IdStr == SelectedId)
                        {
                            j = i + FirstItem;
                            break;
                        }
                    }
                }
                SelectedIndex = j;
            }
            else
            {
                if (!String.IsNullOrEmpty(SelectedId) & SelectedId != "0")
                {
                    IsValueChanged = false;
                    Items.Clear();
                    IsValueChanged = false;
                    if (_oItems.Count <= cboMaxItemsCollection)
                    {
                        LoadItems(_oItems, true);
                        for (int i = 0; i < _oItems.Count; i++)
                        {
                            if (_oItems[i].IdInt.ToString() == SelectedId || _oItems[i].IdStr == SelectedId)
                            {
                                Index = i + FirstItem;
                                break;
                            }
                        }
                        SelectedIndex = Index;
                    }
                    else
                    {
                        if (_oItems.Count != 0)
                        {
                            if (_oItems.Where(x => x.IdInt.ToString() == SelectedId || x.IdStr == SelectedId).Count() > 0)
                            {
                                Edl256.edComboBox oEnt = (Edl256.edComboBox)_oItems.Where(x => x.IdInt.ToString() == SelectedId || x.IdStr == SelectedId).First();
                                if (oEnt != null) Items.Add(oEnt);
                            }
                            SelectedIndex = Items.Count - 1;
                        }
                    }
                }
                else
                {
                    if (_oItems.Count > 0 & Items.Count == 0)
                    {
                        LoadItems(_oItems, true);
                        SelectedIndex = -1;
                    }
                }
            }
            #endregion
        }
        #endregion

        #region OnKeyUp
        public Key KeyPostSearch;

        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            #region Inicializar
            LastKey = e.Key;
            if (e.Key == Key.Escape)
            {
                Text = "";
                ResetSearch();
                return;
            }
            if (dgParent.ExecGetPostList || cboMinLengthToSearch == 0)
            {
                dgParent.ExecGetPostList = false;
                return;
            }
            if (e.Key == Key.Multiply || e.Key == Key.Subtract)
            {
                KeyPostSearch = e.Key;
                AlternativeSearch = e.Key == Key.Multiply ? true : false;
                AlternativePostSearch = e.Key == Key.Subtract ? true : false;
                Text = "";
            }
            eKey = e;
            bool IsNumeric = Text == null ? false : BaseHelper.IsNumeric(Text.ToString().Trim());
            #endregion

            #region Search
            if (!SearchByNumeric)
            {
                if (!IsReadOnly)
                {
                    #region GetList !IsPreLoaded
                    EnterSearch = false;
                    SearchEnter = false;
                    if (!cboIsPreLoaded)
                    {
                        if (Text != null)
                        {
                            //IsKeyBinding = Text.Length == 1 ? false : IsKeyBinding;
                            if (IsNumeric & cboIsNumericSearch)
                            {
                                SearchByNumeric = true;
                                if (e.Key != System.Windows.Input.Key.Down & e.Key != System.Windows.Input.Key.Up)
                                    IsDropDownOpen = false;
                            }
                            if ((e.Key == System.Windows.Input.Key.Enter & SearchByNumeric) ||
                                (((!InSearching & Text.ToString().Trim().Length >= cboMinLengthToSearch) ||
                                Text.ToString().Trim().Length == cboMinLengthToSearch) & HumanKeyPress & !SearchByNumeric))
                            {
                                int lengthText = Text.ToString().Trim().Length;
                                int lengthPreviewSearch = TextEnterSearch.Length;
                                SearchEnter = true;
                                SearchError = false;
                                if (!String.IsNullOrEmpty(TextEnterSearch) & !String.IsNullOrEmpty(Text)
                                    & lengthText >= lengthPreviewSearch)
                                {
                                    int length = lengthText < lengthPreviewSearch ? lengthText : lengthPreviewSearch;
                                    if (TextEnterSearch.Substring(0, length).ToUpper() == Text.Substring(0, length).ToUpper())
                                    {
                                        SearchEnter = false;
                                    }
                                }
                            }
                        }
                        if (SearchEnter)
                        {
                            if (Text.ToString().Trim().Length < cboMinLengthToSearch & !cboIsEnterSearch)
                            {
                                CustomControls.TaskDialog.ShowWarning("NO SE PUEDE REALIZAR LA BUSQUEDA", "DEBE INGRESAR AL MENOS " +
                                    cboMinLengthToSearch.ToString().Trim() + " CARACTERES PARA INICIAR LA CONSULTA");
                            }
                            else
                            {
                                IsLoadData = cboIsPreLoaded;
                                SearchText = Text.ToString().Trim();
                                _oItems.Clear();
                                ExecGetList();
                                if (ValidMsg != "")
                                {
                                    CustomControls.TaskDialog.Show("NO SE OBTUVO UN ELEMENTO VALIDO", ValidMsg);
                                    ValidMsg = "";
                                }
                                GetValueDisplayPath();
                                EnterSearch = true;
                                TextEnterSearch = Text.ToString().Trim();
                                if (_oItems.Count == 0)
                                {
                                    Text = "";
                                    SearchError = true;
                                    Items.Clear();
                                }
                                else
                                {
                                    dgParent.IsEnabledKeyEnterMoveFocus = true;
                                }
                            }
                        }
                    }
                    #endregion
                }
                if (!SearchError & !cboIsPreLoaded)
                {
                    if (e.Key != System.Windows.Input.Key.Escape &&
                        e.Key != System.Windows.Input.Key.Down &&
                        e.Key != System.Windows.Input.Key.Up &&
                        e.Key != System.Windows.Input.Key.Left &&
                        e.Key != System.Windows.Input.Key.Right &&
                        e.Key != System.Windows.Input.Key.Enter)
                    {
                        string value = Text;
                        if (_oItems.Count > 0 & value != null)
                        {
                            if (SearchByNumeric & EnterSearch)
                            {
                                // la busqueda por id puede traer mas de un valor en el caso de buscar
                                // numero de series y encontrarnos con varios productos con distintos
                                // numero de gtin pero iguales numeros de series
                                LoadItems(_oItems, true);
                            }
                            else
                            {
                                if (_oItems.Count == 1)
                                {
                                    Edl256.edComboBox oEntity = (Edl256.edComboBox)_oItems[0];
                                    Items.Clear();
                                    AddHeader();
                                    Items.Add(oEntity);
                                }
                                else
                                {
                                    //Correccion. SIEMPRE DEBE ACTUALIZAR LA LISTA A MEDIDA QUE SE VA TECLEANDO
                                    //NO SOLO POR SI LA BUSQUEDA CONTIENE MAS ITEMS QUE EL MAXIMO DE 30 Y
                                    //POR LO TANTO SE ACTUALIZA PARA MOSTRAR LOS 30 PROXIMOS ITEMS POSIBLE
                                    //SINO QUE TAMBIEN PARA DEJAR LA LISTA VACIA SI EL NUEVO CARACTER HACE QUE
                                    //QUE EL TEXTO INGRESADO NO ESTE CONTENIDO EN LA BUSQUEDA
                                    if (cboLoadAll)
                                        LoadItems(_oItems, true);
                                    else
                                        LoadItems(_oItems.Where(x => x.Name.ToLower().StartsWith(value.ToLower().TrimEnd())).ToList(), true);
                                }
                            }
                        }
                        Text = value;
                    }
                    else
                    {
                        if (e.Key == System.Windows.Input.Key.Enter)
                        {
                            if (Items.Count > 0 & SelectedIndex == -1)
                                SelectedIndex = FirstItem;
                        }
                    }
                    if (_oItems.Count > 0)
                        IsDropDownOpen = _oItems.Count > 1 ? true : false;
                }
                else
                {
                    dgParent.IsEnabledKeyEnterMoveFocus = true;
                }
            }
            #endregion

            #region Si es posible selecciona un Item
            IsValFocus = false;
            //IsDropDownOpen = Items.Count > FirstItem + 1 ? true : false;
            //lo saque porque cuando queda un item hacia un parpadeo en dropdownlist
            if (cboIsNumericSearch & IsNumeric & e.Key != System.Windows.Input.Key.Enter)
            {
                // no se abre cuando voy ingresando numeros
            }
            else
            {
                IsDropDownOpen = Items.Count > FirstItem ? true : false;
            }

            if (Items.Count == FirstItem + 1)
            {
                IsDropDownOpen = true;
                // esta modificacion hace que en vez de elegir automaticamente
                // el unico item que queda disponible, lo sigue mostrando
                // en la ventana porque sino al seguir escribiendo no muestra nada
                // busqueda de proveedor medicina esencial


                /////////////SelectedIndex = FirstItem;
                /// EnterSearch luego se pone en False para que esto se
                /// aplique una sola vez, de lo contrario si se muestra
                /// una lista aunque se seleccione otros items diferentes
                /// al primero sino se reseta EnterSearch siempre
                /// volveria a elegir el primer item
            }
            else
            {
                if (_oItems.Count <= cboMaxItemsCollection & cboIsPreLoaded & Text != null)
                {
                    // selecciona el primer item que coincide con la primer letra ingresada
                    // solo debe aplicarse en colecciones donde IsPreLoaded=true
                    // y ademas sea un colecion que no supere el limite de items a mostrar
                    // en la lista, MaxItemsCollection=30

                    int IsFound = 0;
                    int i = 0;
                    int j = 0;
                    foreach (Edl256.edComboBox oEntity in Items)
                    {
                        if (oEntity.Name.ToLower().StartsWith(Text.ToLower().TrimEnd()))
                        {
                            IsFound++;
                            i = j;
                            if (SelectFirstFoundItemInDropDownList)
                                break;
                        }
                        j++;
                    }
                    SelectedIndex = IsFound == 1 ? i : -1;
                }
            }

            #endregion

            #region Proximo Control si se eligio un Item
            /// Esto solo se aplica cuando hubo una busqueda numerica seguida de enter
            /// al estar anulado el avance a otro control tras un enter en el grid
            /// dgParent.IsEnabledKeyEnterMoveFocus = !cboIsNumericSearch;
            /// se aplica en el evento GotFocus y se resetea en LostFocus
            /// este codigo pasa al siguiente control de la grilla luego de una
            /// busqueda numerica que obtuvo un unico item
            /// no se usa para el resto de las busqueda por al pasar a otro control
            /// desde la grilla no se ejecuta este evento KeyUp
            /// Tambien se usara si en una busqueda progresiva cboIsEnterSearch=false
            /// se obtuvo un unico item forzando que avance al siguiente control
            var uie = e.OriginalSource as UIElement;
            if (((e.Key == Key.Enter & SearchByNumeric & Text != "" & (_oItems.Count == 1 || !EnterSearch)))
                || (_oItems.Count == 1 & !cboIsEnterSearch) || (_oItems.Count == 1 & IsKeyBinding))
            {
                if (cboSetDataGridColumnEdit)
                {
                    if (Items.Count > 0)
                        oEntity = (Edl256.edComboBox)Items[Items.Count - 1];
                    else
                        oEntity = new Edl256.edComboBox();
                    dgParent.SetDataGridColumnEdit(oEntity);
                    dgParent.IsEnabledKeyEnterMoveFocus = true;
                    dgParent.MoveFocusNavigation(e);
                    if (dgParent.CurrentColumn.DisplayIndex == dgParent.FirstColumnEditable &
                        dgParent.CurrentColumn.DisplayIndex == dgParent.LastColumnEditable)
                    {
                        ControlsHelper.SendKey(Key.Enter);
                    }
                }
                else
                {
                    dgParent.IsEnabledKeyEnterMoveFocus = true;
                    dgParent.MoveFocusNavigation(e);
                }
            }
            EnterSearch = false;
            #endregion

        }
        #endregion

        #region OnDrownOpened
        /// <summary>
        /// se utiliza para evitar que el texto quede seleccionado en el primer caracter
        /// cuando IsDrownOpen, osea cuando se desplega la lista de opciones encontradas
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnDropDownOpened(object sender, EventArgs e)
        {
            IsDoubleClickEnabled = false;
            IsDropDownOpened = true;
            ControlsHelper.SendKey(Key.Right);
        }
        #endregion

        #region OnLostFocus
        private void OnLostFocus(object sender, RoutedEventArgs e)
        {
            if (SelectedIndex == -1 && cboSelectFirsItem)
            {
                SelectedIndex = FirstItem;
            }
            if (BaseHelper.IsNumeric(Text) & cboIsNumericSearch & cboIsPreLoaded)
            {
                SearchByEnter();
            }
            if (!IsReadOnly & !String.IsNullOrEmpty(Text))
            {
                if (SelectedIndex == -1 & IsDropDownOpened & Items.Count > 0)
                    SelectedIndex = FirstItem;
            }
            IsDropDownOpened = false;
            dgParent.IsEnabledKeyEnterMoveFocus = true;
            if (AlertMsg != "")
            {
                if (ValidPassword)
                {
                    ucParent = ControlsHelper.FindParentcnChildForm(this);
                    CustomControls.TaskDialog.ShowPassword(ucParent, AlertMsg);
                }
                else
                    CustomControls.TaskDialog.Show("NO SE OBTUVO UN ELEMENTO VALIDO", AlertMsg);
                AlertMsg = "";
            }
        }
        #endregion

        #region OnSizeChanged
        private void OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            try
            {
                Control tmp = sender as Control;
                if (OriginalWidth == 0 & e.PreviousSize.Width != 0)
                {
                    OriginalWidth = e.PreviousSize.Width;
                    OriginalFont = tmp.FontSize;
                }
                if (OriginalWidth != 0)
                {
                    double xchange = e.NewSize.Width / OriginalWidth;
                    tmp.FontSize = OriginalFont * xchange;
                }
            }
            catch (Exception exCmd)
            {
                CustomControls.TaskDialog.ShowException("RESIZE ERROR BCCOMBOBOX", exCmd);
            }
        }
        #endregion

        #region OnMouseDoubleClick
        private void OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (String.IsNullOrEmpty(Text))
                IsDoubleClickEnabled = true;
            if (!IsDropDownOpened & !IsReadOnly & IsDoubleClickEnabled)
            {
                if (dtgRowReset)
                {
                    ceDataGrid dtg = (ceDataGrid)dgParent;
                    dtg.RowReset();
                }
                else
                {
                    ResetSearch();
                }
            }
        }
        #endregion

        #region ResetSearch
        private void ResetSearch()
        {
            AlternativeSearch = false;
            AlternativePostSearch = false;
            try
            {
                if (IsDropDownOpen)
                {
                    IsDropDownOpen = false;
                }
                if (cboMinLengthToSearch != 0)
                {
                    SearchText = "";
                    TextEnterSearch = "";
                    if (!cboIsEnabledDoubleClickClearText)
                    {
                        if (SelectedIndex != -1)
                        {
                            Edl256.edComboBox oEntity = (Edl256.edComboBox)Items[SelectedIndex];
                            Text = oEntity.Name;
                        }
                    }
                    if (Text == "")
                    {
                        Binding myBinding = BindingOperations.GetBinding(this, ComboBox.SelectedValueProperty);
                        Edl256.InpcHelper.ResetProperty((Edl256.cmBaseINPC)this.DataContext, myBinding.Path.Path);
                        if (cboParentName != "")
                        {
                            string[] list = cboParentName.Split(',');
                            for (int i = 0; i < list.Length; i++)
                            {
                                Edl256.InpcHelper.ResetProperty((Edl256.cmBaseINPC)this.DataContext, list[i]);
                            }
                        }
                        if (_oItems.Count > cboMaxItemsCollection || !cboIsPreLoaded)
                        {
                            if (!cboIsPreLoaded)
                                _oItems.Clear();
                            Items.Clear();
                            IsDropDownOpen = false;
                        }
                    }
                }
            }
            catch { }
        }
        #endregion

        #region ExecGetList
        public bool ValidPassword = false;
        private void ExecGetList()
        {
            IsDoubleClickEnabled = true;
            GetList();
            //LO AGREGE PARA CBOWAREHOUSES Y CBOBATCHS
            //cuando encuentra un solo deposito nunca pasa por valuechanged
            //y no actualizaba el nombre del deposito
            if (IsReadOnly & _oItems.Count == 1)
            {
                GetPostSearch();
            }
            //////////////////////////////////
            ExcludeItems();
            InSearching = _oItems.Count > 0 ? true : false;
        }
        #endregion

        public virtual void SetValueDisplayPath() { }
        public virtual void AddHeader() { }
        public virtual void GetList() { }
        public virtual void GetPostSearch() { }

        #region ValueChanged
        public virtual void ValueChanged()
        {
            if (cboParentName != "")
            {
                var obj = dgParent.Items[dgParentSelectedIndex];
                Type type = obj.GetType();
                PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public |
                    BindingFlags.NonPublic).Where(p => p.GetGetMethod(true) != null && p.GetSetMethod(true) != null).ToArray();
                foreach (PropertyInfo item in properties)
                {
                    if (item.Name.ToLower() == cboParentName.ToLower())
                    {
                        // se usa en fontsize, lista de valores numericos
                        if (DisplayMemberPath == "IdInt")
                            item.SetValue(obj, oEntity.IdInt);
                        else
                            item.SetValue(obj, oEntity.Name);
                        break;
                    }
                }
            }
        }
        #endregion

        #region StrLoaded
        public void StrLoaded(string[] list)
        {
            if (list != null)
            {
                _oItems.Clear();
                Items.Clear();
                for (int i = 0; i < list.Length; i++)
                {
                    if (!string.IsNullOrEmpty(list[i]))
                    {
                        Edl256.edComboBox oEntity = new Edl256.edComboBox();
                        // ejemplo FontSize en CrudTemplates, la lista es numerica
                        oEntity.IdInt = DisplayMemberPath == "IdInt" ? Convert.ToInt32(list[i]) : i;
                        oEntity.IdStr = list[i];
                        oEntity.Name = list[i];
                        _oItems.Add(oEntity);
                        Items.Add(oEntity);
                    }
                    else break;
                }
            }
        }
        #endregion

        #region GetPostList
        private void GetPostList()
        {
            GetPostSearch();
            ExcludeItems();
            AlternativeSearch = false;
            AlternativePostSearch = false;
            ExecSelectionChanged = false;
            if (_oItems.Count > 0)
            {
                LoadItems(_oItems, false);
                IsDropDownOpen = true;
            }
            InSearching = _oItems.Count > 0 ? true : false;
            ExecSelectionChanged = true;
        }
        #endregion

        #region ExcludeItems
        private void ExcludeItems()
        {
            for (int j = 0; j < dgParent.cboExcludeItems.Count; j++)
            {
                for (int i = 0; i < _oItems.Count; i++)
                {
                    string id = _oItems[i].IdInt != 0 ? _oItems[i].IdInt.ToString() : !String.IsNullOrEmpty(_oItems[i].IdStr) ? _oItems[i].IdStr : "";
                    bool InExcludeList = false;
                    if (dgParent.cboExcludeItems[j].IdInt.ToString() == id || dgParent.cboExcludeItems[j].IdStr == id)
                    {
                        InExcludeList = true;
                        _oItems[i].Flag = InExcludeList ? "remove" : _oItems[i].Flag;
                        break;
                    }
                }
            }
            _oItems.RemoveAll(x => x.Flag == "remove");
        }
        #endregion
    }


    public class dgComboMul : dgComboBox
    {
        #region colHeader
        public static DependencyProperty col0HeaderProperty =
            DependencyProperty.Register("col0Header", typeof(string), typeof(dgComboMul), new PropertyMetadata(""));
        public string col0Header
        {
            get { return (string)base.GetValue(col0HeaderProperty); }
            set { SetValue(col0HeaderProperty, value); }
        }
        public static DependencyProperty col1HeaderProperty =
            DependencyProperty.Register("col1Header", typeof(string), typeof(dgComboMul), new PropertyMetadata(""));
        public string col1Header
        {
            get { return (string)base.GetValue(col1HeaderProperty); }
            set { SetValue(col1HeaderProperty, value); }
        }
        public static DependencyProperty col2HeaderProperty =
            DependencyProperty.Register("col2Header", typeof(string), typeof(dgComboMul), new PropertyMetadata(""));
        public string col2Header
        {
            get { return (string)base.GetValue(col2HeaderProperty); }
            set { SetValue(col2HeaderProperty, value); }
        }
        public static DependencyProperty col3HeaderProperty =
            DependencyProperty.Register("col3Header", typeof(string), typeof(dgComboMul), new PropertyMetadata(""));
        public string col3Header
        {
            get { return (string)base.GetValue(col3HeaderProperty); }
            set { SetValue(col3HeaderProperty, value); }
        }
        public static DependencyProperty col4HeaderProperty =
            DependencyProperty.Register("col4Header", typeof(string), typeof(dgComboMul), new PropertyMetadata(""));
        public string col4Header
        {
            get { return (string)base.GetValue(col4HeaderProperty); }
            set { SetValue(col4HeaderProperty, value); }
        }
        public static DependencyProperty col5HeaderProperty =
            DependencyProperty.Register("col5Header", typeof(string), typeof(dgComboMul), new PropertyMetadata(""));
        public string col5Header
        {
            get { return (string)base.GetValue(col5HeaderProperty); }
            set { SetValue(col5HeaderProperty, value); }
        }
        public static DependencyProperty col6HeaderProperty =
            DependencyProperty.Register("col6Header", typeof(string), typeof(dgComboMul), new PropertyMetadata(""));
        public string col6Header
        {
            get { return (string)base.GetValue(col6HeaderProperty); }
            set { SetValue(col6HeaderProperty, value); }
        }
        public static DependencyProperty col7HeaderProperty =
            DependencyProperty.Register("col7Header", typeof(string), typeof(dgComboMul), new PropertyMetadata(""));
        public string col7Header
        {
            get { return (string)base.GetValue(col7HeaderProperty); }
            set { SetValue(col7HeaderProperty, value); }
        }
        public static DependencyProperty col8HeaderProperty =
            DependencyProperty.Register("col8Header", typeof(string), typeof(dgComboMul), new PropertyMetadata(""));
        public string col8Header
        {
            get { return (string)base.GetValue(col8HeaderProperty); }
            set { SetValue(col8HeaderProperty, value); }
        }
        public static DependencyProperty col9HeaderProperty =
            DependencyProperty.Register("col9Header", typeof(string), typeof(dgComboMul), new PropertyMetadata(""));
        public string col9Header
        {
            get { return (string)base.GetValue(col9HeaderProperty); }
            set { SetValue(col9HeaderProperty, value); }
        }
        public static DependencyProperty colAHeaderProperty =
            DependencyProperty.Register("colAHeader", typeof(string), typeof(dgComboMul), new PropertyMetadata(""));
        public string colAHeader
        {
            get { return (string)base.GetValue(colAHeaderProperty); }
            set { SetValue(colAHeaderProperty, value); }
        }
        public static DependencyProperty colBHeaderProperty =
            DependencyProperty.Register("colBHeader", typeof(string), typeof(dgComboMul), new PropertyMetadata(""));
        public string colBHeader
        {
            get { return (string)base.GetValue(colBHeaderProperty); }
            set { SetValue(colBHeaderProperty, value); }
        }
        public static DependencyProperty colCHeaderProperty =
            DependencyProperty.Register("colCHeader", typeof(string), typeof(dgComboMul), new PropertyMetadata(""));
        public string colCHeader
        {
            get { return (string)base.GetValue(colCHeaderProperty); }
            set { SetValue(colCHeaderProperty, value); }
        }
        public static DependencyProperty colDHeaderProperty =
            DependencyProperty.Register("colDHeader", typeof(string), typeof(dgComboMul), new PropertyMetadata(""));
        public string colDHeader
        {
            get { return (string)base.GetValue(colDHeaderProperty); }
            set { SetValue(colDHeaderProperty, value); }
        }
        public static DependencyProperty colEHeaderProperty =
            DependencyProperty.Register("colEHeader", typeof(string), typeof(dgComboMul), new PropertyMetadata(""));
        public string colEHeader
        {
            get { return (string)base.GetValue(colEHeaderProperty); }
            set { SetValue(colEHeaderProperty, value); }
        }
        #endregion

        #region colWidth
        public static DependencyProperty col0WidthProperty =
            DependencyProperty.Register("col0Width", typeof(double), typeof(dgComboMul), new PropertyMetadata(0.0));
        public double col0Width
        {
            get { return (double)base.GetValue(col0WidthProperty); }
            set { SetValue(col0WidthProperty, value); }
        }
        public static DependencyProperty col1WidthProperty =
            DependencyProperty.Register("col1Width", typeof(double), typeof(dgComboMul), new PropertyMetadata(0.0));
        public double col1Width
        {
            get { return (double)base.GetValue(col1WidthProperty); }
            set { SetValue(col1WidthProperty, value); }
        }
        public static DependencyProperty col2WidthProperty =
            DependencyProperty.Register("col2Width", typeof(double), typeof(dgComboMul), new PropertyMetadata(0.0));
        public double col2Width
        {
            get { return (double)base.GetValue(col2WidthProperty); }
            set { SetValue(col2WidthProperty, value); }
        }
        public static DependencyProperty col3WidthProperty =
            DependencyProperty.Register("col3Width", typeof(double), typeof(dgComboMul), new PropertyMetadata(0.0));
        public double col3Width
        {
            get { return (double)base.GetValue(col3WidthProperty); }
            set { SetValue(col3WidthProperty, value); }
        }
        public static DependencyProperty col4WidthProperty =
            DependencyProperty.Register("col4Width", typeof(double), typeof(dgComboMul), new PropertyMetadata(0.0));
        public double col4Width
        {
            get { return (double)base.GetValue(col4WidthProperty); }
            set { SetValue(col4WidthProperty, value); }
        }
        public static DependencyProperty col5WidthProperty =
            DependencyProperty.Register("col5Width", typeof(double), typeof(dgComboMul), new PropertyMetadata(0.0));
        public double col5Width
        {
            get { return (double)base.GetValue(col5WidthProperty); }
            set { SetValue(col5WidthProperty, value); }
        }
        public static DependencyProperty col6WidthProperty =
            DependencyProperty.Register("col6Width", typeof(double), typeof(dgComboMul), new PropertyMetadata(0.0));
        public double col6Width
        {
            get { return (double)base.GetValue(col6WidthProperty); }
            set { SetValue(col6WidthProperty, value); }
        }
        public static DependencyProperty col7WidthProperty =
            DependencyProperty.Register("col7Width", typeof(double), typeof(dgComboMul), new PropertyMetadata(0.0));
        public double col7Width
        {
            get { return (double)base.GetValue(col7WidthProperty); }
            set { SetValue(col7WidthProperty, value); }
        }
        public static DependencyProperty col8WidthProperty =
            DependencyProperty.Register("col8Width", typeof(double), typeof(dgComboMul), new PropertyMetadata(0.0));
        public double col8Width
        {
            get { return (double)base.GetValue(col8WidthProperty); }
            set { SetValue(col8WidthProperty, value); }
        }
        public static DependencyProperty col9WidthProperty =
            DependencyProperty.Register("col9Width", typeof(double), typeof(dgComboMul), new PropertyMetadata(0.0));
        public double col9Width
        {
            get { return (double)base.GetValue(col9WidthProperty); }
            set { SetValue(col9WidthProperty, value); }
        }
        public static DependencyProperty colAWidthProperty =
            DependencyProperty.Register("colAWidth", typeof(double), typeof(dgComboMul), new PropertyMetadata(0.0));
        public double colAWidth
        {
            get { return (double)base.GetValue(colAWidthProperty); }
            set { SetValue(colAWidthProperty, value); }
        }
        public static DependencyProperty colBWidthProperty =
            DependencyProperty.Register("colBWidth", typeof(double), typeof(dgComboMul), new PropertyMetadata(0.0));
        public double colBWidth
        {
            get { return (double)base.GetValue(colBWidthProperty); }
            set { SetValue(colBWidthProperty, value); }
        }
        public static DependencyProperty colCWidthProperty =
            DependencyProperty.Register("colCWidth", typeof(double), typeof(dgComboMul), new PropertyMetadata(0.0));
        public double colCWidth
        {
            get { return (double)base.GetValue(colCWidthProperty); }
            set { SetValue(colCWidthProperty, value); }
        }
        public static DependencyProperty colDWidthProperty =
            DependencyProperty.Register("colDWidth", typeof(double), typeof(dgComboMul), new PropertyMetadata(0.0));
        public double colDWidth
        {
            get { return (double)base.GetValue(colDWidthProperty); }
            set { SetValue(colDWidthProperty, value); }
        }
        public static DependencyProperty colEWidthProperty =
            DependencyProperty.Register("colEWidth", typeof(double), typeof(dgComboMul), new PropertyMetadata(0.0));
        public double colEWidth
        {
            get { return (double)base.GetValue(colEWidthProperty); }
            set { SetValue(colEWidthProperty, value); }
        }
        #endregion

        #region colAlignment
        public static DependencyProperty col0TextAlignmentProperty =
            DependencyProperty.Register("col0TextAlignment", typeof(TextAlignment), typeof(dgComboMul),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col0TextAlignment
        {
            get { return (TextAlignment)GetValue(col0TextAlignmentProperty); }
            set { SetValue(col0TextAlignmentProperty, value); }
        }
        public static DependencyProperty col1TextAlignmentProperty =
            DependencyProperty.Register("col1TextAlignment", typeof(TextAlignment), typeof(dgComboMul),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col1TextAlignment
        {
            get { return (TextAlignment)GetValue(col1TextAlignmentProperty); }
            set { SetValue(col1TextAlignmentProperty, value); }
        }
        public static DependencyProperty col2TextAlignmentProperty =
            DependencyProperty.Register("col2TextAlignment", typeof(TextAlignment), typeof(dgComboMul),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col2TextAlignment
        {
            get { return (TextAlignment)GetValue(col2TextAlignmentProperty); }
            set { SetValue(col2TextAlignmentProperty, value); }
        }
        public static DependencyProperty col3TextAlignmentProperty =
            DependencyProperty.Register("col3TextAlignment", typeof(TextAlignment), typeof(dgComboMul),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col3TextAlignment
        {
            get { return (TextAlignment)GetValue(col3TextAlignmentProperty); }
            set { SetValue(col3TextAlignmentProperty, value); }
        }
        public static DependencyProperty col4TextAlignmentProperty =
            DependencyProperty.Register("col4TextAlignment", typeof(TextAlignment), typeof(dgComboMul),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col4TextAlignment
        {
            get { return (TextAlignment)GetValue(col4TextAlignmentProperty); }
            set { SetValue(col4TextAlignmentProperty, value); }
        }
        public static DependencyProperty col5TextAlignmentProperty =
            DependencyProperty.Register("col5TextAlignment", typeof(TextAlignment), typeof(dgComboMul),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col5TextAlignment
        {
            get { return (TextAlignment)GetValue(col5TextAlignmentProperty); }
            set { SetValue(col5TextAlignmentProperty, value); }
        }
        public static DependencyProperty col6TextAlignmentProperty =
            DependencyProperty.Register("col6TextAlignment", typeof(TextAlignment), typeof(dgComboMul),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col6TextAlignment
        {
            get { return (TextAlignment)GetValue(col6TextAlignmentProperty); }
            set { SetValue(col6TextAlignmentProperty, value); }
        }
        public static DependencyProperty col7TextAlignmentProperty =
            DependencyProperty.Register("col7TextAlignment", typeof(TextAlignment), typeof(dgComboMul),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col7TextAlignment
        {
            get { return (TextAlignment)GetValue(col7TextAlignmentProperty); }
            set { SetValue(col7TextAlignmentProperty, value); }
        }
        public static DependencyProperty col8TextAlignmentProperty =
            DependencyProperty.Register("col8TextAlignment", typeof(TextAlignment), typeof(dgComboMul),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col8TextAlignment
        {
            get { return (TextAlignment)GetValue(col8TextAlignmentProperty); }
            set { SetValue(col8TextAlignmentProperty, value); }
        }
        public static DependencyProperty col9TextAlignmentProperty =
            DependencyProperty.Register("col9TextAlignment", typeof(TextAlignment), typeof(dgComboMul),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col9TextAlignment
        {
            get { return (TextAlignment)GetValue(col9TextAlignmentProperty); }
            set { SetValue(col9TextAlignmentProperty, value); }
        }
        public static DependencyProperty colATextAlignmentProperty =
            DependencyProperty.Register("colATextAlignment", typeof(TextAlignment), typeof(dgComboMul),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment colATextAlignment
        {
            get { return (TextAlignment)GetValue(colATextAlignmentProperty); }
            set { SetValue(colATextAlignmentProperty, value); }
        }
        public static DependencyProperty colBTextAlignmentProperty =
            DependencyProperty.Register("colBTextAlignment", typeof(TextAlignment), typeof(dgComboMul),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment colBTextAlignment
        {
            get { return (TextAlignment)GetValue(colBTextAlignmentProperty); }
            set { SetValue(colBTextAlignmentProperty, value); }
        }
        public static DependencyProperty colCTextAlignmentProperty =
            DependencyProperty.Register("colCTextAlignment", typeof(TextAlignment), typeof(dgComboMul),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment colCTextAlignment
        {
            get { return (TextAlignment)GetValue(colCTextAlignmentProperty); }
            set { SetValue(colCTextAlignmentProperty, value); }
        }
        public static DependencyProperty colDTextAlignmentProperty =
            DependencyProperty.Register("colDTextAlignment", typeof(TextAlignment), typeof(dgComboMul),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment colDTextAlignment
        {
            get { return (TextAlignment)GetValue(colDTextAlignmentProperty); }
            set { SetValue(colDTextAlignmentProperty, value); }
        }
        public static DependencyProperty colETextAlignmentProperty =
            DependencyProperty.Register("colETextAlignment", typeof(TextAlignment), typeof(dgComboMul),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment colETextAlignment
        {
            get { return (TextAlignment)GetValue(colETextAlignmentProperty); }
            set { SetValue(colETextAlignmentProperty, value); }
        }
        #endregion

        #region AddHeader
        public override void AddHeader()
        {
            if (col0Header.Length != 0)
            {
                Items.Add(new Edl256.edComboBox()
                {
                    IdInt = -1,
                    ValStr0 = col0Header.ToUpper(),
                    ValStr1 = col1Header.ToUpper(),
                    ValStr2 = col2Header.ToUpper(),
                    ValStr3 = col3Header.ToUpper(),
                    ValStr4 = col4Header.ToUpper(),
                    ValStr5 = col5Header.ToUpper(),
                    ValStr6 = col6Header.ToUpper(),
                    ValStr7 = col7Header.ToUpper(),
                    ValStr8 = col8Header.ToUpper(),
                    ValStr9 = col9Header.ToUpper(),
                    ValStra = colAHeader.ToUpper(),
                    ValStrb = colBHeader.ToUpper(),
                    ValStrc = colCHeader.ToUpper(),
                    ValStrd = colDHeader.ToUpper(),
                    ValStre = colEHeader.ToUpper(),
                    IsHeader = "true",
                    IsEnabled = false,
                });
                FirstItem = 1;
            }
        }
        #endregion
    }

    public class dgComboVar : dgComboBox
    {
        #region col1Header
        public static DependencyProperty col10HeaderProperty =
            DependencyProperty.Register("col10Header", typeof(string), typeof(dgComboVar), new PropertyMetadata(""));
        public string col10Header
        {
            get { return (string)base.GetValue(col10HeaderProperty); }
            set { SetValue(col10HeaderProperty, value); }
        }
        public static DependencyProperty col11HeaderProperty =
            DependencyProperty.Register("col11Header", typeof(string), typeof(dgComboVar), new PropertyMetadata(""));
        public string col11Header
        {
            get { return (string)base.GetValue(col11HeaderProperty); }
            set { SetValue(col11HeaderProperty, value); }
        }
        public static DependencyProperty col12HeaderProperty =
            DependencyProperty.Register("col12Header", typeof(string), typeof(dgComboVar), new PropertyMetadata(""));
        public string col12Header
        {
            get { return (string)base.GetValue(col12HeaderProperty); }
            set { SetValue(col12HeaderProperty, value); }
        }
        public static DependencyProperty col13HeaderProperty =
            DependencyProperty.Register("col13Header", typeof(string), typeof(dgComboVar), new PropertyMetadata(""));
        public string col13Header
        {
            get { return (string)base.GetValue(col13HeaderProperty); }
            set { SetValue(col13HeaderProperty, value); }
        }
        public static DependencyProperty col14HeaderProperty =
            DependencyProperty.Register("col14Header", typeof(string), typeof(dgComboVar), new PropertyMetadata(""));
        public string col14Header
        {
            get { return (string)base.GetValue(col14HeaderProperty); }
            set { SetValue(col14HeaderProperty, value); }
        }
        public static DependencyProperty col15HeaderProperty =
            DependencyProperty.Register("col15Header", typeof(string), typeof(dgComboVar), new PropertyMetadata(""));
        public string col15Header
        {
            get { return (string)base.GetValue(col15HeaderProperty); }
            set { SetValue(col15HeaderProperty, value); }
        }
        public static DependencyProperty col16HeaderProperty =
            DependencyProperty.Register("col16Header", typeof(string), typeof(dgComboVar), new PropertyMetadata(""));
        public string col16Header
        {
            get { return (string)base.GetValue(col16HeaderProperty); }
            set { SetValue(col16HeaderProperty, value); }
        }
        public static DependencyProperty col17HeaderProperty =
            DependencyProperty.Register("col17Header", typeof(string), typeof(dgComboVar), new PropertyMetadata(""));
        public string col17Header
        {
            get { return (string)base.GetValue(col17HeaderProperty); }
            set { SetValue(col17HeaderProperty, value); }
        }
        public static DependencyProperty col18HeaderProperty =
            DependencyProperty.Register("col18Header", typeof(string), typeof(dgComboVar), new PropertyMetadata(""));
        public string col18Header
        {
            get { return (string)base.GetValue(col18HeaderProperty); }
            set { SetValue(col18HeaderProperty, value); }
        }
        public static DependencyProperty col19HeaderProperty =
            DependencyProperty.Register("col19Header", typeof(string), typeof(dgComboVar), new PropertyMetadata(""));
        public string col19Header
        {
            get { return (string)base.GetValue(col19HeaderProperty); }
            set { SetValue(col19HeaderProperty, value); }
        }
        #endregion

        #region col2Header
        public static DependencyProperty col20HeaderProperty =
            DependencyProperty.Register("col20Header", typeof(string), typeof(dgComboVar), new PropertyMetadata(""));
        public string col20Header
        {
            get { return (string)base.GetValue(col20HeaderProperty); }
            set { SetValue(col20HeaderProperty, value); }
        }
        public static DependencyProperty col21HeaderProperty =
            DependencyProperty.Register("col21Header", typeof(string), typeof(dgComboVar), new PropertyMetadata(""));
        public string col21Header
        {
            get { return (string)base.GetValue(col21HeaderProperty); }
            set { SetValue(col21HeaderProperty, value); }
        }
        public static DependencyProperty col22HeaderProperty =
            DependencyProperty.Register("col22Header", typeof(string), typeof(dgComboVar), new PropertyMetadata(""));
        public string col22Header
        {
            get { return (string)base.GetValue(col22HeaderProperty); }
            set { SetValue(col22HeaderProperty, value); }
        }
        public static DependencyProperty col23HeaderProperty =
            DependencyProperty.Register("col23Header", typeof(string), typeof(dgComboVar), new PropertyMetadata(""));
        public string col23Header
        {
            get { return (string)base.GetValue(col23HeaderProperty); }
            set { SetValue(col23HeaderProperty, value); }
        }
        public static DependencyProperty col24HeaderProperty =
            DependencyProperty.Register("col24Header", typeof(string), typeof(dgComboVar), new PropertyMetadata(""));
        public string col24Header
        {
            get { return (string)base.GetValue(col24HeaderProperty); }
            set { SetValue(col24HeaderProperty, value); }
        }
        public static DependencyProperty col25HeaderProperty =
            DependencyProperty.Register("col25Header", typeof(string), typeof(dgComboVar), new PropertyMetadata(""));
        public string col25Header
        {
            get { return (string)base.GetValue(col25HeaderProperty); }
            set { SetValue(col25HeaderProperty, value); }
        }
        public static DependencyProperty col26HeaderProperty =
            DependencyProperty.Register("col26Header", typeof(string), typeof(dgComboVar), new PropertyMetadata(""));
        public string col26Header
        {
            get { return (string)base.GetValue(col26HeaderProperty); }
            set { SetValue(col26HeaderProperty, value); }
        }
        public static DependencyProperty col27HeaderProperty =
            DependencyProperty.Register("col27Header", typeof(string), typeof(dgComboVar), new PropertyMetadata(""));
        public string col27Header
        {
            get { return (string)base.GetValue(col27HeaderProperty); }
            set { SetValue(col27HeaderProperty, value); }
        }
        public static DependencyProperty col28HeaderProperty =
            DependencyProperty.Register("col28Header", typeof(string), typeof(dgComboVar), new PropertyMetadata(""));
        public string col28Header
        {
            get { return (string)base.GetValue(col28HeaderProperty); }
            set { SetValue(col28HeaderProperty, value); }
        }
        public static DependencyProperty col29HeaderProperty =
            DependencyProperty.Register("col29Header", typeof(string), typeof(dgComboVar), new PropertyMetadata(""));
        public string col29Header
        {
            get { return (string)base.GetValue(col29HeaderProperty); }
            set { SetValue(col29HeaderProperty, value); }
        }
        #endregion

        #region SetDropDownList
        public void SetDropDownList()
        {
            col0Width = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col10Width : col20Width;
            col1Width = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col11Width : col21Width;
            col2Width = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col12Width : col22Width;
            col3Width = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col13Width : col23Width;
            col4Width = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col14Width : col24Width;
            col5Width = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col15Width : col25Width;
            col6Width = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col16Width : col26Width;
            col7Width = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col17Width : col27Width;
            col8Width = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col18Width : col28Width;
            col9Width = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col19Width : col29Width;
            col0TextAlignment = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col10TextAlignment : col20TextAlignment;
            col1TextAlignment = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col11TextAlignment : col21TextAlignment;
            col2TextAlignment = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col12TextAlignment : col22TextAlignment;
            col3TextAlignment = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col13TextAlignment : col23TextAlignment;
            col4TextAlignment = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col14TextAlignment : col24TextAlignment;
            col5TextAlignment = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col15TextAlignment : col25TextAlignment;
            col6TextAlignment = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col16TextAlignment : col26TextAlignment;
            col7TextAlignment = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col17TextAlignment : col27TextAlignment;
            col8TextAlignment = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col18TextAlignment : col28TextAlignment;
            col9TextAlignment = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col19TextAlignment : col29TextAlignment;
        }
        #endregion

        #region AddHeader
        public override void AddHeader()
        {
            SetDropDownList();
            Items.Add(new Edl256.edComboBox()
            {
                IdInt = -1,
                ValStr0 = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col10Header.ToUpper() : col20Header.ToUpper(),
                ValStr1 = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col11Header.ToUpper() : col21Header.ToUpper(),
                ValStr2 = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col12Header.ToUpper() : col22Header.ToUpper(),
                ValStr3 = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col13Header.ToUpper() : col23Header.ToUpper(),
                ValStr4 = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col14Header.ToUpper() : col24Header.ToUpper(),
                ValStr5 = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col15Header.ToUpper() : col25Header.ToUpper(),
                ValStr6 = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col16Header.ToUpper() : col26Header.ToUpper(),
                ValStr7 = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col17Header.ToUpper() : col27Header.ToUpper(),
                ValStr8 = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col18Header.ToUpper() : col28Header.ToUpper(),
                ValStr9 = (!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch) ? col19Header.ToUpper() : col29Header.ToUpper(),
                IsHeader = "true",
                IsEnabled = false,
            });
            FirstItem = 1;
        }
        #endregion

        #region colWidth
        public static DependencyProperty col0WidthProperty =
            DependencyProperty.Register("col0Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col0Width
        {
            get { return (double)base.GetValue(col0WidthProperty); }
            set { SetValue(col0WidthProperty, value); }
        }
        public static DependencyProperty col1WidthProperty =
            DependencyProperty.Register("col1Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col1Width
        {
            get { return (double)base.GetValue(col1WidthProperty); }
            set { SetValue(col1WidthProperty, value); }
        }
        public static DependencyProperty col2WidthProperty =
            DependencyProperty.Register("col2Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col2Width
        {
            get { return (double)base.GetValue(col2WidthProperty); }
            set { SetValue(col2WidthProperty, value); }
        }
        public static DependencyProperty col3WidthProperty =
            DependencyProperty.Register("col3Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col3Width
        {
            get { return (double)base.GetValue(col3WidthProperty); }
            set { SetValue(col3WidthProperty, value); }
        }
        public static DependencyProperty col4WidthProperty =
            DependencyProperty.Register("col4Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col4Width
        {
            get { return (double)base.GetValue(col4WidthProperty); }
            set { SetValue(col4WidthProperty, value); }
        }
        public static DependencyProperty col5WidthProperty =
            DependencyProperty.Register("col5Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col5Width
        {
            get { return (double)base.GetValue(col5WidthProperty); }
            set { SetValue(col5WidthProperty, value); }
        }
        public static DependencyProperty col6WidthProperty =
            DependencyProperty.Register("col6Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col6Width
        {
            get { return (double)base.GetValue(col6WidthProperty); }
            set { SetValue(col6WidthProperty, value); }
        }
        public static DependencyProperty col7WidthProperty =
            DependencyProperty.Register("col7Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col7Width
        {
            get { return (double)base.GetValue(col7WidthProperty); }
            set { SetValue(col7WidthProperty, value); }
        }
        public static DependencyProperty col8WidthProperty =
            DependencyProperty.Register("col8Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col8Width
        {
            get { return (double)base.GetValue(col8WidthProperty); }
            set { SetValue(col8WidthProperty, value); }
        }
        public static DependencyProperty col9WidthProperty =
            DependencyProperty.Register("col9Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col9Width
        {
            get { return (double)base.GetValue(col9WidthProperty); }
            set { SetValue(col9WidthProperty, value); }
        }
        #endregion

        #region col1Width
        public static DependencyProperty col10WidthProperty =
            DependencyProperty.Register("col10Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col10Width
        {
            get { return (double)base.GetValue(col10WidthProperty); }
            set { SetValue(col10WidthProperty, value); }
        }
        public static DependencyProperty col11WidthProperty =
            DependencyProperty.Register("col11Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col11Width
        {
            get { return (double)base.GetValue(col11WidthProperty); }
            set { SetValue(col11WidthProperty, value); }
        }
        public static DependencyProperty col12WidthProperty =
            DependencyProperty.Register("col12Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col12Width
        {
            get { return (double)base.GetValue(col12WidthProperty); }
            set { SetValue(col12WidthProperty, value); }
        }
        public static DependencyProperty col13WidthProperty =
            DependencyProperty.Register("col13Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col13Width
        {
            get { return (double)base.GetValue(col13WidthProperty); }
            set { SetValue(col13WidthProperty, value); }
        }
        public static DependencyProperty col14WidthProperty =
            DependencyProperty.Register("col14Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col14Width
        {
            get { return (double)base.GetValue(col14WidthProperty); }
            set { SetValue(col14WidthProperty, value); }
        }
        public static DependencyProperty col15WidthProperty =
            DependencyProperty.Register("col15Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col15Width
        {
            get { return (double)base.GetValue(col15WidthProperty); }
            set { SetValue(col15WidthProperty, value); }
        }
        public static DependencyProperty col16WidthProperty =
            DependencyProperty.Register("col16Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col16Width
        {
            get { return (double)base.GetValue(col16WidthProperty); }
            set { SetValue(col16WidthProperty, value); }
        }
        public static DependencyProperty col17WidthProperty =
            DependencyProperty.Register("col17Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col17Width
        {
            get { return (double)base.GetValue(col17WidthProperty); }
            set { SetValue(col17WidthProperty, value); }
        }
        public static DependencyProperty col18WidthProperty =
            DependencyProperty.Register("col18Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col18Width
        {
            get { return (double)base.GetValue(col18WidthProperty); }
            set { SetValue(col18WidthProperty, value); }
        }
        public static DependencyProperty col19WidthProperty =
            DependencyProperty.Register("col19Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col19Width
        {
            get { return (double)base.GetValue(col19WidthProperty); }
            set { SetValue(col19WidthProperty, value); }
        }
        #endregion

        #region col2Width
        public static DependencyProperty col20WidthProperty =
            DependencyProperty.Register("col20Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col20Width
        {
            get { return (double)base.GetValue(col20WidthProperty); }
            set { SetValue(col20WidthProperty, value); }
        }
        public static DependencyProperty col21WidthProperty =
            DependencyProperty.Register("col21Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col21Width
        {
            get { return (double)base.GetValue(col21WidthProperty); }
            set { SetValue(col21WidthProperty, value); }
        }
        public static DependencyProperty col22WidthProperty =
            DependencyProperty.Register("col22Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col22Width
        {
            get { return (double)base.GetValue(col22WidthProperty); }
            set { SetValue(col22WidthProperty, value); }
        }
        public static DependencyProperty col23WidthProperty =
            DependencyProperty.Register("col23Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col23Width
        {
            get { return (double)base.GetValue(col23WidthProperty); }
            set { SetValue(col23WidthProperty, value); }
        }
        public static DependencyProperty col24WidthProperty =
            DependencyProperty.Register("col24Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col24Width
        {
            get { return (double)base.GetValue(col24WidthProperty); }
            set { SetValue(col24WidthProperty, value); }
        }
        public static DependencyProperty col25WidthProperty =
            DependencyProperty.Register("col25Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col25Width
        {
            get { return (double)base.GetValue(col25WidthProperty); }
            set { SetValue(col25WidthProperty, value); }
        }
        public static DependencyProperty col26WidthProperty =
            DependencyProperty.Register("col26Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col26Width
        {
            get { return (double)base.GetValue(col26WidthProperty); }
            set { SetValue(col26WidthProperty, value); }
        }
        public static DependencyProperty col27WidthProperty =
            DependencyProperty.Register("col27Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col27Width
        {
            get { return (double)base.GetValue(col27WidthProperty); }
            set { SetValue(col27WidthProperty, value); }
        }
        public static DependencyProperty col28WidthProperty =
            DependencyProperty.Register("col28Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col28Width
        {
            get { return (double)base.GetValue(col28WidthProperty); }
            set { SetValue(col28WidthProperty, value); }
        }
        public static DependencyProperty col29WidthProperty =
            DependencyProperty.Register("col29Width", typeof(double), typeof(dgComboVar), new PropertyMetadata(0.0));
        public double col29Width
        {
            get { return (double)base.GetValue(col29WidthProperty); }
            set { SetValue(col29WidthProperty, value); }
        }
        #endregion

        #region colAlignment
        public static DependencyProperty col0TextAlignmentProperty =
            DependencyProperty.Register("col0TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col0TextAlignment
        {
            get { return (TextAlignment)GetValue(col0TextAlignmentProperty); }
            set { SetValue(col0TextAlignmentProperty, value); }
        }
        public static DependencyProperty col1TextAlignmentProperty =
            DependencyProperty.Register("col1TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col1TextAlignment
        {
            get { return (TextAlignment)GetValue(col1TextAlignmentProperty); }
            set { SetValue(col1TextAlignmentProperty, value); }
        }
        public static DependencyProperty col2TextAlignmentProperty =
            DependencyProperty.Register("col2TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col2TextAlignment
        {
            get { return (TextAlignment)GetValue(col2TextAlignmentProperty); }
            set { SetValue(col2TextAlignmentProperty, value); }
        }
        public static DependencyProperty col3TextAlignmentProperty =
            DependencyProperty.Register("col3TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col3TextAlignment
        {
            get { return (TextAlignment)GetValue(col3TextAlignmentProperty); }
            set { SetValue(col3TextAlignmentProperty, value); }
        }
        public static DependencyProperty col4TextAlignmentProperty =
            DependencyProperty.Register("col4TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col4TextAlignment
        {
            get { return (TextAlignment)GetValue(col4TextAlignmentProperty); }
            set { SetValue(col4TextAlignmentProperty, value); }
        }
        public static DependencyProperty col5TextAlignmentProperty =
            DependencyProperty.Register("col5TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col5TextAlignment
        {
            get { return (TextAlignment)GetValue(col5TextAlignmentProperty); }
            set { SetValue(col5TextAlignmentProperty, value); }
        }
        public static DependencyProperty col6TextAlignmentProperty =
            DependencyProperty.Register("col6TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col6TextAlignment
        {
            get { return (TextAlignment)GetValue(col6TextAlignmentProperty); }
            set { SetValue(col6TextAlignmentProperty, value); }
        }
        public static DependencyProperty col7TextAlignmentProperty =
            DependencyProperty.Register("col7TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col7TextAlignment
        {
            get { return (TextAlignment)GetValue(col7TextAlignmentProperty); }
            set { SetValue(col7TextAlignmentProperty, value); }
        }
        public static DependencyProperty col8TextAlignmentProperty =
            DependencyProperty.Register("col8TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col8TextAlignment
        {
            get { return (TextAlignment)GetValue(col8TextAlignmentProperty); }
            set { SetValue(col8TextAlignmentProperty, value); }
        }
        public static DependencyProperty col9TextAlignmentProperty =
            DependencyProperty.Register("col9TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Right));
        public TextAlignment col9TextAlignment
        {
            get { return (TextAlignment)GetValue(col9TextAlignmentProperty); }
            set { SetValue(col9TextAlignmentProperty, value); }
        }
        #endregion

        #region col1Alignment
        public static DependencyProperty col10TextAlignmentProperty =
            DependencyProperty.Register("col10TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col10TextAlignment
        {
            get { return (TextAlignment)GetValue(col10TextAlignmentProperty); }
            set { SetValue(col10TextAlignmentProperty, value); }
        }
        public static DependencyProperty col11TextAlignmentProperty =
            DependencyProperty.Register("col11TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col11TextAlignment
        {
            get { return (TextAlignment)GetValue(col11TextAlignmentProperty); }
            set { SetValue(col11TextAlignmentProperty, value); }
        }
        public static DependencyProperty col12TextAlignmentProperty =
            DependencyProperty.Register("col12TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col12TextAlignment
        {
            get { return (TextAlignment)GetValue(col12TextAlignmentProperty); }
            set { SetValue(col12TextAlignmentProperty, value); }
        }
        public static DependencyProperty col13TextAlignmentProperty =
            DependencyProperty.Register("col13TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col13TextAlignment
        {
            get { return (TextAlignment)GetValue(col13TextAlignmentProperty); }
            set { SetValue(col13TextAlignmentProperty, value); }
        }
        public static DependencyProperty col14TextAlignmentProperty =
            DependencyProperty.Register("col14TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col14TextAlignment
        {
            get { return (TextAlignment)GetValue(col14TextAlignmentProperty); }
            set { SetValue(col14TextAlignmentProperty, value); }
        }
        public static DependencyProperty col15TextAlignmentProperty =
            DependencyProperty.Register("col15TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col15TextAlignment
        {
            get { return (TextAlignment)GetValue(col15TextAlignmentProperty); }
            set { SetValue(col15TextAlignmentProperty, value); }
        }
        public static DependencyProperty col16TextAlignmentProperty =
            DependencyProperty.Register("col16TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col16TextAlignment
        {
            get { return (TextAlignment)GetValue(col16TextAlignmentProperty); }
            set { SetValue(col16TextAlignmentProperty, value); }
        }
        public static DependencyProperty col17TextAlignmentProperty =
            DependencyProperty.Register("col17TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col17TextAlignment
        {
            get { return (TextAlignment)GetValue(col17TextAlignmentProperty); }
            set { SetValue(col17TextAlignmentProperty, value); }
        }
        public static DependencyProperty col18TextAlignmentProperty =
            DependencyProperty.Register("col18TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col18TextAlignment
        {
            get { return (TextAlignment)GetValue(col18TextAlignmentProperty); }
            set { SetValue(col18TextAlignmentProperty, value); }
        }
        public static DependencyProperty col19TextAlignmentProperty =
            DependencyProperty.Register("col19TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Right));
        public TextAlignment col19TextAlignment
        {
            get { return (TextAlignment)GetValue(col19TextAlignmentProperty); }
            set { SetValue(col19TextAlignmentProperty, value); }
        }
        #endregion

        #region col2Alignment
        public static DependencyProperty col20TextAlignmentProperty =
            DependencyProperty.Register("col20TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col20TextAlignment
        {
            get { return (TextAlignment)GetValue(col20TextAlignmentProperty); }
            set { SetValue(col20TextAlignmentProperty, value); }
        }
        public static DependencyProperty col21TextAlignmentProperty =
            DependencyProperty.Register("col21TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col21TextAlignment
        {
            get { return (TextAlignment)GetValue(col21TextAlignmentProperty); }
            set { SetValue(col21TextAlignmentProperty, value); }
        }
        public static DependencyProperty col22TextAlignmentProperty =
            DependencyProperty.Register("col22TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col22TextAlignment
        {
            get { return (TextAlignment)GetValue(col22TextAlignmentProperty); }
            set { SetValue(col22TextAlignmentProperty, value); }
        }
        public static DependencyProperty col23TextAlignmentProperty =
            DependencyProperty.Register("col23TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col23TextAlignment
        {
            get { return (TextAlignment)GetValue(col23TextAlignmentProperty); }
            set { SetValue(col23TextAlignmentProperty, value); }
        }
        public static DependencyProperty col24TextAlignmentProperty =
            DependencyProperty.Register("col24TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col24TextAlignment
        {
            get { return (TextAlignment)GetValue(col24TextAlignmentProperty); }
            set { SetValue(col24TextAlignmentProperty, value); }
        }
        public static DependencyProperty col25TextAlignmentProperty =
            DependencyProperty.Register("col25TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col25TextAlignment
        {
            get { return (TextAlignment)GetValue(col25TextAlignmentProperty); }
            set { SetValue(col25TextAlignmentProperty, value); }
        }
        public static DependencyProperty col26TextAlignmentProperty =
            DependencyProperty.Register("col26TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col26TextAlignment
        {
            get { return (TextAlignment)GetValue(col26TextAlignmentProperty); }
            set { SetValue(col26TextAlignmentProperty, value); }
        }
        public static DependencyProperty col27TextAlignmentProperty =
            DependencyProperty.Register("col27TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col27TextAlignment
        {
            get { return (TextAlignment)GetValue(col27TextAlignmentProperty); }
            set { SetValue(col27TextAlignmentProperty, value); }
        }
        public static DependencyProperty col28TextAlignmentProperty =
            DependencyProperty.Register("col28TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Left));
        public TextAlignment col28TextAlignment
        {
            get { return (TextAlignment)GetValue(col28TextAlignmentProperty); }
            set { SetValue(col28TextAlignmentProperty, value); }
        }
        public static DependencyProperty col29TextAlignmentProperty =
            DependencyProperty.Register("col29TextAlignment", typeof(TextAlignment), typeof(dgComboVar),
            new PropertyMetadata(TextAlignment.Right));
        public TextAlignment col29TextAlignment
        {
            get { return (TextAlignment)GetValue(col29TextAlignmentProperty); }
            set { SetValue(col29TextAlignmentProperty, value); }
        }
        #endregion
    }

    #region WritedgComboBoxCommand
    public class WritedgComboBoxCommand : ICommand
    {
        //error
        //MoveFocusNavigation en bcdatagrid cell is Null por eso no tiene foco
        //error
        public void Execute(object parameter)
        {
            try
            {
                object[] param = (object[])parameter;
                dgComboBox cbo = (dgComboBox)param[0];
                cbo.IsKeyBinding = true;
                cbo.Text = param[1].ToString();
                var txt = (TextBox)cbo.Template.FindName("PART_EditableTextBox", cbo);
                if (txt != null)
                    txt.SelectionStart = txt.Text.Length;
                cbo.SearchByEnter();
            }
            catch { }
        }

        public bool CanExecute(object parameter)
        {
            return true;
        }

        public event EventHandler CanExecuteChanged;
    }
    #endregion
}

