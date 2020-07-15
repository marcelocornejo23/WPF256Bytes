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
    public partial class cnCrudProvinces : Wpf256.cnCRUD
    {
        public cnCrudProvinces()
        {
            EdlERP.cmProvince def = new EdlERP.cmProvince();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.cmProvince();
            _oBrl = new BrlERP.brCrudProvinces();
            InitializeComponent();
        }

        //public override void AfterAddItem()
        //{
        //    EdlERP.cmProvince obj = (EdlERP.cmProvince)_oEntContext;
        //    obj.ProvinceID = _AddRetVal;
        //}
    }
}

