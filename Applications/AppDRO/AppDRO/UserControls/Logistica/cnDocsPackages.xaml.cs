using System;
using System.Collections.Generic;
using System.Globalization;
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
using Wpf256;

namespace AppDRO
{
    public partial class cnDocsPackages : Wpf256.cnDocs
    {
        public cnDocsPackages()
        {
            _IsCnDocs = true;
            EdlDRO.cmPackage def = new EdlDRO.cmPackage();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.cmPackage();
            _oBrl = new BrlERP.Acreedores.brDocsInvDes();
            InitializeComponent();
            EdlDRO.cmPackage obj = (EdlDRO.cmPackage)_oEntContext;
        }

        public override void Debug()
        {
            EdlDRO.cmPackage obj = (EdlDRO.cmPackage)_oEntContext;
        }
    }
}

