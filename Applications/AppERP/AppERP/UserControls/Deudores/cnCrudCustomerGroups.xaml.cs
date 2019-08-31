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

namespace AppERP
{
    public partial class cnCrudCustomerGroups : Wpf256.cnCRUD
    {
        public cnCrudCustomerGroups()
        {
            EdlERP.cmCrudCustomerGroup def = new EdlERP.cmCrudCustomerGroup();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlERP.cmCrudCustomerGroup();
            _oBrl = new BrlERP.brCrudCustomerGroups();
            InitializeComponent();
            EdlERP.cmCrudCustomerGroup obj = (EdlERP.cmCrudCustomerGroup)_oEntContext;
            //dtgInvTypes.ItemsSource = obj.InvTypes;
            //dtgCustomerTypes.ItemsSource = obj.CustomerTypes;
            //dtgPaymentTypes.ItemsSource = obj.PaymentTypes;
            //dtgProvinces.ItemsSource = obj.Provinces;
            //dtgCities.ItemsSource = obj.Cities;
            //dtgAmountGroups.ItemsSource = obj.AmountGroups;
        }

        #region ItemDetails
        public override void ItemDetailNew()
        {
            EdlERP.cmCrudCustomerGroup obj = (EdlERP.cmCrudCustomerGroup)_oEntContext;
            BrlERP.brCrudCustomerGroups oBrl = new BrlERP.brCrudCustomerGroups();
            try
            {
                oBrl.GetAmountGroups(obj.AmountGroups, 0, Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        public override void ItemDetailShow()
        {
            EdlERP.cmCrudCustomerGroup obj = (EdlERP.cmCrudCustomerGroup)_oEntContext;
            if (obj.GroupID != 0)
            {
                BrlERP.brCrudCustomerGroups oBrl = new BrlERP.brCrudCustomerGroups();
                try
                {
                    //oBrl.GetInvTypes(obj.InvTypes, obj.CustGroupID, Wpf256.bcApplication._UserLog);
                    //oBrl.GetCustomerTypes(obj.CustomerTypes, obj.CustGroupID, Wpf256.bcApplication._UserLog);
                    //oBrl.GetPaymentTypes(obj.PaymentTypes, obj.CustGroupID, Wpf256.bcApplication._UserLog);
                    //oBrl.GetProvinces(obj.Provinces, obj.CustGroupID, Wpf256.bcApplication._UserLog);
                    //oBrl.GetCities(obj.Cities, obj.CustGroupID, Wpf256.bcApplication._UserLog);
                    //oBrl.GetAmountGroups(obj.AmountGroups, obj.CustGroupID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region ItemSave
        public override bool ItemSave(int Index)
        {
            Boolean Flag = false;
            if (ValidSave())
            {
                BrlERP.brCrudCustomerGroups oBrl = new BrlERP.brCrudCustomerGroups();
                try
                {
                    EdlERP.cmCrudCustomerGroup objEnt = (EdlERP.cmCrudCustomerGroup)_oEntContext;
                    objEnt.RemoveInvalidItems();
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
    }
}
