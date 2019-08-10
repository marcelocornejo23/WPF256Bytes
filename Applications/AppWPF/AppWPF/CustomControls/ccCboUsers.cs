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

namespace AppWPF
{
    public class ccCboUsers : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlWPF.brUsers oBrl = new BrlWPF.brUsers();
            try
            {
                List<EdlWPF.enUser> oEntities = oBrl.GetList();
                //oEntities.OrderByDescending(x => x.Active).OrderBy(x => x.UserName);
                var SortedList = oEntities.Where(x => x.Active).OrderBy(x => x.UserName);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val.MaxItemsCollection = 1000;
                    foreach (EdlWPF.enUser oEntity in SortedList)
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.UserID,
                            Name = oEntity.UserName.ToString(),
                            Active = oEntity.Active,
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

    public class dgCboUsers : Wpf256.CustomControls.dgComboBox
    {
        public dgCboUsers()
        {
            cboMaxItemsCollection = 1000;
            cboIsEnabledDoubleClickClearText = false;
        }

        #region GetList
        public override void GetList()
        {
            BrlWPF.brUsers oBrl = new BrlWPF.brUsers();
            try
            {
                List<EdlWPF.enUser> oEntities = oBrl.GetList();
                var SortedList = oEntities.OrderBy(x => x.UserName).ToList();
                foreach (EdlWPF.enUser oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.UserID,
                        Name = oEntity.UserName.ToString(),
                        Active = oEntity.Active,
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
    }

    #region #DESARROLLAR#
    public class xgCboUsers : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        //public override void GetList()
        //{
        //    Wpf256.cnChildToolBar ucParent = Wpf256.ControlsHelper.FindParentcnChildToolBar(this);
        //    if (ucParent != null)
        //    {
        //        if (ucParent.dgCboItems.Count != 0)
        //        {
        //            this._oItems = ucParent.dgCboItems;
        //            this.SelectedValuePath = "IdInt";
        //            this.DisplayMemberPath = "Name";
        //        }
        //        else
        //        {
        //            BrlDRO.brProducts oBrl = new BrlDRO.brProducts();
        //            try
        //            {
        //                List<EdlDRO.enProduct> oEntities = oBrl.GetList(SearchText, SearchByID, Wpf256.bcApplication._UserLog);
        //                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
        //                foreach (EdlDRO.enProduct oEntity in SortedList)
        //                {
        //                    _oItems.Add(new Edl256.edComboBox()
        //                    {
        //                        IdInt = oEntity.ProductID,
        //                        IdStr = oEntity.ProductID.ToString(),
        //                        Name = oEntity.Name.ToString(),
        //                        Active = oEntity.Active,
        //                        ValStr0 = oEntity.ProductID.ToString(),
        //                        //Wpf256.BaseHelper.StrZero(oEntity.ProductID, 5),
        //                        ValStr1 = oEntity.Name.ToString(),
        //                        ValStr2 = oEntity.Detail.ToString(),
        //                        ValStr3 = oEntity.LaboratoryName.ToString(),
        //                        ValStr4 = oEntity.LaboratoryID.ToString(),
        //                        ValStr5 = oEntity.QtyDisp.ToString(),
        //                    });
        //                }
        //                this.SelectedValuePath = "IdInt";
        //                this.DisplayMemberPath = "Name";
        //                ucParent.dgCboItems = this._oItems;
        //            }
        //            catch (Exception exCmd)
        //            {
        //                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
        //            }
        //            finally
        //            {
        //                oBrl = null;
        //            }
        //        }
        //    }
        //}
        #endregion

        #region BgDoWork esta cnChildToolBar para cargar datos en background
        //public override void BgDoWork()
        //{
        //    dgCboItems.Clear();
        //    BrlDRO.brProducts oBrl = new BrlDRO.brProducts();
        //    try
        //    {
        //        List<EdlDRO.enProduct> oEntities = oBrl.GetList("", false, Wpf256.bcApplication._UserLog);
        //        var SortedList = oEntities.OrderBy(x => x.Name).ThenBy(x => x.Detail).ToList();
        //        foreach (EdlDRO.enProduct oEntity in SortedList)
        //        {
        //            dgCboItems.Add(new Edl256.edComboBox()
        //            {
        //                IdInt = oEntity.ProductID,
        //                IdStr = oEntity.ProductID.ToString(),
        //                Name = oEntity.Name.ToString(),
        //                Active = oEntity.Active,
        //                ValStr0 = oEntity.ProductID.ToString(),
        //                ValStr1 = oEntity.Name.ToString(),
        //                ValStr2 = oEntity.Detail.ToString(),
        //                ValStr3 = oEntity.LaboratoryName.ToString(),
        //            });
        //        }
        //    }
        //    catch (Exception exCmd)
        //    {
        //        Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
        //    }
        //    finally
        //    {
        //        oBrl = null;
        //    }
        //}
        #endregion
    }
    #endregion
}
