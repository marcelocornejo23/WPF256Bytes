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
    public class ccCboTaxes : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlERP.brTaxes oBrl = new BrlERP.brTaxes();
            try
            {
                List<EdlERP.enTaxes> oEntities = oBrl.GetList(0, 0);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlERP.enTaxes oEntity in oEntities.OrderBy(x => x.TaxID))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.TaxID,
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

    public class dgCboPerIBCust : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        public override void GetList()
        {
            int TaxGroupID = 1;
            int TaxTypeID = 3;
            BrlERP.brTaxes oBrl = new BrlERP.brTaxes();
            try
            {
                List<EdlERP.enTaxes> oEntities = oBrl.GetList(TaxGroupID, TaxTypeID);
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                foreach (EdlERP.enTaxes oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.TaxID,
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

    public class dgCboTaxesSupp : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        public override void GetList()
        {
            int TaxGroupID = 2;
            int TaxTypeID = 0;
            BrlERP.brTaxes oBrl = new BrlERP.brTaxes();
            try
            {
                List<EdlERP.enTaxes> oEntities = oBrl.GetList(TaxGroupID, TaxTypeID);
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                foreach (EdlERP.enTaxes oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.TaxID,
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

    public class dgCboTaxesCust : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        public override void GetList()
        {
            int TaxGroupID = 3;
            int TaxTypeID = 0;
            BrlERP.brTaxes oBrl = new BrlERP.brTaxes();
            try
            {
                List<EdlERP.enTaxes> oEntities = oBrl.GetList(TaxGroupID, TaxTypeID);
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                foreach (EdlERP.enTaxes oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.TaxID,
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

    public class dgCboRetIBSupp : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        public override void GetList()
        {
            int TaxGroupID = 4;
            int TaxTypeID = 10;
            BrlERP.brTaxes oBrl = new BrlERP.brTaxes();
            try
            {
                List<EdlERP.enTaxes> oEntities = oBrl.GetList(TaxGroupID, TaxTypeID);
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                foreach (EdlERP.enTaxes oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.TaxID,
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

    public class dgCboTaxesBank : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        public override void GetList()
        {
            int TaxGroupID = 5;
            int TaxTypeID = 0;
            BrlERP.brTaxes oBrl = new BrlERP.brTaxes();
            try
            {
                List<EdlERP.enTaxes> oEntities = oBrl.GetList(TaxGroupID, TaxTypeID);
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                foreach (EdlERP.enTaxes oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.TaxID,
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
