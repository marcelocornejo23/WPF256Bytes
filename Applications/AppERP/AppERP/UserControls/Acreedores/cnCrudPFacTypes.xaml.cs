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
    public partial class cnCrudPFacTypes : Wpf256.cnCRUD
    {
        public cnCrudPFacTypes()
        {
            EdlERP.Acreedores.cmFacType def = new EdlERP.Acreedores.cmFacType();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlERP.Acreedores.cmFacType();
            _oBrl = new BrlERP.Acreedores.brCrudFacTypes();
            InitializeComponent();
        }

        public override void Debug()
        {
            EdlERP.Acreedores.cmFacType obj = (EdlERP.Acreedores.cmFacType)_oEntContext;
        }
    }
}

