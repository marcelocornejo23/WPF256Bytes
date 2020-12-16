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
    public class dgCboPProductsLab : Wpf256.CustomControls.dgComboMul
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboPProductsLab));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            BrlDRO.Compras.brProducts oBrl = new BrlDRO.Compras.brProducts();
            try
            {
                EdlDRO.Compras.cmDocPur ent = (EdlDRO.Compras.cmDocPur)ucParent._oEntContext;
                int LaboratoryID = Edl256.Helper.ConvertToBool(ent.LabFilter) ? ent.LaboratoryID : 0;
                List<EdlDRO.cmProduct> oEntities = oBrl.GetProdsLab(LaboratoryID, SearchText, SearchByID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                foreach (EdlDRO.cmProduct oEntity in SortedList)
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
            obj.Detail = oEntity.ValStr2;
            obj.SNTInf = oEntity.ValLog0;
            obj.Serialized = oEntity.ValLog1;
            obj.Labelled = oEntity.ValLog2;
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion
    }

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
            BrlDRO.Compras.brProducts oBrl = new BrlDRO.Compras.brProducts();
            try
            {
                EdlDRO.Compras.cmDocPPricesList ent = (EdlDRO.Compras.cmDocPPricesList)ucParent._oEntContext;
                int LaboratoryID = Edl256.Helper.ConvertToBool(ent.LabFilter) ? ent.LaboratoryID : 0;
                List<EdlDRO.cmProduct> oEntities = oBrl.GetProdsLab(LaboratoryID, SearchText, SearchByID, Wpf256.bcApplication._UserLog);
                if (oEntities.Count == 1)
                {
                    for (int i = 0; i < ent.Products.Count; i++)
                    {
                        if(ent.Products[i].ProductID==oEntities[0].ProductID)
                        {
                            ValidMsg = "ESTE PRODUCTO " + oEntities[0].ProdDesc + " YA ESTA VINCULADO EN ESTA LISTA";
                        }
                    }
                }
                if (ValidMsg == "")
                {
                    var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                    foreach (EdlDRO.cmProduct oEntity in SortedList)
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
                            ValStr9 = oEntity.ProdDesc.ToString()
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
