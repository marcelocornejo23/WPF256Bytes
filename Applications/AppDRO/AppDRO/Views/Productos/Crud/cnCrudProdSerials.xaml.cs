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
    public partial class cnCrudProdSerials : Wpf256.cnCRUD
    {
        private EdlDRO.cmProdSerial objDat;
        public cnCrudProdSerials()
        {
            EdlDRO.cmProdSerial def = new EdlDRO.cmProdSerial();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.cmProdSerial();
            _oBrl = new BrlDRO.brCrudProdSerials();
            InitializeComponent();
            objDat = (EdlDRO.cmProdSerial)_oEntContext;
        }
        public override void Debug()
        {
        }
    }
}

