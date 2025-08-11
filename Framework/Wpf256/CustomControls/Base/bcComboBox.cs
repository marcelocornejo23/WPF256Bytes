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
using System.Globalization;

namespace Wpf256.CustomControls
{
    /// <summary>
    /// Combobox base de una sola columna
    /// </summary>
    public class bcComboBox : ComboBox
    {
        #region Properties
        protected bool MultipleColumns = false;
        private bool InSerching = false;
        private ccLblBase cnParent;
        public string cboSelectedValuePath = "";
        public string cboDisplayMemberPath = "";
        public string cboEntityName = "";
        public bool IsPreLoaded = true;
        public string StringCollection = "";
        public bool IsEnabledDoubleClickClearText = true;
        public int MaxItemsCollection = 30;
        public bool IsTargetUpdateEnabled = true;
        public bool IsTargetUpdateByID = false;
        private bool IsTargetUpdateAllow = true;
        public bool TargetUpdateFlag = false;
        private cnChildToolBar _ucParent;
        private ucPopup _ucPopup;
        private cnRegs _ucRegs;
        private string idPreview = "";

        public bool IsLoadData = false;

        public bool ActiveOnly = false;
        public double OriginalWidth = 0;
        public double OriginalFont = 0;
        public int FirstItem = 0;
        double _dropdownitemheight = 20;
        public List<Edl256.edComboBox> _oItems = new List<Edl256.edComboBox>();
        private bool IsDropDownOpened = false;
        public bool IsValFocus = false;

        public int MinLengthToSearch = 1;
        private string TextEnterSearch = "";
        private bool EnterSearch = false;
        private bool SearchEnter = false;
        private string TextPreview = "";

        public bool IsDeviceKeyPressEnabled = false;
        public bool DeviceKeyPressOnly = false;
        private DateTime IniTextChangeTime;
        private DateTime EndTextChangeTime;
        private bool EvaluateTextChange;
        private bool HumanKeyPress = true;

        public int UnClassifiedID = 0;
        public string SearchText = "";
        public bool SearchByID = false;
        public bool IsEnterSearch = false;
        public bool IsKeyBinding = false;
        public bool IsNumericSearch = false;
        private bool SearchByNumeric = false;
        public bool SelectFirstFoundItemInDropDownList = true;
        #endregion

