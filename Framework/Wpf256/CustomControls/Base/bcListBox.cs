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

namespace Wpf256.CustomControls
{
    public class bcListBox : ListBox
    {
        public double OriginalWidth = 0;
        public double OriginalFont = 0;
        private bool IsAllowUpdateTarget = true;
        private bool FlagTargetUpdate = false;
        private bool IsLoadData = false;
        public int FirstItem = 0;
        private cnChildToolBar _ucParent;
        private ucPopup _ucPopup;
        private string idPreview = "";

        public List<Edl256.edComboBox> _oItems = new List<Edl256.edComboBox>();

        #region Events
        public static readonly RoutedEvent GetListEvent = EventManager.RegisterRoutedEvent("GetList", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(bcListBox));
        public event RoutedEventHandler GetList
        {
            add { AddHandler(GetListEvent, value); }
            remove { RemoveHandler(GetListEvent, value); }
        }
        public static readonly RoutedEvent ValueChangedEvent = EventManager.RegisterRoutedEvent("ValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(bcListBox));
        public event RoutedEventHandler ValueChanged
        {
            add { AddHandler(ValueChangedEvent, value); }
            remove { RemoveHandler(ValueChangedEvent, value); }
        }
        #endregion

        public bcListBox()
        {
            IsTextSearchEnabled = false;
            Loaded += OnLoaded;
            TargetUpdated += OnTargetUpdate;
            SizeChanged += OnSizeChanged;
            SelectionChanged += OnSelectionChanged;
            IsEnabledChanged += OnIsEnabledChanged;
        }

        #region OnSelectionChanged
        private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RaiseEvent(new RoutedEventArgs(ValueChangedEvent));
        }
        #endregion

