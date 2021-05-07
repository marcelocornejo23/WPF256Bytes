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
using Wpf256.CustomControls;

namespace AppERP
{
    public class ccCboStdDoc : Wpf256.CustomControls.ccLblComboBox
    {
        public static DependencyProperty cntDocTypProperty =
            DependencyProperty.Register("cntDocTyp", typeof(string), typeof(ccCboStdDoc), new UIPropertyMetadata(""));
        public string cntDocTyp
        {
            get { return (string)base.GetValue(cntDocTypProperty); }
            set { SetValue(cntDocTypProperty, value); }
        }

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlERP.brStdDoc oBrl = new BrlERP.brStdDoc();
            try
            {
                List<EdlERP.enStdDoc> oEntities = oBrl.GetList(cntDocTyp);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlERP.enStdDoc oEntity in oEntities.OrderBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdStr = oEntity.StdID,
                            Name = oEntity.Name.ToString(),
                        });
                    }
                    val.SelectedValuePath = "IdStr";
                    val.DisplayMemberPath = "Name";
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
