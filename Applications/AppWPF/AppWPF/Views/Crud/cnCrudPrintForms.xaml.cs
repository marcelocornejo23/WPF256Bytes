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

namespace AppWPF
{
    public partial class cnCrudPrintForms : Wpf256.cnCRUD
    {
        public cnCrudPrintForms()
        {
            EdlWPF.cmPrintForm def = new EdlWPF.cmPrintForm();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            def.Orientation = "VERTICAL";
            def.BothSides = "NO";
            def.PagesPerSheet = 1;
            _oNewContext = def;
            _oEntContext = new EdlWPF.cmPrintForm();
            _oBrl = new BrlWPF.brCrudPrintForms();
            InitializeComponent();
        }
    }
}
