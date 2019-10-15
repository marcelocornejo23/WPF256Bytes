using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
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
using CrystalDecisions.CrystalReports.Engine;
using Edl256;
using Wpf256;

namespace AppERP
{
    public partial class cnDocsSInvDes : Wpf256.cnDocs
    {
        private bool _wsAfipFElect = false;
        private int SubDiaID = 3;
        private int _IvaTasaID = 0;
        private int _CustIvaID = 0;
        private List<EdlERP.enIvaTasa> _IvaTasas = new List<EdlERP.enIvaTasa>();
        private List<EdlERP.enTaxes> _Taxes = new List<EdlERP.enTaxes>();
        public cnDocsSInvDes()
        {
            _IsCnDocs = true;
            EdlERP.Deudores.cmDocInvDes def = new EdlERP.Deudores.cmDocInvDes();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.Doc = "FC";
            def.DocDate = DateTime.Now;
            def.DocTypeID = 1;
            def.Concepto = 2;
            _oNewContext = def;
            _oEntContext = new EdlERP.Deudores.cmDocInvDes();
            _oBrl = new BrlERP.Deudores.brDocsInvDes();
            InitializeComponent();
            EdlERP.Deudores.cmDocInvDes obj = (EdlERP.Deudores.cmDocInvDes)_oEntContext;
            dtgParent.ItemsSource = obj.Detail;
            if (App.IvaID != 1)
            {
                dtgParent.Columns[2].Visibility = Visibility.Collapsed;
                dtgParent.Columns[1].Width = Convert.ToDouble(dtgParent.Columns[1].Width.ToString()) +
                    Convert.ToDouble(dtgParent.Columns[2].Width.ToString()); ;
            }
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _oParameters = (EdlERP.enParameters)oBiz.GetParameters("1FVFC");
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            _oParameters = (EdlERP.enParameters)oBiz.GetParameters("1FVFC");
            _wsAfipFElect = par.wsAfipFElect;
            _IvaTasaID = bcApplication.IvaID == 1 ? par.IvaTasaID : 0;
            _IvaTasas = par.IvaTasas;
            _Taxes = par.Taxes;
            EdlERP.Deudores.cmDocInvDes def = new EdlERP.Deudores.cmDocInvDes();
            def.DocTypeID = 0;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                Wpf256.InpcHelper.ResetProperties(def);
                def.IvaTaxID = par.IvaTaxIDSal;
                def.Doc = "FC";
                def.DocDate = DateTime.Now;
                def.ExpDate = DateTime.Now;
                def.DocTypeID = 1;
                GetDocNum(def, 1);
            }
            _oDefContext = def;
            _oNewContext = def;
            EdlERP.Deudores.cmDocInvDes obj = (EdlERP.Deudores.cmDocInvDes)_oEntContext;
            if (FormAction == Wpf256.Forms.Action.Update)
            {
                ParEntity((EdlERP.cmCustomer)obj.Entity);
            }
        }
        #endregion

