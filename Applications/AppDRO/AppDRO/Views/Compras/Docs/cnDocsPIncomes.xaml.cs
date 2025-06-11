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
        private EdlDRO.Compras.cmDocReceiving objDoc;
        private bool SelItem;
        public cnDocsPIncomes()
        {
            _IsCnDocs = true;
            EdlDRO.Compras.cmDocReceiving ndf = new EdlDRO.Compras.cmDocReceiving();
            Edl256.InpcHelper.ResetProperties(ndf);
            ndf.EventTypeID = 2;
            ndf.StockID = 1;
            ndf.DocDate = DateTime.Now;
            ndf.Priority = 3;
            ndf.RemLet = "R";
            ndf.InvLet = bcApplication.IvaID == 1 ? "A" : "C";
            ndf.MinExpMonth = 3;
            ndf.MaxExpMonth = 12;
            _oNewContext = ndf;
            EdlDRO.Compras.cmDocReceiving def = new EdlDRO.Compras.cmDocReceiving();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Compras.cmDocReceiving();
            _oBrl = new BrlDRO.Compras.brDocsReceivings();
            InitializeComponent();
            objDoc = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("IT");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            SelItem = FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update ? true : false;
            EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)oEntity;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                if (oSupplier.Name != null)
                {
                    objDoc.SuppPayID = oSupplier.SuppPayID == 0 ? oSupplier.SupplierID : oSupplier.SuppPayID;
                }
                else
                {
                    objDoc.SuppPayID = 0;
                }
                objDoc.InvLet = BrlERP.Comprobantes.ComprobanteHelper.GetDocLet(2, oSupplier.IvaID);
                AgentID.IsEnabled = objDoc.SupplierID == 0 ? false : true;
            }
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                objDoc.AgentID = 0;
            }
            AgentID.UpdList(objDoc.SupplierID, objDoc.AgentID, true, SelItem);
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

        #region ValidFormSave
        public override string ValidFormSave()
        {
            string RetVal = "";
            BrlDRO.Compras.brDocsReceivings oBrl = new BrlDRO.Compras.brDocsReceivings();
            try
            {
                string DocExpDate = Edl256.Helper.DateToYYMM(objDoc.DocDate);
                foreach (EdlDRO.Compras.dgReceivingDetail item in objDoc.Detail)
                {
                    if (Convert.ToInt32(item.ExpDate) < Convert.ToInt32(DocExpDate))
                    {
                        RetVal += item.ProdDesc.Trim() + " LOTE: " + item.Batch.Trim() + " VTO: " + item.ExpDate + Environment.NewLine;
                    }
                }
                if (!String.IsNullOrEmpty(RetVal))
                {
                    RetVal = "PRODUCTOS VENCIDOS (VTO MINIMO: " + DocExpDate + ")" + Environment.NewLine + Environment.NewLine + RetVal;
                }
                else
                {
                    string MinExpDate = Edl256.Helper.DateToYYMM(objDoc.DocDate.AddMonths(objDoc.MinExpMonth));
                    string MaxExpDate = Edl256.Helper.DateToYYMM(objDoc.DocDate.AddMonths(objDoc.MaxExpMonth));
                    string MsgAlert = "";
                    foreach (EdlDRO.Compras.dgReceivingDetail item in objDoc.Detail)
                    {
                        if (Convert.ToInt32(item.ExpDate) < Convert.ToInt32(MinExpDate) || Convert.ToInt32(item.ExpDate) < Convert.ToInt32(MaxExpDate))
                        {
                            MsgAlert += item.ProdDesc.Trim() + " LOTE: " + item.Batch.Trim() + " VTO: " + item.ExpDate + Environment.NewLine;
                        }
                    }
                    if (!String.IsNullOrEmpty(MsgAlert))
                    {
                        MsgAlert = "PRODUCTOS CON PROXIMOS VENCIMIENTOS" + Environment.NewLine +
                            "(VTO MINIMO: " + MinExpDate + " VTO ACEPTABLE " + MaxExpDate + ")" +
                            Environment.NewLine + Environment.NewLine + MsgAlert;
                        if (Wpf256.CustomControls.TaskDialog.ShowNoYes(MsgAlert, "DESEA CONTINUAR") == MessageBoxResult.No)
                            RetVal = "NODIALOG";
                    }
                    if (String.IsNullOrEmpty(RetVal))
                    {
                        if (objDoc.RemNum == 0 & objDoc.InvNum == 0)
                        {
                            if (Wpf256.CustomControls.TaskDialog.ShowNoYes("NO HA REGISTRADO EL NUMERO DE REMITO O FACTURA", "DESEA CONTINUAR") == MessageBoxResult.No)
                                RetVal = "NODIALOG";
                        }
                        else
                        {
                            EdlDRO.Compras.enDocReg oEntity = oBrl.GetDocReg(objDoc, Wpf256.bcApplication._UserLog);
                            if (oEntity.DocID != 0)
                            {
                                string Msg = "YA SE HA REGISTRADO ESTE COMPROBANTE, INGRESO: " + Edl256.Helper.StrZero(oEntity.DocID, 8) +
                                    Environment.NewLine +
                                    (oEntity.RemNum > 0 ? "REMITO: " + Edl256.Helper.StrZero(oEntity.RemPto, 4) + "-" + Edl256.Helper.StrZero(oEntity.RemNum, 8) : "") +
                                    (oEntity.InvNum > 0 ? " FACTURA: " + Edl256.Helper.StrZero(oEntity.InvPto, 4) + "-" + Edl256.Helper.StrZero(oEntity.InvNum, 8) : "") +
                                    Environment.NewLine +
                                    oEntity.CreDate.ToString() + " " + oEntity.CreUser.Trim() +
                                    Environment.NewLine + Environment.NewLine +
                                    "DESEA AGREGAR MAS PRODUCTOS";
                                if (Wpf256.CustomControls.TaskDialog.ShowNoYes(Msg) == MessageBoxResult.No)
                                    RetVal = "NODIALOG";
                            }
                        }
                    }
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
            return RetVal;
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
            return RetVal;
        }
        #endregion
        public override void Debug()
        {
        }
    }
}


