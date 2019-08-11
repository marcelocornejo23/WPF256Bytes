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
    public class ccCboIvaTasaTypes : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlERP.brIvaTasaTypes oBrl = new BrlERP.brIvaTasaTypes();
            try
            {
                List<EdlERP.enIvaTasaType> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlERP.enIvaTasaType oEntity in oEntities.OrderBy(x => x.IvaTypeID))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.IvaTypeID,
                            Name = oEntity.Name.ToString(),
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
    public class ccCboIvaTasas : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlERP.brIvaTasas oBrl = new BrlERP.brIvaTasas();
            try
            {
                List<EdlERP.enIvaTasa> oEntities = oBrl.GetList(0);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlERP.enIvaTasa oEntity in oEntities.OrderBy(x => x.IvaTasaID))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.IvaTasaID,
                            Name = oEntity.Name.ToString(),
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

    public class dgCboIvaTasasSal : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        public override void GetList()
        {
            int TaxGroupID = 1;
            BrlERP.brIvaTasas oBrl = new BrlERP.brIvaTasas();
            try
            {
                List<EdlERP.enIvaTasa> oEntities = oBrl.GetList(TaxGroupID);
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                foreach (EdlERP.enIvaTasa oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.IvaTasaID,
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

        #region ValueChanged
        public override void ValueChanged()
        {
            EdlERP.Deudores.dgInvDesDetail obj=(EdlERP.Deudores.dgInvDesDetail)dgParent.Items[dgParent.SelectedIndex];
            obj.IvaTasaName = oEntity.Name;
        }
        #endregion
    }

    public class dgCboIvaTasasPur : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        public override void GetList()
        {
            int TaxGroupID = 2;
            BrlERP.brIvaTasas oBrl = new BrlERP.brIvaTasas();
            try
            {
                List<EdlERP.enIvaTasa> oEntities = oBrl.GetList(TaxGroupID);
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                foreach (EdlERP.enIvaTasa oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.IvaTasaID,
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

        #region ValueChanged
        public override void ValueChanged()
        {
            EdlERP.Acreedores.dgInvDesDetail obj = (EdlERP.Acreedores.dgInvDesDetail)dgParent.Items[dgParent.SelectedIndex];
            obj.IvaTasaName = oEntity.Name;
        }
        #endregion
    }
}
