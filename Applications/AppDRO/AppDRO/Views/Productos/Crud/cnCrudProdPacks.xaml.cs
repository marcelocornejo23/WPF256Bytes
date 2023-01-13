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
    public partial class cnCrudProdPacks : Wpf256.cnCRUD
    {
        private EdlDRO.cmCrudProdPack objDat;
        public cnCrudProdPacks()
        {
            EdlDRO.cmCrudProdPack def = new EdlDRO.cmCrudProdPack();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = true;
            def.Cancel = false;
            _oNewContext = def;
            _oEntContext = new EdlDRO.cmCrudProdPack();
            _oBrl = new BrlDRO.brCrudProdPacks();
            InitializeComponent();
            objDat = (EdlDRO.cmCrudProdPack)_oEntContext;
            dtgProdPackSeries.ItemsSource = objDat.Series;
        }

        #region ItemDetails
        public override void ItemDetailShow()
        {
            if (objDat.PackID != 0)
            {
                BrlDRO.brCrudProdPacks oBrl = new BrlDRO.brCrudProdPacks();
                try
                {
                    oBrl.GetSeries(objDat.Series,objDat.PackID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region SpecProcess
        public override void SpecProcess()
        {
            if((bool)objDat.Cancel)
            {
                Wpf256.CustomControls.TaskDialog.Show("ESTE PACK YA SE ENCUENTRA CANCELADO");
            }
            else
            {
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("SE CANCELARA EL PACK LIBERANDO LAS SERIES", "DESEA CONTINUAR") == MessageBoxResult.Yes)
                {
                    BrlDRO.brCrudProdPacks oBrl = new BrlDRO.brCrudProdPacks();
                    try
                    {
                        objDat.Cancel = true;
                        oBrl.SpeData(objDat,objDat.Cancel, Wpf256.bcApplication._UserLog);
                    }
                    catch (Exception exCmd)
                    {
                        Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                    }
                }
            }
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

