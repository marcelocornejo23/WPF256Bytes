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
    public partial class cnDocsPrescriptions : Wpf256.cnDocs
    {
        private EdlDRO.ObrasSociales.cmPrescription objDoc;
        public cnDocsPrescriptions()
        {
            _IsCnDocs = true;
            EdlDRO.ObrasSociales.cmPrescription def = new EdlDRO.ObrasSociales.cmPrescription();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.ObrasSociales.cmPrescription();
            _oBrl = new BrlDRO.ObrasSociales.brDocsPrescriptions();
            InitializeComponent();
            objDoc = (EdlDRO.ObrasSociales.cmPrescription)_oEntContext;
        }

        public override void Debug()
        {
        }
    }
}

