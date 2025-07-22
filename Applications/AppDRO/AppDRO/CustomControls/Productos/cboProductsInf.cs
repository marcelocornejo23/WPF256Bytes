using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AppDRO
{
    /// <summary>
    /// /////////////CORREGIR PERUTISUG PARA QUE NO AFECTE LA LISTA
    /// </summary>
    public class dgCboProductsTen : Wpf256.CustomControls.dgComboVar
    {
        EdlDRO.cmDroDocs objDoc;
        private EdlDRO.Ventas.dgProdTenDetail obj;

        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboProductsTen));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            if ((!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch))
            {
                #region Drugs
                dgParent.cboAlternativeSearch = cboAlternativeSecondSearch ? false : true;
                BrlDRO.AlfaBeta.brDrugs oBrl = new BrlDRO.AlfaBeta.brDrugs();
                try
                {
                    objDoc = (EdlDRO.cmDroDocs)ucParent._oEntContext;
                    List<EdlDRO.AlfaBeta.enDrug> oEntities = oBrl.GetList(SearchText, SearchByID, Wpf256.bcApplication._UserLog);
                    var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).ToList();
                    foreach (EdlDRO.AlfaBeta.enDrug oEntity in SortedList)
                    {
                        _oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.DrugID,
                            Name = oEntity.Name.ToString(),
                            Active = oEntity.Active == oEntity.Active,
                            ValStr0 = Wpf256.BaseHelper.StrZero(oEntity.DrugID, 5),
                            ValStr1 = oEntity.Name.ToString(),
                        });
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
                }
                finally
                {
                    oBrl = null;
                }
                #endregion
            }
            else
            {
                #region Products
                dgParent.cboAlternativeSearch = cboAlternativeSecondSearch ? true : false;
                BrlDRO.brProductsInf oBrl = new BrlDRO.brProductsInf();
                try
                {
                    objDoc = (EdlDRO.cmDroDocs)ucParent._oEntContext;
                    int StockID = objDoc.StockID == 0 ? 1 : objDoc.StockID;
                    int LaboratoryID = objDoc.LaboratoryID;
                    int DrugID = 0;
                    List<EdlDRO.enProductInf> oEntities = new List<EdlDRO.enProductInf>();
                    switch (objDoc.DocTyp)
                    {
                        case "OC":
                        case "PC":
                            EdlDRO.Compras.cmDocPur objCom = (EdlDRO.Compras.cmDocPur)ucParent._oEntContext;
                            BrlDRO.Compras.brProducts oBrlCom = new BrlDRO.Compras.brProducts();
                            oEntities = oBrlCom.GetProductsInf(objCom.DocDate, objCom.SupplierID,
                                objCom.FacTypeID, objCom.FacItemID, objCom.DesTyp, objCom.DesID, 
                                StockID, LaboratoryID, DrugID, SearchText, Wpf256.bcApplication._UserLog);
                            break;
                        case "LI":
                        case "PR":
                        case "PV":
                            bool PBase = false;
                            EdlDRO.Ventas.cmDocSal objSal = (EdlDRO.Ventas.cmDocSal)ucParent._oEntContext;
                            decimal PerUtiSug = objSal.DocID > 0 ? objSal.PerUtiSug : 0;
                            BrlDRO.Ventas.brProducts oBrlSal = new BrlDRO.Ventas.brProducts();
                            oEntities = oBrlSal.GetProductsInf(objDoc.DocTyp, objDoc.DocID, objSal.CustomerID,
                                objSal.FacTypeID, objSal.FacItemID, objSal.DesTyp, objSal.DesID, 
                                PBase, PerUtiSug,
                                StockID, LaboratoryID, DrugID, SearchText, Wpf256.bcApplication._UserLog);
                            break;
                    }
                    AddItems(oEntities);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
                }
                finally
                {
                    oBrl = null;
                }
                #endregion
            }
        }
        #endregion

        #region AddItems
        private void AddItems(List<EdlDRO.enProductInf> oEntities)
        {
            var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).ToList();
            foreach (EdlDRO.enProductInf oEntity in SortedList)
            {
                _oItems.Add(new Edl256.edComboBox()
                {
                    IdInt = oEntity.ProductID,
                    IdStr = oEntity.ProductID.ToString(),
                    Name = oEntity.Name.ToString(),
                    Active = oEntity.Active,
                    ValStr0 = Wpf256.BaseHelper.StrZero(oEntity.ProductID, 5),
                    ValStr1 = oEntity.Name.ToString(),
                    ValStr2 = oEntity.Detail.ToString(),
                    ValStr3 = oEntity.LaboratoryName.ToString(),
                    ValStr4 = oEntity.HType.ToString(),
                    ValStr5 = Wpf256.BaseHelper.LSpace(oEntity.QtySRes.ToString("######"), 6),
                    ValStr6 = Wpf256.BaseHelper.LSpace(oEntity.QtySSeg.ToString("######"), 6),
                    ValStr7 = Wpf256.BaseHelper.LSpace(oEntity.QtyDisp.ToString("######"), 6),
                    ValStr8 = oEntity.DecPrice == 3 ? oEntity.Price.ToString("#,###,###.000;;#") : oEntity.Price.ToString("##,###,###.00;;#"),

                    ValInt3 = oEntity.LaboratoryID,
                    ValInt4 = oEntity.DrugID,
                    ValStrh = oEntity.DrugName.ToString(),
                    ValInt5 = oEntity.CTempID,
                    ValStrk = oEntity.CTempName.ToString(),
                    ValStro = oEntity.CTempNote.ToString(),
                    ValInt6 = oEntity.HTypeID,
                    ValStrl = oEntity.Gtin.ToString(),
                    ValStrm = oEntity.BarCode.ToString(),
                    ValStrn = oEntity.Troquel.ToString(),
                    ValLog0 = (bool)oEntity.SNTInf,
                    ValLog1 = (bool)oEntity.Serialized,
                    ValLog2 = (bool)oEntity.Labelled,
                    ValStra = oEntity.HTypeName.ToString(),
                    ValInt7 = oEntity.Units,
                    ValStrb = oEntity.Power.ToString(),
                    ValStrc = oEntity.Certificate.ToString(),
                    ValInt8 = oEntity.DosageID,
                    ValStrd = oEntity.DosageName.ToString(),
                    ValStre = oEntity.DosageUnit.ToString(),
                    ValInt9 = oEntity.MUnitID,
                    ValStrf = oEntity.MUnitName.ToString(),
                    ValInta = oEntity.CTypeID,
                    ValStrg = oEntity.CTypeName.ToString(),
                    ValIntb = oEntity.STypeID,
                    ValStri = oEntity.STypeName.ToString(),
                    ValIntc = oEntity.UTypeID,
                    ValStrj = oEntity.UTypeName.ToString(),
                    ValLog3 = oEntity.TempLack,
                    ValLog4 = oEntity.Fragile,
                    ValIntd = oEntity.PDrugID,
                    ValInte = oEntity.QtySRes,
                    ValIntf = oEntity.QtySSeg,
                    ValIntg = oEntity.QtyDisp,
                    ValStr9 = oEntity.PriceType,
                    ValInth = oEntity.DecPrice,
                    ValDec0 = oEntity.UnitPrice,
                    ValDec1 = oEntity.Disc1,
                    ValDec2 = oEntity.Disc2,
                    ValDec3 = oEntity.UnitPCost,
                    ValDec4 = oEntity.AverageCost,
                    ValLog5 = oEntity.PriceUnq,
                    ValStrp = oEntity.UnitName.ToString(),
                    ValStrq = oEntity.DosageComp.ToString(),
                    ValStrr = oEntity.CostType,
                    ValDte0 = oEntity.UnitPCostDate,
                    ValDte1 = oEntity.UnitPriceDate,
                    Flag = oEntity.Flag.ToString()
                });
            }
        }
        #endregion

        #region GetPostSearch
        public override void GetPostSearch()
        {
            BrlDRO.brProductsInf oBrl = new BrlDRO.brProductsInf();
            try
            {
                EdlDRO.cmDroDocs objDoc = (EdlDRO.cmDroDocs)ucParent._oEntContext;
                int StockID = objDoc.StockID == 0 ? 1 : objDoc.StockID;
                int LaboratoryID = objDoc.LaboratoryID;
                SearchText = "";
                obj = (EdlDRO.Ventas.dgProdTenDetail)dgParent.Items[dgParent.SelectedIndex];
                List<EdlDRO.enProductInf> oEntities = new List<EdlDRO.enProductInf>();
                switch (objDoc.DocTyp)
                {
                    case "OC":
                    case "PC":
                        EdlDRO.Compras.cmDocPur objCom = (EdlDRO.Compras.cmDocPur)ucParent._oEntContext;
                        BrlDRO.Compras.brProducts oBrlCom = new BrlDRO.Compras.brProducts();
                        if (KeyPostSearch == Key.Multiply)
                            oEntities = oBrlCom.GetProductsInf(objCom.DocDate, objCom.SupplierID,
                                objCom.FacTypeID, objCom.FacItemID, objCom.DesTyp, objCom.DesID,
                                StockID, LaboratoryID, obj.DrugID, SearchText, Wpf256.bcApplication._UserLog);
                        else
                            oEntities = oBrlCom.GetProductsPdr(objCom.SupplierID,
                                objCom.FacTypeID, objCom.FacItemID, objCom.DesTyp, objCom.DesID,
                                StockID, LaboratoryID, obj.PDrugID, Wpf256.bcApplication._UserLog);
                        break;
                    case "LI":
                    case "PR":
                    case "PV":
                        bool PBase = false;
                        EdlDRO.Ventas.cmDocSal objSal = (EdlDRO.Ventas.cmDocSal)ucParent._oEntContext;
                        BrlDRO.Ventas.brProducts oBrlSal = new BrlDRO.Ventas.brProducts();
                        if (KeyPostSearch == Key.Multiply)
                            oEntities = oBrlSal.GetProductsInf(objDoc.DocTyp, objDoc.DocID, objSal.CustomerID,
                                objSal.FacTypeID, objSal.FacItemID, 
                                objSal.DesTyp, objSal.DesID, PBase, objSal.PerUtiSug,
                                StockID, LaboratoryID, obj.DrugID, SearchText, Wpf256.bcApplication._UserLog);
                        else
                            oEntities = oBrlSal.GetProductsPdr(objDoc.DocTyp, objDoc.DocID, objSal.CustomerID,
                                objSal.FacTypeID, objSal.FacItemID, 
                                objSal.DesTyp, objSal.DesID, PBase, objSal.PerUtiSug,
                                StockID, LaboratoryID, obj.PDrugID, Wpf256.bcApplication._UserLog);
                        break;
                }
                _oItems.Clear();
                AddItems(oEntities);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
            finally
            {
                oBrl = null;
            }
        }
        #endregion

        #region ValueChanged
        public override void ValueChanged()
        {
            this.contador = this.contador + 1;
            if (this.contador > 1)
            {
                int a = 1;
            }
            obj = (EdlDRO.Ventas.dgProdTenDetail)dgParent.Items[dgParent.SelectedIndex];
            obj.PriceUnit = objDoc.PriceUnit;
            if ((!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch))
            {
                #region Drugs
                obj.DrugID = (int)oEntity.IdInt;
                obj.DrugName = oEntity.ValStr1;
                #endregion
            }
            else
            {
                obj.ProductID = (int)oEntity.IdInt;
                obj.ProductName = oEntity.ValStr1;
                obj.Detail = oEntity.ValStr2;
                obj.LaboratoryName = oEntity.ValStr3;
                obj.DrugName = oEntity.ValStrh;
                obj.HTypeID = oEntity.ValInt6;
                obj.PriceType = oEntity.ValStr9;
                obj.CostType = oEntity.ValStrr;
                Execute(oEntity);
                obj.RaiseProperties();
                if (AlternativeSearch)
                    DisplayMemberPath = "ValStr1";
            }
            if (!(AlternativeSearch & cboPostSearch))
            {
                RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
                AlternativeSearch = false;
                SetDropDownList();
            }
            obj.UpdPrices();
        }
        #endregion

        #region RunProcess_DoWork
        private void Execute(Edl256.edComboBox oEntity)
        {
            RunProcess.RunWorkerAsync(oEntity);
        }
        public override void RunProcess_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            EdlDRO.cmDroDocs objDoc = (EdlDRO.cmDroDocs)ucParent._oEntContext;
            obj.PriceUnit = objDoc.PriceUnit;

            Edl256.edComboBox oEntity = (Edl256.edComboBox)e.Argument;

            #region Products
            obj.UnitName = oEntity.ValStrp;
            obj.Units = oEntity.ValInt7;
            obj.LaboratoryID = oEntity.ValInt3;
            obj.DrugID = oEntity.ValInt4;
            obj.DrugName = oEntity.ValStrh;
            obj.CTempID = oEntity.ValInt5;
            obj.CTempName = oEntity.ValStrk;
            obj.CTempNote = oEntity.ValStro;
            obj.Gtin = oEntity.ValStrl;
            obj.BarCode = oEntity.ValStrm;
            obj.Troquel = oEntity.ValStrn;
            obj.SNTInf = oEntity.ValLog0;
            obj.Serialized = oEntity.ValLog1;
            obj.Labelled = oEntity.ValLog2;
            obj.HTypeID = oEntity.ValInt6;
            obj.HTypeName = oEntity.ValStra;
            obj.Power = oEntity.ValStrb;
            obj.Certificate = oEntity.ValStrc;
            obj.DosageID = oEntity.ValInt8;
            obj.DosageName = oEntity.ValStrd;
            obj.DosageComp = oEntity.ValStrq;
            obj.DosageUnit = oEntity.ValStre;
            obj.MUnitID = oEntity.ValInt9;
            obj.MUnitName = oEntity.ValStrf;
            obj.CTypeID = oEntity.ValInta;
            obj.CTypeName = oEntity.ValStrg;
            obj.STypeID = oEntity.ValIntb;
            obj.STypeName = oEntity.ValStri;
            obj.UTypeID = oEntity.ValIntc;
            obj.UTypeName = oEntity.ValStrj;
            obj.TempLack = oEntity.ValLog3;
            obj.Fragile = oEntity.ValLog4;
            obj.PDrugID = oEntity.ValIntd;
            #endregion

            #region Stock
            obj.QtySRes = oEntity.ValInte;
            obj.QtySSeg = oEntity.ValIntf;
            obj.QtyDisp = oEntity.ValIntg;
            #endregion

            #region Precios
            obj.DecPrice = oEntity.ValInth;
            obj.UnitPrice = oEntity.ValDec0;
            obj.Disc1 = oEntity.ValDec1;
            obj.Disc2 = oEntity.ValDec2;
            obj.UnitPCost = oEntity.ValDec3;
            obj.PriceType = oEntity.ValStr9;
            obj.CostType = oEntity.ValStrr;
            obj.AverageCost = oEntity.ValDec4;
            obj.UnitPCostDate = oEntity.ValDte0;
            obj.UnitPriceDate = oEntity.ValDte1;    
            #endregion
        }
        #endregion
    }

    public class dgCboProductsPre : Wpf256.CustomControls.dgComboVar
    {
        private EdlDRO.dgProdPreDetail obj;

        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboProductsPre));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            if ((!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch))
            {
                #region Drugs
                dgParent.cboAlternativeSearch = cboAlternativeSecondSearch ? false : true;
                BrlDRO.AlfaBeta.brDrugs oBrl = new BrlDRO.AlfaBeta.brDrugs();
                try
                {
                    List<EdlDRO.AlfaBeta.enDrug> oEntities = oBrl.GetList(SearchText, SearchByID, Wpf256.bcApplication._UserLog);
                    var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).ToList();
                    foreach (EdlDRO.AlfaBeta.enDrug oEntity in SortedList)
                    {
                        _oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.DrugID,
                            Name = oEntity.Name.ToString(),
                            Active = oEntity.Active == oEntity.Active,
                            ValStr0 = Wpf256.BaseHelper.StrZero(oEntity.DrugID, 5),
                            ValStr1 = oEntity.Name.ToString(),
                        });
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
                }
                finally
                {
                    oBrl = null;
                }
                #endregion
            }
            else
            {
                #region Products
                dgParent.cboAlternativeSearch = cboAlternativeSecondSearch ? true : false;
                BrlDRO.brProductsInf oBrl = new BrlDRO.brProductsInf();
                try
                {
                    EdlDRO.cmDroDocs objDoc = (EdlDRO.cmDroDocs)ucParent._oEntContext;
                    int StockID = objDoc.StockID == 0 ? 1 : objDoc.StockID;
                    int LaboratoryID = objDoc.LaboratoryID;
                    int DrugID = 0;
                    List<EdlDRO.enProductInf> oEntities = new List<EdlDRO.enProductInf>();
                    switch (objDoc.DocTyp)
                    {
                        case "OC":
                        case "PC":
                            EdlDRO.Compras.cmDocPur objCom = (EdlDRO.Compras.cmDocPur)ucParent._oEntContext;
                            BrlDRO.Compras.brProducts oBrlCom = new BrlDRO.Compras.brProducts();
                            oEntities = oBrlCom.GetProductsInf(objCom.DocDate, objCom.SupplierID,
                                objCom.FacTypeID, objCom.FacItemID, objCom.DesTyp, objCom.DesID,
                                StockID, LaboratoryID, DrugID, SearchText, Wpf256.bcApplication._UserLog);
                            break;
                        case "LI":
                        case "PR":
                        case "PV":
                            bool PBase = false;
                            decimal PerUtiSug = 0;//objSal.PerUtiSug
                            EdlDRO.Ventas.cmDocSal objSal = (EdlDRO.Ventas.cmDocSal)ucParent._oEntContext;
                            BrlDRO.Ventas.brProducts oBrlSal = new BrlDRO.Ventas.brProducts();
                            oEntities = oBrlSal.GetProductsInf(objDoc.DocTyp, objDoc.DocID, objSal.CustomerID,
                                objSal.FacTypeID, objSal.FacItemID, objSal.DesTyp, objSal.DesID, 
                                PBase, PerUtiSug,
                                StockID, LaboratoryID, DrugID, SearchText, Wpf256.bcApplication._UserLog);
                            break;
                    }
                    AddItems(oEntities);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
                }
                finally
                {
                    oBrl = null;
                }
                #endregion
            }
        }
        #endregion

        #region AddItems
        private void AddItems(List<EdlDRO.enProductInf> oEntities)
        {
            var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).ToList();
            foreach (EdlDRO.enProductInf oEntity in SortedList)
            {
                _oItems.Add(new Edl256.edComboBox()
                {
                    IdInt = oEntity.ProductID,
                    IdStr = oEntity.ProductID.ToString(),
                    Name = oEntity.Name.ToString(),
                    Active = oEntity.Active,
                    ValStr0 = Wpf256.BaseHelper.StrZero(oEntity.ProductID, 5),
                    ValStr1 = oEntity.Name.ToString(),
                    ValStr2 = oEntity.Detail.ToString(),
                    ValStr3 = oEntity.LaboratoryName.ToString(),
                    ValStr4 = oEntity.HType.ToString(),
                    ValStr5 = Wpf256.BaseHelper.LSpace(oEntity.QtySRes.ToString("######"), 6),
                    ValStr6 = Wpf256.BaseHelper.LSpace(oEntity.QtySSeg.ToString("######"), 6),
                    ValStr7 = Wpf256.BaseHelper.LSpace(oEntity.QtyDisp.ToString("######"), 6),
                    ValStr8 = oEntity.DecPrice == 3 ? oEntity.Price.ToString("#,###,###.000;;#") : oEntity.Price.ToString("##,###,###.00;;#"),

                    ValInt3 = oEntity.LaboratoryID,
                    ValInt4 = oEntity.DrugID,
                    ValStrh = oEntity.DrugName.ToString(),
                    ValInt5 = oEntity.CTempID,
                    ValStrk = oEntity.CTempName.ToString(),
                    ValStro = oEntity.CTempNote.ToString(),
                    ValInt6 = oEntity.HTypeID,
                    ValStrl = oEntity.Gtin.ToString(),
                    ValStrm = oEntity.BarCode.ToString(),
                    ValStrn = oEntity.Troquel.ToString(),
                    ValLog0 = (bool)oEntity.SNTInf,
                    ValLog1 = (bool)oEntity.Serialized,
                    ValLog2 = (bool)oEntity.Labelled,
                    ValStra = oEntity.HTypeName.ToString(),
                    ValInt7 = oEntity.Units,
                    ValStrb = oEntity.Power.ToString(),
                    ValStrc = oEntity.Certificate.ToString(),
                    ValInt8 = oEntity.DosageID,
                    ValStrd = oEntity.DosageName.ToString(),
                    ValStre = oEntity.DosageUnit.ToString(),
                    ValInt9 = oEntity.MUnitID,
                    ValStrf = oEntity.MUnitName.ToString(),
                    ValInta = oEntity.CTypeID,
                    ValStrg = oEntity.CTypeName.ToString(),
                    ValIntb = oEntity.STypeID,
                    ValStri = oEntity.STypeName.ToString(),
                    ValIntc = oEntity.UTypeID,
                    ValStrj = oEntity.UTypeName.ToString(),
                    ValLog3 = oEntity.TempLack,
                    ValLog4 = oEntity.Fragile,
                    ValIntd = oEntity.PDrugID,
                    ValInte = oEntity.QtySRes,
                    ValIntf = oEntity.QtySSeg,
                    ValIntg = oEntity.QtyDisp,
                    ValStr9 = oEntity.PriceType,
                    ValInth = oEntity.DecPrice,
                    ValDec0 = oEntity.UnitPrice,
                    ValDec1 = oEntity.Disc1,
                    ValDec2 = oEntity.Disc2,
                    ValDec3 = oEntity.UnitPCost,
                    ValDec4 = oEntity.AverageCost,
                    ValLog5 = oEntity.PriceUnq,
                    ValStrp = oEntity.UnitName.ToString(),
                    ValStrq = oEntity.DosageComp.ToString(),
                    ValStrr = oEntity.CostType,
                    ValDte0 = oEntity.UnitPCostDate,
                    ValDte1 = oEntity.UnitPriceDate,
                    Flag = oEntity.Flag.ToString()
                });
            }
        }
        #endregion

        #region GetPostSearch
        public override void GetPostSearch()
        {
            BrlDRO.brProductsInf oBrl = new BrlDRO.brProductsInf();
            try
            {
                EdlDRO.cmDroDocs objDoc = (EdlDRO.cmDroDocs)ucParent._oEntContext;
                int StockID = objDoc.StockID == 0 ? 1 : objDoc.StockID;
                int LaboratoryID = objDoc.LaboratoryID;
                SearchText = "";
                obj = (EdlDRO.dgProdPreDetail)dgParent.Items[dgParent.SelectedIndex];
                List<EdlDRO.enProductInf> oEntities = new List<EdlDRO.enProductInf>();
                switch (objDoc.DocTyp)
                {
                    case "OC":
                    case "PC":
                        EdlDRO.Compras.cmDocPur objCom = (EdlDRO.Compras.cmDocPur)ucParent._oEntContext;
                        BrlDRO.Compras.brProducts oBrlCom = new BrlDRO.Compras.brProducts();
                        if (KeyPostSearch == Key.Multiply)
                            oEntities = oBrlCom.GetProductsInf(objCom.DocDate, objCom.SupplierID,
                                objCom.FacTypeID, objCom.FacItemID, objCom.DesTyp, objCom.DesID,
                                StockID, LaboratoryID, obj.DrugID, SearchText, Wpf256.bcApplication._UserLog);
                        else
                            oEntities = oBrlCom.GetProductsPdr(objCom.SupplierID,
                                objCom.FacTypeID, objCom.FacItemID, objCom.DesTyp, objCom.DesID,
                                StockID, LaboratoryID, obj.PDrugID, Wpf256.bcApplication._UserLog);
                        break;
                    case "LI":
                    case "PR":
                    case "PV":
                        bool PBase = false;
                        EdlDRO.Ventas.cmDocSal objSal = (EdlDRO.Ventas.cmDocSal)ucParent._oEntContext;
                        BrlDRO.Ventas.brProducts oBrlSal = new BrlDRO.Ventas.brProducts();
                        if (KeyPostSearch == Key.Multiply)
                            oEntities = oBrlSal.GetProductsInf(objDoc.DocTyp, objDoc.DocID, objSal.CustomerID,
                                objSal.FacTypeID, objSal.FacItemID, objSal.DesTyp, objSal.DesID, PBase, objSal.PerUtiSug,
                                StockID, LaboratoryID, obj.DrugID, SearchText, Wpf256.bcApplication._UserLog);
                        else
                            oEntities = oBrlSal.GetProductsPdr(objDoc.DocTyp, objDoc.DocID, objSal.CustomerID,
                                objSal.FacTypeID, objSal.FacItemID, objSal.DesTyp, objSal.DesID, PBase, objSal.PerUtiSug,
                                StockID, LaboratoryID, obj.PDrugID, Wpf256.bcApplication._UserLog);
                        break;
                }
                _oItems.Clear();
                AddItems(oEntities);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
            finally
            {
                oBrl = null;
            }
        }
        #endregion

        #region ValueChanged
        public override void ValueChanged()
        {
            this.contador = this.contador + 1;
            if (this.contador > 1)
            {
                int a = 1;
            }
            obj = (EdlDRO.dgProdPreDetail)dgParent.Items[dgParent.SelectedIndex];
            if ((!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch))
            {
                #region Drugs
                obj.DrugID = (int)oEntity.IdInt;
                obj.DrugName = oEntity.ValStr1;
                #endregion
            }
            else
            {
                obj.ProductID = (int)oEntity.IdInt;
                obj.ProductName = oEntity.ValStr1;
                obj.Detail = oEntity.ValStr2;
                obj.LaboratoryName = oEntity.ValStr3;
                obj.DrugName = oEntity.ValStrh;
                obj.HTypeID = oEntity.ValInt6;
                obj.PriceType = oEntity.ValStr9;
                obj.CostType = oEntity.ValStrr;
                Execute(oEntity);
                obj.RaiseProperties();
                if (AlternativeSearch)
                    DisplayMemberPath = "ValStr1";
            }
            if (!(AlternativeSearch & cboPostSearch))
            {
                RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
                AlternativeSearch = false;
                SetDropDownList();
            }
            obj.UpdTotUnid();
        }
        #endregion

        #region RunProcess_DoWork
        private void Execute(Edl256.edComboBox oEntity)
        {
            RunProcess.RunWorkerAsync(oEntity);
        }
        public override void RunProcess_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            EdlDRO.cmDroDocs objDoc = (EdlDRO.cmDroDocs)ucParent._oEntContext;
            obj.PriceUnit = objDoc.PriceUnit;

            Edl256.edComboBox oEntity = (Edl256.edComboBox)e.Argument;

            #region Products
            obj.UnitName = oEntity.ValStrp;
            obj.Units = oEntity.ValInt7;
            obj.LaboratoryID = oEntity.ValInt3;
            obj.DrugID = oEntity.ValInt4;
            obj.DrugName = oEntity.ValStrh;
            obj.CTempID = oEntity.ValInt5;
            obj.CTempName = oEntity.ValStrk;
            obj.CTempNote = oEntity.ValStro;
            obj.Gtin = oEntity.ValStrl;
            obj.BarCode = oEntity.ValStrm;
            obj.Troquel = oEntity.ValStrn;
            obj.SNTInf = oEntity.ValLog0;
            obj.Serialized = oEntity.ValLog1;
            obj.Labelled = oEntity.ValLog2;
            obj.HTypeID = oEntity.ValInt6;
            obj.HTypeName = oEntity.ValStra;
            obj.Power = oEntity.ValStrb;
            obj.Certificate = oEntity.ValStrc;
            obj.DosageID = oEntity.ValInt8;
            obj.DosageName = oEntity.ValStrd;
            obj.DosageComp = oEntity.ValStrq;
            obj.DosageUnit = oEntity.ValStre;
            obj.MUnitID = oEntity.ValInt9;
            obj.MUnitName = oEntity.ValStrf;
            obj.CTypeID = oEntity.ValInta;
            obj.CTypeName = oEntity.ValStrg;
            obj.STypeID = oEntity.ValIntb;
            obj.STypeName = oEntity.ValStri;
            obj.UTypeID = oEntity.ValIntc;
            obj.UTypeName = oEntity.ValStrj;
            obj.TempLack = oEntity.ValLog3;
            obj.Fragile = oEntity.ValLog4;
            obj.PDrugID = oEntity.ValIntd;
            #endregion

            #region Stock
            obj.QtySRes = oEntity.ValInte;
            obj.QtySSeg = oEntity.ValIntf;
            obj.QtyDisp = oEntity.ValIntg;
            #endregion

            #region Precios
            obj.DecPrice = oEntity.ValInth;
            obj.UnitPrice = oEntity.ValDec0;
            obj.Disc1 = oEntity.ValDec1;
            obj.Disc2 = oEntity.ValDec2;
            obj.UnitPCost = oEntity.ValDec3;
            obj.PriceType = oEntity.ValStr9;
            obj.CostType = oEntity.ValStrr;
            obj.AverageCost = oEntity.ValDec4;
            obj.UnitPCostDate = oEntity.ValDte0;
            obj.UnitPriceDate = oEntity.ValDte1;
            #endregion
        }
        #endregion
    }
    public class dgCboProductsDrg : Wpf256.CustomControls.dgComboMul
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboProductsDrg));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            BrlDRO.brProductsInf oBrl = new BrlDRO.brProductsInf();
            try
            {
                //this.contador = this.contador + 1;
                //if (this.contador > 1)
                //{
                //    int a = 1;
                //}
                EdlDRO.cmDroDocs objDoc = (EdlDRO.cmDroDocs)ucParent._oEntContext;
                int StockID = objDoc.StockID == 0 ? 1 : objDoc.StockID;
                EdlDRO.dgProdInfDetail obj = (EdlDRO.dgProdInfDetail)dgParent.Items[dgParent.SelectedIndex];
                List<EdlDRO.enProductInf> oEntities = new List<EdlDRO.enProductInf>();
                switch (objDoc.DocTyp)
                {
                    case "OC":
                    case "PC":
                        EdlDRO.Compras.cmDocPur objCom = (EdlDRO.Compras.cmDocPur)ucParent._oEntContext;
                        BrlDRO.Compras.brProducts oBrlCom = new BrlDRO.Compras.brProducts();
                        oEntities = oBrlCom.GetProductsDrg(objCom.SupplierID,
                            objCom.FacTypeID, objCom.FacItemID, objCom.DesTyp, objCom.DesID,
                            StockID, obj.DrugID, obj.Power, obj.MUnitID, obj.DosageID,
                            Wpf256.bcApplication._UserLog);
                        break;
                    case "LI":
                    case "PR":
                    case "PV":
                        bool PBase = false;
                        EdlDRO.Ventas.cmDocSal objSal = (EdlDRO.Ventas.cmDocSal)ucParent._oEntContext;
                        BrlDRO.Ventas.brProducts oBrlSal = new BrlDRO.Ventas.brProducts();
                        oEntities = oBrlSal.GetProductsDrg(objDoc.DocTyp, objDoc.DocID, objSal.CustomerID,
                            objSal.FacTypeID, objSal.FacItemID, objSal.DesTyp, objSal.DesID, 
                            PBase, objSal.PerUtiSug,
                            StockID, obj.DrugID, obj.Power, obj.MUnitID, obj.DosageID,
                            Wpf256.bcApplication._UserLog);
                        break;
                }
                AddItems(oEntities);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
            finally
            {
                oBrl = null;
            }
        }
        #endregion

        #region AddItems
        private void AddItems(List<EdlDRO.enProductInf> oEntities)
        {
            var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).ToList();
            foreach (EdlDRO.enProductInf oEntity in SortedList)
            {
                _oItems.Add(new Edl256.edComboBox()
                {
                    IdInt = oEntity.ProductID,
                    IdStr = oEntity.ProductID.ToString(),
                    Name = oEntity.Name.ToString(),
                    Active = oEntity.Active,
                    ValStr0 = Wpf256.BaseHelper.StrZero(oEntity.ProductID, 5),
                    ValStr1 = oEntity.Name.ToString(),
                    ValStr2 = oEntity.Detail.ToString(),
                    ValStr3 = oEntity.LaboratoryName.ToString(),
                    ValStr4 = oEntity.HType.ToString(),
                    ValStr5 = Wpf256.BaseHelper.LSpace(oEntity.QtySRes.ToString("######"), 6),
                    ValStr6 = Wpf256.BaseHelper.LSpace(oEntity.QtySSeg.ToString("######"), 6),
                    ValStr7 = Wpf256.BaseHelper.LSpace(oEntity.QtyDisp.ToString("######"), 6),
                    ValStr8 = oEntity.DecPrice == 3 ? oEntity.Price.ToString("#,###,###.000;;#") : oEntity.Price.ToString("##,###,###.00;;#"),


                    ValInt3 = oEntity.LaboratoryID,
                    ValInt4 = oEntity.DrugID,
                    ValStrh = oEntity.DrugName.ToString(),
                    ValInt5 = oEntity.CTempID,
                    ValStrk = oEntity.CTempName.ToString(),
                    ValStro = oEntity.CTempNote.ToString(),
                    ValInt6 = oEntity.HTypeID,
                    ValStrl = oEntity.Gtin.ToString(),
                    ValStrm = oEntity.BarCode.ToString(),
                    ValStrn = oEntity.Troquel.ToString(),
                    ValLog0 = (bool)oEntity.SNTInf,
                    ValLog1 = (bool)oEntity.Serialized,
                    ValLog2 = (bool)oEntity.Labelled,
                    ValStra = oEntity.HTypeName.ToString(),
                    ValInt7 = oEntity.Units,
                    ValStrb = oEntity.Power.ToString(),
                    ValStrc = oEntity.Certificate.ToString(),
                    ValInt8 = oEntity.DosageID,
                    ValStrd = oEntity.DosageName.ToString(),
                    ValStre = oEntity.DosageUnit.ToString(),
                    ValInt9 = oEntity.MUnitID,
                    ValStrf = oEntity.MUnitName.ToString(),
                    ValInta = oEntity.CTypeID,
                    ValStrg = oEntity.CTypeName.ToString(),
                    ValIntb = oEntity.STypeID,
                    ValStri = oEntity.STypeName.ToString(),
                    ValIntc = oEntity.UTypeID,
                    ValStrj = oEntity.UTypeName.ToString(),
                    ValLog3 = oEntity.TempLack,
                    ValLog4 = oEntity.Fragile,
                    ValIntd = oEntity.PDrugID,
                    ValInte = oEntity.QtySRes,
                    ValIntf = oEntity.QtySSeg,
                    ValIntg = oEntity.QtyDisp,
                    ValStr9 = oEntity.PriceType,
                    ValInth = oEntity.DecPrice,
                    ValDec0 = oEntity.UnitPrice,
                    ValDec1 = oEntity.Disc1,
                    ValDec2 = oEntity.Disc2,
                    ValDec3 = oEntity.UnitPCost,
                    ValLog5 = oEntity.PriceUnq,
                    ValStrp = oEntity.UnitName,
                    ValStrq = oEntity.DosageComp.ToString(),
                    ValStrr = oEntity.CostType,
                    ValDte0 = oEntity.UnitPCostDate,
                    ValDte1 = oEntity.UnitPriceDate,
                    Flag = oEntity.Flag.ToString()
                });
            }
        }
        #endregion

        #region ValueChanged
        public override void ValueChanged()
        {
            this.contador = this.contador + 1;
            //if (this.contador > 1)
            //{
            //    int a = 1;
            //}
            EdlDRO.Ventas.dgProdTenDetail obj = (EdlDRO.Ventas.dgProdTenDetail)dgParent.Items[dgParent.SelectedIndex];
            obj.ProductID = (int)oEntity.IdInt;
            obj.ProductName = oEntity.ValStr1;
            obj.Detail = oEntity.ValStr2;
            obj.LaboratoryName = oEntity.ValStr3;

            #region Products
            obj.UnitName = oEntity.ValStrp;
            obj.Units = oEntity.ValInt7;
            obj.LaboratoryID = oEntity.ValInt3;
            obj.DrugID = oEntity.ValInt4;
            obj.DrugName = oEntity.ValStrh;
            obj.CTempID = oEntity.ValInt5;
            obj.CTempName = oEntity.ValStrk;
            obj.CTempNote = oEntity.ValStro;
            obj.Gtin = oEntity.ValStrl;
            obj.BarCode = oEntity.ValStrm;
            obj.Troquel = oEntity.ValStrn;
            obj.SNTInf = oEntity.ValLog0;
            obj.Serialized = oEntity.ValLog1;
            obj.Labelled = oEntity.ValLog2;
            obj.HTypeID = oEntity.ValInt6;
            obj.HTypeName = oEntity.ValStra;
            obj.Power = oEntity.ValStrb;
            obj.Certificate = oEntity.ValStrc;
            obj.DosageID = oEntity.ValInt8;
            obj.DosageName = oEntity.ValStrd;
            obj.DosageComp = oEntity.ValStrq;
            obj.DosageUnit = oEntity.ValStre;
            obj.MUnitID = oEntity.ValInt9;
            obj.MUnitName = oEntity.ValStrf;
            obj.PriceUnq = oEntity.ValLog5;
            obj.CTypeID = oEntity.ValInta;
            obj.CTypeName = oEntity.ValStrg;
            obj.STypeID = oEntity.ValIntb;
            obj.STypeName = oEntity.ValStri;
            obj.UTypeID = oEntity.ValIntc;
            obj.UTypeName = oEntity.ValStrj;
            obj.TempLack = oEntity.ValLog3;
            obj.Fragile = oEntity.ValLog4;
            obj.PDrugID = oEntity.ValIntd;
            #endregion

            #region Stock
            obj.QtySRes = oEntity.ValInte;
            obj.QtySSeg = oEntity.ValIntf;
            obj.QtyDisp = oEntity.ValIntg;
            #endregion

            #region Precios
            obj.DecPrice = oEntity.ValInth;
            obj.UnitPrice = oEntity.ValDec0;
            obj.Disc1 = oEntity.ValDec1;
            obj.Disc2 = oEntity.ValDec2;
            obj.UnitPCost = oEntity.ValDec3;
            obj.PriceType = oEntity.ValStr9;
            obj.CostType = oEntity.ValStrr;
            obj.UnitPCostDate = oEntity.ValDte0;
            obj.UnitPriceDate = oEntity.ValDte1;
            #endregion
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion
    }
    public class dgCboProductDrug : Wpf256.CustomControls.dgComboMul
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboProductDrug));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            BrlDRO.AlfaBeta.brProductDrugs oBrl = new BrlDRO.AlfaBeta.brProductDrugs();
            try
            {
                EdlDRO.dgProdInfDetail obj = (EdlDRO.dgProdInfDetail)dgParent.Items[dgParent.SelectedIndex];
                List<EdlDRO.AlfaBeta.cmProductDrug> oEntities = oBrl.GetList(obj.DrugID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.PowerName).ThenBy(x => x.DosageName).ToList();
                foreach (EdlDRO.AlfaBeta.cmProductDrug oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.PDrugID,
                        Name = oEntity.PowerName.ToString(),
                        ValStr0 = oEntity.PowerName,
                        ValInt1 = oEntity.DosageID,
                        ValStr1 = oEntity.DosageName,
                        ValStr2 = oEntity.AMethName,
                        ValInt3 = oEntity.MUnitID,
                        ValStr3 = oEntity.MUnitName,
                        ValStr4 = oEntity.Power,
                        ValStr5 = oEntity.DosageComp,
                    });
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
            finally
            {
                oBrl = null;
            }
        }
        #endregion

        #region ValueChanged
        public override void ValueChanged()
        {
            try
            {
                EdlDRO.dgProdInfDetail obj = (EdlDRO.dgProdInfDetail)dgParent.Items[dgParent.SelectedIndex];
                obj.Power = oEntity.ValStr4;
                obj.DosageID = oEntity.ValInt1;
                obj.DosageName = oEntity.ValStr1;
                obj.MUnitID = oEntity.ValInt3;
                obj.MUnitName = oEntity.ValStr3;
                obj.DosageComp = oEntity.ValStr5;
                RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
            }
            catch { }
        }
        #endregion
    }

    public class dgCboProductFact : Wpf256.CustomControls.dgComboMul
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboProductFact));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            BrlDRO.brProducts oBrl = new BrlDRO.brProducts();
            try
            {
                int LaboratoryID = 0;
                int StockID = 0;
                int DrugID = 0;
                string DesTyp = "";
                int DesID = 0;
                List<EdlDRO.enProductInf> oEntities = new List<EdlDRO.enProductInf>();
                EdlDRO.Compras.cmDocInvoice objDoc = (EdlDRO.Compras.cmDocInvoice)ucParent._oEntContext;
                BrlDRO.Compras.brProducts oBrlDoc = new BrlDRO.Compras.brProducts();
                oEntities = oBrlDoc.GetProductsInf(objDoc.DocDate, objDoc.SupplierID,
                    objDoc.FacTypeID, objDoc.FacItemID, DesTyp, DesID,
                    StockID, LaboratoryID, DrugID, SearchText, Wpf256.bcApplication._UserLog);
                AddItems(oEntities);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
            finally
            {
                oBrl = null;
            }
        }
        #endregion

        #region AddItems
        private void AddItems(List<EdlDRO.enProductInf> oEntities)
        {
            var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).ToList();
            foreach (EdlDRO.enProductInf oEntity in SortedList)
            {
                _oItems.Add(new Edl256.edComboBox()
                {
                    IdInt = oEntity.ProductID,
                    IdStr = oEntity.ProductID.ToString(),
                    Name = oEntity.Name.ToString(),
                    Active = oEntity.Active,
                    ValStr0 = Wpf256.BaseHelper.StrZero(oEntity.ProductID, 5),
                    ValStr1 = oEntity.Name.ToString(),
                    ValStr2 = oEntity.Detail.ToString(),
                    ValStr3 = oEntity.LaboratoryName.ToString(),
                    ValStr4 = oEntity.HType.ToString(),
                    ValStr5 = Wpf256.BaseHelper.LSpace(oEntity.QtySRes.ToString("######"), 6),
                    ValStr6 = Wpf256.BaseHelper.LSpace(oEntity.QtySSeg.ToString("######"), 6),
                    ValStr7 = Wpf256.BaseHelper.LSpace(oEntity.QtyDisp.ToString("######"), 6),
                    ValStr8 = oEntity.DecPrice == 3 ? oEntity.Price.ToString("#,###,###.000;;#") : oEntity.Price.ToString("##,###,###.00;;#"),

                    ValInt3 = oEntity.LaboratoryID,
                    ValInt4 = oEntity.DrugID,
                    ValStrh = oEntity.DrugName.ToString(),
                    ValInt5 = oEntity.CTempID,
                    ValStrk = oEntity.CTempName.ToString(),
                    ValStro = oEntity.CTempNote.ToString(),
                    ValInt6 = oEntity.HTypeID,
                    ValStrl = oEntity.Gtin.ToString(),
                    ValStrm = oEntity.BarCode.ToString(),
                    ValStrn = oEntity.Troquel.ToString(),
                    ValLog0 = (bool)oEntity.SNTInf,
                    ValLog1 = (bool)oEntity.Serialized,
                    ValLog2 = (bool)oEntity.Labelled,
                    ValStra = oEntity.HTypeName.ToString(),
                    ValInt7 = oEntity.Units,
                    ValStrb = oEntity.Power.ToString(),
                    ValStrc = oEntity.Certificate.ToString(),
                    ValInt8 = oEntity.DosageID,
                    ValStrd = oEntity.DosageName.ToString(),
                    ValStre = oEntity.DosageUnit.ToString(),
                    ValInt9 = oEntity.MUnitID,
                    ValStrf = oEntity.MUnitName.ToString(),
                    ValInta = oEntity.CTypeID,
                    ValStrg = oEntity.CTypeName.ToString(),
                    ValIntb = oEntity.STypeID,
                    ValStri = oEntity.STypeName.ToString(),
                    ValIntc = oEntity.UTypeID,
                    ValStrj = oEntity.UTypeName.ToString(),
                    ValLog3 = oEntity.TempLack,
                    ValLog4 = oEntity.Fragile,
                    ValIntd = oEntity.PDrugID,
                    ValInte = oEntity.QtySRes,
                    ValIntf = oEntity.QtySSeg,
                    ValIntg = oEntity.QtyDisp,
                    ValStr9 = oEntity.PriceType,
                    ValInth = oEntity.DecPrice,
                    ValDec0 = oEntity.UnitPrice,
                    ValDec1 = oEntity.Disc1,
                    ValDec2 = oEntity.Disc2,
                    ValDec3 = oEntity.UnitPCost,
                    ValDec4 = oEntity.AverageCost,
                    ValLog5 = oEntity.PriceUnq,
                    ValStrp = oEntity.UnitName.ToString(),
                    ValStrq = oEntity.DosageComp.ToString(),
                    ValStrr = oEntity.CostType,
                    ValDte0 = oEntity.UnitPCostDate,
                    ValDte1 = oEntity.UnitPriceDate,
                    Flag = oEntity.Flag.ToString()
                });
            }
        }
        #endregion

        #region ValueChanged
        public override void ValueChanged()
        {
            if (dgParent.SelectedIndex > -1)
            {
                this.contador = this.contador + 1;
                if (this.contador > 1)
                {
                    int a = 1;
                }
                EdlDRO.Compras.dgInvoiceDetail obj = (EdlDRO.Compras.dgInvoiceDetail)dgParent.Items[dgParent.SelectedIndex];
                obj.ProductName = oEntity.ValStr1;
                // mostraba el titulo presentacion y despues detail
                obj.Detail = oEntity.ValStrh;
                obj.HTypeID = oEntity.ValInt3;
                obj.LaboratoryID = oEntity.ValInt4;
                obj.LaboratoryName = oEntity.ValStr8;
                obj.DrugID = oEntity.ValInt5;
                obj.DrugName = oEntity.ValStr9;
                obj.CTempID = oEntity.ValInt6;
                obj.CTempName = oEntity.ValStra;
                obj.CTempNote = oEntity.ValStrb;
                obj.Gtin = oEntity.ValStrc;
                obj.BarCode = oEntity.ValStrd;
                obj.Troquel = oEntity.ValStre;
                obj.SNTInf = oEntity.ValLog0;
                obj.Serialized = oEntity.ValLog1;
                obj.Labelled = oEntity.ValLog2;
                #region Precios
                obj.DecPrice = oEntity.ValInth;
                obj.UnitPrice = oEntity.ValDec0;
                obj.Disc1 = oEntity.ValDec1;
                obj.Disc2 = oEntity.ValDec2;
                obj.UnitPCost = oEntity.ValDec3;
                obj.AverageCost = oEntity.ValDec4;
                obj.PriceType = oEntity.ValStr9;
                obj.CostType = oEntity.ValStrr;
                obj.UnitPCostDate = oEntity.ValDte0;
                obj.UnitPriceDate = oEntity.ValDte1;
                #endregion
                RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
            }
        }
        #endregion
    }
}
