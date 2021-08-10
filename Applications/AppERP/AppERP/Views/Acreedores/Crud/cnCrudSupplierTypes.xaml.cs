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
    public partial class cnCrudSupplierTypes : Wpf256.cnCRUD
    {
        public cnCrudSupplierTypes()
        {
            EdlERP.cmSupplierType def = new EdlERP.cmSupplierType();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            EdlERP.cmSupplierType ndf = new EdlERP.cmSupplierType();
            ndf.Active = true;
            _oNewContext = ndf;
            _oEntContext = new EdlERP.cmSupplierType();
            _oBrl = new BrlERP.brCrudSupplierTypes();
            InitializeComponent();
        }
    }
}

