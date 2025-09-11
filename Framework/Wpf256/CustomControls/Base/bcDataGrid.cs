using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using System.Windows;
using System.ComponentModel;
using System.Windows.Data;
using System.Collections;
using System.Windows.Controls.Primitives;
using System.Collections.Specialized;
using System.Windows.Input;
using System.Globalization;
using Wpf256;
using System.Windows.Media;
using System.Reflection;
using System.Resources;

namespace Wpf256.CustomControls
{
    public delegate Point GetDragDropPosition(IInputElement theElement);
    public class bcDataGrid : DataGrid
    {
        #region Properties
        public static DependencyProperty cntColSetColumnEditProperty =
            DependencyProperty.Register("cntColSetColumnEdit", typeof(int), typeof(bcDataGrid), new UIPropertyMetadata(-1));
        public int cntColSetColumnEdit
        {
            get { return (int)base.GetValue(cntColSetColumnEditProperty); }
            set { SetValue(cntColSetColumnEditProperty, value); }
        }
        public static DependencyProperty cntDescriptionProperty =
            DependencyProperty.Register("cntDescription", typeof(string), typeof(bcDataGrid), new UIPropertyMetadata(""));
        public string cntDescription
        {
            get { return (string)base.GetValue(cntDescriptionProperty); }
            set { SetValue(cntDescriptionProperty, value); }
        }

        public static DependencyProperty cntBorderThicknessProperty =
            DependencyProperty.Register("cntBorderThickness", typeof(Thickness), typeof(bcDataGrid), new UIPropertyMetadata(new Thickness(2)));
        public Thickness cntBorderThickness
        {
            get { return (Thickness)base.GetValue(cntBorderThicknessProperty); }
            set { SetValue(cntBorderThicknessProperty, value); }
        }

        public static DependencyProperty cntCornerRadiusProperty =
            DependencyProperty.Register("cntCornerRadius", typeof(CornerRadius), typeof(bcDataGrid), new UIPropertyMetadata(new CornerRadius(5)));
        public CornerRadius cntCornerRadius
        {
            get { return (CornerRadius)base.GetValue(cntCornerRadiusProperty); }
            set { SetValue(cntCornerRadiusProperty, value); }
        }
        public static DependencyProperty cntIsReadOnlyProperty =
            DependencyProperty.Register("cntIsReadOnly", typeof(bool), typeof(bcDataGrid), new PropertyMetadata(false));
        public bool cntIsReadOnly
        {
            get { return (bool)GetValue(cntIsReadOnlyProperty); }
            set { SetValue(cntIsReadOnlyProperty, value); }
        }
        public static DependencyProperty cntRowExpandProperty =
            DependencyProperty.Register("cntRowExpand", typeof(bool), typeof(bcDataGrid), new PropertyMetadata(false));
        public bool cntRowExpand
        {
            get { return (bool)GetValue(cntRowExpandProperty); }
            set { SetValue(cntRowExpandProperty, value); }
        }
        #endregion

        #region Setting
        public bool AddValidationRules;
        public bool DeleteRow;
        public List<Edl256.edComboBox> cboExcludeItems = new List<Edl256.edComboBox>();
        public bool ExecGetPostList = false;
        public bool cboExecSelectionChanged;
        // REVISAR //
        /// <summary>
        /// puedo utilizar esta propiedad para no permitir que se ejecute el evento
        /// selectionchanged de los combos para que no se ejecute luego valuechanged
        /// en ajustes negativos de stock al cargar un producto leyendo su serie
        /// en su evento valuechanged determina ya el valor del lote y deposito
        /// por lo tanto no tiene sentido que se ejecute los eventos selectionchanged
        /// de estos dos combobox
        /// </summary>
        public double _RowHeight = 20;
        public double _BarVerticalWidth = 15;
        public Forms.Action FormAction = Forms.Action.Init;
        public virtual void IsReadOnlyChanged() { }
        public virtual void SetValidationRules() { }
        public bool IsEnabledKeyEnterMoveFocus = true;
        /// <summary dgCboItems #DESARROLLAR#>
        /// se deberia utilizar para cargar listas cuyos datos no tengan  
        /// gran variabilidad durante la vida del comprobante, las mismas
        /// no pueden ser grandes colecciones, no se utilizaria en productos
        /// lotes o series, si podria ser en localidades y en colecciones
        /// menores, la coleccion se solicita desde la grilla y la primera
        /// vez debe cargar la coleccion completa en esta propiedad, el
        /// store procedure en la bd debe permitir devolver la coleccion
        /// completa si no se enviaron parametros de busqueda, a partir de
        /// alli en el control dgCbo debe aplicar linq sobre esta propiedad
        /// para resolver las busquedas por caracters, numeros o id
        /// esta propiedad es una coleccion que debera tener colecciones a
        /// su vez para cada combo de la grilla
        /// desarrollarlo en CrudCustomerGroups en los combos dgCboUsers,
        /// dgCboUserGroups, dgCboUserLevels
        /// la coleccion se puede cargar en background si se utiliza
        /// desde el comprobante BgDoWork
        /// </summary>
        public List<Edl256.dgComboBox> dgCboItems = new List<Edl256.dgComboBox>();
        public int FirstColumnEditable = -1;
        public int LastColumnEditable = 0;
        #endregion

        #region RoutedEvents
        public static readonly RoutedEvent DataGridColumnEditEvent = EventManager.RegisterRoutedEvent("DataGridColumnEdit", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(bcDataGrid));
        public event RoutedEventHandler DataGridColumnEdit
        {
            add { AddHandler(DataGridColumnEditEvent, value); }
            remove { RemoveHandler(DataGridColumnEditEvent, value); }
        }
        #endregion

