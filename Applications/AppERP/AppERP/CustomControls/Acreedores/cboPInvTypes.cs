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

namespace AppERP
{
    public class ccCboPInvTypes : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlERP.Acreedores.brInvTypes oBrl = new BrlERP.Acreedores.brInvTypes();
            try
            {
                List<EdlERP.Acreedores.enInvType> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlERP.Acreedores.enInvType oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.InvTypeID,
                            Name = oEntity.Name.ToString(),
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

    public class ccCboInvTypesSupp : Wpf256.CustomControls.ccLblComboMul
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            UpdList();
        }
        #endregion

        #region UpdList
        public void UpdList()
        {
            BrlERP.Acreedores.brInvTypesSupp oBrl = new BrlERP.Acreedores.brInvTypesSupp();
            try
            {
                Edl256.cmReps oContext = (Edl256.cmReps)DataContext;
                Filter = oContext.Filter.ToString();
                List<Edl256.enCollectionItems> oEntities = oBrl.GetList(Filter, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (Edl256.enCollectionItems oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.IdInt,
                            Name = oEntity.Name.ToString(),
                            ValStr0 = oEntity.Name,
                            ValStr1 = oEntity.Items.ToString().Trim().PadLeft(5, ' ')
                        });
                    }
                    val.FilterList();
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
    public class ccCboPInvTypesEnt : Wpf256.CustomControls.ccLblComboBox
    {
        #region UpdList
        public void UpdList(int EntityID, int InvTypeID, bool UpdList)
        {
            BrlERP.Acreedores.brInvTypesEnt oBrl = new BrlERP.Acreedores.brInvTypesEnt();
            try
            {
                List<EdlERP.Acreedores.enInvTypesEnt> oEntities = oBrl.GetList(EntityID, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (EdlERP.Acreedores.enInvTypesEnt oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.InvTypeID,
                            Name = oEntity.Name.ToString(),
                            Active = oEntity.Active,
                        });
                    }
                    val.SelectedValuePath = "IdInt";
                    val.DisplayMemberPath = "Name";
                    if (UpdList)
                    {
                        val.UpdList();
                        //val.SelectedIndex = EntityID != 0 ? 0 : -1;
                        if (InvTypeID != 0)
                        {
                            val.SelectedIndex = -1;
                            for (int i = 0; i < oEntities.Count; i++)
                            {
                                if (oEntities[i].InvTypeID == InvTypeID)
                                {
                                    val.SelectedIndex = i;
                                }
                            }
                        }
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

        #region UpdList
        public void UpdList(int EntityID, bool UpdList)
        {
            BrlERP.Acreedores.brInvTypesEnt oBrl = new BrlERP.Acreedores.brInvTypesEnt();
            try
            {
                List<EdlERP.Acreedores.enInvTypesEnt> oEntities = oBrl.GetList(EntityID, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (EdlERP.Acreedores.enInvTypesEnt oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.InvTypeID,
                            Name = oEntity.Name.ToString(),
                            Active = oEntity.Active,
                        });
                    }
                    val.SelectedValuePath = "IdInt";
                    val.DisplayMemberPath = "Name";
                    if (UpdList || oEntities.Count == 1)
                    {
                        val.UpdList();
                        val.SelectedIndex = oEntities.Count == 1 ? 0 : -1;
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

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            UpdList(0, 0, false);
        }
        #endregion
    }

    public class dgCboPInvTypes : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        public override void GetList()
        {
            BrlERP.Acreedores.brInvTypes oBrl = new BrlERP.Acreedores.brInvTypes();
            try
            {
                List<EdlERP.Acreedores.enInvType> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.InvTypeID).ToList();
                foreach (EdlERP.Acreedores.enInvType oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.InvTypeID,
                        Name = oEntity.Name.ToString(),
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
}
