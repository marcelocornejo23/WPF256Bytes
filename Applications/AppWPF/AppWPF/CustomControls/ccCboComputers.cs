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
    public class ccCboComputers : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlWPF.brComputers oBrl = new BrlWPF.brComputers();
            try
            {
                List<EdlWPF.enComputer> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.ComputerID).ToList();
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlWPF.enComputer oEntity in SortedList)
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.ComputerID,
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

    public class dgCboComputers : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        public override void GetList()
        {
            BrlWPF.brComputers oBrl = new BrlWPF.brComputers();
            try
            {
                List<EdlWPF.enComputer> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.ComputerID).ToList();
                foreach (EdlWPF.enComputer oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.ComputerID,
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
