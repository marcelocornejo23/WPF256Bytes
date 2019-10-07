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
    public partial class cnCrudSFacTypes : Wpf256.cnCRUD
    {
        public cnCrudSFacTypes()
        {
            EdlERP.Deudores.cmFacType def = new EdlERP.Deudores.cmFacType();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlERP.Deudores.cmFacType();
            _oBrl = new BrlERP.Deudores.brCrudFacTypes();
            InitializeComponent();
        }

        #region TabFocus
        public override void TabFocus()
        {
            EdlERP.Deudores.cmFacType obj = (EdlERP.Deudores.cmFacType)_oEntContext;
            switch (TabName)
            {
                case "Tab0":
                    DataContext = obj;
                    break;
                case "Tab1":
                    DataContext = obj.Commercial;
                    break;
                case "Tab2":
                    DataContext = obj.Accounting;
                    break;
                case "Tab3":
                    DataContext = obj.Documents;
                    break;
                case "Tab4":
                    DataContext = obj.Commission;
                    break;
            }
        }
        #endregion

        #region ItemDetailShow
        public override void ItemDetailShow()
        {
            EdlERP.Deudores.cmFacType obj = (EdlERP.Deudores.cmFacType)_oEntContext;
            if (obj.FacTypeID != 0)
            {
                try
                {
                    BrlERP.Deudores.brCrudFacTypes oBrl = new BrlERP.Deudores.brCrudFacTypes();
                    obj.Commercial = oBrl.GetCommercial(obj.FacComID, Wpf256.bcApplication._UserLog);
                    obj.Accounting = oBrl.GetAccounting(obj.FacAccID, Wpf256.bcApplication._UserLog);
                    obj.Documents = oBrl.GetDocuments(obj.FacDocID, Wpf256.bcApplication._UserLog);
                    obj.Commission = oBrl.GetCommission(obj.FacSalID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        public override void Debug()
        {
            EdlERP.Deudores.cmFacType obj = (EdlERP.Deudores.cmFacType)_oEntContext;
        }
    }
}

