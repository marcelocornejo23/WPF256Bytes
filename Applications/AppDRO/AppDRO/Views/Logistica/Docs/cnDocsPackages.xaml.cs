using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Runtime.Remoting;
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
    public partial class cnDocsPackages : Wpf256.cnDocs
    {
        private EdlDRO.cmDocPackage objDoc;
        int DocPtoRV = 2;
        int DocPtoRX = 5;
        private bool _CtrlGln;
        public cnDocsPackages()
        {
            _UpdateTabDetail = true;
            _IsCnDocs = true;
            EdlDRO.cmDocPackage def = new EdlDRO.cmDocPackage();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            EdlDRO.cmDocPackage nef = new EdlDRO.cmDocPackage();
            Edl256.InpcHelper.ResetProperties(nef);
            nef.ShipTypeID = 1;
            nef.Priority = 3;
            nef.DeliveryPayment = false;
            _oNewContext = nef;
            _oEntContext = new EdlDRO.cmDocPackage();
            _oBrl = new BrlDRO.brDocsPackages();
            InitializeComponent();
            objDoc = (EdlDRO.cmDocPackage)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
            dtgEnvios.ItemsSource = objDoc.Envios;
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            cnVar.Visibility = objDoc.ShipTypeID == 0 || objDoc.ShipTypeID > 4 ? Visibility.Visible : Visibility.Collapsed;
            cnCus.Visibility = objDoc.ShipTypeID == 1 || objDoc.ShipTypeID == 4 ? Visibility.Visible : Visibility.Collapsed;
            cnSup.Visibility = objDoc.ShipTypeID == 2 || objDoc.ShipTypeID == 3 ? Visibility.Visible : Visibility.Collapsed;
        }
        #endregion

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlERP.enParameters)oBiz.GetParameters("ED");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
            _CtrlGln = par.CtrlGlnEnvios;
            objDoc.PrintFormName = par.PrintFormName;
        }
        #endregion

        #region ShipTypeID
        private void ShipTypeID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            cnVar.Visibility = objDoc.ShipTypeID == 0 || objDoc.ShipTypeID > 4 ? Visibility.Visible : Visibility.Collapsed;
            cnCus.Visibility = objDoc.ShipTypeID == 1 || objDoc.ShipTypeID == 4 ? Visibility.Visible : Visibility.Collapsed;
            cnSup.Visibility = objDoc.ShipTypeID == 2 || objDoc.ShipTypeID == 3 ? Visibility.Visible : Visibility.Collapsed;
            dtgDetail.Visibility = objDoc.ShipTypeID == 5 || objDoc.ShipTypeID == 0 ? Visibility.Collapsed : Visibility.Visible;
            dtgEnvios.Visibility = dtgDetail.Visibility;
            PackCode.Margin = objDoc.ShipTypeID == 5 || objDoc.ShipTypeID == 0 ? new Thickness(75, 0, 55, 0) : new Thickness(110, 0, 55, 0);
            PackID.Margin = objDoc.ShipTypeID == 5 || objDoc.ShipTypeID == 0 ? new Thickness(275, 0, 0, 0) : new Thickness(345, 0, 0, 0);
            grd4.Margin = objDoc.ShipTypeID == 5 || objDoc.ShipTypeID == 0 ? new Thickness(0, 5, 0, 0) : new Thickness(35, 5, 0, 0);
            grd5.Margin = objDoc.ShipTypeID == 5 || objDoc.ShipTypeID == 0 ? new Thickness(0, 5, 0, 0) : new Thickness(35, 5, 0, 0);
            if (ShipTypeID.IsEnabled)
            {
                bool IsEnabled = objDoc.ShipTypeID == 5 || FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update ? true : false;
                DeliveryPayment.IsEnabled = IsEnabled;
                LargeVolumes.IsEnabled = IsEnabled;
                ColdType.IsEnabled = IsEnabled;
                Priority.IsEnabled = IsEnabled;
            }
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            try
            {
                switch (objDoc.ShipTypeID)
                {
                    case 1:
                    case 4:
                        EdlERP.cmCustomer oCustomer = (EdlERP.cmCustomer)oEntity;
                        objDoc.Entity = oCustomer;
                        objDoc.EntityID = objDoc.CustomerID;
                        objDoc.EntityName = oCustomer.Name;
                        if (objDoc.CustomerID == 0) objDoc.AgentID = 0;
                        cnCus.SetAgent(objDoc.CustomerID, objDoc.AgentID);
                        break;
                    case 2:
                    case 3:
                        EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)oEntity;
                        objDoc.Entity = oSupplier;
                        objDoc.EntityID = objDoc.SupplierID;
                        objDoc.EntityName = oSupplier.Name;
                        if (objDoc.SupplierID == 0) objDoc.AgentID = 0;
                        cnSup.SetAgent(objDoc.SupplierID, objDoc.AgentID);
                        break;
                }
            }
            catch { }
        }
        #endregion

        #region SetCarrierID
        public void SetCarrierID(int AgentID, int CityID, int CarrierIX, bool NotDispatch)
        {
            bool SelItem = true;
            CarrierID.UpdList(AgentID, CityID, CarrierIX, NotDispatch, true, SelItem);
        }
        #endregion

        #region CarrierID
        private void CarrierID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                objDoc.CarrierName = CarrierID.oEntity.CarrierName;
                //objDoc.CarrierDeliveryPayment = CarrierID.oEntity.DeliveryPayment;
                //objDoc.CarrierLargeVolumes = CarrierID.oEntity.LargeVolumes;
                objDoc.CarrierZoneID = CarrierID.oEntity.CarrierZoneID;
                objDoc.CarrierZoneName = CarrierID.oEntity.CarrierZoneName;
            }
            objDoc.DocCopies = 0;
                //objDoc.CarrierID == 1 ? 0 : 1;
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.PackID != 0)
            {
                objDoc.DocCopies = objDoc.CarrierID == 1 ? 0 : 1;
                BrlDRO.brDocsPackages oBrl = new BrlDRO.brDocsPackages();
                try
                {
                    //SOLO PERMITE EDITAR EL CLIENTE Y EL AGENTE
                    //SI LOS REMITOS SON LOS QUE NO SE TRAZARON
                    //Y LA ETIQUETA SOLO CONTIENE ESTE TIPO DE REMITOS
                    if (FormAction == Wpf256.Forms.Action.Update)
                    {
                        ShipTypeID.IsEnabled = false;
                        bool IsEnabled = true;
                        foreach (EdlDRO.dgPackDet item in objDoc.Detail)
                        {
                            if (item.IsLocked)
                            {
                                IsEnabled = false;
                                break;
                            }
                        }
                        if (!IsEnabled)
                        {
                            switch (objDoc.ShipTypeID)
                            {
                                case 1:
                                case 4:
                                    cnCus.SetEnabled(IsEnabled);
                                    break;
                                case 2:
                                case 3:
                                    cnSup.SetEnabled(IsEnabled);
                                    break;
                            }
                        }
                    }
                    else
                    {
                        oBrl.GetDetail(objDoc, Wpf256.bcApplication._UserLog);
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region ItemPrint
        public override void ItemPrint(bool Preview, string OtherDocs = null)
        {
            if (String.IsNullOrEmpty(objDoc.PrnTrayName))
            {
                Wpf256.CustomControls.TaskDialog.Show("NO SE HA SELECCIONADO LA IMPRESORA");
            }
            else
            {
                if (objDoc.DocCopies > 0)
                {
                    Reports.Logistica.zplPackdoc pkg = new Reports.Logistica.zplPackdoc();
                    for (int i = 0; i < objDoc.DocCopies; i++)
                    {
                        string zplcmd = pkg.CreateZplCommand();
                        pkg.SendDataByPrinterName(zplcmd, objDoc.PrnTrayName);
                    }
                }
                if (objDoc.Boxes > 0)
                {
                    objDoc.SetDocs();
                    Reports.Logistica.zplPackage pkg = new Reports.Logistica.zplPackage();
                    for (int i = 0; i < objDoc.Boxes; i++)
                    {
                        string zplcommand = pkg.CreateZplCommand(objDoc, i + 1);
                        pkg.SendDataByPrinterName(zplcommand, objDoc.PrnTrayName);
                    }
                }
            }
        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            if (_AddRetVal.Length >= 12)
            {
                objDoc.PackID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
        }
        #endregion

        #region dtgDetail_DataGridBeginEdit
        private void dtgDetail_DataGridBeginEdit(object sender, RoutedEventArgs e)
        {
            try
            {
                EdlDRO.dgPackDet objDet = (EdlDRO.dgPackDet)dtgDetail.Items[dtgDetail.SelectedIndex];
                objDet.ShipTypeID = objDoc.ShipTypeID;
                string DocTyp = "";
                string DocLet = "";
                int DocPto = 0;
                switch (objDoc.ShipTypeID)
                {
                    case 1:
                        DocTyp = "RV";
                        DocLet = "R";
                        DocPto = DocPtoRV;
                        dtgDetail.Columns[0].IsReadOnly = true;
                        dtgDetail.Columns[2].IsReadOnly = true;
                        dtgDetail.Columns[4].IsReadOnly = true;
                        break;
                    case 2:
                        DocTyp = "DC";
                        DocLet = "R";
                        DocPto = DocPtoRX;
                        dtgDetail.Columns[0].IsReadOnly = true;
                        dtgDetail.Columns[4].IsReadOnly = true;
                        break;
                    case 3:
                        DocTyp = "DE";
                        DocLet = "R";
                        DocPto = DocPtoRX;
                        dtgDetail.Columns[0].IsReadOnly = true;
                        dtgDetail.Columns[4].IsReadOnly = true;
                        break;
                    case 4:
                        DocTyp = "RD";
                        DocLet = "R";
                        DocPto = DocPtoRX;
                        dtgDetail.Columns[0].IsReadOnly = true;
                        dtgDetail.Columns[4].IsReadOnly = true;
                        break;
                    case 9:
                        DocTyp = "XX";
                        dtgDetail.Columns[0].IsReadOnly = true;
                        dtgDetail.Columns[4].IsReadOnly = true;
                        dtgDetail.Columns[5].IsReadOnly = true;
                        break;
                }
                objDet.DocTyp = DocTyp;
                objDet.DocLet = DocLet;
                objDet.DocPto = DocPto;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion

        #region dtgDetail_DataGridCellValid
        private void dtgDetail_DataGridCellValid(object sender, RoutedEventArgs e)
        {
            if (objDoc != null)
            {
                try
                {
                    int Index = objDoc.Detail.Count - 1;
                    if (Index >= 0)
                    {
                        EdlDRO.dgPackDet objDet = (EdlDRO.dgPackDet)dtgDetail.Items[Index];
                        if (objDet.SendID != 0 || objDet.DocNum > 0)
                        {
                            BrlDRO.brDocsPackages oBrl = new BrlDRO.brDocsPackages();
                            int PackID = oBrl.GetPackagePack(objDoc.ShipTypeID, objDet.SendID,
                                objDet.DocLet, objDet.DocPto, objDet.DocNum, Wpf256.bcApplication._UserLog);
                            if (PackID != 0)
                            {
                                string MsgErr = "ESTE COMPROBANTE ESTA INCLUIDO EN EL ENVIO " + PackID.ToString();
                                objDoc.Detail[Index].MsgErr = MsgErr;
                                Wpf256.CustomControls.TaskDialog.ShowWarning("ERROR EDITANDO LA GRILLA", MsgErr);
                            }
                        }
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
                }
            }
        }
        #endregion

        #region dtgEnvios_DataGridCellValue
        private void dtgEnvios_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            if (objDoc != null)
            {
                if (!String.IsNullOrEmpty(objDoc.Envios[objDoc.Envios.Count - 1].PackCode))
                {
                    string PackCode = objDoc.Envios[objDoc.Envios.Count - 1].PackCode.ToString();
                    if (PackCode.Length != 13)
                    {
                        dtgEnvios.ValidErrorMsg = "EL CODIGO DE LA ETIQUETA ES INVALIDO";
                    }
                    else
                    {
                        int PackID = Bdl256.fnHelper.ConvertToInt32(PackCode.Substring(1, 9));
                        int BoxNum = Bdl256.fnHelper.ConvertToInt32(PackCode.Substring(10, 3));
                        if (objDoc.PackID == 0)
                        {
                            dtgEnvios.ValidErrorMsg = "EL CODIGO DE LA ETIQUETA ES INVALIDO";
                        }
                        else
                        {
                            if (objDoc.PackID == PackID)
                            {
                                dtgEnvios.ValidErrorMsg = "ESTE ENVIO ES EL MISMO QUE EL ENVIO PRINCIPAL";
                            }
                            else
                            {
                                foreach (EdlDRO.dgPackDet item in objDoc.Detail.Where(x => x.PackID == PackID))
                                {
                                    dtgEnvios.ValidErrorMsg = "ESTE ENVIO YA HA SIDO AGREGADO";
                                    break;
                                }
                                if (String.IsNullOrEmpty(dtgEnvios.ValidErrorMsg))
                                {
                                    objDoc.Envios[objDoc.Envios.Count - 1].PackID = PackID;
                                    try
                                    {
                                        BrlDRO.brDocsPackages oBrl = new BrlDRO.brDocsPackages();
                                        EdlDRO.dgPackEnv oPackage = oBrl.GetPackageDocs(PackID, Wpf256.bcApplication._UserLog);
                                        string Msg = "";
                                        if (oPackage.PackID == 0)
                                        {
                                            Msg = "NO EXISTE NINGUN ENVIO CON ESTE CODIGO DE BARRAS";
                                        }
                                        else
                                        {
                                            if (!String.IsNullOrEmpty(oPackage.StdID))
                                            {
                                                Msg = "ESTE ENVIO NO SE ENCUENTRA PENDIENTE DE DESPACHO";
                                            }
                                            else
                                            {
                                                if (objDoc.ShipTypeID != oPackage.ShipTypeID ||
                                                    objDoc.EntityID != oPackage.EntityID ||
                                                    objDoc.AgentID != oPackage.AgentID)
                                                {
                                                    Msg = "ESTE ENVIO NO COINCIDE CON EL ENVIO PRINCIPAL" +
                                                        Environment.NewLine + Environment.NewLine + "ENTIDAD: " + oPackage.EntityName +
                                                        Environment.NewLine + Environment.NewLine + "AGENTE: " + oPackage.AgentName;
                                                }
                                            }
                                        }
                                        dtgEnvios.ValidErrorMsg = Msg;
                                        if (String.IsNullOrEmpty(Msg))
                                        {
                                            objDoc.Detail.AddRange(oPackage.Detail);
                                        }
                                    }
                                    catch (Exception exCmd)
                                    {
                                        Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        #endregion

        #region ValidFormSave
        public override string ValidFormSave()
        {
            string RetVal = "";
            try
            {
                if (_CtrlGln & objDoc.ShipTypeID == 1)
                {
                    RetVal = ValidGLN();
                }
                if (!string.IsNullOrEmpty(RetVal))
                {
                    BrlDRO.brPackages oBrl = new BrlDRO.brPackages();
                    EdlDRO.enCarrierZone oZon = oBrl.GetCarrierZone(objDoc.AgentID, objDoc.CityID,
                        objDoc.CarrierID, Wpf256.bcApplication._UserLog);
                    objDoc.CarrierZoneID = oZon.CarrierZoneID;
                    objDoc.CarrierZoneName = oZon.Name;
                    EdlDRO.cmServiceType oCod = oBrl.GetServiceCode(objDoc.CarrierID, objDoc.ShipTypeID,
                        objDoc.ColdType, objDoc.Urgent, Wpf256.bcApplication._UserLog);
                    objDoc.ServiceTypeID = oCod.ServiceTypeID;
                    objDoc.ServiceTypeName = oCod.Name;
                    objDoc.ServiceCode = oCod.ServiceCode;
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
            }
            return RetVal;
        }
        #endregion

        #region ValidGLN
        private string ValidGLN()
        {
            string RetVal = "";
            try
            {
                DateTime FechaBaja = new DateTime(2001, 01, 01);
                SntDRO.brWebService oBrl = new SntDRO.brWebService();
                string Gln = objDoc.AgentGln;
                string Cuit = objDoc.AgentCuit;
                bool Excep = false;
                switch(objDoc.ShipTypeID)
                {
                    case 1:
                        Excep = (bool)objDoc.AgentExcepVentas;
                        break;
                    case 2:
                        Excep = (bool)objDoc.AgentExcepCompras;
                        break;
                }
                string Descripcion = "";
                int LocalidadID = 0;
                int ProvinciaID = 0;
                int ATypeID = 0;
                if (!String.IsNullOrEmpty(Gln))
                {
                    List<SntDRO.agente> Agentes = oBrl.GetAnmatAgentes(Gln, Cuit, Wpf256.bcApplication._UserLog);
                    if (Agentes.Count == 1)
                    {
                        LocalidadID = Edl256.Helper.ConvertToInt32(Agentes[0].id_localidad);
                        ProvinciaID = Edl256.Helper.ConvertToInt32(Agentes[0].id_provincia);
                        ATypeID = Edl256.Helper.ConvertToInt32(Agentes[0].id_tipo_agente);
                    }
                    List<SntDRO.agente> Agents = SntDRO.WsSNTHelper.GetCatalogoElectronicoByGLN(Gln, Cuit, Descripcion,
                        ATypeID, ProvinciaID, LocalidadID, Wpf256.bcApplication._UserLog);
                    if (Agents.Count == 1)
                    {
                        FechaBaja = Edl256.Helper.ConvertToDateTime(Agents[0].fechabaja);
                        oBrl.UpdAnmatAgente(Agents, Wpf256.bcApplication._UserLog);
                    }
                }
                if (FechaBaja > new DateTime(2001, 01, 01) & FechaBaja < DateTime.Now & !Excep)
                {
                    RetVal = "EL GLN SE ENCUENTRA DADO DE BAJA DESDE EL " + Edl256.Helper.DateToDD_MM_YY(FechaBaja);
                }
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("NO SE PUDO CONTROLAR EL GLN", ex);
            }
            return RetVal;
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