        #region RoutedEvents
        public static readonly RoutedEvent GetListEvent = EventManager.RegisterRoutedEvent("GetList", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(bcComboBox));
        public event RoutedEventHandler GetList
        {
            add { AddHandler(GetListEvent, value); }
            remove { RemoveHandler(GetListEvent, value); }
        }
        public static readonly RoutedEvent ValueChangedEvent = EventManager.RegisterRoutedEvent("ValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(bcComboBox));
        public event RoutedEventHandler ValueChanged
        {
            add { AddHandler(ValueChangedEvent, value); }
            remove { RemoveHandler(ValueChangedEvent, value); }
        }
        #endregion
        public bcComboBox()
        {
            IsEditable = true;
            IsTextSearchEnabled = false;
            StaysOpenOnEdit = true;
            Loaded += OnLoaded;
            KeyUp += OnKeyUp;
            MouseDoubleClick += OnMouseDoubleClick;
            GotFocus += OnGotFocus;
            LostFocus += OnLostFocus;
            SizeChanged += OnSizeChanged;
            SelectionChanged += OnSelectionChanged;
            IsEnabledChanged += OnIsEnabledChanged;
            DropDownOpened += OnDropDownOpened;
            IsDropDownOpen = false;
        }

        #region SetSelectedItems
        protected void SetSelectedItems(int Index)
        {
            if (DisplayMemberPath == "")
            {
                SelectedValuePath = cboSelectedValuePath;
                DisplayMemberPath = cboDisplayMemberPath;
            }
            if (Index != -9)
            {
                SelectedIndex = Index;
                //REVISAR
                //Index == -1 & IsEnabled & IsPreLoaded & Items.Count <= MaxItemsCollection ? 0 : I++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++ndex;
            }
        }
        #endregion

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            IsTabStop = true;
            KeyBindingsHelper.AddKeyBinding(this, new WriteComboBoxCommand());
            MaxDropDownHeight = MaxItemsCollection * _dropdownitemheight;
            cnParent = ControlsHelper.FindParentccLblBase(this);
            if (IsTargetUpdateEnabled)
                TargetUpdated += OnTargetUpdate;
            if (IsPreLoaded)
            {
                if (StringCollection.Length != 0)
                    StrLoaded(StringCollection.Split(','));
                else
                    PreLoaded();
            }
            AddUnClassifiedID();
            if (IsDeviceKeyPressEnabled)
                AddHandler(System.Windows.Controls.Primitives.TextBoxBase.TextChangedEvent,
                    new System.Windows.Controls.TextChangedEventHandler(TextBoxBase_TextChanged));
            /// este codigo es necesario para actualizar combos en fichas con varias solapas
            /// ejemplo CrudCustomers solapa Impuestos control IvaID
            if (DataContext != null)
            {
                Edl256.cmBaseINPC objDataContext = (Edl256.cmBaseINPC)DataContext;
                if (IsTargetUpdateEnabled)
                {
                    cnChildToolBar ucParent = ControlsHelper.FindParentcnChildToolBar(this);
                    cnRegs ucRegs = Wpf256.ControlsHelper.FindParentcnRegs(this);
                    if (ucParent != null || ucRegs != null)
                    {
                        cnChildForm ucForm = ucParent != null ? (cnChildForm)ucParent : (cnChildForm)ucRegs;
                        Binding myBinding = BindingOperations.GetBinding(this, ComboBox.SelectedValueProperty);
                        if (myBinding != null)
                        {
                            string ctrlName = myBinding.Path.Path;
                            //MODIFICADO
                            //string id = Edl256.InpcHelper.GetValueProperty(ucForm._oEntContext, ctrlName);
                            string id = Edl256.InpcHelper.GetValueProperty(objDataContext, ctrlName);
                            //MODIFICADO
                            if (Items.Count == 0)
                            {
                                string entityname = !String.IsNullOrEmpty(cboEntityName) ? cboEntityName : ctrlName.Replace("ID", "Name");
                                //MODIFICADO
                                //string valuename = Edl256.InpcHelper.GetValueProperty(ucForm._oEntContext, entityname);
                                string valuename = Edl256.InpcHelper.GetValueProperty(objDataContext, entityname);
                                //MODIFICADO
                                TargetUpdateByName(id, valuename, id, valuename);
                            }
                            else
                            {
                                if (!String.IsNullOrEmpty(id) & SelectedIndex < 0)
                                {
                                    int i = 0;
                                    foreach (Edl256.edComboBox oEntity in Items)
                                    {
                                        if (oEntity.IdInt.ToString() == id || oEntity.IdStr == id)
                                        {
                                            SelectedIndex = i;
                                            break;
                                        }
                                        i++;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        #endregion

        #region PreLoaded
        private void PreLoaded()
        {
            try
            {
                if (DisplayMemberPath == "")
                {
                    SelectedValuePath = cboSelectedValuePath;
                    DisplayMemberPath = cboDisplayMemberPath;
                }
                string ctrlName = "";
                cnParent = ControlsHelper.FindParentccLblBase(this);
                // obtiene el valor del control
                Edl256.cmBaseINPC objDataContext = (Edl256.cmBaseINPC)DataContext;
                string id = null;
                cnChildToolBar ucParent = ControlsHelper.FindParentcnChildToolBar(this);
                if (ucParent != null & _ucParent == null)
                {
                    _ucParent = ucParent;
                }
                if (_ucParent == null & _ucPopup == null)
                {
                    _ucPopup = Wpf256.ControlsHelper.FindParentucPopup(this);
                }
                if (_ucParent == null & _ucRegs == null)
                {
                    _ucRegs = Wpf256.ControlsHelper.FindParentcnRegs(this);
                }
                if (ucParent != null)
                {
                    Binding myBinding = BindingOperations.GetBinding(this, ComboBox.SelectedValueProperty);
                    if (myBinding != null)
                    {
                        ctrlName = myBinding.Path.Path;
                        if (ctrlName != "Value")
                        {
                            //MODIFICADO
                            //id = Edl256.InpcHelper.GetValueProperty(ucParent._oEntContext, ctrlName);
                            id = Edl256.InpcHelper.GetValueProperty(objDataContext, ctrlName);
                            //MODIFICADO
                            if (id == "0" || id == "") id = null;
                        }
                    }
                }
                else
                {
                    if (_ucPopup != null)
                    {
                        if (_ucPopup._oEntContext != null)
                        {
                            Binding myBinding = BindingOperations.GetBinding(this, ComboBox.SelectedValueProperty);
                            ctrlName = myBinding.Path.Path;
                            //MODIFICADO
                            //id = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, ctrlName);
                            id = Edl256.InpcHelper.GetValueProperty(objDataContext, ctrlName);
                            //MODIFICADO
                        }
                    }
                    else
                    {
                        if (_ucRegs != null)
                        {
                            if (_ucRegs._oEntContext != null)
                            {
                                Binding myBinding = BindingOperations.GetBinding(this, ComboBox.SelectedValueProperty);
                                if (myBinding != null)
                                {
                                    ctrlName = myBinding.Path.Path;
                                    //MODIFICADO
                                    //id = Edl256.InpcHelper.GetValueProperty(_ucRegs._oEntContext, ctrlName);
                                    id = Edl256.InpcHelper.GetValueProperty(objDataContext, ctrlName);
                                    //MODIFICADO
                                }
                            }
                        }
                    }
                }
                bool loaditems = Items.Count == 0 ? true : false;
                /// si nunca se carga busca la coleccion
                if (!IsLoadData)
                {
                    InSerching = true;
                    IsLoadData = true;
                    _oItems.Clear();
                    RaiseEvent(new RoutedEventArgs(GetListEvent));
                }
                // busca en los primeros MaxItemsCollection (30)
                int i = 0;
                if (loaditems)
                {
                    //AGREGADO DOS, esto evita que cargue nuevamente la lista, el error se veia en la toolbar printrayname
                    Items.Clear();
                    foreach (Edl256.edComboBox oEntity in _oItems.Where(x => x.Active == true || !ActiveOnly))
                    {
                        i++;
                        if (i > MaxItemsCollection)
                            break;
                        if (Items.Count == 0) AddHeader();
                        Items.Add(oEntity);
                    }
                    SetSelectedItems(-9);
                }

                // si no lo encontro carga MaxItemsCollection (30) empezando con el valor del control (id)
                // o cargando toda la coleccion si la cantidad de _oItems es menor o igual a MaxItemsCollection
                if (((!String.IsNullOrEmpty(id) & SelectedValue == null) || SelectedValue != null) & SelectedIndex < 0)
                {
                    Items.Clear();
                    i = 0;
                    bool load = false;
                    foreach (Edl256.edComboBox oEntity in _oItems.Where(x => x.Active == true || !ActiveOnly))
                    {
                        if (oEntity.IdInt.ToString() == id || oEntity.IdStr == id || _oItems.Count <= MaxItemsCollection) load = true;
                        if (load)
                        {
                            i++;
                            if (i > MaxItemsCollection)
                                break;
                            if (Items.Count == 0) AddHeader();
                            Items.Add(oEntity);
                        }
                    }
                    SetSelectedItems(-9);
                    if (!String.IsNullOrEmpty(id))
                    {
                        if (id.ToString() == "0")
                            SelectedIndex = -1;
                        else
                            SelectedIndex = FirstItem;
                    }
                    else SelectedIndex = -1;
                }
                if (Text != null)
                {
                    if (Text.Contains("Edl256")) SelectedIndex = -1;
                }
            }
            catch { }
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
                SetSelectedItems(0);
            }
        }
        #endregion

        #region AddUnClassifiedID
        private void AddUnClassifiedID()
        {
            if (UnClassifiedID != 0)
            {
                Edl256.edComboBox oEntity = new Edl256.edComboBox();
                if (UnClassifiedID == 99)
                    oEntity.IdStr = "ZZ";
                else
                    oEntity.IdInt = UnClassifiedID;
                oEntity.Name = "SIN CLASIFICAR";
                oEntity.ValStr0 = oEntity.Name;
                if (Items.Count == 0) AddHeader();
                Items.Add(oEntity);
                SetSelectedItems(-9);
            }
        }
        #endregion

        #region TextBoxBase_TextChanged
        private void TextBoxBase_TextChanged(object sender, TextChangedEventArgs e)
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
                        HumanKeyPress = true;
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
        #endregion

        #region OnSelectionChanged
        public bool RaiseValueChanged = true;
        private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            /// fuerza el disparo del evento cboTextChanged en ParentControl 
            /// para que actualice las columnas val1, val2, val3, val4
            /// si por ejemplo en una lista de localidades tengo varias que se
            /// llaman del mismo nombre "LOMA BLANCA" aunque se dispare este evento
            /// porque cambia selectedindex al ir recorriendo el dropdownlist
            /// text no cambia porque manteniente el mismo nombre de localidad y 
            /// no se actualizan los codigos postales
            if (MultipleColumns)
                Text = "";
            string displayvalue = "";
            ccLblBase ctr = ControlsHelper.FindParentccLblBase(this);
            if (ctr != null)
            {
                if (SelectedIndex > -1)
                {
                    Edl256.edComboBox obj = (Edl256.edComboBox)Items[SelectedIndex];
                    displayvalue = obj.Name;
                }
                ctr.DisplayValue = displayvalue;
            }
            if (RaiseValueChanged)
                RaiseEvent(new RoutedEventArgs(ValueChangedEvent));
        }
        #endregion

        #region OnLostFocus
        private void OnLostFocus(object sender, RoutedEventArgs e)
        {
            IsTargetUpdateAllow = false;
            try
            {
                if (Text != null & !IsPreLoaded)
                {
                    if (BaseHelper.IsNumeric(Text) & IsNumericSearch)
                    {
                        string id = Text.ToString().Trim();
                        Items.Clear();
                        if (_oItems.Count == 0 & !String.IsNullOrEmpty(id))
                        {
                            SearchText = Text.ToString().Trim();
                            RaiseEvent(new RoutedEventArgs(GetListEvent));
                            TextEnterSearch = Text.ToString().Trim();
                        }
                        if (_oItems.Count != 0)
                        {
                            foreach (Edl256.edComboBox oEntity in _oItems)
                            {
                                oEntity.IsEnabled = (cnParent.FormAction == Wpf256.Forms.Action.Insert ||
                                    cnParent.FormAction == Wpf256.Forms.Action.Update) ? oEntity.Active : true;
                                if (Items.Count == 0) AddHeader();
                                Items.Add(oEntity);
                            }
                            SelectedIndex = FirstItem;
                        }
                    }
                    else
                    {
                        if (SelectedIndex == -1 & IsDropDownOpened & bcApplication.LastKeyEnter)
                            SelectedIndex = FirstItem;
                    }
                    TextPreview = Text;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            IsDropDownOpened = false;
        }
        #endregion

        #region OnGotFocus
        private void OnGotFocus(object sender, RoutedEventArgs e)
        {
            InSerching = false;
            IsDropDownOpen = false;
            if (_oItems.Count > 1 & Items.Count == 0 & cnParent != null)
            {
                //AGREGADO UNO
                Items.Clear();
                int j = 0;
                foreach (Edl256.edComboBox oEntity in _oItems.Where(x => x.Active == true || !ActiveOnly))
                {
                    oEntity.IsEnabled = (cnParent.FormAction == Wpf256.Forms.Action.Insert ||
                        cnParent.FormAction == Wpf256.Forms.Action.Update) ? oEntity.Active : true;
                    j++;
                    if (j > MaxItemsCollection)
                        break;
                    else
                    {
                        if (Items.Count == 0) AddHeader();
                        Items.Add(oEntity);
                    }
                }
                SetSelectedItems(-1);
            }
            if (_ucParent != null && Items.Count == 1 && _oItems.Count <= MaxItemsCollection)
            {
                //si el control tiene un valor asignado, su lista de items solo contiene un item
                //el que corresponde a dicho valor, pero al evaluar que es un combo de pocos items
                //en este evento que ocurre en modo de edicion se cargan todos los items para que
                //esten disponibles en la lista que muestra el combo estando seleccionado el 
                //que corresponde, de lo contrario para listas mayores solo se sigue mostrando
                //un solo valor y hay que hacer doble click para introducir caracteres de busqueda
                Items.Clear();
                bool IsFound = false;
                Binding myBinding = BindingOperations.GetBinding(this, ComboBox.SelectedValueProperty);
                if (myBinding != null)
                {
                    string ctrlName = myBinding.Path.Path;
                    //MODIFICADO
                    //string id = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntContext, ctrlName);
                    Edl256.cmBaseINPC objDataContext = (Edl256.cmBaseINPC)DataContext;
                    string id = Edl256.InpcHelper.GetValueProperty(objDataContext, ctrlName);
                    //MODIFICADO
                    int j = FirstItem;
                    foreach (Edl256.edComboBox oEntity in _oItems.Where(x => x.Active == true || !ActiveOnly))
                    {
                        oEntity.IsEnabled = (cnParent.FormAction == Wpf256.Forms.Action.Insert ||
                            cnParent.FormAction == Wpf256.Forms.Action.Update) ? oEntity.Active : true;
                        if (Items.Count == 0) AddHeader();
                        Items.Add(oEntity);
                        if (oEntity.IdInt.ToString() == id || oEntity.IdStr == id) IsFound = true;
                        if (!IsFound)
                        {
                            j++;
                        }
                    }
                    SetSelectedItems(IsFound ? j : -1);
                }
            }
        }
        #endregion

        #region OnKeyUp
        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                Text = "";
                ResetSearch();
                return;
            }
            if (IsPreLoaded & Items.Count == 0)
            {
                AddHeader();
                foreach (Edl256.edComboBox oEntity in _oItems.Where(x => x.Active == true || !ActiveOnly))
                {
                    Items.Add(oEntity);
                }
            }
            bool SearchError = false;
            Binding myBinding = BindingOperations.GetBinding(this, ComboBox.SelectedValueProperty);
            if (!IsReadOnly & myBinding != null)
            {
                string ctrlName = myBinding.Path.Path;
                #region GetList
                EnterSearch = false;
                SearchEnter = false;
                SearchByNumeric = false;
                if (!IsPreLoaded)
                {
                    if (Text != null)
                    {
                        IsKeyBinding = Text.Length == 1 ? false : IsKeyBinding;
                        bool IsNumeric = BaseHelper.IsNumeric(Text.ToString().Trim());
                        if (IsNumeric & IsNumericSearch)
                        {
                            SearchByNumeric = true;
                            if (e.Key != System.Windows.Input.Key.Down & e.Key != System.Windows.Input.Key.Up)
                                IsDropDownOpen = false;
                        }
                        if ((e.Key == System.Windows.Input.Key.Enter & (SearchByNumeric || IsEnterSearch)) || IsKeyBinding ||
                            ((!InSerching || Text.ToString().Trim().Length == MinLengthToSearch) & HumanKeyPress & !SearchByNumeric & !IsEnterSearch))
                        {
                            int lengthText = Text.ToString().Trim().Length;
                            int lengthPreviewSearch = TextEnterSearch.Length;
                            SearchEnter = Text.ToString() != TextPreview.ToString() & (Text.ToString().Trim().Length >= MinLengthToSearch || SearchByNumeric);
                            //true;
                            if (!String.IsNullOrEmpty(TextEnterSearch) & !String.IsNullOrEmpty(Text) & !IsEnterSearch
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
                        if (Text.ToString().Trim().Length < MinLengthToSearch & !IsEnterSearch & !SearchByNumeric)
                        {
                            CustomControls.TaskDialog.ShowWarning("NO SE PUEDE REALIZAR LA BUSQUEDA", "DEBE INGRESAR AL MENOS " +
                                MinLengthToSearch.ToString().Trim() + " CARACTERES PARA INICIAR LA CONSULTA");
                        }
                        else
                        {
                            InSerching = true;
                            IsLoadData = IsPreLoaded;
                            _oItems.Clear();
                            SearchText = Text.ToString().Trim();
                            RaiseEvent(new RoutedEventArgs(GetListEvent));
                            EnterSearch = true;
                            TextEnterSearch = Text.ToString().Trim();
                            if (_oItems.Count == 0)
                            {
                                Text = "";
                                SearchError = true;
                                Items.Clear();
                            }
                        }
                    }
                }
                #endregion

                #region SearchError
                if (!SearchError)
                {
                    if ((e.Key != System.Windows.Input.Key.Escape &&
                            e.Key != System.Windows.Input.Key.Down &&
                            e.Key != System.Windows.Input.Key.Up &&
                            e.Key != System.Windows.Input.Key.Left &&
                            e.Key != System.Windows.Input.Key.Right &&
                            e.Key != System.Windows.Input.Key.Enter) || EnterSearch)
                    {
                        string value = Text;
                        int i = 0;
                        if (_oItems.Count > 0 & value != null)
                        {
                            if ((SearchByNumeric || IsEnterSearch) & EnterSearch)
                            {
                                if (_oItems.Count == 1)
                                {
                                    Edl256.edComboBox oEntity = (Edl256.edComboBox)_oItems[0];
                                    Items.Clear();
                                    AddHeader();
                                    Items.Add(oEntity);
                                    SetSelectedItems(-9);
                                }
                                else
                                {
                                    // la busqueda por id puede traer mas de un valor en el caso de buscar
                                    // numero de series y encontrarnos con varios productos con distintos
                                    // numero de gtin pero iguales numeros de series
                                    Items.Clear();
                                    foreach (Edl256.edComboBox oEntity in _oItems)
                                    {
                                        if (oEntity.Active == true || !ActiveOnly)
                                        {
                                            oEntity.IsEnabled = (cnParent.FormAction == Wpf256.Forms.Action.Insert ||
                                                cnParent.FormAction == Wpf256.Forms.Action.Update) ? oEntity.Active : true;
                                            i++;
                                            if (i > MaxItemsCollection)
                                                break;
                                            else
                                            {
                                                if (Items.Count == 0) AddHeader();
                                                Items.Add(oEntity);
                                            }
                                        }
                                    }
                                    SetSelectedItems(-9);
                                }
                            }
                            else
                            {
                                if (_oItems.Count > MaxItemsCollection || !IsPreLoaded)
                                {
                                    Items.Clear();
                                    foreach (Edl256.edComboBox oEntity in _oItems.Where(x => x.Name.ToLower().StartsWith(value.ToLower().TrimEnd())))
                                    {
                                        if (oEntity.Active == true || !ActiveOnly)
                                        {
                                            oEntity.IsEnabled = (cnParent.FormAction == Wpf256.Forms.Action.Insert ||
                                                cnParent.FormAction == Wpf256.Forms.Action.Update) ? oEntity.Active : true;
                                            i++;
                                            if (i > MaxItemsCollection)
                                                break;
                                            else
                                            {
                                                if (Items.Count == 0) AddHeader();
                                                Items.Add(oEntity);
                                            }
                                        }
                                    }
                                    SetSelectedItems(-9);
                                }
                            }
                        }
                        //Text = value;
                    }
                    else
                    {
                        if (e.Key == System.Windows.Input.Key.Enter & SelectedIndex == -1 & !IsValFocus & Text != null & !IsNumericSearch)
                        {
                            SetSelectedItems(FirstItem);
                        }
                    }

                    #region Si es posible selecciona un Item
                    IsValFocus = false;
                    //IsDropDownOpen = Items.Count > FirstItem + 1 ? true : false;
                    //lo saque porque cuando queda un item hacia un parpadeo en dropdownlist
                    bool IsNumeric = Text == null ? false : BaseHelper.IsNumeric(Text.ToString().Trim());
                    if (IsNumericSearch & IsNumeric & e.Key != System.Windows.Input.Key.Enter)
                    {
                        // no se abre cuando voy ingresando numeros
                    }
                    else
                    {
                        //cboPriority esta en falso para que no se despliegue el combo al recibir el foco
                        if (IsTabStop)
                            IsDropDownOpen = Items.Count > FirstItem ? true : false;
                    }


                    if (Items.Count == FirstItem + 1 & Text != null)
                    {
                        if (IsKeyBinding)
                        {
                            IsDropDownOpen = false;
                            SetSelectedItems(FirstItem);
                        }
                        else IsDropDownOpen = true;
                    }
                    else
                    {
                        if (_oItems.Count <= MaxItemsCollection & IsPreLoaded & Text != null)
                        {
                            // selecciona el primer item que coincide con la primer letra ingresada
                            // solo debe aplicarse en colecciones donde IsPreLoaded=true
                            // y ademas sea un colecion que no supere el limite de items a mostrar
                            // en la lista, MaxItemsCollection=30
                            int IsFound = 0;
                            int i = 0;
                            int j = 0;
                            if (IsNumericSearch & IsNumeric)
                            {
                                if (e.Key == System.Windows.Input.Key.Enter)
                                {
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
                                    SetSelectedItems(IsFound == 1 ? i : -1);
                                    if (IsFound == 0) Text = "";
                                }
                            }
                            else
                            {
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
                                SetSelectedItems(IsFound == 1 ? i : -1);
                            }
                        }
                    }
                    #endregion
                }
                #endregion
            }

            #region Proximo Control si se eligio un Item
            bcApplication.LastKeyEnter = false;
            var uie = e.OriginalSource as UIElement;
            if (e.Key == Key.Enter & Text != "" & !((SearchByNumeric || IsEnterSearch) & _oItems.Count > 1))
            {
                bcApplication.LastKeyEnter = true;
                e.Handled = true;
                uie.MoveFocus(
                new TraversalRequest(
                FocusNavigationDirection.Next));
            }
            #endregion
        }
        #endregion

        #region OnDropDownOpened
        /// <summary>
        /// se utiliza para evitar que el texto quede seleccionado en el primer caracter
        /// cuando IsDrownOpen, osea cuando se desplega la lista de opciones encontradas
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnDropDownOpened(object sender, EventArgs e)
        {
            IsDropDownOpened = true;
            ControlsHelper.SendKey(Key.Right);
        }
        #endregion

        #region OnIsEnabledChanged
        private void OnIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            IsTargetUpdateAllow = !IsEnabled;
            if (!IsEnabled & TargetUpdateFlag)
            {
                TargetUpdate();
            }
        }
        #endregion

        #region OnTargetUpdate
        public void OnTargetUpdate(object sender, DataTransferEventArgs e)
        {
            Binding myBinding = BindingOperations.GetBinding(this, ComboBox.SelectedValueProperty);
            string ctrlName = myBinding.Path.Path;
            if (IsTargetUpdateAllow || IsTargetUpdateByID)
            {
                if (!IsLoadData & IsPreLoaded)
                {
                    InSerching = true;
                    IsLoadData = true;
                    _oItems.Clear();
                    RaiseEvent(new RoutedEventArgs(GetListEvent));
                }
                else
                {
                    if (IsTargetUpdateByID)
                    {
                        Edl256.cmBaseINPC objDataContext = (Edl256.cmBaseINPC)DataContext;
                        SearchText = Edl256.InpcHelper.GetValueProperty(objDataContext, ctrlName);
                        _oItems.Clear();
                        if (SearchText != "0" & SearchText != "")
                        {
                            InSerching = true;
                            SearchByNumeric = true;
                            RaiseEvent(new RoutedEventArgs(GetListEvent));
                        }
                        if (_oItems.Count > 0 & Items.Count == 0)
                        {
                            foreach (Edl256.edComboBox oEntity in _oItems.Where(x => x.IdInt.ToString() == SearchText || x.IdStr == SearchText))
                            {
                                Items.Clear();
                                Items.Add(oEntity);
                                SetSelectedItems(0);
                            }
                        }
                    }
                }
                TargetUpdateFlag = true;
                if (!IsEnabled) TargetUpdate();
            }
        }
        #endregion

        #region TargetUpdate
        public virtual void TargetUpdate()
        {
            cnChildToolBar ucParent = ControlsHelper.FindParentcnChildToolBar(this);
            if (ucParent != null & _ucParent == null)
            {
                _ucParent = ucParent;
            }
            if (_ucParent == null & _ucPopup == null)
            {
                _ucPopup = Wpf256.ControlsHelper.FindParentucPopup(this);
            }
            ccLblBase cbo = ControlsHelper.FindParentccLblBase(this);
            Edl256.cmBaseINPC objDataContext = (Edl256.cmBaseINPC)DataContext;
            if (_ucParent != null & cbo != null)
            {
                #region ucParentSource
                Binding myBinding = BindingOperations.GetBinding(this, ComboBox.SelectedValueProperty);
                string ctrlName = myBinding.Path.Path;
                //MODIFICADO
                //string id = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntContext, ctrlName);
                string id = Edl256.InpcHelper.GetValueProperty(objDataContext, ctrlName);
                //MODIFICADO
                #region changePreview
                if (id != idPreview)
                {
                    idPreview = id;
                    if (id != "0" & id != "")
                    {
                        if (!IsPreLoaded & _ucParent._oEntCollection.Count > _ucParent.IndexQ & !IsTargetUpdateByID)
                        {
                            string entityname = !String.IsNullOrEmpty(cboEntityName) ? cboEntityName : ctrlName.Replace("ID", "Name");
                            string valuename = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntCollection[_ucParent.IndexQ], entityname);
                            TargetUpdateByName(id, valuename);
                        }
                        else
                        {
                            if (!IsPreLoaded || _ucParent._oEntCollection.Count == 1 || _oItems.Count > MaxItemsCollection)
                            {
                                foreach (Edl256.edComboBox oEntity in _oItems.Where(x => x.IdInt.ToString() == id || x.IdStr == id))
                                {
                                    Items.Clear();
                                    Items.Add(oEntity);
                                    SetSelectedItems(0);
                                }
                            }
                            else
                            {
                                bool IsFound = false;
                                int j = FirstItem;
                                foreach (Edl256.edComboBox oEntity in _oItems.Where(x => x.Active == true || !ActiveOnly))
                                {
                                    oEntity.IsEnabled = (cnParent.FormAction == Wpf256.Forms.Action.Insert ||
                                        cnParent.FormAction == Wpf256.Forms.Action.Update) ? oEntity.Active : true;
                                    if (oEntity.IdInt.ToString() == id || oEntity.IdStr == id)
                                    {
                                        IsFound = true;
                                        break;
                                    }
                                    j++;
                                }
                                SetSelectedItems(IsFound ? j : -1);
                            }
                        }
                    }
                    else
                    {
                        // limpia la coleccion para que en gotfocus la encuentre vacia y cargue la lista
                        if (!IsPreLoaded)
                            Items.Clear();
                        SetSelectedItems(-1);
                    }
                }
                #endregion
                #endregion
            }
            else
            {
                #region ucPopupSource
                if (_ucPopup != null)
                {
                    if (_ucPopup._oEntContext != null)
                    {
                        Binding myBinding = BindingOperations.GetBinding(this, ComboBox.SelectedValueProperty);
                        string ctrlName = myBinding.Path.Path;
                        //MODIFICADO
                        //string id = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, ctrlName);
                        string id = Edl256.InpcHelper.GetValueProperty(objDataContext, ctrlName);
                        //MODIFICADO
                        #region changePreview
                        if (id != idPreview)
                        {
                            idPreview = id;
                            if (id != "0" & id != "")
                            {
                                if (!IsPreLoaded & !IsTargetUpdateByID)
                                {
                                    string entityname = !String.IsNullOrEmpty(cboEntityName) ? cboEntityName : ctrlName.Replace("ID", "Name");
                                    //MODIFICADO
                                    //string valuename = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, entityname);
                                    string valuename = Edl256.InpcHelper.GetValueProperty(objDataContext, entityname);
                                    //MODIFICADO
                                    TargetUpdateByName(id, valuename);
                                }
                                else
                                {
                                    if (_oItems.Count <= MaxItemsCollection)
                                    {
                                        int SelectedItem = -1;
                                        int i = 0;
                                        foreach (Edl256.edComboBox oEntity in _oItems)
                                        {
                                            if (oEntity.IdInt.ToString() == id || oEntity.IdStr == id)
                                            {
                                                SelectedItem = i;
                                            }
                                            i++;
                                        }
                                        SelectedIndex = SelectedItem;
                                    }
                                    else
                                    {
                                        foreach (Edl256.edComboBox oEntity in _oItems.Where(x => x.IdInt.ToString() == id || x.IdStr == id))
                                        {
                                            Items.Clear();
                                            Items.Add(oEntity);
                                            SetSelectedItems(0);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                SetSelectedItems(-1);
                            }
                        }
                        #endregion
                    }
                }
                #endregion
            }
        }
        #endregion

        #region TargetUpdateByName
        public virtual void TargetUpdateByName(string id, string valuename,
            string value0 = null, string value1 = null, string value2 = null, string value3 = null,
            string value4 = null, string value5 = null, string value6 = null, string value7 = null,
            string valueflag = null)
        {
            if (valuename != "")
            {
                if (!IsLoadData)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = id.Length > 10 ? 0 : Convert.ToInt32(id),   //evita el error de convertir un numero mayor de 2.147.483.647, limite de Int32
                        IdStr = id,
                        Name = valuename,
                    });
                }
                if (_oItems.Count > 0)
                {
                    Items.Clear();
                    Edl256.edComboBox oEnt = (Edl256.edComboBox)_oItems.Where(x => x.IdInt.ToString() == id || x.IdStr == id).First();
                    if (oEnt != null)
                    {
                        Items.Add(oEnt);
                    }
                    SetSelectedItems(Items.Count - 1);
                    Text = valuename;
                }
            }
        }
        #endregion

        #region OnMouseDoubleClick
        private void OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ResetSearch();
        }
        #endregion

        #region ResetSearch
        private void ResetSearch()
        {
            if (IsDropDownOpen)
            {
                IsDropDownOpen = false;
            }
            if (!IsEnabledDoubleClickClearText)
            {
                if (SelectedIndex != -1)
                {
                    Edl256.edComboBox oEntity = (Edl256.edComboBox)Items[SelectedIndex];
                    Text = oEntity.Name;
                }
            }
            bcApplication.LastKeyEnter = false;
            if (Text == "")
            {
                ccLblBase cbo = ControlsHelper.FindParentccLblBase(this);
                if (cbo != null) cbo.DisplayValue = "";
                Binding myBinding = BindingOperations.GetBinding(this, ComboBox.SelectedValueProperty);
                if (myBinding != null)
                {
                    Edl256.InpcHelper.ResetProperty((Edl256.cmBaseINPC)this.DataContext, myBinding.Path.Path);
                    if (_oItems.Count > MaxItemsCollection || !IsPreLoaded)
                    {
                        _oItems.Clear();
                        Items.Clear();
                        TextEnterSearch = "";
                        EnterSearch = false;
                        IsDropDownOpen = false;
                        AddUnClassifiedID();
                    }
                }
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
                CustomControls.TaskDialog.ShowException("RESIZE ERROR bcComboBox", exCmd);
            }
        }
        #endregion

        #region UpdList
        public void UpdList()
        {
            try
            {
                Items.Clear();
                int j = 0;
                foreach (Edl256.edComboBox oEntity in _oItems.Where(x => x.Active == true || !ActiveOnly))
                {
                    if (cnParent != null)
                    {
                        oEntity.IsEnabled = (cnParent.FormAction == Wpf256.Forms.Action.Insert ||
                            cnParent.FormAction == Wpf256.Forms.Action.Update) ? oEntity.Active : true;
                    }
                    j++;
                    if (j > MaxItemsCollection) break;
                    if (Items.Count == 0) AddHeader();
                    Items.Add(oEntity);
                }
                SetSelectedItems(-9);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region AddHeader
        public virtual void AddHeader() { }
        #endregion

        #region FilterList
        public void FilterList()
        {
            Items.Clear();
            int i = 0;
            foreach (Edl256.edComboBox oEntity in _oItems.Where(x => x.Active == true || !ActiveOnly))
            {
                i++;
                if (i > MaxItemsCollection)
                    break;
                if (Items.Count == 0) AddHeader();
                Items.Add(oEntity);
            }
        }
        #endregion
    }

    /// <summary>
    /// Combobox de multiple columnas
    /// </summary>
    public class bcComboMul : bcComboBox
    {
        private cnChildToolBar _ucParent;
        private ucPopup _ucPopup;
        private string idPreview = "";

        public bcComboMul()
        {
            MultipleColumns = true;
        }

        #region colHeader
        public static DependencyProperty col0HeaderProperty =
            DependencyProperty.Register("col0Header", typeof(string), typeof(bcComboMul), new PropertyMetadata(""));
        public string col0Header
        {
            get { return (string)base.GetValue(col0HeaderProperty); }
            set { SetValue(col0HeaderProperty, value); }
        }
        public static DependencyProperty col1HeaderProperty =
            DependencyProperty.Register("col1Header", typeof(string), typeof(bcComboMul), new PropertyMetadata(""));
        public string col1Header
        {
            get { return (string)base.GetValue(col1HeaderProperty); }
            set { SetValue(col1HeaderProperty, value); }
        }
        public static DependencyProperty col2HeaderProperty =
            DependencyProperty.Register("col2Header", typeof(string), typeof(bcComboMul), new PropertyMetadata(""));
        public string col2Header
        {
            get { return (string)base.GetValue(col2HeaderProperty); }
            set { SetValue(col2HeaderProperty, value); }
        }
        public static DependencyProperty col3HeaderProperty =
            DependencyProperty.Register("col3Header", typeof(string), typeof(bcComboMul), new PropertyMetadata(""));
        public string col3Header
        {
            get { return (string)base.GetValue(col3HeaderProperty); }
            set { SetValue(col3HeaderProperty, value); }
        }
        public static DependencyProperty col4HeaderProperty =
            DependencyProperty.Register("col4Header", typeof(string), typeof(bcComboMul), new PropertyMetadata(""));
        public string col4Header
        {
            get { return (string)base.GetValue(col4HeaderProperty); }
            set { SetValue(col4HeaderProperty, value); }
        }
        public static DependencyProperty col5HeaderProperty =
            DependencyProperty.Register("col5Header", typeof(string), typeof(bcComboMul), new PropertyMetadata(""));
        public string col5Header
        {
            get { return (string)base.GetValue(col5HeaderProperty); }
            set { SetValue(col5HeaderProperty, value); }
        }
        public static DependencyProperty col6HeaderProperty =
            DependencyProperty.Register("col6Header", typeof(string), typeof(bcComboMul), new PropertyMetadata(""));
        public string col6Header
        {
            get { return (string)base.GetValue(col6HeaderProperty); }
            set { SetValue(col6HeaderProperty, value); }
        }
        public static DependencyProperty col7HeaderProperty =
            DependencyProperty.Register("col7Header", typeof(string), typeof(bcComboMul), new PropertyMetadata(""));
        public string col7Header
        {
            get { return (string)base.GetValue(col7HeaderProperty); }
            set { SetValue(col7HeaderProperty, value); }
        }
        #endregion

        #region colWidth
        public static DependencyProperty col0WidthProperty =
            DependencyProperty.Register("col0Width", typeof(double), typeof(bcComboMul), new PropertyMetadata(0.0));
        public double col0Width
        {
            get { return (double)base.GetValue(col0WidthProperty); }
            set { SetValue(col0WidthProperty, value); }
        }
        public static DependencyProperty col1WidthProperty =
            DependencyProperty.Register("col1Width", typeof(double), typeof(bcComboMul), new PropertyMetadata(0.0));
        public double col1Width
        {
            get { return (double)base.GetValue(col1WidthProperty); }
            set { SetValue(col1WidthProperty, value); }
        }
        public static DependencyProperty col2WidthProperty =
            DependencyProperty.Register("col2Width", typeof(double), typeof(bcComboMul), new PropertyMetadata(0.0));
        public double col2Width
        {
            get { return (double)base.GetValue(col2WidthProperty); }
            set { SetValue(col2WidthProperty, value); }
        }
        public static DependencyProperty col3WidthProperty =
            DependencyProperty.Register("col3Width", typeof(double), typeof(bcComboMul), new PropertyMetadata(0.0));
        public double col3Width
        {
            get { return (double)base.GetValue(col3WidthProperty); }
            set { SetValue(col3WidthProperty, value); }
        }
        public static DependencyProperty col4WidthProperty =
            DependencyProperty.Register("col4Width", typeof(double), typeof(bcComboMul), new PropertyMetadata(0.0));
        public double col4Width
        {
            get { return (double)base.GetValue(col4WidthProperty); }
            set { SetValue(col4WidthProperty, value); }
        }
        public static DependencyProperty col5WidthProperty =
            DependencyProperty.Register("col5Width", typeof(double), typeof(bcComboMul), new PropertyMetadata(0.0));
        public double col5Width
        {
            get { return (double)base.GetValue(col5WidthProperty); }
            set { SetValue(col5WidthProperty, value); }
        }
        public static DependencyProperty col6WidthProperty =
            DependencyProperty.Register("col6Width", typeof(double), typeof(bcComboMul), new PropertyMetadata(0.0));
        public double col6Width
        {
            get { return (double)base.GetValue(col6WidthProperty); }
            set { SetValue(col6WidthProperty, value); }
        }
        public static DependencyProperty col7WidthProperty =
            DependencyProperty.Register("col7Width", typeof(double), typeof(bcComboMul), new PropertyMetadata(0.0));
        public double col7Width
        {
            get { return (double)base.GetValue(col7WidthProperty); }
            set { SetValue(col7WidthProperty, value); }
        }
        #endregion

        #region valuePath
        public static DependencyProperty value0PathProperty =
            DependencyProperty.Register("value0Path", typeof(string), typeof(bcComboMul), new PropertyMetadata(""));
        public string value0Path
        {
            get { return (string)base.GetValue(value0PathProperty); }
            set { SetValue(value0PathProperty, value); }
        }
        public static DependencyProperty value1PathProperty =
            DependencyProperty.Register("value1Path", typeof(string), typeof(bcComboMul), new PropertyMetadata(""));
        public string value1Path
        {
            get { return (string)base.GetValue(value1PathProperty); }
            set { SetValue(value1PathProperty, value); }
        }
        public static DependencyProperty value2PathProperty =
            DependencyProperty.Register("value2Path", typeof(string), typeof(bcComboMul), new PropertyMetadata(""));
        public string value2Path
        {
            get { return (string)base.GetValue(value2PathProperty); }
            set { SetValue(value2PathProperty, value); }
        }
        public static DependencyProperty value3PathProperty =
            DependencyProperty.Register("value3Path", typeof(string), typeof(bcComboMul), new PropertyMetadata(""));
        public string value3Path
        {
            get { return (string)base.GetValue(value3PathProperty); }
            set { SetValue(value3PathProperty, value); }
        }
        public static DependencyProperty value4PathProperty =
            DependencyProperty.Register("value4Path", typeof(string), typeof(bcComboMul), new PropertyMetadata(""));
        public string value4Path
        {
            get { return (string)base.GetValue(value4PathProperty); }
            set { SetValue(value4PathProperty, value); }
        }
        public static DependencyProperty value5PathProperty =
            DependencyProperty.Register("value5Path", typeof(string), typeof(bcComboMul), new PropertyMetadata(""));
        public string value5Path
        {
            get { return (string)base.GetValue(value5PathProperty); }
            set { SetValue(value5PathProperty, value); }
        }
        public static DependencyProperty value6PathProperty =
            DependencyProperty.Register("value6Path", typeof(string), typeof(bcComboMul), new PropertyMetadata(""));
        public string value6Path
        {
            get { return (string)base.GetValue(value6PathProperty); }
            set { SetValue(value6PathProperty, value); }
        }
        public static DependencyProperty value7PathProperty =
            DependencyProperty.Register("value7Path", typeof(string), typeof(bcComboMul), new PropertyMetadata(""));
        public string value7Path
        {
            get { return (string)base.GetValue(value7PathProperty); }
            set { SetValue(value7PathProperty, value); }
        }
        public static DependencyProperty flagPathProperty =
            DependencyProperty.Register("flagPath", typeof(string), typeof(bcComboMul), new PropertyMetadata(""));
        public string flagPath
        {
            get { return (string)base.GetValue(flagPathProperty); }
            set { SetValue(flagPathProperty, value); }
        }
        #endregion

        #region AddHeader
        public override void AddHeader()
        {
            if (col0Header.Length != 0)
            {
                Items.Add(new Edl256.edComboBox()
                {
                    IdInt = 1,
                    ValStr0 = col0Header.ToUpper(),
                    ValStr1 = col1Header.ToUpper(),
                    ValStr2 = col2Header.ToUpper(),
                    ValStr3 = col3Header.ToUpper(),
                    ValStr4 = col4Header.ToUpper(),
                    ValStr5 = col5Header.ToUpper(),
                    ValStr6 = col6Header.ToUpper(),
                    ValStr7 = col7Header.ToUpper(),
                    IsHeader = "true",
                    IsEnabled = false,
                });
                FirstItem = 1;
            }
        }
        #endregion

        #region TargetUpdate
        public override void TargetUpdate()
        {
            cnChildToolBar ucParent = ControlsHelper.FindParentcnChildToolBar(this);
            if (ucParent != null & _ucParent == null)
            {
                _ucParent = ucParent;
            }
            if (_ucParent == null & _ucPopup == null)
            {
                _ucPopup = ControlsHelper.FindParentucPopup(this);
            }
            if (_ucParent != null)
            {
                #region ucParentSource
                Binding myBinding = BindingOperations.GetBinding(this, ComboBox.SelectedValueProperty);
                string ctrlName = myBinding.Path.Path;
                //MODIFICADO
                //string id = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntContext, ctrlName);
                Edl256.cmBaseINPC objDataContext = (Edl256.cmBaseINPC)DataContext;
                string id = Edl256.InpcHelper.GetValueProperty(objDataContext, ctrlName);
                //MODIFICADO
                #region changePreview
                if (id == idPreview)
                {
                    if (Text == "" & id != "0" & id != "" & _oItems.Count > 0)
                    {
                        Items.Clear();
                        Edl256.edComboBox oEnt = (Edl256.edComboBox)_oItems.Where(x => x.IdInt.ToString() == id || x.IdStr == id).First();
                        if (oEnt != null)
                        {
                            RaiseValueChanged = false;
                            Items.Add(oEnt);
                            SetSelectedItems(Items.Count - 1);
                            string entityname = !String.IsNullOrEmpty(cboEntityName) ? cboEntityName : ctrlName.Replace("ID", "Name");
                            string valuename = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntCollection[_ucParent.IndexQ], entityname);
                            Text = valuename;
                            RaiseValueChanged = true;
                        }
                    }
                }
                else
                {
                    idPreview = id;
                    if (id != "0" & id != "")
                    {
                        if (_ucParent._oEntCollection.Count > _ucParent.IndexQ & !IsTargetUpdateByID)
                        {
                            string entityname = !String.IsNullOrEmpty(cboEntityName) ? cboEntityName : ctrlName.Replace("ID", "Name");
                            string valuename = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntCollection[_ucParent.IndexQ], entityname);
                            string value0 = "";
                            string value1 = "";
                            string value2 = "";
                            string value3 = "";
                            string value4 = "";
                            string value5 = "";
                            string value6 = "";
                            string value7 = "";
                            string valueflag = null;
                            if (value0Path != "")
                                value0 = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntCollection[_ucParent.IndexQ], value0Path, true);
                            if (value1Path != "")
                                value1 = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntCollection[_ucParent.IndexQ], value1Path, true);
                            if (value2Path != "")
                                value2 = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntCollection[_ucParent.IndexQ], value2Path, true);
                            if (value3Path != "")
                                value3 = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntCollection[_ucParent.IndexQ], value3Path, true);
                            if (value4Path != "")
                                value4 = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntCollection[_ucParent.IndexQ], value4Path, true);
                            if (value5Path != "")
                                value5 = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntCollection[_ucParent.IndexQ], value5Path, true);
                            if (value6Path != "")
                                value6 = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntCollection[_ucParent.IndexQ], value6Path, true);
                            if (value7Path != "")
                                value7 = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntCollection[_ucParent.IndexQ], value7Path, true);
                            if (flagPath != "")
                                valueflag = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntCollection[_ucParent.IndexQ], flagPath);
                            TargetUpdateByName(id, valuename,
                                value0, value1, value2, value3, value4, value5, value6, value7, valueflag);
                        }
                        else
                        {
                            if (IsEnabled) //MODIFIQUE PORQUE SI EN DOCPAYMENT HAGO CUSTOMERID ISENABLED FALSE FALLABA
                            {
                                foreach (Edl256.edComboBox oEntity in _oItems.Where(x => x.IdInt.ToString() == id || x.IdStr == id))
                                {
                                    Items.Clear();
                                    AddHeader();
                                    Items.Add(oEntity);
                                    SetSelectedItems(FirstItem);
                                }
                            }
                        }
                    }
                    else
                    {
                        // limpia la coleccion para que en gotfocus la encuentre vacia y cargue la lista
                        Items.Clear();
                        SetSelectedItems(-1);
                    }
                }
                #endregion
                #endregion
            }
            else
            {
                #region ucPopupSource
                if (_ucPopup != null)
                {
                    if (_ucPopup._oEntContext != null)
                    {
                        Binding myBinding = BindingOperations.GetBinding(this, ComboBox.SelectedValueProperty);
                        string ctrlName = myBinding.Path.Path;
                        //MODIFICADO
                        //string id = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, ctrlName);
                        Edl256.cmBaseINPC objDataContext = (Edl256.cmBaseINPC)DataContext;
                        string id = Edl256.InpcHelper.GetValueProperty(objDataContext, ctrlName);
                        //MODIFICADO
                        #region changePreview
                        if (id != idPreview)
                        {
                            idPreview = id;
                            if (id != "0" & id != "" & !IsTargetUpdateByID)
                            {
                                string entityname = !String.IsNullOrEmpty(cboEntityName) ? cboEntityName : ctrlName.Replace("ID", "Name");
                                string valuename = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, entityname);
                                string value0 = "";
                                string value1 = "";
                                string value2 = "";
                                string value3 = "";
                                string value4 = "";
                                string value5 = "";
                                string value6 = "";
                                string value7 = "";
                                string valueflag = null;
                                if (value0Path != "")
                                    value0 = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, value0Path, true);
                                if (value1Path != "")
                                    value1 = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, value1Path, true);
                                if (value2Path != "")
                                    value2 = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, value2Path, true);
                                if (value3Path != "")
                                    value3 = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, value3Path, true);
                                if (value4Path != "")
                                    value4 = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, value4Path, true);
                                if (value5Path != "")
                                    value5 = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, value5Path, true);
                                if (value6Path != "")
                                    value6 = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, value6Path, true);
                                if (value7Path != "")
                                    value7 = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, value7Path, true);
                                if (flagPath != "")
                                    valueflag = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, flagPath);
                                TargetUpdateByName(id, valuename,
                                    value0, value1, value2, value3, value4, value5, value6, value7, valueflag);
                            }
                            else
                            {
                                foreach (Edl256.edComboBox oEntity in _oItems.Where(x => x.IdInt.ToString() == id || x.IdStr == id))
                                {
                                    Items.Clear();
                                    AddHeader();
                                    Items.Add(oEntity);
                                    SetSelectedItems(FirstItem);
                                }
                            }
                        }
                        else
                        {
                            // limpia la coleccion para que en gotfocus la encuentre vacia y cargue la lista
                            Items.Clear();
                            SetSelectedItems(-1);
                        }
                        #endregion
                    }
                }
                #endregion
            }
        }
        #endregion

        #region TargetUpdateByName
        public override void TargetUpdateByName(string id, string valuename,
            string value0 = null, string value1 = null, string value2 = null, string value3 = null,
            string value4 = null, string value5 = null, string value6 = null, string value7 = null,
            string valueflag = null)
        {
            if (valuename != "")
            {
                if (!IsLoadData || _oItems.Count == 0)
                {
                    _oItems.Clear();
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = Convert.ToInt32(id),
                        IdStr = id,
                        Name = valuename,
                        ValStr0 = String.IsNullOrEmpty(value0) ? "" : value0,
                        ValStr1 = String.IsNullOrEmpty(value1) ? "" : value1,
                        ValStr2 = String.IsNullOrEmpty(value2) ? "" : value2,
                        ValStr3 = String.IsNullOrEmpty(value3) ? "" : value3,
                        ValStr4 = String.IsNullOrEmpty(value4) ? "" : value4,
                        ValStr5 = String.IsNullOrEmpty(value5) ? "" : value5,
                        ValStr6 = String.IsNullOrEmpty(value6) ? "" : value6,
                        ValStr7 = String.IsNullOrEmpty(value7) ? "" : value7,
                        Flag = String.IsNullOrEmpty(valueflag) ? "" : valueflag,
                    });
                }
                Items.Clear();
                AddHeader();
                Edl256.edComboBox oEnt = (Edl256.edComboBox)_oItems.Where(x => x.IdInt.ToString() == id || x.IdStr == id).First();
                if (oEnt != null) Items.Add(oEnt);
                SetSelectedItems(FirstItem);
                Text = valuename;
            }
        }
        #endregion
    }

    #region WriteComboBoxCommand
    public class WriteComboBoxCommand : ICommand
    {
        public void Execute(object parameter)
        {
            try
            {
                object[] param = (object[])parameter;
                bcComboBox cbo = (bcComboBox)param[0];
                cbo.IsKeyBinding = true;
                cbo.Text = param[1].ToString();
                var txt = (TextBox)cbo.Template.FindName("PART_EditableTextBox", cbo);
                if (txt != null)
                    txt.SelectionStart = txt.Text.Length;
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

