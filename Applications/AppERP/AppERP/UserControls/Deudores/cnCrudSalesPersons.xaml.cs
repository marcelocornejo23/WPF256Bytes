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
    public partial class cnCrudSalesPersons : Wpf256.cnCRUD
    {
        public cnCrudSalesPersons()
        {
            EdlERP.cmSalesPerson def = new EdlERP.cmSalesPerson();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlERP.cmSalesPerson();
            _oBrl = new BrlERP.brCrudSalesPersons();
            InitializeComponent();
        }
    }
}