        #region GetEntity
        public override void GetEntity(cmBaseINPC oEntity)
        {
            EdlERP.cmCustomer oCustomer = (EdlERP.cmCustomer)oEntity;
            EdlERP.Deudores.cmDocInvDes obj = (EdlERP.Deudores.cmDocInvDes)_oEntContext;
            obj.Entity = oCustomer;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                ParEntity(oCustomer);
            }
            else
            {
                FacTipoID.UpdList(obj.CustomerID, true, false);
            }
        }
        #endregion

        #region ParEntity
        private void ParEntity(EdlERP.cmCustomer oEntity)
        {
            EdlERP.Deudores.cmDocInvDes obj = (EdlERP.Deudores.cmDocInvDes)_oEntContext;
            if (oEntity.Name != null)
            {
                obj.CustomerID = oEntity.CustomerID;
                obj.CustomerName = oEntity.Name;
                obj.CustPayID = oEntity.CustomerID;
                obj.AccDeuID = oEntity.AccDeuID;
                obj.AccDeuName = oEntity.AccDeuName;
                obj.AccAcrID = oEntity.AccAcrID;
                obj.AccAcrName = oEntity.AccAcrName;
                obj.Note = oEntity.NoteInv;
                obj.Cuit = oEntity.Cuit;
                obj.IvaID = oEntity.IvaID;
                obj.Address = oEntity.Address;
                obj.CityName = oEntity.CityName;
                obj.PostalCode = oEntity.PostalCode;
                obj.ProvinceName = oEntity.ProvinceName;
                obj.IvaName = oEntity.IvaName;
                _CustIvaID = oEntity.IvaID;
                GetDocNum(obj, oEntity.IvaID);
            }
            else
            {
                obj.InvTypeID = 0;
                obj.FacTypeID = 0;
                obj.FacItemID = 0;
                obj.PayTypeID = 0;
                obj.PayMethID = 0;
                obj.SPersonID = 0;
                obj.PerSale = 0;
                obj.PerPaid = 0;
            }
            FacTipoID.UpdList(obj.CustomerID, true, true);
            BrlERP.brPercepcionesIBCust oBiz = new BrlERP.brPercepcionesIBCust();
            List<EdlERP.dgPercepcionesIBCust> oPerIBCust = oBiz.GetList(obj.FacTypeID == 0 ? 0 : obj.CustomerID, Wpf256.bcApplication._UserLog);
            for (int i = 0; i < _Taxes.Count; i++)
            {
                if (_Taxes[i].TaxTypeID == 3)
                    _Taxes[i].Tasa = oPerIBCust.Where(x => x.TaxID == _Taxes[i].TaxID).Select(x => x.Tasa).Single();
            }
        }
        #endregion

        #region DocValueChanged
        private void Doc_ValueChanged(object sender, RoutedEventArgs e)
        {
            EdlERP.Deudores.cmDocInvDes obj = (EdlERP.Deudores.cmDocInvDes)_oEntContext;
            GetDocNum(obj, _CustIvaID);
        }
        #endregion

        #region ConceptoValueChanged
        private void Concepto_ValueChanged(object sender, RoutedEventArgs e)
        {
            bool IsRequired = false;
            EdlERP.Deudores.cmDocInvDes obj = (EdlERP.Deudores.cmDocInvDes)_oEntContext;
            if (obj.Concepto > 1 & (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update))
            {
                IsRequired = true;
            }
            PerSerIni.cntIsRequired = IsRequired;
            PerSerEnd.cntIsRequired = IsRequired;
        }
        #endregion

        #region GetDocNum
        private void GetDocNum(EdlERP.Deudores.cmDocInvDes obj, int IvaID)
        {
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                if (bcApplication.IvaID == 1)
                {
                    if (IvaID == 1 || IvaID == 2)
                    {
                        for (int i = 0; i < par.DocNums.Count; i++)
                        {
                            if (par.DocNums[i].DocLet == "A" & par.DocNums[i].Doc == obj.Doc)
                            {
                                obj.DocLet = par.DocNums[i].DocLet;
                                obj.Doc = par.DocNums[i].Doc;
                                obj.DocPto = par.DocNums[i].DocPto;
                                obj.DocNum = par.DocNums[i].DocNum;
                                obj.Cai = par.DocNums[i].Cai;
                                obj.CaiExp = par.DocNums[i].CaiExp;
                                break;
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < par.DocNums.Count; i++)
                        {
                            if (par.DocNums[i].DocLet == "B" & par.DocNums[i].Doc == obj.Doc)
                            {
                                obj.DocLet = par.DocNums[i].DocLet;
                                obj.Doc = par.DocNums[i].Doc;
                                obj.DocPto = par.DocNums[i].DocPto;
                                obj.DocNum = par.DocNums[i].DocNum;
                                obj.Cai = par.DocNums[i].Cai;
                                obj.CaiExp = par.DocNums[i].CaiExp;
                                break;
                            }
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < par.DocNums.Count; i++)
                    {
                        if (par.DocNums[i].DocLet == "C" & par.DocNums[i].Doc == obj.Doc)
                        {
                            obj.DocLet = par.DocNums[i].DocLet;
                            obj.Doc = par.DocNums[i].Doc;
                            obj.DocPto = par.DocNums[i].DocPto;
                            obj.DocNum = par.DocNums[i].DocNum;
                            obj.Cai = par.DocNums[i].Cai;
                            obj.CaiExp = par.DocNums[i].CaiExp;
                            break;
                        }
                    }
                }
            }
        }
        #endregion

        #region FacTipoID
        private void FacTipoID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlERP.Deudores.cmDocInvDes obj = (EdlERP.Deudores.cmDocInvDes)_oEntContext;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {

                if (!String.IsNullOrEmpty(FacTipoID.oEntity.AccAcrID))
                {
                    obj.AccAcrID = FacTipoID.oEntity.AccAcrID;
                    obj.AccAcrName = FacTipoID.oEntity.AccAcrName;
                    obj.AccDeuID = FacTipoID.oEntity.AccDeuID;
                    obj.AccDeuName = FacTipoID.oEntity.AccDeuName;

                    obj.DiscountG = FacTipoID.oEntity.DiscountG;
                    obj.PayTypeID = FacTipoID.oEntity.PayTypeID;
                    obj.PayMethID = FacTipoID.oEntity.PayMethID;
                    obj.PayTypeName = FacTipoID.oEntity.PayTypeName;
                    obj.PayMethName = FacTipoID.oEntity.PayMethName;
                    obj.DaysVal = FacTipoID.oEntity.DaysVal;
                    obj.DaysExp = FacTipoID.oEntity.DaysExp;
                    obj.DiscExp = FacTipoID.oEntity.DiscExp;
                    obj.DaysFin = FacTipoID.oEntity.DaysFin;
                    obj.DiscFin = FacTipoID.oEntity.DiscFin;
                    obj.ExpDate = obj.DocDate.AddDays(FacTipoID.oEntity.DaysExp);
                    obj.FinDate = obj.DocDate.AddDays(FacTipoID.oEntity.DaysFin == 0 ? FacTipoID.oEntity.DaysExp : FacTipoID.oEntity.DaysFin);
                    obj.SPersonID = FacTipoID.oEntity.SPersonID;
                    obj.PerSale = FacTipoID.oEntity.PerSale;
                    obj.PerPaid = FacTipoID.oEntity.PerPaid;

                    InvTypeID.UpdList(obj.FacTypeID == 0 ? 0 : obj.CustomerID, FacTipoID.oEntity.InvTypeID, true);
                    PayTypeID.UpdList(obj.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayTypeID, true);
                    PayMethID.UpdList(obj.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayMethID, true);
                    Concepto.UpdList(obj.FacTypeID == 0 ? 0 : FacTipoID.oEntity.ConceptoID, true);
                    obj.UpdEntry();
                }
            }
            else
            {
                if (String.IsNullOrEmpty(obj.FacTipoID))
                {
                    obj.FacTipoID = Edl256.Helper.StrZero(obj.FacTypeID, 3) + Edl256.Helper.StrZero(obj.FacItemID, 3);
                }
            }
        }
        #endregion

        #region dtgParent_DataGridCellValue
        private void dtgParent_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            EdlERP.Deudores.cmDocInvDes obj = (EdlERP.Deudores.cmDocInvDes)_oEntContext;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                obj.ItemsList();
            }
            if (_IvaTasas.Count > 0)
            {
                obj.IvaTaxID = par.IvaTaxIDSal;
                obj.Taxes = _Taxes;
                int Item = 0;
                for (int i = 0; i < obj.Detail.Count; i++)
                {
                    Item++;
                    obj.Detail[i].Item = Item;
                    if (_IvaTasaID != 0)
                    {
                        if (obj.Detail[i].IvaTasaID == 0)
                            obj.Detail[i].IvaTasaID = _IvaTasaID;
                        obj.Detail[i].IvaTasa = _IvaTasas.Where(x => x.IvaTasaID == obj.Detail[i].IvaTasaID).Select(x => x.Tasa).Single();
                        obj.Detail[i].IvaTypeID = _IvaTasas.Where(x => x.IvaTasaID == obj.Detail[i].IvaTasaID).Select(x => x.IvaTypeID).Single();
                        obj.Detail[i].IvaTasaName = _IvaTasas.Where(x => x.IvaTasaID == obj.Detail[i].IvaTasaID).Select(x => x.Name).Single();
                    }
                }
            }
        }
        #endregion

        #region dtgParent_RowDelete
        private void dtgParent_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            EdlERP.Deudores.cmDocInvDes objDoc = (EdlERP.Deudores.cmDocInvDes)_oEntContext;
            objDoc.Detail.RemoveAt(dtgParent.SelectedIndex);
            objDoc.ItemsList();
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            EdlERP.Deudores.cmDocInvDes obj = (EdlERP.Deudores.cmDocInvDes)_oEntContext;
            if (obj.DocID != 0)
            {
                obj.IvaTaxID = par.IvaTaxIDPur;
                BrlERP.Deudores.brDocsInvDes oBrl = new BrlERP.Deudores.brDocsInvDes();
                try
                {
                    oBrl.GetDetail(obj.Detail, obj.DocID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
                finally { oBrl = null; }
                BrlERP.brDocsEntry oBrE = new BrlERP.brDocsEntry();
                try
                {
                    oBrE.GetData(obj, SubDiaID, obj.Doc);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
                finally { oBrE = null; }
            }
        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.cnDocs FormRep)
        {
            try
            {
                string dsSort = "ComprobanteNumero ASC";
                Reports.Deudores.dsComFactura.dtDetalleDataTable dtDetail = new Reports.Deudores.dsComFactura.dtDetalleDataTable();
                Reports.Deudores.dsComFactura.dtTributosDataTable dtTributos = new Reports.Deudores.dsComFactura.dtTributosDataTable();
                Reports.Deudores.dsComFactura.dtComprobanteDataTable dtParent = new Reports.Deudores.dsComFactura.dtComprobanteDataTable();

                List<EdlERP.Deudores.cmDocInvDes> objDocs = new List<EdlERP.Deudores.cmDocInvDes>();
                EdlERP.Deudores.cmDocInvDes obj = (EdlERP.Deudores.cmDocInvDes)_oEntContext;
                objDocs.Add(obj);
                BrlERP.Deudores.brDocFactura oBiz = new BrlERP.Deudores.brDocFactura();
                List<EdlERP.Deudores.enDocFactura> Comprobantes = oBiz.GetComprobantes(objDocs);

                #region DataTables
                foreach (EdlERP.Deudores.enDocFactura item in Comprobantes)
                {
                    dtParent.AdddtComprobanteRow(
                        item.DocID,
                        item.EmpresaRazonSocial,
                        item.EmpresaNombreFantasia,
                        item.EmpresaDomicilio,
                        item.EmpresaLocalidad,
                        item.EmpresaProvincia,
                        item.EmpresaCodigoPostal,
                        item.EmpresaCondicionIva,
                        item.EmpresaCUIT,
                        item.EmpresaGLN,
                        item.EmpresaCondicionIngresosBrutos,
                        item.EmpresaInscripcionIngresosBrutos,
                        item.EmpresaFechaInicioActividades,
                        item.EmpresaLogoCabecera,
                        item.EmpresaLogoDetalle,
                        item.ComprobanteConcepto,
                        item.ComprobanteCopia,
                        item.ComprobanteLetra,
                        item.ComprobanteCodigo,
                        item.Comprobante,
                        item.ComprobantePuntoVenta,
                        item.ComprobanteNumero,
                        item.ComprobanteCodigoBarras,
                        item.FechaEmision,
                        item.FechaVencimiento,
                        item.CondicionVenta,
                        item.PlazoVencimiento,
                        item.FormaPago,
                        item.PlazoValores,
                        item.FechaPeriodoDesde,
                        item.FechaPeriodoHasta,
                        item.ClienteCodigo,
                        item.ClienteCondicionIva,
                        item.ClienteCuit,
                        item.ClienteGln,
                        item.ClienteRazonSocial,
                        item.ClienteDomicilio,
                        item.ClienteLocalidad,
                        item.ClienteProvincia,
                        item.ClienteCodigoPostal,
                        item.ObservacionesCabecera,
                        item.ObservacionesPie,
                        item.SubTotalDetalle,
                        item.DescuentoFinanciero,
                        item.DescuentoFinancieroImporte,
                        item.DescuentoFinancieroLeyenda,
                        item.DescuentoImporte1,
                        item.DescuentoImporte2,
                        item.DescuentoGeneral,
                        item.DescuentoGeneralImporte,
                        item.SubTotal,
                        item.IvaTasa1,
                        item.IvaImporte1,
                        item.IvaTasa2,
                        item.IvaImporte2,
                        item.PercepcionIva,
                        item.PercepcionIngresosBrutos,
                        item.PercepcionMunicipal,
                        item.OtrosTributos,
                        item.Total,
                        item.CAE,
                        item.CAEFechaVencimiento,
                        item.CAECodificado,
                        item.CAECodigoBarras,
                        item.DetalleTipo,
                        item.ObsAdicionales1,
                        item.ObsAdicionales2,
                        item.ObsAdicionales3,
                        item.ObsAdicionales4,
                        item.ObsAdicionales5,
                        item.ObsAdicionales6,
                        item.Anulado,
                        item.Remito);
                    foreach (EdlERP.Deudores.enFacturaTributo det in item.Tributos)
                    {
                        dtTributos.AdddtTributosRow(
                            det.DocID,
                            det.Descripcion,
                            det.Observaciones,
                            det.BaseImponible,
                            det.Alicuota,
                            det.Importe);
                    }
                    foreach (EdlERP.Deudores.enFacturaDetalle det in item.Detalle)
                    {
                        dtDetail.AdddtDetalleRow(
                            det.DocID,
                            det.Item,
                            det.Descripcion,
                            det.Observaciones,
                            det.Precio,
                            det.Cantidad,
                            det.Total);
                    }
                }
                #endregion

                DataSet dsSource = new DataSet();
                dsSource.Tables.Add(dtParent);
                dsSource.Tables.Add(dtTributos);
                dsSource.Tables.Add(dtDetail);

                string ReporteFactura= System.Configuration.ConfigurationManager.AppSettings["ReporteFactura"];
                Type type = Type.GetType(ReporteFactura);
                ReportClass Report=(ReportClass)Activator.CreateInstance(type, true);
                FormRep.BuildReport(Report, obj.DocNum, dsSource,
                    dsSort, obj.PrnDocCopie, true);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region ValidFormSave
        public override string ValidFormSave()
        {
            string RetVal = "";
            if (_wsAfipFElect)
            {
                try
                {
                    EdlERP.Deudores.cmDocInvDes obj = (EdlERP.Deudores.cmDocInvDes)_oEntContext;
                    //AQUI SE CARGAN LOS DATOS DE UNA FACTURA AUTORIZADA//
                    //obj.Cai = "69419007632803";
                    //obj.CaiExp = obj.DocDate.AddDays(10);
                    //obj.CbteTipo = 6;
                    //////////////////////////////////////////////////////
                    if (String.IsNullOrEmpty(obj.Cai))
                    {
                        BrlERP.Deudores.brAfipFElect oBiz = new BrlERP.Deudores.brAfipFElect();
                        RetVal = oBiz.GetCae(obj, Wpf256.bcApplication._UserLog);
                    }
                }
                catch (Exception ex)
                {
                    RetVal = ex.Message;
                }
            }
            return RetVal;
        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            EdlERP.Deudores.cmDocInvDes obj = (EdlERP.Deudores.cmDocInvDes)_oEntContext;
            if (_AddRetVal.Length >= 20)
            {
                obj.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
                obj.DocNum = Convert.ToInt32(_AddRetVal.Substring(12, 8));
            }
        }
        #endregion

        public override void Debug()
        {
            EdlERP.Deudores.cmDocInvDes obj = (EdlERP.Deudores.cmDocInvDes)_oEntContext;
        }
    }
}

