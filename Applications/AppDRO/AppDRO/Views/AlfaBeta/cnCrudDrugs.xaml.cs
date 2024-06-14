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
    public partial class cnCrudDrugs : Wpf256.cnCRUD
    {
        private EdlDRO.AlfaBeta.cmDrug objDat;
        public cnCrudDrugs()
        {
            EdlDRO.AlfaBeta.cmDrug def = new EdlDRO.AlfaBeta.cmDrug();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.AlfaBeta.cmDrug();
            _oBrl = new BrlDRO.AlfaBeta.brCrudDrugs();
            InitializeComponent();
            objDat = (EdlDRO.AlfaBeta.cmDrug)_oEntContext;
        }

        #region SetQuery 
        public override void SetQuery()
        {
            objDat.Active = objDat.DrugID != 0 ? null : objDat.Active;
        }
        #endregion
    }
}