        #region Build
        public void Build(List<ecDataGridColumn> oCollection)
        {
            double dtgWidth = VerticalScrollBarVisibility == ScrollBarVisibility.Visible ? _BarVerticalWidth : 0;
            if (oCollection != null)
            {
                foreach (var item in oCollection.OrderBy(x => x.ordnum).ToList())
                {
                    if (item.classname.ToString().ToLower().Contains("checkbox"))
                    {
                        if (item.name.ToLower() == "active")
                        {
                            DataGridTextColumn oCol = new DataGridTextColumn();
                            oCol.Header = item.header;
                            oCol.Width = 10;
                            Binding myBinding = new Binding();
                            myBinding.Path = new PropertyPath("Flag");
                            oCol.Binding = myBinding;
                            oCol.CellStyle = this.FindResource("DataGridFlagStyle") as Style;
                            Columns.Add(oCol);
                            dtgWidth = dtgWidth + 10;
                        }
                        else
                        {
                            DataGridCheckBoxColumn oCol = new DataGridCheckBoxColumn();
                            oCol.Header = item.header;
                            oCol.Width = 20;
                            Binding myBinding = new Binding();
                            myBinding.Path = new PropertyPath(item.name);
                            oCol.Binding = myBinding;
                            Columns.Add(oCol);
                            dtgWidth = dtgWidth + 20;
                        }
                    }
                    else
                    {
                        DataGridTextColumn oCol = new DataGridTextColumn();
                        oCol.Header = item.header;
                        string stylename = "";
                        switch (item.alignment)
                        {
                            case TextAlignment.Left:
                                stylename = "DataGridAlignToLeftCellStyle";
                                break;
                            case TextAlignment.Center:
                                stylename = "DataGridAlignToCenterCellStyle";
                                break;
                            case TextAlignment.Right:
                                stylename = "DataGridAlignToRightCellStyle";
                                break;
                        }
                        double colwidth = item.width;
                        if (item.name.ToLower() == "state" || item.name.ToLower() == "stdid")
                        {
                            colwidth = 10;
                            stylename = "DataGridFlagStyle";
                        }
                        if (item.stringformat == "dd/MM/yy")
                        {
                            colwidth = 55;
                            stylename = "DataGridAlignToCenterCellStyle";
                        }
                        stylename = !String.IsNullOrEmpty(item.stylename) ? item.stylename : stylename;
                        oCol.Width = colwidth;
                        oCol.CellStyle = this.FindResource(stylename) as Style;
                        Binding myBinding = new Binding();
                        myBinding.Path = new PropertyPath(item.name);
                        myBinding.StringFormat = item.stringformat;
                        oCol.Binding = myBinding;
                        Columns.Add(oCol);
                        dtgWidth = dtgWidth + colwidth;
                    }
                }
                this.Width = dtgWidth + this.RowHeaderWidth + (VerticalScrollBarVisibility == ScrollBarVisibility.Visible ? 25 : 0);
            }
        }
        #endregion

        #region GetFirstColumnEditable
        public void GetFirstColumnEditable()
        {
            FirstColumnEditable = -1;
            foreach (DataGridColumn dc in Columns)
            {
                if (dc.GetType().Name != "DataGridCheckBoxColumn")
                {
                    if (!dc.IsReadOnly & dc.Visibility == Visibility.Visible)
                    {
                        if (FirstColumnEditable == -1)
                            FirstColumnEditable = dc.DisplayIndex;
                        LastColumnEditable = dc.DisplayIndex;
                    }
                }
            }
        }
        public bool IsLastColumnEditable()
        {
            bool RetVal = false;
            if (CurrentColumn != null)
            {
                if (LastColumnEditable == CurrentColumn.DisplayIndex)
                {
                    RetVal = true;
                    return RetVal;
                }
            }
            return RetVal;
        }
        #endregion

        #region MoveFocusNavigation
        public void MoveFocusNavigation(KeyEventArgs e)
        {
            var uiElement = e.OriginalSource as UIElement;
            if (uiElement != null)
            {
                if (IsEnabledKeyEnterMoveFocus)
                {
                    if (CurrentCell.Column.DisplayIndex == LastColumnEditable)
                    {
                        DataGridCell cell = this.GetCell(SelectedIndex, FirstColumnEditable);
                        if (cell != null) cell.Focus();
                    }
                    else
                    {
                        e.Handled = true;
                        uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
                    }
                    if (!IsReadOnly)
                    {
                        DataGridCell cell = DataGridHelper.GetSelectedCell(this);
                        if (cell != null)
                        {
                            cell.IsEditing = false;
                            BeginEdit();
                        }
                    }
                }
            }
        }

        public void MoveFocusNavigation(RoutedEventArgs e)
        {
            var uiElement = e.OriginalSource as UIElement;
            if (IsEnabledKeyEnterMoveFocus)
            {
                if (CurrentCell.Column.DisplayIndex == LastColumnEditable)
                {
                    DataGridCell cell = this.GetCell(SelectedIndex, FirstColumnEditable);
                    if (cell != null) cell.Focus();
                }
                else
                {
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
                }
                if (!IsReadOnly)
                {
                    DataGridCell cell = DataGridHelper.GetSelectedCell(this);
                    if (cell != null)
                    {
                        cell.IsEditing = false;
                        BeginEdit();
                    }
                }
            }
        }
        #endregion

        #region SetDecimals
        public void SetDecimals(int Decimals)
        {
            foreach (TextBlock txt in ControlsHelper.FindVisualChildren<TextBlock>(this))
            {
                switch (txt.Name)
                {
                    case "txt2dec":
                        txt.Visibility = Decimals == 3 ? Visibility.Collapsed : Visibility.Visible;
                        break;
                    case "txt3dec":
                        txt.Visibility = Decimals == 3 ? Visibility.Visible : Visibility.Collapsed;
                        break;
                }
            }
            foreach (TextBox txt in ControlsHelper.FindVisualChildren<TextBox>(this))
            {
                switch (txt.Name)
                {
                    case "txt2dec":
                        txt.Visibility = Decimals == 3 ? Visibility.Collapsed : Visibility.Visible;
                        break;
                    case "txt3dec":
                        txt.Visibility = Decimals == 3 ? Visibility.Visible : Visibility.Collapsed;
                        break;
                }
            }
        }
        #endregion

        #region SetDataGridColumnEdit
        protected bool SettingColumnEdit = false;
        public Edl256.edComboBox cboEntity;
        public bool cboAlternativeSearch;
        public void SetDataGridColumnEdit(Edl256.edComboBox oEntity)
        {
            SettingColumnEdit = true;
            cboEntity = oEntity;
            RaiseEvent(new RoutedEventArgs(DataGridColumnEditEvent));
            if (cntColSetColumnEdit != -1)
                FirstColumnEditable = cntColSetColumnEdit;
            else
                GetFirstColumnEditable();
        }
        #endregion

        #region SetCtrls
        public void SetCtrls(Wpf256.Forms.Action FormAction, bool ReadOnly)
        {
            IsReadOnly = ReadOnly;
            this.FormAction = FormAction;
            IsReadOnlyChanged();
            SetValidationRules();
        }
        #endregion

    }

