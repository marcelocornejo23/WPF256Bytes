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
    public partial class cnCrudPaymentTypes : Wpf256.cnCRUD
    {
        public cnCrudPaymentTypes()
        {
            EdlERP.cmPaymentType def = new EdlERP.cmPaymentType();
            Edl256.InpcHelper.ResetProperties(def);
            def.LimCred = true;
            _oNewContext = def;
            _oEntContext = new EdlERP.cmPaymentType();
            _oBrl = new BrlERP.brCrudPaymentTypes();
            InitializeComponent();
        }
    }
}

