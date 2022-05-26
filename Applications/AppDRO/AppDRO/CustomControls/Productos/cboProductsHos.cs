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
                        ValInt5 = oEntity.CTempID,
                        ValStr5 = oEntity.CTempName.ToString(),
                        ValStr6 = oEntity.CTempNote.ToString(),
                        ValInt6 = oEntity.HTypeID,
                        ValStr7 = oEntity.Gtin.ToString(),
                        ValStr8 = oEntity.BarCode.ToString(),
                        ValStr9 = oEntity.Troquel.ToString(),
                        ValInt7 = oEntity.Units,
                        ValLog0 = (bool)oEntity.SNTInf,
                        ValLog1 = (bool)oEntity.Serialized,
                        ValLog2 = (bool)oEntity.Labelled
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
            // mostraba el titulo presentacion y despues detail
            obj.Detail = oEntity.ValStrh;
            obj.LaboratoryID = oEntity.ValInt3;
            obj.LaboratoryName = oEntity.ValStr3;
            obj.DrugID = oEntity.ValInt4;
            obj.DrugName = oEntity.ValStr4;
            obj.CTempID = oEntity.ValInt5;
            obj.CTempName = oEntity.ValStr5;
            obj.CTempNote = oEntity.ValStr6;
            obj.HTypeID = oEntity.ValInt6;
            obj.Gtin = oEntity.ValStr7;
            obj.BarCode = oEntity.ValStr8;
            obj.Troquel = oEntity.ValStr9;
            obj.Units = oEntity.ValInt7;
        }
        #endregion
    }
}
