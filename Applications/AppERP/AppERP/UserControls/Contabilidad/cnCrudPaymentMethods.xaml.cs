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
    public partial class cnCrudPaymentMethods : Wpf256.cnCRUD
    {
        public cnCrudPaymentMethods()
        {
            EdlERP.cmPaymentMethod def = new EdlERP.cmPaymentMethod();
            Wpf256.InpcHelper.ResetProperties(def);
            _oNewContext = def;
            _oEntContext = new EdlERP.cmPaymentMethod();
            _oBrl = new BrlERP.brCrudPaymentMethods();
            InitializeComponent();
        }
    }
}

