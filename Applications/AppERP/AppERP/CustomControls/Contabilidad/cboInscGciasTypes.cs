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
    public class ccCboInscGciasTypes : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlERP.brInscGciasTypes oBrl = new BrlERP.brInscGciasTypes();
            try
            {
                List<EdlERP.enInscGciasType> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlERP.enInscGciasType oEntity in oEntities.OrderBy(x => x.GciaTypeID))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.GciaTypeID,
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

    public class ccCboGciasInscTypes : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlERP.brGciasInscTypes oBrl = new BrlERP.brGciasInscTypes();
            try
            {
                List<EdlERP.enGciasInscType> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlERP.enGciasInscType oEntity in oEntities.OrderBy(x => x.GciaInscID))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.GciaInscID,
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
}
