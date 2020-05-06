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
    public partial class cnCrudCarriers : Wpf256.cnCRUD
    {
        private bool Tab0Refresh = false;
        private bool Tab1Refresh = false;

        public cnCrudCarriers()
        {
            _UpdateTabDetail = true;
            EdlDRO.cmCrudCarrier def = new EdlDRO.cmCrudCarrier();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.cmCrudCarrier();
            _oBrl = new BrlDRO.brCrudCarriers();
            InitializeComponent();
            EdlDRO.cmCrudCarrier obj = (EdlDRO.cmCrudCarrier)_oEntContext;
            dtgCarrierZones.ItemsSource = obj.CarrierZones;
        }

        #region ItemDetails
        public override void ItemDetailClear()
        {
            Tab0Refresh = false;
            Tab1Refresh = false;
        }
        public override void ItemDetailNew()
        {
            EdlDRO.cmCrudCarrier obj = (EdlDRO.cmCrudCarrier)_oEntContext;
            BrlDRO.brCrudCarriers oBrl = new BrlDRO.brCrudCarriers();
            try
            {
                oBrl.GetCarrierZones(obj.CarrierZones, 0, Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        public override void ItemDetailShow()
        {
            EdlDRO.cmCrudCarrier obj = (EdlDRO.cmCrudCarrier)_oEntContext;
            if (obj.CarrierID != 0)
            {
                BrlDRO.brCrudCarriers oBrl = new BrlDRO.brCrudCarriers();
                try
                {
                    if (FormAction == Wpf256.Forms.Action.Update)
                    {
                        GetDetail(obj, oBrl, "Tab1");
                        GetDetail(obj, oBrl, "Tab2");
                    }
                    else
                    {
                        GetDetail(obj, oBrl, TabName);
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }

        private void GetDetail(EdlDRO.cmCrudCarrier obj, BrlDRO.brCrudCarriers oBrl, string TabName)
        {
            switch (TabName)
            {
                case "Tab0":
                    if (!Tab0Refresh)
                    {
                        Tab0Refresh = true;
                    }
                    break;
                case "Tab1":
                    if (!Tab1Refresh)
                    {
                        Tab1Refresh = true;
                        oBrl.GetCarrierZones(obj.CarrierZones, obj.CarrierID, Wpf256.bcApplication._UserLog);
                    }
                    break;
            }
        }
        #endregion

        #region ItemSave
        public override bool ItemSave(int Index)
        {
            Boolean Flag = false;
            if (ValidSave())
            {
                BrlDRO.brCrudCarriers oBrl = new BrlDRO.brCrudCarriers();
                try
                {
                    EdlDRO.cmCrudCarrier objEnt = (EdlDRO.cmCrudCarrier)_oEntContext;
                    if (objEnt.CarrierZones.Count > 0)
                    {
                        if (objEnt.CarrierZones[objEnt.CarrierZones.Count - 1].CarrierZoneID == 0)
                            objEnt.CarrierZones.RemoveAt(objEnt.CarrierZones.Count - 1);
                    }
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

        #region TabFocus
        public override void TabFocus()
        {
            ItemDetailShow();
        }
        #endregion

        public override void Debug()
        {
            EdlDRO.cmCrudCarrier obj = (EdlDRO.cmCrudCarrier)_oEntContext;
        }
    }
}

