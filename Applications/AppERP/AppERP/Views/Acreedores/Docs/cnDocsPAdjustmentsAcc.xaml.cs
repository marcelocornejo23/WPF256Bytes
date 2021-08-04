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
        private EdlERP.Acreedores.cmAdjustmentsAcc objDoc;
        public cnDocsPAdjustmentsAcc()
        {
            _IsCnDocs = true;
            EdlERP.Acreedores.cmAdjustmentsAcc def = new EdlERP.Acreedores.cmAdjustmentsAcc();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Acreedores.cmAdjustmentsAcc();
            _oBrl = new BrlERP.Acreedores.brDocsAdjustmentsAcc();
            InitializeComponent();
            objDoc = (EdlERP.Acreedores.cmAdjustmentsAcc)_oEntContext;
        }

        #region GetParameters
        public override void GetParameters()
        {
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlERP.Acreedores.cmAdjustmentsAcc def = new EdlERP.Acreedores.cmAdjustmentsAcc();
                Edl256.InpcHelper.ResetProperties(def);
                BrlERP.brParameters oBiz = new BrlERP.brParameters();
                _oParameters = (EdlERP.enParameters)oBiz.GetParameters("0AC");
                EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
                def.DocLet = par.DocNums[0].DocLet;
                def.DocPto = par.DocNums[0].DocPto;
                def.DocNum = par.DocNums[0].DocNum;
                def.Doc = "NC";
                def.DocDate = DateTime.Now;
                _oNewContext = def;
            }
        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            if (_AddRetVal.Length >= 20)
            {
                objDoc.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
                objDoc.DocNum = Convert.ToInt32(_AddRetVal.Substring(12, 8));
            }
            UpdFilesAttachments(objDoc.DocID);
        }
        #endregion
    }
}