        #region OnTargetUpdate
        private void OnIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            IsAllowUpdateTarget = !IsEnabled;
            if (!IsEnabled & FlagTargetUpdate)
            {
                TargetUpdate();
            }
        }
        public void OnTargetUpdate(object sender, DataTransferEventArgs e)
        {
            Binding myBinding = BindingOperations.GetBinding(this, ComboBox.SelectedValueProperty);
            string ctrlName = myBinding.Path.Path;
            if (IsAllowUpdateTarget)
            {
                if (!IsLoadData)
                {
                    IsLoadData = true;
                    _oItems.Clear();
                    RaiseEvent(new RoutedEventArgs(GetListEvent));
                }
                FlagTargetUpdate = true;
                if (!IsEnabled) TargetUpdate();
            }
        }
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
            if (_ucParent != null & cbo != null)
            {
                #region ucParentSource
                Binding myBinding = BindingOperations.GetBinding(this, ComboBox.SelectedValueProperty);
                string ctrlName = myBinding.Path.Path;
                string id = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntContext, ctrlName);
                #region changePreview
                if (id != idPreview)
                {
                    idPreview = id;
                    if (id != "0" & id != "")
                    {
                        if (_ucParent._oEntCollection.Count > _ucParent.IndexQ)
                        {
                            string entityname = ctrlName.Replace("ID", "Name");
                            string valuename = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntCollection[_ucParent.IndexQ], entityname);
                            if (valuename != "")
                            {
                                if (!IsLoadData)
                                {
                                    _oItems.Add(new Edl256.edComboBox()
                                    {
                                        IdInt = Convert.ToInt32(id),
                                        Name = valuename,
                                    });
                                }
                                Items.Clear();
                                Edl256.edComboBox oEnt = (Edl256.edComboBox)_oItems.Where(x => x.IdInt.ToString() == id || x.IdStr == id).First();
                                if (oEnt != null)
                                {
                                    Items.Add(oEnt);
                                }
                                SelectedIndex = Items.Count - 1;
                                SelectedValue = valuename;
                            }
                        }
                        else
                        {
                            foreach (Edl256.edComboBox oEntity in _oItems.Where(x => x.IdInt.ToString() == id || x.IdStr == id))
                            {
                                Items.Clear();
                                Items.Add(oEntity);
                                SelectedIndex = 0;
                            }
                        }
                    }
                    else
                    {
                        // limpia la coleccion para que en gotfocus la encuentre vacia y cargue la lista
                        Items.Clear();
                        SelectedIndex = -1;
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
                        string id = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, ctrlName);
                        #region changePreview
                        if (id != idPreview)
                        {
                            idPreview = id;
                            if (id != "0" & id != "")
                            {
                                    string entityname = ctrlName.Replace("ID", "Name");
                                    string valuename = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, entityname);
                                    if (valuename != "")
                                    {
                                        if (!IsLoadData)
                                        {
                                            _oItems.Add(new Edl256.edComboBox()
                                            {
                                                IdInt = Convert.ToInt32(id),
                                                Name = valuename,
                                            });
                                        }
                                        Items.Clear();
                                        Edl256.edComboBox oEnt = (Edl256.edComboBox)_oItems.Where(x => x.IdInt.ToString() == id || x.IdStr == id).First();
                                        if (oEnt != null) Items.Add(oEnt);
                                        SelectedIndex = Items.Count - 1;
                                        SelectedValue = valuename;
                                    }
                            }
                            else
                            {
                                SelectedIndex = -1;
                            }
                        }
                        #endregion
                    }
                }
                #endregion
            }
        }
        #endregion

        #region UpdList
        public void UpdList()
        {
            Items.Clear();
            int j = 0;
            foreach (Edl256.edComboBox oEntity in _oItems)
            {
                j++;
                if (Items.Count == 0) AddHeader();
                Items.Add(oEntity);
            }
        }
        #endregion

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            RaiseEvent(new RoutedEventArgs(GetListEvent));
            foreach (Edl256.edComboBox oEntity in _oItems)
            {
                if (Items.Count == 0) AddHeader();
                Items.Add(oEntity);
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
                CustomControls.TaskDialog.ShowException("RESIZE ERROR BCLISTBOX", exCmd);
            }
        }
        #endregion
        public virtual void AddHeader() { }
    }

    public class bcListMul : bcListBox
    {
        private cnChildToolBar _ucParent;
        private ucPopup _ucPopup;
        private string idPreview = "";

        #region colHeader
        public static DependencyProperty col0HeaderProperty =
            DependencyProperty.Register("col0Header", typeof(string), typeof(bcListMul), new PropertyMetadata(""));
        public string col0Header
        {
            get { return (string)base.GetValue(col0HeaderProperty); }
            set { SetValue(col0HeaderProperty, value); }
        }
        public static DependencyProperty col1HeaderProperty =
            DependencyProperty.Register("col1Header", typeof(string), typeof(bcListMul), new PropertyMetadata(""));
        public string col1Header
        {
            get { return (string)base.GetValue(col1HeaderProperty); }
            set { SetValue(col1HeaderProperty, value); }
        }
        public static DependencyProperty col2HeaderProperty =
            DependencyProperty.Register("col2Header", typeof(string), typeof(bcListMul), new PropertyMetadata(""));
        public string col2Header
        {
            get { return (string)base.GetValue(col2HeaderProperty); }
            set { SetValue(col2HeaderProperty, value); }
        }
        public static DependencyProperty col3HeaderProperty =
            DependencyProperty.Register("col3Header", typeof(string), typeof(bcListMul), new PropertyMetadata(""));
        public string col3Header
        {
            get { return (string)base.GetValue(col3HeaderProperty); }
            set { SetValue(col3HeaderProperty, value); }
        }
        public static DependencyProperty col4HeaderProperty =
            DependencyProperty.Register("col4Header", typeof(string), typeof(bcListMul), new PropertyMetadata(""));
        public string col4Header
        {
            get { return (string)base.GetValue(col4HeaderProperty); }
            set { SetValue(col4HeaderProperty, value); }
        }
        public static DependencyProperty col5HeaderProperty =
            DependencyProperty.Register("col5Header", typeof(string), typeof(bcListMul), new PropertyMetadata(""));
        public string col5Header
        {
            get { return (string)base.GetValue(col5HeaderProperty); }
            set { SetValue(col5HeaderProperty, value); }
        }
        public static DependencyProperty col6HeaderProperty =
            DependencyProperty.Register("col6Header", typeof(string), typeof(bcListMul), new PropertyMetadata(""));
        public string col6Header
        {
            get { return (string)base.GetValue(col6HeaderProperty); }
            set { SetValue(col6HeaderProperty, value); }
        }
        public static DependencyProperty col7HeaderProperty =
            DependencyProperty.Register("col7Header", typeof(string), typeof(bcListMul), new PropertyMetadata(""));
        public string col7Header
        {
            get { return (string)base.GetValue(col7HeaderProperty); }
            set { SetValue(col7HeaderProperty, value); }
        }
        #endregion

        #region colWidth
        public static DependencyProperty col0WidthProperty =
            DependencyProperty.Register("col0Width", typeof(double), typeof(bcListMul), new PropertyMetadata(0.0));
        public double col0Width
        {
            get { return (double)base.GetValue(col0WidthProperty); }
            set { SetValue(col0WidthProperty, value); }
        }
        public static DependencyProperty col1WidthProperty =
            DependencyProperty.Register("col1Width", typeof(double), typeof(bcListMul), new PropertyMetadata(0.0));
        public double col1Width
        {
            get { return (double)base.GetValue(col1WidthProperty); }
            set { SetValue(col1WidthProperty, value); }
        }
        public static DependencyProperty col2WidthProperty =
            DependencyProperty.Register("col2Width", typeof(double), typeof(bcListMul), new PropertyMetadata(0.0));
        public double col2Width
        {
            get { return (double)base.GetValue(col2WidthProperty); }
            set { SetValue(col2WidthProperty, value); }
        }
        public static DependencyProperty col3WidthProperty =
            DependencyProperty.Register("col3Width", typeof(double), typeof(bcListMul), new PropertyMetadata(0.0));
        public double col3Width
        {
            get { return (double)base.GetValue(col3WidthProperty); }
            set { SetValue(col3WidthProperty, value); }
        }
        public static DependencyProperty col4WidthProperty =
            DependencyProperty.Register("col4Width", typeof(double), typeof(bcListMul), new PropertyMetadata(0.0));
        public double col4Width
        {
            get { return (double)base.GetValue(col4WidthProperty); }
            set { SetValue(col4WidthProperty, value); }
        }
        public static DependencyProperty col5WidthProperty =
            DependencyProperty.Register("col5Width", typeof(double), typeof(bcListMul), new PropertyMetadata(0.0));
        public double col5Width
        {
            get { return (double)base.GetValue(col5WidthProperty); }
            set { SetValue(col5WidthProperty, value); }
        }
        public static DependencyProperty col6WidthProperty =
            DependencyProperty.Register("col6Width", typeof(double), typeof(bcListMul), new PropertyMetadata(0.0));
        public double col6Width
        {
            get { return (double)base.GetValue(col6WidthProperty); }
            set { SetValue(col6WidthProperty, value); }
        }
        public static DependencyProperty col7WidthProperty =
            DependencyProperty.Register("col7Width", typeof(double), typeof(bcListMul), new PropertyMetadata(0.0));
        public double col7Width
        {
            get { return (double)base.GetValue(col7WidthProperty); }
            set { SetValue(col7WidthProperty, value); }
        }
        #endregion

        #region valuePath
        public static DependencyProperty value0PathProperty =
            DependencyProperty.Register("value0Path", typeof(string), typeof(bcListMul), new PropertyMetadata(""));
        public string value0Path
        {
            get { return (string)base.GetValue(value0PathProperty); }
            set { SetValue(value0PathProperty, value); }
        }
        public static DependencyProperty value1PathProperty =
            DependencyProperty.Register("value1Path", typeof(string), typeof(bcListMul), new PropertyMetadata(""));
        public string value1Path
        {
            get { return (string)base.GetValue(value1PathProperty); }
            set { SetValue(value1PathProperty, value); }
        }
        public static DependencyProperty value2PathProperty =
            DependencyProperty.Register("value2Path", typeof(string), typeof(bcListMul), new PropertyMetadata(""));
        public string value2Path
        {
            get { return (string)base.GetValue(value2PathProperty); }
            set { SetValue(value2PathProperty, value); }
        }
        public static DependencyProperty value3PathProperty =
            DependencyProperty.Register("value3Path", typeof(string), typeof(bcListMul), new PropertyMetadata(""));
        public string value3Path
        {
            get { return (string)base.GetValue(value3PathProperty); }
            set { SetValue(value3PathProperty, value); }
        }
        public static DependencyProperty value4PathProperty =
            DependencyProperty.Register("value4Path", typeof(string), typeof(bcListMul), new PropertyMetadata(""));
        public string value4Path
        {
            get { return (string)base.GetValue(value4PathProperty); }
            set { SetValue(value4PathProperty, value); }
        }
        public static DependencyProperty value5PathProperty =
            DependencyProperty.Register("value5Path", typeof(string), typeof(bcListMul), new PropertyMetadata(""));
        public string value5Path
        {
            get { return (string)base.GetValue(value5PathProperty); }
            set { SetValue(value5PathProperty, value); }
        }
        public static DependencyProperty value6PathProperty =
            DependencyProperty.Register("value6Path", typeof(string), typeof(bcListMul), new PropertyMetadata(""));
        public string value6Path
        {
            get { return (string)base.GetValue(value6PathProperty); }
            set { SetValue(value6PathProperty, value); }
        }
        public static DependencyProperty value7PathProperty =
            DependencyProperty.Register("value7Path", typeof(string), typeof(bcListMul), new PropertyMetadata(""));
        public string value7Path
        {
            get { return (string)base.GetValue(value7PathProperty); }
            set { SetValue(value7PathProperty, value); }
        }
        public static DependencyProperty flagPathProperty =
            DependencyProperty.Register("flagPath", typeof(string), typeof(bcListMul), new PropertyMetadata(""));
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

        #region OnTargetUpdate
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
                string id = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntContext, ctrlName);
                #region changePreview
                if (id == idPreview)
                {
                    if (id != "0" & id != "")
                    {
                        Items.Clear();
                        Edl256.edComboBox oEnt = (Edl256.edComboBox)_oItems.Where(x => x.IdInt.ToString() == id || x.IdStr == id).First();
                        if (oEnt != null)
                        {
                            Items.Add(oEnt);
                            SelectedIndex = Items.Count - 1;
                            string entityname = ctrlName.Replace("ID", "Name");
                            string valuename = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntCollection[_ucParent.IndexQ], entityname);
                        }
                    }
                }
                else
                {
                    idPreview = id;
                    if (id != "0" & id != "")
                    {
                        if (_ucParent._oEntCollection.Count > _ucParent.IndexQ)
                        {
                            string entityname = ctrlName.Replace("ID", "Name");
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
                                value0 = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntCollection[_ucParent.IndexQ], value0Path);
                            if (value1Path != "")
                                value1 = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntCollection[_ucParent.IndexQ], value1Path);
                            if (value2Path != "")
                                value2 = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntCollection[_ucParent.IndexQ], value2Path);
                            if (value3Path != "")
                                value3 = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntCollection[_ucParent.IndexQ], value3Path);
                            if (value4Path != "")
                                value4 = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntCollection[_ucParent.IndexQ], value4Path);
                            if (value5Path != "")
                                value5 = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntCollection[_ucParent.IndexQ], value5Path);
                            if (value6Path != "")
                                value6 = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntCollection[_ucParent.IndexQ], value6Path);
                            if (value7Path != "")
                                value7 = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntCollection[_ucParent.IndexQ], value7Path);
                            if (flagPath != "")
                                valueflag = Edl256.InpcHelper.GetValueProperty(_ucParent._oEntCollection[_ucParent.IndexQ], flagPath);
                            if (valuename != "")
                            {
                                _oItems.Clear();
                                _oItems.Add(new Edl256.edComboBox()
                                {
                                    IdInt = Convert.ToInt32(id),
                                    IdStr = id,
                                    Name = valuename,
                                    ValStr0 = value0,
                                    ValStr1 = value1,
                                    ValStr2 = value2,
                                    ValStr3 = value3,
                                    ValStr4 = value4,
                                    ValStr5 = value5,
                                    ValStr6 = value6,
                                    ValStr7 = value7,
                                    Flag = valueflag,
                                });
                                Items.Clear();
                                Edl256.edComboBox oEnt = (Edl256.edComboBox)_oItems.Where(x => x.IdInt.ToString() == id || x.IdStr == id).First();
                                if (oEnt != null) Items.Add(oEnt);
                                SelectedIndex = Items.Count - 1;
                            }
                        }
                        else
                        {
                            foreach (Edl256.edComboBox oEntity in _oItems.Where(x => x.IdInt.ToString() == id || x.IdStr == id))
                            {
                                Items.Clear();
                                Items.Add(oEntity);
                                SelectedIndex = 0;
                            }
                        }
                    }
                    else
                    {
                        // limpia la coleccion para que en gotfocus la encuentre vacia y cargue la lista
                        Items.Clear();
                        SelectedIndex = -1;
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
                        string id = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, ctrlName);
                        #region changePreview
                        if (id != idPreview)
                        {
                            idPreview = id;
                            if (id != "0" & id != "")
                            {
                                string entityname = ctrlName.Replace("ID", "Name");
                                string valuename = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, entityname);
                                string value0 = "";
                                string value1 = "";
                                string value2 = "";
                                string value3 = "";
                                string value4 = "";
                                string value5 = "";
                                string value6 = "";
                                string value7 = "";
                                if (value0Path != "")
                                    value0 = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, value0Path);
                                if (value1Path != "")
                                    value1 = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, value1Path);
                                if (value2Path != "")
                                    value2 = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, value2Path);
                                if (value3Path != "")
                                    value3 = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, value3Path);
                                if (value4Path != "")
                                    value4 = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, value4Path);
                                if (value5Path != "")
                                    value5 = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, value5Path);
                                if (value6Path != "")
                                    value6 = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, value6Path);
                                if (value7Path != "")
                                    value7 = Edl256.InpcHelper.GetValueProperty(_ucPopup._oEntContext, value7Path);
                                if (valuename != "")
                                {
                                    _oItems.Clear();
                                    _oItems.Add(new Edl256.edComboBox()
                                    {
                                        IdInt = Convert.ToInt32(id),
                                        IdStr = id,
                                        Name = valuename,
                                        ValStr0 = value0,
                                        ValStr1 = value1,
                                        ValStr2 = value2,
                                        ValStr3 = value3,
                                        ValStr4 = value4,
                                        ValStr5 = value5,
                                        ValStr6 = value6,
                                        ValStr7 = value7,
                                    });
                                    Items.Clear();
                                    Edl256.edComboBox oEnt = (Edl256.edComboBox)_oItems.Where(x => x.IdInt.ToString() == id || x.IdStr == id).First();
                                    if (oEnt != null) Items.Add(oEnt);
                                    SelectedIndex = Items.Count - 1;
                                }
                            }
                            else
                            {
                                // limpia la coleccion para que en gotfocus la encuentre vacia y cargue la lista
                                Items.Clear();
                                SelectedIndex = -1;
                            }
                        }
                        #endregion
                    }
                }
                #endregion
            }
        }
        #endregion
    }
}