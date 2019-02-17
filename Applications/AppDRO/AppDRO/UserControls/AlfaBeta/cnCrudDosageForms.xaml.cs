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
    public partial class cnCrudDosageForms : Wpf256.cnCRUD
    {
        public cnCrudDosageForms()
        {
            EdlDRO.AlfaBeta.cmDosageForm def = new EdlDRO.AlfaBeta.cmDosageForm();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oDefContext = def;
            _oEntContext = new EdlDRO.AlfaBeta.cmDosageForm();
            _oBrl = new BrlDRO.AlfaBeta.brCrudDosageForms();
            InitializeComponent();
        }
    }
}

