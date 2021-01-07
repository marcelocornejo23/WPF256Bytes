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
    public partial class cnCrudDeliveryPerson : Wpf256.cnCRUD
    {
        public cnCrudDeliveryPerson()
        {
            EdlDRO.cmDeliveryPerson def = new EdlDRO.cmDeliveryPerson();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.cmDeliveryPerson();
            _oBrl = new BrlDRO.brCrudDeliveryPerson();
            InitializeComponent();
        }
    }
}

