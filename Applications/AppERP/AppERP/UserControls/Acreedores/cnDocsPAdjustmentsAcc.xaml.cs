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
    public partial class cnDocsPAdjustmentsAcc : Wpf256.cnDocs
    {
        public cnDocsPAdjustmentsAcc()
        {
            _IsCnDocs = true;
            EdlERP.Acreedores.cmAdjustmentsAcc def = new EdlERP.Acreedores.cmAdjustmentsAcc();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Acreedores.cmAdjustmentsAcc();
            _oBrl = new BrlERP.Acreedores.brDocsAdjustmentsAcc();
            InitializeComponent();
        }

        #region GetParameters
        public override void GetParameters()
        {
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlERP.Acreedores.cmAdjustmentsAcc def = new EdlERP.Acreedores.cmAdjustmentsAcc();
                Wpf256.InpcHelper.ResetProperties(def);
                BrlERP.brParameters oBiz = new BrlERP.brParameters();
                _oParameters = (EdlERP.enParameters)oBiz.GetParameters("0AC");
                EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
                def.DocLet = par.DocNums[0].DocLet;
                def.DocPto = par.DocNums[0].DocPto;
                def.DocNum = par.DocNums[0].DocNum;
                def.Doc = "FC";
                def.DocDate = DateTime.Now;
                _oNewContext = def;
            }
        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            EdlERP.Acreedores.cmAdjustmentsAcc obj = (EdlERP.Acreedores.cmAdjustmentsAcc)_oEntContext;
            if (_AddRetVal.Length >= 20)
            {
                obj.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
                obj.DocNum = Convert.ToInt32(_AddRetVal.Substring(12, 8));
            }
        }
        #endregion
    }
}

