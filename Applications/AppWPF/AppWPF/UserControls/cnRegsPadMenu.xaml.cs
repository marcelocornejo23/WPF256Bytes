using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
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
using Wpf256;

namespace AppWPF
{
    public partial class cnRegsPadMenu : Wpf256.cnRegs
    {
        public Edl256.FullObservableCollection<EdlWPF.dgPadMenu> _oEntCollection = new Edl256.FullObservableCollection<EdlWPF.dgPadMenu>();
        public cnRegsPadMenu()
        {
            Loaded += OnLoaded;
            InitializeComponent();
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            dtgParent.ItemsSource = _oEntCollection;
            dtgParent._Action = Wpf256.Forms.Action.Insert;
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                _oEntCollection.Clear();
                BrlWPF.brRegsPadMenu oBiz = new BrlWPF.brRegsPadMenu();
                oBiz.GetData(_oEntCollection, Wpf256.bcApplication._UserLog);
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(true, true);
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess()
        {
            string RetVal = "NO SE HA INGRESADO NINGUN RENGLON VALIDO EN LA GRILLA";
            try
            {
                for (int i = 0; i < _oEntCollection.Count; i++)
                {
                    if (_oEntCollection[i].OrdNum != 0)
                    {
                        RetVal = "";
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                RetVal = ex.Message;
            }
            return RetVal;
        }
        #endregion

        #region Process
        public override string Process()
        {
            string RetVal = "";
            try
            {
                pgbBegin(10);
                if (_oEntCollection[_oEntCollection.Count - 1].OrdNum == 0)
                    _oEntCollection.RemoveAt(_oEntCollection.Count - 1);
                pgbUpdate(5);
                BrlWPF.brRegsPadMenu oBiz = new BrlWPF.brRegsPadMenu();
                int Flag = oBiz.UpdData(_oEntCollection, Wpf256.bcApplication._UserLog);
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal;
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

        private void dtgParent_MouseClick(MouseButtonEventArgs e, bool Down)
        {
            if (dtgParent.CurrentCell.Column.DisplayIndex == 3)
            {
                int index = dtgParent.SelectedIndex;
                DataGridRow row = Wpf256.DataGridHelper.GetSelectedRow(dtgParent);
                DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgParent, index, 3);
                object value = Wpf256.DataGridHelper.GetBoundValue(row, cell);
                int order = Convert.ToInt32(value.ToString());
                dtgParent.ItemsSource = "";
                if (Down)
                {
                    if (index + 1 < _oEntCollection.Count)
                    {
                        _oEntCollection.Where(w => w.OrdNum == order).ToList().ForEach(i => i.OrdNum = 999);
                        _oEntCollection.Where(w => w.OrdNum == order + 1).ToList().ForEach(i => i.OrdNum = order);
                        _oEntCollection.Where(w => w.OrdNum == 999).ToList().ForEach(i => i.OrdNum = order + 1);
                        index++;
                    }
                }
                else
                {
                    if (index > 0)
                    {
                        _oEntCollection.Where(w => w.OrdNum == order).ToList().ForEach(i => i.OrdNum = 999);
                        _oEntCollection.Where(w => w.OrdNum == order - 1).ToList().ForEach(i => i.OrdNum = order);
                        _oEntCollection.Where(w => w.OrdNum == 999).ToList().ForEach(i => i.OrdNum = order - 1);
                        index--;
                    }
                }
                dtgParent.ItemsSource = _oEntCollection.OrderBy(x => x.OrdNum).ToList();
                dtgParent.SelectedIndex = index;
            }
        }
        #endregion

        #region dtgParent_DataGridCustomRowDelete
        private void dtgParent_DataGridCustomRowDelete(object sender, RoutedEventArgs e)
        {
            _oEntCollection.RemoveAt(dtgParent.SelectedIndex);
            dtgParent.IsCustomDeleteRow = true;
        }
        #endregion
    }
}
