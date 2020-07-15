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

namespace AppDRO
{
    public partial class cnCrudPFacTypes : Wpf256.cnCRUD
    {
        public cnCrudPFacTypes()
        {
            EdlDRO.Acreedores.cdFacType def = new EdlDRO.Acreedores.cdFacType();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            def.StockID = 1;
            def.TemplateID = 1;
            def.DecPrice = 2;
            _oNewContext = def;
            _oEntContext = new EdlDRO.Acreedores.cdFacType();
            _oBrl = new BrlDRO.Acreedores.brCrudFacTypes();
            InitializeComponent();
        }

        public override void Debug()
        {
            EdlDRO.Acreedores.cdFacType obj = (EdlDRO.Acreedores.cdFacType)_oEntContext;
        }
    }
}

