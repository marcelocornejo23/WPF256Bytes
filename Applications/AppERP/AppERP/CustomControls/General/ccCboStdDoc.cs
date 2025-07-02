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
using Wpf256;
using Wpf256.CustomControls;

namespace AppERP
{
    public class ccCboStdDoc : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            Wpf256.cnChildToolBar ucParent = Wpf256.ControlsHelper.FindParentcnChildToolBar(this);
            if (ucParent != null)
            {
                Edl256.cmDocs objDoc = (Edl256.cmDocs)ucParent._oEntContext;
                BrlERP.brStdDoc oBrl = new BrlERP.brStdDoc();
                try
                {
                    if (!String.IsNullOrEmpty(objDoc.DocTyp))
                    {
                        List<EdlERP.enStdDoc> oEntities = oBrl.GetList(objDoc.DocTyp, Wpf256.bcApplication._UserLog);
                        //if (ucParent.FormAction == Wpf256.Forms.Action.Insert || ucParent.FormAction == Wpf256.Forms.Action.Update)
                        //{
                        //    foreach (EdlERP.enStdDoc oEntity in oEntities)
                        //    {
                        //        if(oEntity.StdID=="F" || oEntity.StdID == "X" || oEntity.StdID == "A")
                        //        {
                        //            oEntity.DisEnabled = true;
                        //        }
                        //    }
                        //}
                        Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                        if (val != null)
                        {
                            foreach (EdlERP.enStdDoc oEntity in oEntities.OrderBy(x => x.StdID).ThenBy(x => x.DisEnabled))
                            {
                                val._oItems.Add(new Edl256.edComboBox()
                                {
                                    IdStr = oEntity.StdID,
                                    Name = oEntity.Name.ToString(),
                                    IsEnabled = !oEntity.DisEnabled,
                                });
                            }
                            val.SelectedValuePath = "IdStr";
                            val.DisplayMemberPath = "Name";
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
        }
        #endregion
    }
}
