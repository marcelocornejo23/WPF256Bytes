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
    public partial class cnCrudProdPacks : Wpf256.cnCRUD
    {
        private EdlDRO.cmProdPack objDat;
        public cnCrudProdPacks()
        {
            EdlDRO.cmProdPack def = new EdlDRO.cmProdPack();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = true;
            def.Cancel = false;
            _oNewContext = def;
            _oEntContext = new EdlDRO.cmProdPack();
            _oBrl = new BrlDRO.brCrudProdPacks();
            InitializeComponent();
            objDat = (EdlDRO.cmProdPack)_oEntContext;
        }

        public override void Debug()
        {
        }
    }
}

