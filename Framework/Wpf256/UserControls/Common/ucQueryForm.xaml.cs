using System;
using System.Collections.Generic;
using System.Drawing.Text;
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

namespace Wpf256
{
    public partial class ucQueryForm : UserControl
    {
        public string ParentFormID;
        public double _FormHeight = 53;
        public double _ContainerHeight;
        //private bool _firstime = true;
        private string Index = "";
        public ucQueryForm()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Index = "";
            //_firstime = true;
            var dtg = (CustomControls.bcDataGrid)this.FindName("dtgQuery");
            if (dtg != null)
            {
                dtg.SelectedIndex = 0;
                DataGridCell FirstCell = DataGridHelper.GetCell(dtg, 0, 0);
                FirstCell.Focus();
            }
        }
        #endregion

        #region Build
        public void Build(List<ecDataGridColumn> oCollection, List<Edl256.cmBaseINPC> oColData, double ContainerHeight)
        {
            int QueryRowIndex = 0;
            foreach (Edl256.cmBaseINPC obj in oColData)
            {
                QueryRowIndex++;
                obj.Index = QueryRowIndex;
            }
            var dtg = (CustomControls.bcDataGrid)this.FindName("dtgQuery");
            if (dtg != null)
            {
                dtg.ItemsSource = oColData;
                dtg.Build(oCollection);
                double ParentHeight = _FormHeight + ContainerHeight;
                double dtgHeight = (oColData.Count + 1) * dtg._RowHeight + 10;
                if (ParentHeight < dtgHeight)
                    dtgHeight = ((ParentHeight / dtg._RowHeight) * dtg._RowHeight) - (_FormHeight + 60);
                dtg.Height = dtgHeight;
                this.Height = dtg.Height + _FormHeight;
                dtg.Width = dtg.Width + 7 + 5; // columna index
                this.Width = dtg.Width;
            }
            var txt = (TextBlock)this.FindName("txtQueryQty");
            double QtyWidth = 120;
            if (txt != null)
            {
                txt.Width = QtyWidth;
                txt.Text = "REGISTROS: " + oColData.Count.ToString().Trim();
            }
            txt = (TextBlock)this.FindName("txtQueryTex");
            if (txt != null)
            {
                txt.Width = this.Width-QtyWidth;
                txt.Text = "" +"Ingrese el Número de Renglón o DOBLE CLICK en la Fila que Desea Seleccionar" + Environment.NewLine + "ESC para Cancelar";
            }
        }
        #endregion

        #region QueryShow
        private void QueryShow(int ItemIndex)
        {
            bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
            if (Win != null)
            {
                var Men = (ucMenuTop)Win.FindName("ucMainMenu");
                if (Men != null)
                {
                    var Con = (MdiContainer)Men.FindName("cntMain");
                    if (Con != null)
                    {
                        for (int i = 0; i < Con.Children.Count; i++)
                        {
                            Wpf256.MdiChild mdiChild = Con.Children[i];
                            if (mdiChild is MdiForm)
                            {
                                if (mdiChild.FormID == this.ParentFormID)
                                {
                                    foreach (FrameworkElement chw in ControlsHelper.FindVisualChildren<FrameworkElement>(mdiChild))
                                    {
                                        if (chw is bcChildWindow)
                                        {
                                            var tbf = (UserControl)chw.FindName("ucToolBar");
                                            if (tbf != null)
                                            {
                                                var tbb = (ucToolBar)tbf.FindName("tbBase");
                                                if (tbb != null)
                                                {
                                                    tbb._ItemIndex = ItemIndex;
                                                    tbb.btnClick("tbQueryForm","");
                                                    foreach (UserControl cnf in ControlsHelper.FindVisualChildren<UserControl>(chw))
                                                    {
                                                        if (cnf is cnChildToolBar)
                                                        {
                                                            cnChildToolBar ctb = (cnChildToolBar)cnf;
                                                            if(ctb.IsFileLoaded)
                                                            {
                                                                ctb.FilesShow(ItemIndex);
                                                                break;
                                                            }
                                                        }
                                                    }
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        #endregion

        #region QueryClose
        /// <summary>
        /// Cierra la ventana y actualiza MdiFormVisible=false en la ventana asociada
        /// </summary>
        private void QueryClose()
        {
            bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
            if (Win != null)
            {
                var Men = (ucMenuTop)Win.FindName("ucMainMenu");
                if (Men != null)
                {
                    var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                    if (Con != null)
                    {
                        for (int i = 0; i < Con.Children.Count; i++)
                        {
                            Wpf256.MdiChild mdiChild = Con.Children[i];
                            // Setea en falso MdiFormVisible
                            if (mdiChild is MdiForm)
                            {
                                if (mdiChild.FormID == ParentFormID)
                                {
                                    mdiChild.MdiFormVisible = false;
                                    foreach (bcChildWindow chw in ControlsHelper.FindVisualChildren<bcChildWindow>(mdiChild))
                                    {
                                        Grid grd = (Grid)chw.FindName("grdChildWindow");
                                        if (grd != null)
                                        {
                                            foreach (cnChildToolBar chf in ControlsHelper.FindVisualChildren<cnChildToolBar>(grd))
                                            {
                                                chf._MdiFormVisible = false;
                                            }
                                        }
                                        foreach (UserControl cnf in ControlsHelper.FindVisualChildren<UserControl>(chw))
                                        {
                                            if (cnf is cnRegs)
                                            {
                                                cnRegs cnr = (cnRegs)cnf;
                                                cnr.QueryClose(dtgQuery.SelectedIndex);
                                            }
                                        }

                                    }
                                }
                            }
                            // Cierra el formulario de registros encontrados en la consulta
                            if (mdiChild is MdiQuery)
                            {
                                if (mdiChild.ParentFormID == ParentFormID)
                                {
                                    mdiChild.Close();
                                    break;
                                }
                            }
                        }
                    }
                }
            }
        }
        #endregion

        #region dtgQuery_Events
        private void dtgQuery_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //paso tres veces en el primer registro, si paso una vez ok
            //la segunda vez me borra los impuesto recibo cliente 2241
            //la tercer vez me recupera los impuestos
            DataGrid dataGrid = sender as DataGrid;
            //if(!_firstime)
            Edl256.cmBaseINPC item = (Edl256.cmBaseINPC)dataGrid.Items[dataGrid.SelectedIndex];
            QueryShow(item.Index - 1);

            //QueryShow(dataGrid.SelectedIndex);
            //_firstime = false;
        }
        private void dtgQuery_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            if (dep is DataGridCell)
            {
                QueryClose();
            }
        }
        private void dtgQuery_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if ((e.Key >= Key.D0 && e.Key <= Key.D9) || (e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9))
            {
                var strKey = new KeyConverter().ConvertToString(e.Key).Replace("NumPad","");
                Index = Index + strKey;
            }
            if (e.Key == Key.Enter)
            {
                if (Index.Length > 0)
                {
                    dtgQuery.SelectedIndex = Convert.ToInt32(Index) - 1;
                }
            }
            if (e.Key == Key.Enter || e.Key == Key.Escape)
            {
                QueryClose();
            }
        }
        #endregion
    }
}
