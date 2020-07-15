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
    public partial class cnCrudSFacTypes : Wpf256.cnCRUD
    {
        public cnCrudSFacTypes()
        {
            EdlDRO.Deudores.cdFacType def = new EdlDRO.Deudores.cdFacType();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            def.StockID = 1;
            def.TemplateID = 1;
            def.DecPrice = 2;
            _oNewContext = def;
            _oEntContext = new EdlDRO.Deudores.cdFacType();
            _oBrl = new BrlDRO.Deudores.brCrudFacTypes();
            InitializeComponent();
        }
    }
}

