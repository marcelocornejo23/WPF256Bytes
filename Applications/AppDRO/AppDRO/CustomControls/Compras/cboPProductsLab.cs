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
    public class dgCboPriceProdLab : Wpf256.CustomControls.dgComboMul
    {
        #region SetValueDisplayPath
        public override void SetValueDisplayPath()
        {
            SelectedValuePath = "IdInt";
            DisplayMemberPath = "ValStr9";
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            //Trae Productos que tambien esten deshabilitados
            BrlDRO.Compras.brPLabPricesProd oBrl = new BrlDRO.Compras.brPLabPricesProd();
            try
            {
                EdlDRO.Compras.cmDocPLabPricesList ent = (EdlDRO.Compras.cmDocPLabPricesList)ucParent._oEntContext;
                int LaboratoryID = Edl256.Helper.ConvertToBool(ent.LabFilter) ? ent.LaboratoryID : 0;
                List<EdlDRO.enProduct> oEntities = oBrl.GetList(LaboratoryID, SearchText, Wpf256.bcApplication._UserLog);
                if (oEntities.Count == 1)
                {
                    for (int i = 0; i < ent.Products.Count; i++)
                    {
                        if (ent.Products[i].ProductID == oEntities[0].ProductID)
                        {
                            ValidMsg = "ESTE PRODUCTO " + oEntities[0].Description + " YA ESTA VINCULADO EN ESTA LISTA";
                        }
                    }
                }
                if (ValidMsg == "")
                {
                    //var SortedList = oEntities.Where(x => !x.Discontinued).OrderBy(x => x.Name).ThenBy(x => x.Detail).ToList();
                    var SortedList = oEntities.OrderBy(x => x.Name).ThenBy(x => x.Detail).ToList();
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
                            ValStr5 = oEntity.SNTLet.ToString(),
                            ValStr6 = oEntity.PscLet.ToString(),
                            ValStr7 = oEntity.EstLet.ToString(),
                            ValInt4 = oEntity.LaboratoryID,
                            ValStr8 = oEntity.LaboratoryName.ToString(),
                            ValInt5 = oEntity.DrugID,
                            ValStr9 = oEntity.DrugName.ToString(),
                            ValInt6 = oEntity.CTempID,
                            ValStra = oEntity.CTempName.ToString(),
                            ValStrb = oEntity.CTempNote.ToString(),
                            ValStrc = oEntity.Gtin.ToString(),
                            ValStrd = oEntity.BarCode.ToString(),
                            ValStre = oEntity.Troquel.ToString(),
                            ValLog0 = (bool)oEntity.SNTInf,
                            ValLog1 = (bool)oEntity.Serialized,
                            ValLog2 = (bool)oEntity.Labelled
                        });
                    }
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
            obj.Detail = oEntity.ValStr2;
        }
        #endregion
    }
}
