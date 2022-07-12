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
    public class ccCboBatchs : Wpf256.CustomControls.ccLblComboMul
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            UpdList(0);
        }
        #endregion

        #region UpdList
        public void UpdList(int ProductID)
        {
            BrlDRO.brBatchs oBrl = new BrlDRO.brBatchs();
            try
            {
                Wpf256.CustomControls.bcComboMul val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboMul;
                if (val != null)
                {
                    val._oItems.Clear();
                    val.Items.Clear();
                    List<EdlDRO.enBatch> oEntities = oBrl.GetList(val.SearchText, val.SearchByID,
                        ProductID, Wpf256.bcApplication._UserLog);
                    foreach (EdlDRO.enBatch oEntity in oEntities.OrderBy(x => x.Batch))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.BatchID,
                            Name = oEntity.Batch.ToString(),
                            Active = oEntity.Active,
                            ValStr0 = oEntity.BatchName.ToString(),
                            ValStr1 = Wpf256.BaseHelper.ConvertToDD_MM_YY(oEntity.VtoDate),
                            ValStr2 = oEntity.Description.ToString(),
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
    }

    public class dgCboBatchs : Wpf256.CustomControls.dgComboMul
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboBatchs));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            BrlDRO.brBatchs oBrl = new BrlDRO.brBatchs();
            try
            {
                bool ModoConsulta = true;
                if (dgParent._Action == Wpf256.Forms.Action.Insert || dgParent._Action == Wpf256.Forms.Action.Update)
                {
                    ModoConsulta = false;
                }
                EdlDRO.cmDroDocs objParent = (EdlDRO.cmDroDocs)ucParent._oEntContext;
                bool AllowAddNew = false;
                int StockID = objParent.StockID;
                if (!ModoConsulta & StockID == 0)
                {
                    StockID = 99;   //fuerza que falle la busqueda sino especifico stock
                }
                int BatchID = Edl256.Helper.ConvertToInt32(SearchText);
                string ExpDate = Edl256.Helper.DateToYYMM(objParent.MinExpDate);
                if (objParent.DocTyp == "IN" || objParent.DocTyp == "IC")
                {
                    AllowAddNew = true;
                }
                if (objParent.DocTyp == "IN" || objParent.DocTyp == "IC" || objParent.DocTyp == "ID" || ModoConsulta)
                {
                    StockID = 0;
                }
                EdlDRO.dgProdStoDetail obj = (EdlDRO.dgProdStoDetail)dgParent.Items[dgParent.SelectedIndex];
                List<EdlDRO.enBatch> oEntities = oBrl.GetDocsList(obj.ProductID, BatchID, ExpDate, StockID,
                     Wpf256.bcApplication._UserLog);
                if (AllowAddNew)
                {
                    _oItems.Add(new Edl256.edComboBox() { ValLog0 = true });
                    cboSelectFirsItem = true;
                }
                var SortedList = oEntities;
                if (cboParameter == "OrderByAscending")
                    SortedList = oEntities.OrderBy(x => x.ExpDate).ThenBy(x => x.Batch).ToList();
                else
                    SortedList = oEntities.OrderByDescending(x => x.ExpDate).ThenBy(x => x.Batch).ToList();

                foreach (EdlDRO.enBatch oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.BatchID,
                        Name = oEntity.Batch.ToString(),
                        Active = oEntity.Active,
                        ValStr0 = oEntity.BatchName.ToString(),
                        ValStr1 = oEntity.ExpDate.ToString(),
                        ValStr2 = oEntity.Description.ToString(),
                        ValStr3 = Wpf256.BaseHelper.ConvertToDD_MM_YY(oEntity.VtoDate),
                        ValDte0 = oEntity.VtoDate,
                        ValLog0 = false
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
            EdlDRO.dgProdStoDetail obj = (EdlDRO.dgProdStoDetail)dgParent.Items[dgParent.SelectedIndex];
            obj.AddNewBatch = oEntity.ValLog0;
            if (!string.IsNullOrEmpty(oEntity.Name))
            {
                obj.Batch = oEntity.Name;
                obj.ExpDate = oEntity.ValStr1;
                obj.VtoDate = oEntity.ValDte0;
            }
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region GetPostSearch
        public override void GetPostSearch()
        {
            EdlDRO.dgProdStoDetail obj = (EdlDRO.dgProdStoDetail)dgParent.Items[dgParent.SelectedIndex];
            if (_oItems.Count == 1)
            {
                obj.Batch = _oItems[0].Name;
                obj.ExpDate = _oItems[0].ValStr1;
                obj.VtoDate = _oItems[0].ValDte0;
                obj.AddNewBatch = _oItems[0].ValLog0;
            }
        }
        #endregion
    }
}
