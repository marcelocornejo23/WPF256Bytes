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
    public partial class cnCrudAccounts : Wpf256.cnCRUD
    {
        public cnCrudAccounts()
        {
            EdlERP.cmAccount def = new EdlERP.cmAccount();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            def.Entries = true;
            _oNewContext = def;
            _oEntContext = new EdlERP.cmAccount();
            _oBrl = new BrlERP.brCrudAccounts();
            InitializeComponent();
        }

        //public override void AfterAddItem()
        //{
        //    EdlERP.cmAccount obj = (EdlERP.cmAccount)_oEntContext;
        //    obj.AccountID = _AddRetVal;
        //}
    }
}

