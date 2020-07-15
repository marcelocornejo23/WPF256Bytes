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
    public partial class cnCrudCash : Wpf256.cnCRUD
    {
        public cnCrudCash()
        {
            EdlERP.cmCrudCash def = new EdlERP.cmCrudCash();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlERP.cmCrudCash();
            _oBrl = new BrlERP.brCrudCash();
            InitializeComponent();
            EdlERP.cmCrudCash obj = (EdlERP.cmCrudCash)_oEntContext;
            dtgDocs.ItemsSource = obj.Docs;
        }

        #region ItemDetails
        public override void ItemDetailNew()
        {
            EdlERP.cmCrudCash obj = (EdlERP.cmCrudCash)_oEntContext;
            BrlERP.brCrudCash oBrl = new BrlERP.brCrudCash();
            try
            {
                oBrl.GetCashDocs(obj.Docs, 0, Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        public override void ItemDetailShow()
        {
            EdlERP.cmCrudCash obj = (EdlERP.cmCrudCash)_oEntContext;
            if (obj.CashID != 0)
            {
                BrlERP.brCrudCash oBrl = new BrlERP.brCrudCash();
                try
                {
                    oBrl.GetCashDocs(obj.Docs, obj.CashID, Wpf256.bcApplication._UserLog);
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
                BrlERP.brCrudCash oBrl = new BrlERP.brCrudCash();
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

        public override void Debug()
        {
            EdlERP.cmCrudCash obj = (EdlERP.cmCrudCash)_oEntContext;
        }
    }
}