    public class cmDataGrid : bcDataGrid
    {
        #region Properties
        public static DependencyProperty cntIncludeTotalProperty =
            DependencyProperty.Register("cntIncludeTotal", typeof(bool), typeof(cmDataGrid), new UIPropertyMetadata(false));
        public bool cntIncludeTotal
        {
            get { return (bool)base.GetValue(cntIncludeTotalProperty); }
            set { SetValue(cntIncludeTotalProperty, value); }
        }
        public static DependencyProperty cntZeroTotalProperty =
            DependencyProperty.Register("cntZeroTotal", typeof(bool), typeof(cmDataGrid), new UIPropertyMetadata(false));
        public bool cntZeroTotal
        {
            get { return (bool)base.GetValue(cntZeroTotalProperty); }
            set { SetValue(cntZeroTotalProperty, value); }
        }
        public static DependencyProperty cntIncludeAverageProperty =
            DependencyProperty.Register("cntIncludeAverage", typeof(bool), typeof(cmDataGrid), new UIPropertyMetadata(false));
        public bool cntIncludeAverage
        {
            get { return (bool)base.GetValue(cntIncludeAverageProperty); }
            set { SetValue(cntIncludeAverageProperty, value); }
        }
        public static DependencyProperty cntZeroAverageProperty =
            DependencyProperty.Register("cntZeroAverage", typeof(bool), typeof(cmDataGrid), new UIPropertyMetadata(false));
        public bool cntZeroAverage
        {
            get { return (bool)base.GetValue(cntZeroAverageProperty); }
            set { SetValue(cntZeroAverageProperty, value); }
        }
        #endregion

        #region SetMonth
        public void SetMonth(DateTime DateIni, ecDataGridColumn ColFormat, bool Flag = false)
        {
            List<ecDataGridColumn> oCollection = new List<ecDataGridColumn>();
            int Month = DateIni.Month;
            for (int i = 1; i < 13; i++)
            {
                string MontShortName = Edl256.Helper.GetMonthShortName(Month);
                oCollection.Add(new ecDataGridColumn()
                {
                    ordnum = i,
                    name = Flag ? "Flag" + MontShortName : MontShortName,
                    header = MontShortName,
                    classname = ColFormat.classname,
                    alignment = ColFormat.alignment,
                    stringformat = ColFormat.stringformat,
                    width = ColFormat.width,
                    stylename = Flag ? "DataGridFlag" + MontShortName : ColFormat.stylename
                });
                Month++;
                if (Month == 13) Month = 1;
            }
            if (cntIncludeTotal)
            {
                oCollection.Add(new ecDataGridColumn()
                {
                    ordnum = 13,
                    name = Flag ? "FlagTOT" : !cntZeroTotal ? "TOT" : "ZERO",
                    header = "TOT",
                    classname = ColFormat.classname,
                    alignment = ColFormat.alignment,
                    stringformat = ColFormat.stringformat,
                    width = ColFormat.width,
                    stylename = Flag ? "DataGridFlagTOT" : ColFormat.stylename
                });
            }
            if (cntIncludeAverage)
            {
                oCollection.Add(new ecDataGridColumn()
                {
                    ordnum = 14,
                    name = Flag ? "FlagPRO" : !cntZeroAverage ? "PRO" : "ZERO",
                    header = "PRO",
                    classname = ColFormat.classname,
                    alignment = ColFormat.alignment,
                    stringformat = ColFormat.stringformat,
                    width = ColFormat.width,
                    stylename = Flag ? "DataGridFlagPRO" : ColFormat.stylename
                });
            }
            Columns.Clear();
            Build(oCollection);
        }
        #endregion
    }

    public class ccDataGrid : bcDataGrid
    {
        public double OriginalWidth = 0;
        public double OriginalFont = 0;
        public double OriginalLeft = 0;
        public double OriginalRowHeight = 0;
        public double SFactor = 1;
        public bool NotReSizeRow = false;
        public bool NotReSize = false;

        public ccDataGrid()
        {
            IsSynchronizedWithCurrentItem = true;
            SizeChanged += OnSizeChanged;
            LoadingRow += OnLoadingRow;
        }

        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            OriginalWidth = Width;
            OriginalFont = FontSize;
            OriginalLeft = Margin.Left;
        }
        #endregion

        #region OnLoadingRow
        private void OnLoadingRow(object sender, DataGridRowEventArgs e)
        {
            if (cntRowExpand)
                e.Row.HeaderTemplate = (DataTemplate)this.FindResource("RowHeaderTemplateExpander");
            if (!NotReSizeRow)
                ReSizeRow();
        }
        #endregion

