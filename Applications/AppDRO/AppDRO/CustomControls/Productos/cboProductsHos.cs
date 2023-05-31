using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppDRO
{
    public class dgCboProductsFox : Wpf256.CustomControls.dgComboMul
    {
        #region GetList
        public override void GetList()
        {
            BrlDRO.brRegProductsHosp oBrl = new BrlDRO.brRegProductsHosp();
            try
            {
                int LaboratoryID = 0;
                int DrugID = 0;
                if (dgParent.SelectedIndex > -1)
                {
                    EdlDRO.dgProductHosp obj = (EdlDRO.dgProductHosp)dgParent.Items[dgParent.SelectedIndex];
                    EdlDRO.cmRegProductsHosp ent = (EdlDRO.cmRegProductsHosp)ucParent._oEntContext;
                    LaboratoryID = ent.FilterLab ? obj.LabCliID : 0;
                    DrugID = ent.FilterDro ? obj.DrugCliID : 0;
                }
                List<EdlDRO.enProduct> oEntities = oBrl.GetProductsFox(LaboratoryID, DrugID,
                    SearchText, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).ThenBy(x => x.Detail).ToList();
                foreach (EdlDRO.enProduct oEntity in SortedList)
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
                        ValStrh = oEntity.Detail,
                        ValInt3 = oEntity.LaboratoryID,
                        ValStr3 = oEntity.LaboratoryName.ToString(),
                        ValInt4 = oEntity.DrugID,
                        ValStr4 = oEntity.DrugName.ToString(),
                        ValStr7 = oEntity.Gtin.ToString(),
                        ValStr8 = oEntity.BarCode.ToString(),
                        ValStr9 = oEntity.Troquel.ToString(),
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
            EdlDRO.dgProductHosp obj = (EdlDRO.dgProductHosp)dgParent.Items[dgParent.SelectedIndex];
            obj.ProdFoxID = (int)oEntity.IdInt;
            obj.ProdFoxDesc = oEntity.ValStr1.Trim() + " " + oEntity.ValStrh;
        }
        #endregion
    }

    public class dgCboProductsHos : Wpf256.CustomControls.dgComboMul
    {
        #region GetList
        public override void GetList()
        {
            BrlDRO.brRegProductsHosp oBrl = new BrlDRO.brRegProductsHosp();
            try
            {
                int LaboratoryID = 0;
                int DrugID = 0;
                if (dgParent.SelectedIndex > -1)
                {
                    EdlDRO.dgProductHosp obj = (EdlDRO.dgProductHosp)dgParent.Items[dgParent.SelectedIndex];
                    EdlDRO.cmRegProductsHosp ent = (EdlDRO.cmRegProductsHosp)ucParent._oEntContext;
                    LaboratoryID = ent.FilterLab ? obj.LabCliID : 0;
                    DrugID = ent.FilterDro ? obj.DrugCliID : 0;
                }
                List<EdlDRO.enProduct> oEntities = oBrl.GetProductsHos(LaboratoryID, DrugID,
                    SearchText, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.LaboratoryName).ThenByDescending(x => x.Active).ThenBy(x => x.Name).ThenBy(x => x.Detail).ToList();
                foreach (EdlDRO.enProduct oEntity in SortedList)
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
                        ValStrh = oEntity.Detail,
                        ValInt3 = oEntity.HTypeID,
                        ValStr3 = oEntity.HType.ToString(),
                        ValStr4 = oEntity.CTempLet.ToString(),
                        ValStr5 = oEntity.LaboratoryName.ToString(),
                        ValStr6 = oEntity.BarCode.ToString(),
                        ValStr7 = Edl256.Helper.ConvertToDD_MM_YY(oEntity.AlfDate),
                        ValStr8 = Edl256.Helper.ConvertToDD_MM_YY(oEntity.CreDate),
                        ValStr9 = oEntity.CreUser,
                        ValStra = oEntity.QtyDisp == 0 ? "" : oEntity.QtyDisp.ToString(),
                        ValStrb = Edl256.Helper.ConvertToDD_MM_YY(oEntity.IngDate),
                        ValStrc = Wpf256.BaseHelper.StrZero(oEntity.IngID, 5, true),
                        ValStrd = oEntity.Remito,
                        ValStre = oEntity.Factura,
                        ValDte1 = oEntity.IngDate,
                        ValInt9 = oEntity.QtyDisp,
                        ValInt4 = oEntity.LaboratoryID,
                        ValInt5 = oEntity.DrugID,
                        ValStri = oEntity.DrugName.ToString(),
                        ValInt6 = oEntity.CTempID,
                        ValStrf = oEntity.CTempName.ToString(),
                        ValStrg = oEntity.CTempNote.ToString(),
                        ValStrj = oEntity.Gtin.ToString(),
                        ValStrk = oEntity.Troquel.ToString(),
                        ValLog0 = (bool)oEntity.SNTInf,
                        ValLog1 = (bool)oEntity.Serialized,
                        ValLog2 = (bool)oEntity.Labelled,
                        ValLog3 = (bool)oEntity.Discontinued,
                        ValInt7 = oEntity.Units,
                        ValInt8 = oEntity.IngID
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
            EdlDRO.dgProductHosp obj = (EdlDRO.dgProductHosp)dgParent.Items[dgParent.SelectedIndex];
            obj.ProductName = oEntity.ValStr1;
            obj.Detail = oEntity.ValStrh;
            obj.HTypeID = oEntity.ValInt3;
            obj.LaboratoryID = oEntity.ValInt4;
            obj.LaboratoryName = oEntity.ValStr5;
            obj.DrugID = oEntity.ValInt5;
            obj.DrugName = oEntity.ValStri;
            obj.CTempID = oEntity.ValInt6;
            obj.CTempName = oEntity.ValStrf;
            obj.CTempNote = oEntity.ValStrg;
            obj.Gtin = oEntity.ValStrj;
            obj.BarCode = oEntity.ValStr6;
            obj.Troquel = oEntity.ValStrk;
            obj.SNTInf = oEntity.ValLog0;
            obj.Serialized = oEntity.ValLog1;
            obj.Labelled = oEntity.ValLog2;
            obj.Discontinued = oEntity.ValLog3;
            obj.Units = oEntity.ValInt7;
            obj.QtyDisp = oEntity.ValInt9;
            obj.IngDate = oEntity.ValDte1;
            obj.IngID = oEntity.ValInt8;
            obj.Remito = oEntity.ValStrd;
            obj.Factura = oEntity.ValStre;
        }
        #endregion
    }

    public class dgCboProductsNue : Wpf256.CustomControls.dgComboMul
    {
        #region GetList
        public override void GetList()
        {
            BrlDRO.brRegProductsHosp oBrl = new BrlDRO.brRegProductsHosp();
            try
            {
                int LaboratoryID = 0;
                int DrugID = 0;
                if (dgParent.SelectedIndex > -1)
                {
                    EdlDRO.dgProductHosp obj = (EdlDRO.dgProductHosp)dgParent.Items[dgParent.SelectedIndex];
                    EdlDRO.cmRegProductsHosp ent = (EdlDRO.cmRegProductsHosp)ucParent._oEntContext;
                    LaboratoryID = ent.FilterLab ? obj.LabCliID : 0;
                    DrugID = ent.FilterDro ? obj.DrugCliID : 0;
                }
                List<EdlDRO.enProduct> oEntities = oBrl.GetProductsNue(LaboratoryID, DrugID,
                    SearchText, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).ThenBy(x => x.Detail).ToList();
                foreach (EdlDRO.enProduct oEntity in SortedList)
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
                        ValStrh = oEntity.Detail,
                        ValInt3 = oEntity.HTypeID,
                        ValStr3 = oEntity.HType.ToString(),
                        ValStr4 = oEntity.CTempLet.ToString(),
                        ValStr5 = oEntity.LaboratoryName.ToString(),
                        ValStr6 = oEntity.BarCode.ToString(),
                        ValStr7 = Edl256.Helper.ConvertToDD_MM_YY(oEntity.AlfDate),
                        ValStr8 = Edl256.Helper.ConvertToDD_MM_YY(oEntity.CreDate),
                        ValStr9 = oEntity.CreUser,
                        ValInt4 = oEntity.LaboratoryID,
                        ValInt5 = oEntity.DrugID,
                        ValStrd = oEntity.DrugName.ToString(),
                        ValInt6 = oEntity.CTempID,
                        ValStra = oEntity.CTempName.ToString(),
                        ValStrb = oEntity.CTempNote.ToString(),
                        ValStrc = oEntity.Gtin.ToString(),
                        ValStre = oEntity.Troquel.ToString(),
                        ValLog0 = (bool)oEntity.SNTInf,
                        ValLog1 = (bool)oEntity.Serialized,
                        ValLog2 = (bool)oEntity.Labelled,
                        ValLog3 = (bool)oEntity.Discontinued,
                        ValInt7 = oEntity.Units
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
            EdlDRO.dgProductDetail obj = (EdlDRO.dgProductDetail)dgParent.Items[dgParent.SelectedIndex];
            obj.ProductName = oEntity.ValStr1;
            obj.Detail = oEntity.ValStrh;
            obj.HTypeID = oEntity.ValInt3;
            obj.LaboratoryID = oEntity.ValInt4;
            obj.LaboratoryName = oEntity.ValStr5;
            obj.DrugID = oEntity.ValInt5;
            obj.DrugName = oEntity.ValStrd;
            obj.CTempID = oEntity.ValInt6;
            obj.CTempName = oEntity.ValStra;
            obj.CTempNote = oEntity.ValStrb;
            obj.Gtin = oEntity.ValStrc;
            obj.BarCode = oEntity.ValStr6;
            obj.Troquel = oEntity.ValStre;
            obj.SNTInf = oEntity.ValLog0;
            obj.Serialized = oEntity.ValLog1;
            obj.Labelled = oEntity.ValLog2;
            obj.Discontinued = oEntity.ValLog3;
            obj.Units = oEntity.ValInt7;
        }
        #endregion
    }
}
