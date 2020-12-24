using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace AppDRO
{
    public class dgCboSTenderDrugProducts : Wpf256.CustomControls.dgComboVar
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboSTenderDrugProducts));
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
                    var SortedList = oEntities.OrderBy(x => x.Name).ToList();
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
                    int StockID = 0;
                    int LaboratoryID = 0;
                    int DrugID = 0;
                    List<EdlDRO.enProductInf> oEntities = oBrl.GetList(StockID, LaboratoryID, DrugID, SearchText, Wpf256.bcApplication._UserLog);
                    var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                    foreach (EdlDRO.enProductInf oEntity in SortedList)
                    {
                        _oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.ProductID,
                            IdStr = Wpf256.BaseHelper.StrZero(oEntity.ProductID, 5),
                            Name = oEntity.Name.ToString(),
                            Active = oEntity.Active,
                            ValInt0 = oEntity.Units,
                            ValStr0 = oEntity.DrugName.ToString(),
                            ValStr2 = Wpf256.BaseHelper.StrZero(oEntity.ProductID, 5),
                            ValStr3 = oEntity.Name.ToString(),
                            ValStr4 = oEntity.Detail.ToString(),
                            //ValStr5 = oEntity.SaleType,
                            ValStr6 = oEntity.LaboratoryName.ToString(),
                            ValInt6 = oEntity.LaboratoryID,
                            ValInt1 = oEntity.DrugID,
                            ValStr1 = oEntity.DrugName.ToString(),
                            ValInt7 = oEntity.DosageID,
                            ValStr7 = oEntity.DosageName,
                            ValInt8 = oEntity.MUnitID,
                            ValStr8 = oEntity.MUnitName,
                            ValInt9 = oEntity.CTempID,
                            ValStr9 = oEntity.CTempName,
                            ValInta = oEntity.CTypeID,
                            ValStra = oEntity.CTypeName,
                            ValIntb = oEntity.STypeID,
                            ValStrb = oEntity.STypeName,
                            ValIntc = oEntity.UTypeID,
                            ValStrc = oEntity.UTypeName,
                            ValStrd = oEntity.Gtin,
                            ValStre = oEntity.BarCode,
                            ValStrf = oEntity.Troquel,
                            ValStrg = oEntity.Certificate,
                            ValStrh = oEntity.CTempNote,
                            ValStri = oEntity.Power,
                            ValStrj = oEntity.DosageUnit,
                            ValLog0 = (bool)oEntity.SNTInf,
                            ValLog1 = (bool)oEntity.Serialized,
                            ValLog2 = (bool)oEntity.Labelled,
                            ValLog3 = (bool)oEntity.TempLack,
                            ValLog4 = (bool)oEntity.Fragile,
                            ValInt5 = oEntity.PDrugID,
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
        }
        #endregion

        #region GetPostSearch
        public override void GetPostSearch()
        {
            BrlDRO.Ventas.brProducts oBrl = new BrlDRO.Ventas.brProducts();
            try
            {
                EdlDRO.Ventas.cmDocTender ent = (EdlDRO.Ventas.cmDocTender)ucParent._oEntContext;
                EdlDRO.Ventas.dgTenderDetail obj = (EdlDRO.Ventas.dgTenderDetail)dgParent.Items[dgParent.SelectedIndex];
                List<EdlDRO.cmProduct> oEntities = oBrl.GetProdsDrg(ent.CustomerID, ent.FacTypeID, ent.DesID,
                    obj.DrugID, obj.Power, obj.MUnitID, obj.DosageID, obj.LaboratoryID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                _oItems.Clear();
                foreach (EdlDRO.cmProduct oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.ProductID,
                        IdStr = Wpf256.BaseHelper.StrZero(oEntity.ProductID, 5),
                        Name = oEntity.Name.ToString(),
                        Active = oEntity.Active,
                        ValInt0 = oEntity.Units,
                        ValStr1 = oEntity.DrugName.ToString(),
                        ValStr2 = Wpf256.BaseHelper.StrZero(oEntity.ProductID, 5),
                        ValStr3 = oEntity.Name.ToString(),
                        ValStr4 = oEntity.Detail.ToString(),
                        ValStr5 = oEntity.SaleType,
                        ValStr6 = oEntity.LaboratoryName.ToString(),
                        ValInt6 = oEntity.LaboratoryID,
                        ValInt1 = oEntity.DrugID,
                        ValInt7 = oEntity.DosageID,
                        ValStr7 = oEntity.DosageName,
                        ValInt8 = oEntity.MUnitID,
                        ValStr8 = oEntity.MUnitName,
                        ValInt9 = oEntity.CTempID,
                        ValStr9 = oEntity.CTempName,
                        ValInta = oEntity.CTypeID,
                        ValStra = oEntity.CTypeName,
                        ValIntb = oEntity.STypeID,
                        ValStrb = oEntity.STypeName,
                        ValIntc = oEntity.UTypeID,
                        ValStrc = oEntity.UTypeName,
                        ValStrd = oEntity.Gtin,
                        ValStre = oEntity.BarCode,
                        ValStrf = oEntity.Troquel,
                        ValStrg = oEntity.Certificate,
                        ValStrh = oEntity.CTempNote,
                        ValStri = oEntity.Power,
                        ValStrj = oEntity.DosageUnit,
                        ValLog0 = (bool)oEntity.SNTInf,
                        ValLog1 = (bool)oEntity.Serialized,
                        ValLog2 = (bool)oEntity.Labelled,
                        ValLog3 = (bool)oEntity.TempLack,
                        ValLog4 = (bool)oEntity.Fragile,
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
            EdlDRO.dgProdInfDetail obj = (EdlDRO.dgProdInfDetail)dgParent.Items[dgParent.SelectedIndex];
            if ((!AlternativeSearch & cboAlternativeSecondSearch) || (AlternativeSearch & !cboAlternativeSecondSearch))
            {
                #region Drugs
                obj.DrugID = (int)oEntity.IdInt;
                obj.DrugName = oEntity.ValStr1;
                #endregion
            }
            else
            {
                #region Products
                obj.ProductID = (int)oEntity.IdInt;
                obj.ProductName = oEntity.ValStr3;
                obj.Detail = oEntity.ValStr4;
                obj.Units = oEntity.ValInt0;
                obj.UTypeID = oEntity.ValIntc;
                obj.UTypeName = oEntity.ValStrc;
                //obj.SaleType = oEntity.ValStr5;
                obj.LaboratoryID = oEntity.ValInt6;
                obj.LaboratoryName = oEntity.ValStr6;
                obj.DrugID = oEntity.ValInt1;
                obj.DrugName = oEntity.ValStr1;
                obj.DosageID = oEntity.ValInt7;
                obj.DosageName = oEntity.ValStr7;
                obj.MUnitID = oEntity.ValInt8;
                obj.MUnitName = oEntity.ValStr8;
                obj.CTempID = oEntity.ValInt9;
                obj.CTempName = oEntity.ValStr9;
                obj.CTempNote = oEntity.ValStrh;
                obj.CTypeID = oEntity.ValInta;
                obj.CTypeName = oEntity.ValStra;
                obj.STypeID = oEntity.ValIntb;
                obj.STypeName = oEntity.ValStrb;
                obj.Gtin = oEntity.ValStrd;
                obj.BarCode = oEntity.ValStre;
                obj.Troquel = oEntity.ValStrf;
                obj.Certificate = oEntity.ValStrg;
                obj.Power = oEntity.ValStri;
                obj.DosageUnit = oEntity.ValStrj;
                obj.SNTInf = oEntity.ValLog0;
                obj.Serialized = oEntity.ValLog1;
                obj.Labelled = oEntity.ValLog2;
                obj.TempLack = oEntity.ValLog3;
                obj.Fragile = oEntity.ValLog4;
                obj.PDrugID = oEntity.ValInt5;

                obj.BasePrice = (Decimal)512.80;
                obj.Disc1 = (Decimal)20.30;
                obj.Disc2 = (Decimal)10.00;
                #endregion
                if (AlternativeSearch)
                    DisplayMemberPath = "ValStr1";
            }
            if (!(AlternativeSearch & cboPostSearch))
            {
                RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
                AlternativeSearch = false;
                SetDropDownList();
            }
        }
        #endregion
    }
    public class dgCboSTenderProductDrug : Wpf256.CustomControls.dgComboMul
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboSTenderProductDrug));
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
                //EdlDRO.Ventas.dgTenderDetail obj = (EdlDRO.Ventas.dgTenderDetail)dgParent.Items[dgParent.SelectedIndex];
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
                        ValStr4 = oEntity.Power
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
            //EdlDRO.Ventas.dgTenderDetail obj = (EdlDRO.Ventas.dgTenderDetail)dgParent.Items[dgParent.SelectedIndex];
            try
            {
                EdlDRO.dgProdInfDetail obj = (EdlDRO.dgProdInfDetail)dgParent.Items[dgParent.SelectedIndex];
                obj.Power = oEntity.ValStr4;
                obj.DosageID = oEntity.ValInt1;
                obj.DosageName = oEntity.ValStr1;
                obj.MUnitID = oEntity.ValInt3;
                obj.MUnitName = oEntity.ValStr3;
                RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
            }
            catch { }
        }
        #endregion
    }

    public class dgCboSTenderProductsDrg : Wpf256.CustomControls.dgComboMul
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboSTenderProductsDrg));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            BrlDRO.Ventas.brProducts oBrl = new BrlDRO.Ventas.brProducts();
            try
            {
                //this.contador = this.contador + 1;
                //if (this.contador > 1)
                //{
                //    int a = 1;
                //}
                EdlDRO.Ventas.cmDocTender ent = (EdlDRO.Ventas.cmDocTender)ucParent._oEntContext;
                EdlDRO.Ventas.dgTenderDetail obj = (EdlDRO.Ventas.dgTenderDetail)dgParent.Items[dgParent.SelectedIndex];
                List<EdlDRO.cmProduct> oEntities = oBrl.GetProdsDrg(ent.CustomerID, ent.FacTypeID, ent.DesID,
                    obj.DrugID, obj.Power, obj.MUnitID, obj.DosageID, obj.LaboratoryID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                foreach (EdlDRO.cmProduct oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.ProductID,
                        IdStr = oEntity.ProductID.ToString(),
                        Name = oEntity.Name.ToString().Trim() + " " + oEntity.Detail.ToString(),
                        Active = oEntity.Active,
                        ValStr0 = oEntity.ProductID.ToString(),
                        ValStr1 = oEntity.Name.ToString(),
                        ValStr2 = oEntity.Detail.ToString(),
                        ValStrh = oEntity.Detail,
                        ValInt0 = oEntity.Units,
                        ValInt3 = oEntity.HTypeID,
                        ValStr3 = oEntity.SaleType.ToString(),
                        ValInt4 = oEntity.LaboratoryID,
                        ValStr4 = oEntity.LaboratoryName.ToString(),
                        ValInt7 = oEntity.CTempID,
                        ValStr7 = oEntity.CTempName,
                        ValStrf = oEntity.CTempNote,
                        ValInt8 = oEntity.CTypeID,
                        ValStr8 = oEntity.CTypeName,
                        ValInt9 = oEntity.STypeID,
                        ValStr9 = oEntity.STypeName,
                        ValStra = oEntity.Gtin,
                        ValStrb = oEntity.BarCode,
                        ValStrc = oEntity.Troquel,
                        ValStrd = oEntity.Certificate,
                        ValInt2 = oEntity.UTypeID,
                        ValStrg = oEntity.UTypeName,
                        ValLog0 = (bool)oEntity.SNTInf,
                        ValLog1 = (bool)oEntity.Serialized,
                        ValLog2 = (bool)oEntity.Labelled,
                        ValLog3 = (bool)oEntity.TempLack,
                        ValLog4 = (bool)oEntity.Fragile,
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
            this.contador = this.contador + 1;
            //if (this.contador > 1)
            //{
            //    int a = 1;
            //}
            EdlDRO.Ventas.dgTenderDetail obj = (EdlDRO.Ventas.dgTenderDetail)dgParent.Items[dgParent.SelectedIndex];
            obj.ProductName = oEntity.ValStr1;
            obj.Detail = oEntity.ValStrh;
            obj.Units = oEntity.ValInt0;
            obj.UTypeID = oEntity.ValInt2;
            obj.UTypeName = oEntity.ValStrg;
            obj.HTypeID = oEntity.ValInt3;
            obj.LaboratoryID = oEntity.ValInt4;
            obj.LaboratoryName = oEntity.ValStr4;
            obj.CTempID = oEntity.ValInt7;
            obj.CTempName = oEntity.ValStr7;
            obj.CTempNote = oEntity.ValStrf;
            obj.CTypeID = oEntity.ValInt8;
            obj.CTypeName = oEntity.ValStr8;
            obj.STypeID = oEntity.ValInt9;
            obj.STypeName = oEntity.ValStr9;
            obj.Gtin = oEntity.ValStra;
            obj.BarCode = oEntity.ValStrb;
            obj.Troquel = oEntity.ValStrc;
            obj.Certificate = oEntity.ValStrd;
            obj.SNTInf = oEntity.ValLog0;
            obj.Serialized = oEntity.ValLog1;
            obj.Labelled = oEntity.ValLog2;
            obj.TempLack = oEntity.ValLog3;
            obj.Fragile = oEntity.ValLog4;

            obj.BasePCost = (Decimal)328.40;
            obj.BasePrice = (Decimal)512.80;
            obj.Disc1 = (Decimal)20.30;
            obj.Disc2 = (Decimal)10.00;
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion
    }

}
