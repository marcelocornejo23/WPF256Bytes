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
    public partial class cnCrudCustomerTypes : Wpf256.cnCRUD
    {
        public cnCrudCustomerTypes()
        {
            EdlERP.cmCustomerType def = new EdlERP.cmCustomerType();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            EdlERP.cmCustomerType ndf = new EdlERP.cmCustomerType();
            ndf.Active = true;
            _oNewContext = ndf;
            _oEntContext = new EdlERP.cmCustomerType();
            _oBrl = new BrlERP.brCrudCustomerTypes();
            InitializeComponent();
        }
    }
}

