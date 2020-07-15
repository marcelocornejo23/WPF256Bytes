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
    public partial class cnCrudPPriceList : Wpf256.cnCRUD
    {
        public cnCrudPPriceList()
        {
            EdlDRO.cmCrudPPriceList def = new EdlDRO.cmCrudPPriceList();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.cmCrudPPriceList();
            _oBrl = new BrlDRO.brCrudPPriceList();
            InitializeComponent();
            EdlDRO.cmCrudPPriceList obj = (EdlDRO.cmCrudPPriceList)_oEntContext;
            dtgParent.ItemsSource = obj.Cols;
        }

        #region ItemDetails
        public override void ItemDetailNew()
        {
            EdlDRO.cmCrudPPriceList obj = (EdlDRO.cmCrudPPriceList)_oEntContext;
            try
            {
                BrlDRO.brCrudPPriceList oBrl = new BrlDRO.brCrudPPriceList();
                oBrl.GetPriceListColumns(obj.Cols, 0);
                obj.Cols.Select(x => x.ColOrd = x.ColID).ToList();
                obj.Cols.Select(x => x.AlternationIndex = 0).ToList();
                Wpf256.DataGridHelper.SortDataGrid(dtgParent, 2, System.ComponentModel.ListSortDirection.Ascending);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        public override void ItemDetailShow()
        {
            EdlDRO.cmCrudPPriceList obj = (EdlDRO.cmCrudPPriceList)_oEntContext;
            if (obj.PListID != 0)
            {
                BrlDRO.brCrudPPriceList oBrl = new BrlDRO.brCrudPPriceList();
                oBrl.GetPriceListColumns(obj.Cols, obj.PListID);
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
                BrlDRO.brCrudPPriceList oBrl = new BrlDRO.brCrudPPriceList();
                try
                {
                    if (Index > _oEntCollection.Count - 1)
                    {
                        _AddRetVal = oBrl.AddData(_oEntContext, Wpf256.bcApplication._UserLog);
                        AfterAddItem();
                        Type type = _oEntContext.GetType();
                        Edl256.cmBaseINPC obj = (Edl256.cmBaseINPC)Activator.CreateInstance(type);
                        Wpf256.InpcHelper.CopyObject(_oEntContext, obj);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        _oEntCollection.Add(obj);
                    }
                    else
                    {
                        int Result = oBrl.UpdData(_oEntContext, Wpf256.bcApplication._UserLog);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        Wpf256.InpcHelper.CopyObject(_oEntContext, _oEntCollection[Index]);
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
            EdlDRO.cmCrudPPriceList obj = (EdlDRO.cmCrudPPriceList)_oEntContext;
            obj.Cols.Select(x => x.ColOrd = 0).ToList();
            obj.Cols.Select(x => x.AlternationIndex = 0).ToList();
            obj.Cols.Where(x => x.ColNro == 0).Select(x => x.ColOrd = 99).ToList();
            obj.Cols.Where(x => x.ColNro != 0).Select(x => x.ColOrd = x.ColNro).ToList();
            obj.Cols.Where(x => x.ColOrd == 99).Select(x => x.AlternationIndex = 1).ToList();
            Wpf256.DataGridHelper.SortDataGrid(dtgParent, 2, System.ComponentModel.ListSortDirection.Ascending);
        }
        #endregion

        public override void Debug()
        {
            EdlDRO.cmCrudPPriceList obj = (EdlDRO.cmCrudPPriceList)_oEntContext;
        }
    }
}


