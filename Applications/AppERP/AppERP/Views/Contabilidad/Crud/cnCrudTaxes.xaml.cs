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
    public partial class cnCrudTaxes : Wpf256.cnCRUD
    {
        public cnCrudTaxes()
        {
            EdlERP.cmTaxes def = new EdlERP.cmTaxes();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.cmTaxes();
            _oBrl = new BrlERP.brCrudTaxes();
            InitializeComponent();
        }

        public override void Debug()
        {
            EdlERP.cmTaxes obj = (EdlERP.cmTaxes)_oEntContext;
        }
    }
}