        #region SizeChanged
        private void OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (!NotReSize)
            {
                try
                {
                    double PreviewSFactor = SFactor;
                    Control tmp = sender as Control;
                    if (OriginalWidth == 0 & e.PreviousSize.Width != 0)
                    {
                        OriginalWidth = e.PreviousSize.Width;
                        OriginalFont = tmp.FontSize;
                    }
                    if (OriginalWidth != 0)
                    {
                        double sChange = e.NewSize.Width / OriginalWidth;
                        double PreviousSize = tmp.FontSize;
                        tmp.FontSize = OriginalFont * sChange;
                        SFactor = tmp.FontSize / PreviousSize;
                    }
                    if (PreviewSFactor != SFactor)
                    {
                        ReSizeRow();
                        ReSizeCol();
                    }
                }
                catch (Exception oEx)
                {
                    CustomControls.TaskDialog.ShowException("RESIZE ERROR BCDATAGRID", oEx);
                }
            }
        }
        public void ReSizeRow()
        {
            if (!Double.IsNaN(OriginalWidth))
            {
                double sChange = ActualWidth / OriginalWidth;
                var itemsSource = this.ItemsSource as IEnumerable;
                if (itemsSource != null & sChange != 0)
                {
                    foreach (var item in itemsSource)
                    {
                        var row = this.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;
                        if (row != null)
                        {
                            if (OriginalRowHeight == 0) OriginalRowHeight = row.Height;
                            row.FontSize = OriginalFont * sChange;
                            row.Height = OriginalRowHeight * sChange;
                        }

                    }
                }
            }
        }

        public void ReSizeCol()
        {
            for (int i = 0; i < Columns.Count; i++)
            {
                if (Columns[i].MaxWidth != 0)
                {
                    Columns[i].Width = Columns[i].Width.Value * SFactor;
                    DataGridColumnHeader colHeader = DataGridHelper.GetHeader(Columns[i], this);
                    if (colHeader != null)
                    {
                        colHeader.FontSize = colHeader.FontSize * SFactor;
                        colHeader.Height = colHeader.Height * SFactor;
                    }
                }
            }
            // OJO QUE AFECTA ROWDETAILSTEMPLATE
            foreach (FrameworkElement cc in ControlsHelper.FindVisualChildren<FrameworkElement>(this))
            {
                if (cc.Name.Contains("Scroll"))
                {
                    cc.Height = cc.ActualHeight * SFactor;
                    cc.Width = cc.ActualWidth * SFactor;
                }
            }
        }
        #endregion
    }

    public class ceDataGrid : ccDataGrid
    {
        public bool AlertInvalid = true;
        public string ValidErrorMsg = "";
        public string CellValue;
        public string[] RowValue;
        private bool IsEditing;
        private bool IsCanUserAddRows;
        public bool IsCanUserDeleteRows;
        public int RowIndex;
        public bool RowDetailVisible;
        private int prevRowIndex = -1;
        private int currRowIndex = -1;

        #region Properties
        public static DependencyProperty cntCustomRowDeleteProperty =
            DependencyProperty.Register("cntCustomRowDelete", typeof(bool), typeof(ceDataGrid), new UIPropertyMetadata(false));
        public bool cntCustomRowDelete
        {
            get { return (bool)base.GetValue(cntCustomRowDeleteProperty); }
            set { SetValue(cntCustomRowDeleteProperty, value); }
        }
        public static DependencyProperty cntCanUserDropRowProperty =
            DependencyProperty.Register("cntCanUserDropRow", typeof(bool), typeof(ceDataGrid), new UIPropertyMetadata(false));
        public bool cntCanUserDropRow
        {
            get { return (bool)base.GetValue(cntCanUserDropRowProperty); }
            set { SetValue(cntCanUserDropRowProperty, value); }
        }
        public static DependencyProperty cntCanUserDuplicateRowProperty =
            DependencyProperty.Register("cntCanUserDuplicateRow", typeof(bool), typeof(ceDataGrid), new UIPropertyMetadata(false));
        public bool cntCanUserDuplicateRow
        {
            get { return (bool)base.GetValue(cntCanUserDuplicateRowProperty); }
            set { SetValue(cntCanUserDuplicateRowProperty, value); }
        }
        public static DependencyProperty cntAllowOrderDropRowProperty =
            DependencyProperty.Register("cntAllowOrderDropRow", typeof(bool), typeof(ceDataGrid), new UIPropertyMetadata(true));
        public bool cntAllowOrderDropRow
        {
            get { return (bool)base.GetValue(cntAllowOrderDropRowProperty); }
            set { SetValue(cntAllowOrderDropRowProperty, value); }
        }

        public static DependencyProperty cntColAddEnterEventProperty =
            DependencyProperty.Register("cntColAddEnterEvent", typeof(int), typeof(bcDataGrid), new UIPropertyMetadata(-1));
        public int cntColAddEnterEvent
        {
            get { return (int)base.GetValue(cntColAddEnterEventProperty); }
            set { SetValue(cntColAddEnterEventProperty, value); }
        }
        public static DependencyProperty cntColSubEnterEventProperty =
            DependencyProperty.Register("cntColSubEnterEvent", typeof(int), typeof(bcDataGrid), new UIPropertyMetadata(-1));
        public int cntColSubEnterEvent
        {
            get { return (int)base.GetValue(cntColSubEnterEventProperty); }
            set { SetValue(cntColSubEnterEventProperty, value); }
        }
        public static DependencyProperty cntValidateProperty =
            DependencyProperty.Register("cntValidate", typeof(bool), typeof(bcDataGrid), new UIPropertyMetadata(false));
        public bool cntValidate
        {
            get { return (bool)base.GetValue(cntValidateProperty); }
            set { SetValue(cntValidateProperty, value); }
        }
        public static DependencyProperty cntIsRequiredProperty =
            DependencyProperty.Register("cntIsRequired", typeof(bool), typeof(bcDataGrid), new UIPropertyMetadata(true));
        public bool cntIsRequired
        {
            get { return (bool)base.GetValue(cntIsRequiredProperty); }
            set { SetValue(cntIsRequiredProperty, value); }
        }
        public static DependencyProperty cntMsgRequiredProperty =
            DependencyProperty.Register("cntMsgRequired", typeof(string), typeof(bcDataGrid),
                new UIPropertyMetadata("NO HA INGRESADO DATOS VALIDOS EN LA GRILLA"));
        public string cntMsgRequired
        {
            get { return (string)base.GetValue(cntMsgRequiredProperty); }
            set { SetValue(cntMsgRequiredProperty, value); }
        }

        public static DependencyProperty UniqueErrorMsgProperty =
            DependencyProperty.Register("UniqueErrorMsg", typeof(string), typeof(ceDataGrid), new UIPropertyMetadata(""));
        public string UniqueErrorMsg
        {
            get { return (string)base.GetValue(UniqueErrorMsgProperty); }
            set { SetValue(UniqueErrorMsgProperty, value); }
        }

        public static DependencyProperty cntRowHeaderTemplateExpanderVisibleProperty =
            DependencyProperty.Register("cntRowHeaderTemplateExpanderVisible", typeof(bool), typeof(ceDataGrid), new UIPropertyMetadata(true));
        public bool cntRowHeaderTemplateExpanderVisible
        {
            get { return (bool)base.GetValue(cntRowHeaderTemplateExpanderVisibleProperty); }
            set { SetValue(cntRowHeaderTemplateExpanderVisibleProperty, value); }
        }

        public static DependencyProperty cntValidPassErrorProperty =
            DependencyProperty.Register("cntValidPassError", typeof(bool), typeof(bcDataGrid), new UIPropertyMetadata(false));
        public bool cntValidPassError
        {
            get { return (bool)base.GetValue(cntValidPassErrorProperty); }
            set { SetValue(cntValidPassErrorProperty, value); }
        }
        #endregion

        #region RoutedEvents
        public static readonly RoutedEvent DataGridRowDeleteEvent = EventManager.RegisterRoutedEvent("DataGridRowDelete", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ceDataGrid));
        public event RoutedEventHandler DataGridRowDelete
        {
            add { AddHandler(DataGridRowDeleteEvent, value); }
            remove { RemoveHandler(DataGridRowDeleteEvent, value); }
        }
        public static readonly RoutedEvent DataGridAddRowValEvent = EventManager.RegisterRoutedEvent("DataGridAddRowVal", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ceDataGrid));
        public event RoutedEventHandler DataGridAddRowVal
        {
            add { AddHandler(DataGridAddRowValEvent, value); }
            remove { RemoveHandler(DataGridAddRowValEvent, value); }
        }
        public static readonly RoutedEvent DataGridPKeyEnterEvent = EventManager.RegisterRoutedEvent("DataGridPKeyEnter", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ceDataGrid));
        public event RoutedEventHandler DataGridPKeyEnter
        {
            add { AddHandler(DataGridPKeyEnterEvent, value); }
            remove { RemoveHandler(DataGridPKeyEnterEvent, value); }
        }
        public static readonly RoutedEvent DataGridBeginEditEvent = EventManager.RegisterRoutedEvent("DataGridBeginEdit", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ceDataGrid));
        public event RoutedEventHandler DataGridBeginEdit
        {
            add { AddHandler(DataGridBeginEditEvent, value); }
            remove { RemoveHandler(DataGridBeginEditEvent, value); }
        }
        public static readonly RoutedEvent DataGridCellValueEvent = EventManager.RegisterRoutedEvent("DataGridCellValue", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ceDataGrid));
        public event RoutedEventHandler DataGridCellValue
        {
            add { AddHandler(DataGridCellValueEvent, value); }
            remove { RemoveHandler(DataGridCellValueEvent, value); }
        }
        public static readonly RoutedEvent DataGridCellValidEvent = EventManager.RegisterRoutedEvent("DataGridCellValid", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ceDataGrid));
        public event RoutedEventHandler DataGridCellValid
        {
            add { AddHandler(DataGridCellValidEvent, value); }
            remove { RemoveHandler(DataGridCellValidEvent, value); }
        }
        #endregion
        public ceDataGrid()
        {
            if (!IsReadOnly)
            {
                //RowHeaderWidth = 15; //es necesario en cacos como sdispachtnotes en las vistas que inicialmente estan hidden
                PreviewKeyDown += OnPreviewKeyDown;
                BeginningEdit += OnBeginningEdit;
                CellEditEnding += OnCellEditEnding;
                CurrentCellChanged += OnCurrentCellChanged;
                LoadingRow += OnLoadingRow;
                Loaded += OnLoaded;
                MouseDoubleClick += OnMouseDoubleClick;
                IsEnabledChanged += OnIsEnabledChanged;
                IsCanUserAddRows = CanUserAddRows;
                SelectionChanged += OnSelectionChanged;
                MouseRightButtonDown += OnMouseRightButtonDown;
                RowDetailsVisibilityChanged += OnRowDetailsVisibilityChanged;
                Drop += OnDrop;
                PreviewMouseRightButtonDown += OnPreviewMouseRightButtonDown;
            }
        }

        #region OnPreviewMouseRightButtonDown
        private void OnPreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            // no se puede tener dos grillas anidadas con la posibilidad de arrastrar las filas
            // ej cnRegsCarrierDelivery, solo lo hacemos en la grilla interna
            if (cntCanUserDropRow)
            {
                prevRowIndex = GetDataGridItemCurrentRowIndex(e.GetPosition);
                if (prevRowIndex < 0)
                    return;
                SelectedIndex = prevRowIndex;
                Edl256.dgRow obj = Items[prevRowIndex] as Edl256.dgRow;
                if (obj == null)
                    return;
                DragDropEffects dragdropeffects = DragDropEffects.Move;
                if (DragDrop.DoDragDrop(this, obj, dragdropeffects)
                                    != DragDropEffects.None)
                {
                    SelectedItem = obj;
                }
            }
        }
        private int GetDataGridItemCurrentRowIndex(GetDragDropPosition pos)
        {
            int currIndex = -1;
            for (int i = 0; i < Items.Count; i++)
            {
                DataGridRow itm = GetDataGridRowItem(i);
                if (IsTheMouseOnTargetRow(itm, pos))
                {
                    currIndex = i;
                    break;
                }
            }
            return currIndex;
        }
        private DataGridRow GetDataGridRowItem(int index)
        {
            if (ItemContainerGenerator.Status
                    != GeneratorStatus.ContainersGenerated)
                return null;
            return ItemContainerGenerator.ContainerFromIndex(index) as DataGridRow;
        }
        private bool IsTheMouseOnTargetRow(Visual theTarget, GetDragDropPosition pos)
        {
            if (theTarget == null) return false;
            Rect posBounds = VisualTreeHelper.GetDescendantBounds(theTarget);
            Point theMousePos = pos((IInputElement)theTarget);
            return posBounds.Contains(theMousePos);
        }
        #endregion

        #region OnDrop
        private void OnDrop(object sender, DragEventArgs e)
        {
            if (prevRowIndex < 0)
                return;
            currRowIndex = GetDataGridItemCurrentRowIndex(e.GetPosition);
            if (currRowIndex < 0)
                return;
            if (currRowIndex == prevRowIndex)
                return;
            RowDrop();
        }
        #endregion

        #region OnRowDetailsVisibilityChanged
        private void OnRowDetailsVisibilityChanged(object sender, DataGridRowDetailsEventArgs e)
        {
            RowDetailVisible = !RowDetailVisible;
            if (RowDetailVisible)
            {
                try
                {
                    foreach (DockPanel ctrl in Wpf256.ControlsHelper.FindLogicalChildren<DockPanel>(e.DetailsElement))
                    {
                        if (ctrl.Name == "dkpEditDetail")
                        {
                            ctrl.Visibility = FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update ? Visibility.Visible : Visibility.Collapsed;
                            break;
                        }
                    }
                    int ctrEn = 0;
                    foreach (Wpf256.CustomControls.ccLblBase ctrl in Wpf256.ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblBase>(e.DetailsElement))
                    {
                        ctrEn++;
                        Wpf256.ControlsHelper.SetCtrEnabled(FormAction, !IsReadOnly, ctrl, ctrEn);
                    }
                    //foreach (Wpf256.ccBtnToolBar ctrl in Wpf256.ControlsHelper.FindLogicalChildren<Wpf256.ccBtnToolBar>(e.DetailsElement))
                    //{
                    //    ctrl.IsEnabled = !IsReadOnly;
                    //}
                    //foreach (Wpf256.CustomControls.ccPopupExpander ctrl in Wpf256.ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccPopupExpander>(e.DetailsElement))
                    //{
                    //    ctrl.IsEnabled = !IsReadOnly;
                    //}
                }
                catch { }
            }
        }
        #endregion

        #region OnMouseRightButtonDown
        private void OnMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                currRowIndex = GetDataGridItemCurrentRowIndex(e.GetPosition);
                if (currRowIndex < 0)
                    return;
                DataGridRow dgRow = DataGridHelper.GetRow(this, currRowIndex);
                if (dgRow != null)
                {
                    Edl256.dgRow obj = (Edl256.dgRow)dgRow.Item;
                    string rowError = "";
                    if (dgRow.ToolTip != null)
                    {
                        rowError = Validation.GetHasError(dgRow) ? dgRow.ToolTip.ToString() : "";
                        if (obj != null)
                        {
                            if (!obj.IsValid)
                            {
                                rowError = dgRow.ToolTip.ToString();
                            }
                        }
                    }
                    if (rowError != "")
                        CustomControls.TaskDialog.ShowWarning("ESTE RENGLON ES INVALIDO", rowError);
                    else
                    {
                        if (cntCanUserDuplicateRow)
                        {
                            DependencyObject dep = (DependencyObject)e.OriginalSource;
                            while ((dep != null) & !(dep is DataGridRowHeader) & !(dep is DataGridCell))
                            {
                                dep = VisualTreeHelper.GetParent(dep);
                            }
                            if (dep == null)
                                return;
                            if (dep is DataGridRowHeader)
                            {
                                RowDuplicate(obj);
                            }
                        }
                    }
                }
            }
            catch { }
        }
        #endregion

        #region OnCurrentCellChanged
        private void OnCurrentCellChanged(object sender, EventArgs e)
        {
            if (SelectedIndex > -1 & Items.Count > SelectedIndex)
                RaiseEvent(new RoutedEventArgs(DataGridCellValidEvent));
        }
        #endregion

        #region OnSelectionChanged
        private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CurrentCell.Column != null)
            {
                if ((CurrentCell.Column.DisplayIndex == cntColSetColumnEdit || SettingColumnEdit) & SelectedIndex > -1 & Items.Count > SelectedIndex + 1)
                {
                    cboEntity = null;
                    RaiseEvent(new RoutedEventArgs(DataGridColumnEditEvent));
                    if (cntColSetColumnEdit != -1)
                        FirstColumnEditable = cntColSetColumnEdit;
                    else
                        GetFirstColumnEditable();
                }
            }
        }
        #endregion

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            RowDetailsVisibilityMode = DataGridRowDetailsVisibilityMode.Collapsed;
            IsCanUserDeleteRows = CanUserDeleteRows;
            RowValue = new string[Columns.Count];
            if (String.IsNullOrEmpty(UniqueErrorMsg))
                UniqueErrorMsg = "EXISTEN RENGLONES QUE CONTIENE VALORES DUPLICADOS";
            SetValidationRules();
        }
        #endregion

        #region IsEnabledChanged
        private void OnIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (IsEnabled)
                SetValidationRules();
        }
        #endregion

        #region SetValidationRules
        public override void SetValidationRules()
        {
            AddValidationRules = false;
            RowValidationRules.Clear();
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                //Comprueba los errores de validación provocados por la implementación de IDataErrorInfo.
                RowValidationRules.Add(new DataErrorValidationRule());
            }
            else
            {
                //es util en los casos que las grillas se expanden sino se cargan siempre en modo de edicion
                //de este modo se fuerza que sean solo de lecturas cuando se esta en una consulta
                if (FormAction == Wpf256.Forms.Action.Query)
                    IsReadOnly = true;
            }
            if (IsCanUserAddRows)
            {
                RowValidationRules.Add(new dgUniqueRowValidationRule(UniqueErrorMsg));
                if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
                {
                    RaiseEvent(new RoutedEventArgs(DataGridAddRowValEvent));
                    AddValidationRules = true;
                }
            }
        }
        #endregion

        #region OnLoadingRow
        private void OnLoadingRow(object sender, DataGridRowEventArgs e)
        {
            if (RowValidationRules.Count > 0)
            {
                try
                {
                    var rv = (CustomControls.dgUniqueRowValidationRule)RowValidationRules[RowValidationRules.Count > 1 ? 1 : 0];
                    rv.Collection = ItemsSource.Cast<Edl256.dgRow>().ToList();
                    RaiseEvent(new RoutedEventArgs(DataGridAddRowValEvent));
                }
                catch { }
            }
            if (FirstColumnEditable == -1)
            {
                GetFirstColumnEditable();
            }
            UpdateRowHeaderTemplate("LoadingRow", e.Row);
        }
        #endregion

        #region UpdateRowHeaderTemplate
        private void UpdateRowHeaderTemplate(string EventName, DataGridRow dgRow)
        {
            bool OneRow = Items.Count > 1 & ItemsSource.Cast<Edl256.dgRow>().ToList().Count > 1 ? false : true;
            IsEditing = false;
            string RowHeaderTemplate = "RowHeaderTemplateDefault";
            bool IsValid = true;
            bool IsLocked = false;
            bool NotExpand = false;
            if (dgRow.Item != CollectionView.NewItemPlaceholder)
            {
                Edl256.dgRow obj = (Edl256.dgRow)dgRow.Item;
                if (obj != null)
                {
                    IsLocked = obj.IsLocked;
                    IsValid = obj.IsValid;
                    NotExpand = obj.NotExpand;
                }
            }
            if (!IsValid)
            {
                RowHeaderTemplate = "RowHeaderTemplateError";
            }
            else
            {
                switch (EventName)
                {
                    case "LoadingRow":
                        if (dgRow.Item == CollectionView.NewItemPlaceholder)
                        {
                            if ((FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update || FormAction == Wpf256.Forms.Action.Query))
                            {
                                RowHeaderTemplate = "RowHeaderTemplateAdd";
                            }
                        }
                        else
                        {
                            RowHeaderTemplate = IsLocked ? "RowHeaderTemplateLocked" :
                                (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update) & (CanUserDeleteRows || IsCanUserDeleteRows) & (!OneRow || !IsReadOnly) ? (cntCanUserDuplicateRow ? "RowHeaderTemplateDuplicate" : "RowHeaderTemplateDelete") :
                                IsReadOnly ? "RowHeaderTemplateDefault" : "RowHeaderTemplateEditBegin";
                        }
                        break;
                    case "BeginningEdit":
                        IsEditing = true;
                        RowHeaderTemplate = IsLocked ? "RowHeaderTemplateLocked" : "RowHeaderTemplateEditBegin";
                        break;
                    case "CellEditEnding":
                        RowHeaderTemplate = IsLocked ? "RowHeaderTemplateLocked" :
                            (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update) & (CanUserDeleteRows || IsCanUserDeleteRows) & !OneRow ? (cntCanUserDuplicateRow ? "RowHeaderTemplateDuplicate" : "RowHeaderTemplateDelete") : "RowHeaderTemplateDefault";
                        break;
                    case "IsReadOnlyChanged":
                        RowHeaderTemplate = IsLocked ? "RowHeaderTemplateLocked" :
                            (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update) & (CanUserDeleteRows || IsCanUserDeleteRows) & !OneRow ? (cntCanUserDuplicateRow ? "RowHeaderTemplateDuplicate" : "RowHeaderTemplateDelete") : "RowHeaderTemplateDefault";
                        break;
                }
            }
            dgRow.HeaderTemplate = (DataTemplate)this.FindResource(RowDetailsTemplate != null & RowHeaderTemplate != "RowHeaderTemplateAdd" &
                cntRowHeaderTemplateExpanderVisible & !NotExpand ? "RowHeaderTemplateExpander" : RowHeaderTemplate);
            try
            {
                dgRow.UpdateLayout();
            }
            catch { }
        }
        #endregion

        #region OnBeginingEdit
        private void OnBeginningEdit(object sender, DataGridBeginningEditEventArgs e)
        {
            RowIndex = DataGridHelper.GetRowIndex(e.Row);
            Edl256.dgRow obj = (Edl256.dgRow)e.Row.Item;
            if (obj != null)
            {
                obj.IsFormEditing = ((FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update) & !IsReadOnly) ? true : false;
                if (obj.IsLocked) e.Cancel = true;
                obj.Index = SelectedIndex;
            }
            UpdateRowHeaderTemplate("BeginningEdit", e.Row);
            RaiseEvent(new RoutedEventArgs(DataGridBeginEditEvent));
        }
        #endregion

        #region OnCellEditEnding
        private void OnCellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            ValidErrorMsg = "";
            Edl256.dgRow obj = (Edl256.dgRow)e.Row.Item;
            if (obj != null)
            {
                Edl256.cmBaseINPC var = (Edl256.cmBaseINPC)DataContext;
                if (var != null)
                    var.ItemsList();
                if (obj.IsValid)
                {
                    RaiseEvent(new RoutedEventArgs(DataGridCellValueEvent));
                    if (IsLastColumnEditable() && ValidErrorMsg != "")
                    {
                        cnChildForm ucParent = ControlsHelper.FindParentcnChildForm(this);
                        if (cntValidPassError & ucParent != null)
                            Wpf256.CustomControls.TaskDialog.ShowPassword(ucParent, "ERROR EDITANDO LA GRILLA", ValidErrorMsg);
                        else
                            Wpf256.CustomControls.TaskDialog.ShowWarning("ERROR EDITANDO LA GRILLA", ValidErrorMsg);
                        e.Cancel = true;
                    }
                }
                else
                {
                    RaiseEvent(new RoutedEventArgs(DataGridCellValueEvent));
                    if (IsLastColumnEditable() && AlertInvalid & !String.IsNullOrWhiteSpace(obj.Error))
                    {
                        cnChildForm ucParent = ControlsHelper.FindParentcnChildForm(this);
                        if (cntValidPassError & ucParent != null)
                            Wpf256.CustomControls.TaskDialog.ShowPassword(ucParent, "ERROR EDITANDO LA GRILLA", obj.Error);
                        else
                            Wpf256.CustomControls.TaskDialog.ShowWarning("ERROR EDITANDO LA GRILLA", obj.Error);
                        e.Cancel = true;
                        AlertInvalid = false;   // esto evita que el cartel aparezca dos veces
                    }
                }
            }
        }
        #endregion

        #region IsReadOnlyChanged
        public override void IsReadOnlyChanged()
        {
            try
            {
                AllowDrop = !IsReadOnly & cntCanUserDropRow ? true : false;
                if ((FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update))
                {
                    foreach (DataGridRow row in DataGridHelper.GetDataGridRows(this))
                    {
                        if (row != null)
                        {
                            UpdateRowHeaderTemplate("IsReadOnlyChanged", row);
                        }
                    }
                }
            }
            catch { }
        }
        #endregion

        #region OnPreviewKeyDown
        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (CurrentCell.Column != null)
            {
                if (CanUserDeleteRows & e.Key == Key.Delete & CurrentCell.Column.DisplayIndex == FirstColumnEditable & !IsEditing)
                {
                    RowDelete();
                }
                else
                {
                    if (CurrentCell.Column != null)
                    {
                        #region Move Next Control When Pressed Key Enter 
                        var uiElement = e.OriginalSource as UIElement;
                        /// presionando la tecla +/- sobre una columna predeterminada se ejecuta el evento datagridpkeyenterevent 
                        /// ej carga de producto alternativo presionando sobre el numero de renglon
                        /// tiene la limitacion que solo se puede aplicar sobre una sola columna de la grilla y contemplar solo
                        /// dos variantes determinadas por haber presionado la tecla + o la tecla -
                        if ((e.Key == Key.Enter) || (e.Key == Key.Return)
                            || (e.Key == Key.Add & CurrentCell.Column.DisplayIndex == cntColAddEnterEvent)
                            || (e.Key == Key.Subtract & CurrentCell.Column.DisplayIndex == cntColSubEnterEvent))
                        {
                            if ((e.Key == Key.Add & CurrentCell.Column.DisplayIndex == cntColAddEnterEvent)
                                || (e.Key == Key.Subtract & CurrentCell.Column.DisplayIndex == cntColSubEnterEvent))
                            {
                                cboExecSelectionChanged = false;
                                RaiseEvent(new RoutedEventArgs(DataGridPKeyEnterEvent));
                                cboExecSelectionChanged = true;
                            }
                            MoveFocusNavigation(e);
                        }
                        else
                        {
                            if (CurrentCell.Column.DisplayIndex == FirstColumnEditable)
                            {
                                BeginEdit();
                            }
                        }
                        #endregion
                    }
                }
            }
        }
        #endregion

        #region OnMouseDoubleClick
        private void OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridRowHeader) & !(dep is DataGridCell))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            //DataGridCell cell = DataGridHelper.GetSelectedCell(this);
            if ((FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update) & (CanUserDeleteRows || IsCanUserDeleteRows)
                & dep is DataGridRowHeader)
            {
                RowDelete();
            }
        }
        #endregion

        #region RowDelete
        private void RowDelete()
        {
            DataGridRow dgRow = (DataGridRow)ItemContainerGenerator.ContainerFromItem(CurrentItem);
            if (dgRow != null)
            {
                try
                {
                    bool IsDuplicate = dgRow.ToolTip != null && dgRow.ToolTip.ToString().Contains("ESTA FILA CONTIENE VALORES DUPLICADOS") ? true : false;
                    Edl256.dgRow obj = (Edl256.dgRow)dgRow.Item;
                    if (obj != null)
                    {
                        if ((obj.IsLocked || obj.IsNotRowReset) & !IsDuplicate)
                        {
                            CustomControls.TaskDialog.Show("ESTE RENGLON NO PUEDE ELIMINARSE", obj.IsLocked ? obj.MsgLocked : obj.MsgNotRowReset);
                        }
                        else
                        {
                            // en DataTemplate x:Key="RowHeaderTemplateAdd" agrego el Tag="NewRow" que me indica
                            // que tengo un renglon nuevo por lo tanto puedo borrar el renglon actual
                            // sin riesgo a quedarme sin renglones en la grilla
                            bool IsExistNewRow = false;
                            foreach (FrameworkElement fe in ControlsHelper.FindVisualChildren<FrameworkElement>(this))
                            {
                                if (fe.Tag != null)
                                {
                                    if (fe.Tag.ToString() == "NewRow" & fe.IsVisible)
                                    {
                                        IsExistNewRow = true;
                                        break;
                                    }
                                }
                            }
                            //sino se pueden agregar filas entonces no se blanquea la ultima y se trata en el evento ruteado
                            //esto lo utilizo en la grilla de los archivos adjuntos
                            if (IsExistNewRow || !CanUserAddRows)
                            {
                                string Msg = obj.IsDelete ? "DESEA REVERTIR LA ELIMINACION DE ESTE RENGLON" : "DESEA ELIMINAR ESTE RENGLON";
                                if (CustomControls.TaskDialog.ShowNoYes(Msg) == MessageBoxResult.Yes)
                                {
                                    obj.IsDelete = !obj.IsDelete;
                                    // se ucFilesForm donde se marca para eliminar pero luego en otro poceso se borra
                                    if (cntCustomRowDelete)
                                        RaiseEvent(new RoutedEventArgs(DataGridRowDeleteEvent));
                                    else
                                    {
                                        Edl256.cmBaseINPC var = (Edl256.cmBaseINPC)DataContext;
                                        var.DeleteItemList(obj, SelectedIndex);
                                        var.ItemsList();
                                    }
                                    for (int i = 0; i < Items.Count; i++)
                                    {
                                        obj = (Edl256.dgRow)Items[i];
                                        obj.OrdNum = i;
                                    }
                                }
                            }
                            else
                            {
                                RowReset();
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    string pupo = e.Message;
                }

            }
        }
        #endregion

        #region RowReset
        public void RowReset()
        {
            DataGridRow dgRow = (DataGridRow)ItemContainerGenerator.ContainerFromItem(CurrentItem);
            if (dgRow != null)
            {
                try
                {
                    Edl256.dgRow obj = (Edl256.dgRow)dgRow.Item;
                    cboExecSelectionChanged = false;
                    var itemsSource = this.ItemsSource as IEnumerable;
                    this.ItemsSource = "";
                    Edl256.InpcHelper.ResetProperties(obj);
                    this.ItemsSource = itemsSource;
                    cboExecSelectionChanged = true;
                }
                catch { }
            }
        }
        #endregion

        #region RowDrop
        private void RowDrop()
        {
            if (currRowIndex == Items.Count - 1)
            {
                return;
            }
            DataGridRow dgRow = (DataGridRow)ItemContainerGenerator.ContainerFromItem(CurrentItem);
            if (dgRow != null)
            {
                try
                {
                    Edl256.dgRow obj = Items[prevRowIndex] as Edl256.dgRow;
                    if (obj != null)
                    {
                        Edl256.cmBaseINPC var = (Edl256.cmBaseINPC)DataContext;
                        var.DropItemList(obj, prevRowIndex, currRowIndex);
                        if (cntAllowOrderDropRow)
                        {
                            for (int i = 0; i < Items.Count; i++)
                            {
                                obj = (Edl256.dgRow)Items[i];
                                obj.OrdNum = i;
                            }
                            var.AfterDropItem(obj);
                        }
                    }
                }
                catch { }
            }
        }
        #endregion

        #region RowDuplicate
        private void RowDuplicate(Edl256.dgRow obj)
        {
            try
            {
                if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
                {
                    if (CustomControls.TaskDialog.ShowNoYes("DESEA DUPLICAR ESTE RENGLON") == MessageBoxResult.Yes)
                    {
                        Edl256.cmBaseINPC var = (Edl256.cmBaseINPC)DataContext;
                        var.DuplicateItemList(obj);
                        for (int i = 0; i < Items.Count; i++)
                        {
                            obj = (Edl256.dgRow)Items[i];
                            obj.OrdNum = i;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                string pupo = e.Message;
            }
        }
        #endregion

        #region Validate
        public string Validate()
        {
            string RetVal = "";
            List<Edl256.dgRow> obj = ItemsSource.Cast<Edl256.dgRow>().ToList();
            for (int i = 0; i < obj.Count; i++)
            {
                if (!String.IsNullOrEmpty(obj[i].Error))
                {
                    RetVal = cntMsgRequired;
                    break;
                }
            }
            return RetVal;
        }
        #endregion
    }

    public class bcDataGridRowDetailsExpander : Expander
    {
        public bcDataGridRowDetailsExpander()
        {
            Expanded += OnExpanded;
            Collapsed += OnCollapsed;
        }

        #region Expanded
        private void OnExpanded(object sender, RoutedEventArgs e)
        {
            try
            {
                for (var vis = sender as Visual; vis != null; vis = VisualTreeHelper.GetParent(vis) as Visual)
                    if (vis is DataGridRow)
                    {
                        var row = (DataGridRow)vis;

                        // me aseguro que quede seleccionada la fila que se esta expandiendo
                        DataGrid dtg = ItemsControl.ItemsControlFromItemContainer(row) as DataGrid;
                        int index = row == null ? -1 : dtg.ItemContainerGenerator.
                            IndexFromContainer(row);
                        dtg.SelectedIndex = index;
                        //

                        Edl256.dgRow obj = (Edl256.dgRow)row.Item;
                        if (obj.IsValid & String.IsNullOrWhiteSpace(obj.Error))
                        {
                            row.DetailsVisibility = row.DetailsVisibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
                        }
                        break;
                    }
            }
            catch { }
        }
        #endregion

        #region Collapsed
        private void OnCollapsed(object sender, RoutedEventArgs e)
        {
            try
            {
                for (var vis = sender as Visual; vis != null; vis = VisualTreeHelper.GetParent(vis) as Visual)
                    if (vis is DataGridRow)
                    {
                        var row = (DataGridRow)vis;
                        Edl256.dgRow obj = (Edl256.dgRow)row.Item;
                        if (obj.IsValid & String.IsNullOrWhiteSpace(obj.Error))
                        {
                            row.DetailsVisibility = row.DetailsVisibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
                        }
                        break;
                    }
            }
            catch { }
        }
        #endregion
    }
}
