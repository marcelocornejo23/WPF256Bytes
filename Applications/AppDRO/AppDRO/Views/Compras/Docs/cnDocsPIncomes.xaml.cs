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
using Wpf256;

namespace AppDRO
{
    public partial class cnDocsPIncomes : Wpf256.cnDocs
    {
        private EdlDRO.Compras.cmDocIncome objDoc;
        private bool SelItem;
        public cnDocsPIncomes()
        {
            _IsCnDocs = true;
            EdlDRO.Compras.cmDocIncome ndf = new EdlDRO.Compras.cmDocIncome();
            Edl256.InpcHelper.ResetProperties(ndf);
            ndf.CondVehID = 1;
            ndf.CondEmbID = 1;
            ndf.FechaDia=DateTime.Now;
            ndf.FechaHor = Convert.ToInt32(DateTime.Now.Hour);
            ndf.FechaMin = Convert.ToInt32(DateTime.Now.Minute);
            _oNewContext = ndf;
            EdlDRO.Compras.cmDocIncome def = new EdlDRO.Compras.cmDocIncome();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Compras.cmDocIncome();
            _oBrl = new BrlDRO.Compras.brDocsIncomes();
            InitializeComponent();
            objDoc = (EdlDRO.Compras.cmDocIncome)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("IT");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
            //StdID.UpdList(objDoc.StdID);
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            SelItem = FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update ? true : false;
            EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)oEntity;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                AgentID.IsEnabled = objDoc.SupplierID == 0 ? false : true;
            }
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                objDoc.AgentID = 0;
            }
            AgentID.UpdList(objDoc.SupplierID, objDoc.AgentID, true, SelItem);
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                BrlDRO.Compras.brDocsIncomes oBrl = new BrlDRO.Compras.brDocsIncomes();
                try
                {
                    oBrl.GetDetail(objDoc.Detail, objDoc.DocID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            if (_AddRetVal.Length >= 12)
            {
                objDoc.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
            UpdFilesAttachments(objDoc.DocID);
        }
        #endregion

        #region ValidEdit
        public override string ValidEdit()
        {
            string RetVal = "";
            Edl256.cmDocs obj = (Edl256.cmDocs)_oEntContext;
            if (obj.Closed != null && (bool)obj.Closed) return "Pertenece a un Periodo Anterior que ha sido Cerrado";
            switch (obj.StdID)
            {
                case "A":
                    RetVal = "El Comprobante se encuentra Anulado";
                    break;
                case "X":
                    RetVal = "El Comprobante no se encuentra Pendiente";
                    break;
            }
            if(objDoc.Detail.Count>0)
            {
                RetVal = "*ESTE COMPROBANTE TIENE INGRESOS ASOCIADOS";
            }
            return RetVal;
        }
        #endregion

        #region ValidDelete
        public override string ValidDelete()
        {
            string RetVal = "";
            Edl256.cmDocs obj = (Edl256.cmDocs)_oEntContext;
            if (obj.Closed != null && (bool)obj.Closed) return "Pertenece a un Periodo Anterior que ha sido Cerrado";
            if (obj.StdID == "X" || obj.StdID == "F")
                return "El Comprobante no se encuentra Pendiente";
            if (objDoc.Detail.Count > 0)
            {
                RetVal = "ESTE COMPROBANTE TIENE INGRESOS ASOCIADOS";
            }
            return RetVal;
        }
        #endregion
        public override void Debug()
        {
        }
    }
}


