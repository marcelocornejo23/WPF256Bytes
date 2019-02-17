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
    public partial class cnCrudHolidays : Wpf256.cnCRUD
    {
        public cnCrudHolidays()
        {
            EdlERP.cmHoliday def = new EdlERP.cmHoliday();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Bank = true;
            def.Logistic = true;
            _oNewContext = def;
            _oEntContext = new EdlERP.cmHoliday();
            _oBrl = new BrlERP.brCrudHolidays();
            InitializeComponent();
        }

        //public override void AfterAddItem()
        //{
        //    EdlERP.cmHoliday obj = (EdlERP.cmHoliday)_oEntContext;
        //    obj.HolidayID = Convert.ToDateTime(_AddRetVal);
        //}
    }
}

