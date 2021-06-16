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
    public class ccCboErpProdSerials : Wpf256.CustomControls.ccLblComboMul
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brErpProdSerials oBrl = new BrlDRO.brErpProdSerials();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    if (!String.IsNullOrEmpty(val.SearchText))
                    {
                        List<EdlDRO.enProdSerial> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                        foreach (EdlDRO.enProdSerial oEntity in oEntities.OrderBy(x => x.ProductName).ThenBy(x => x.LabelCode))
                        {
                            val._oItems.Add(new Edl256.edComboBox()
                            {
                                IdInt = oEntity.SerialID,
                                Name = oEntity.TraceGS1.ToString(),
                                Active = oEntity.Active,
                                ValStr0 = oEntity.TraceGS1.ToString(),
                                ValStr1 = oEntity.Description.ToString(),
                                ValStr2 = oEntity.BatchName.ToString(),
                                ValStr3 = Bdl256.fnHelper.ConvertToDD_MM_YY(oEntity.VtoDate),
                            });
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
    }
}
