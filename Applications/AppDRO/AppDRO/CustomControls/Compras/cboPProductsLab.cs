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
                        if(ent.Products[i].ProductID==oEntities[0].ProductID)
                        {
                            ValidMsg = "ESTE PRODUCTO " + oEntities[0].Description + " YA ESTA VINCULADO EN ESTA LISTA";
                        }
                    }
                }
                if (ValidMsg == "")
                {
                    var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name).ToList();
                    foreach (EdlDRO.enProduct oEntity in SortedList)
                    {
                        _oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.ProductID,
                            IdStr = oEntity.ProductID.ToString(),
                            Name = oEntity.Name.ToString(),
                            Active = oEntity.Active,
                            ValStr0 = oEntity.ProductID.ToString(),
                            ValStr1 = oEntity.Name.ToString(),
                            ValStr2 = oEntity.Detail.ToString(),
                            ValInt3 = oEntity.LaboratoryID,
                            ValStr3 = oEntity.LaboratoryName.ToString(),
                            ValInt4 = oEntity.DrugID,
                            ValStr4 = oEntity.DrugName.ToString(),
                            ValStr9 = oEntity.Description.ToString()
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
