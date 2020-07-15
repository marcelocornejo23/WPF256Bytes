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

        public override void Debug()
        {
            EdlERP.Deudores.cmFacType obj = (EdlERP.Deudores.cmFacType)_oEntContext;
        }
    }
}

