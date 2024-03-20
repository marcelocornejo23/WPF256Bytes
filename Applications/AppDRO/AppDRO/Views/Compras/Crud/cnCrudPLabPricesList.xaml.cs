using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AppDRO
{
    public partial class cnCrudPLabPricesList : Wpf256.cnCRUD
    {
        private EdlDRO.cmCrudPLabPriceList objDat;
        public cnCrudPLabPricesList()
        {
            EdlDRO.cmCrudPLabPriceList def = new EdlDRO.cmCrudPLabPriceList();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.cmCrudPLabPriceList();
            _oBrl = new BrlDRO.brCrudPLabPriceList();
            InitializeComponent();
            objDat = (EdlDRO.cmCrudPLabPriceList)_oEntContext;
            dtgParent.ItemsSource = objDat.Cols;
        }

        #region ItemDetails
        public override void ItemDetailNew()
        {
            try
            {
                BrlDRO.brCrudPLabPriceList oBrl = new BrlDRO.brCrudPLabPriceList();
                oBrl.GetLabPriceListColumns(objDat.Cols, 0);
                objDat.Cols.Select(x => x.ColOrd = x.ColID).ToList();
                objDat.Cols.Select(x => x.AlternationIndex = 0).ToList();
                Wpf256.DataGridHelper.SortDataGrid(dtgParent, 4, System.ComponentModel.ListSortDirection.Ascending);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        public override void ItemDetailShow()
        {
            if (objDat.LListID != 0)
            {
                BrlDRO.brCrudPLabPriceList oBrl = new BrlDRO.brCrudPLabPriceList();
                oBrl.GetLabPriceListColumns(objDat.Cols, objDat.LListID);
                GridSort();
            }
        }
        #endregion

        #region ItemSave
        public override bool ItemSave(int Index)
        {
            Boolean Flag = false;
            if (ValidSave())
            {
                BrlDRO.brCrudPLabPriceList oBrl = new BrlDRO.brCrudPLabPriceList();
                try
                {
                    if (Index > _oEntCollection.Count - 1)
                    {
                        GridSort();
                        _AddRetVal = oBrl.AddData(_oEntContext, Wpf256.bcApplication._UserLog);
                        AfterAddItem();
                        Type type = _oEntContext.GetType();
                        Edl256.cmBaseINPC obj = (Edl256.cmBaseINPC)Activator.CreateInstance(type);
                        Edl256.InpcHelper.CopyObject(_oEntContext, obj);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        _oEntCollection.Add(obj);
                    }
                    else
                    {
                        int Result = oBrl.UpdData(_oEntContext, Wpf256.bcApplication._UserLog);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        Edl256.InpcHelper.CopyObject(_oEntContext, _oEntCollection[Index]);
                        AfterUpdItem();
                    }
                    Flag = true;
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowException("SE PRODUJO UN ERROR EN EL PROCESO DE GRABACION", exCmd);
                }
            }
            return Flag;
        }
        #endregion

        #region dtgParentSort
        private void dtgParent_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            GridSort();
        }
        private void GridSort()
        {
            objDat.Cols.Select(x => x.ColOrd = 0).ToList();
            objDat.Cols.Select(x => x.AlternationIndex = 0).ToList();
            objDat.Cols.Where(x => x.ColNro == 0).Select(x => x.ColOrd = 99).ToList();
            objDat.Cols.Where(x => x.ColNro != 0).Select(x => x.ColOrd = x.ColNro).ToList();
            objDat.Cols.Where(x => x.ColOrd == 99).Select(x => x.AlternationIndex = 1).ToList();
            Wpf256.DataGridHelper.SortDataGrid(dtgParent, 4, System.ComponentModel.ListSortDirection.Ascending);
        }
        #endregion

        public override void Debug()
        {
        }
    }
}


