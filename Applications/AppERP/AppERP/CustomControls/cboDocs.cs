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
    public class ccCboDocLet : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    Edl256.edComboBox oEntity1 = new Edl256.edComboBox();
                    oEntity1.IdStr = "A";
                    oEntity1.Name = "  A ";
                    val._oItems.Add(oEntity1);
                    Edl256.edComboBox oEntity2 = new Edl256.edComboBox();
                    oEntity2.IdStr = "B";
                    oEntity2.Name = "  B ";
                    val._oItems.Add(oEntity2);
                    Edl256.edComboBox oEntity3 = new Edl256.edComboBox();
                    oEntity3.IdStr = "C";
                    oEntity3.Name = "  C ";
                    val._oItems.Add(oEntity3);
                    Edl256.edComboBox oEntity4 = new Edl256.edComboBox();
                    oEntity4.IdStr = "X";
                    oEntity4.Name = "  X ";
                    val._oItems.Add(oEntity4);
                    Edl256.edComboBox oEntity5 = new Edl256.edComboBox();
                    oEntity5.IdStr = "R";
                    oEntity5.Name = "  R ";
                    val._oItems.Add(oEntity5);
                    val.SelectedValuePath = "IdStr";
                    val.DisplayMemberPath = "Name";
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion
    }

    public class ccCboDocs : Wpf256.CustomControls.ccLblComboBox
    {
        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            bcComboBox val = this.Template.FindName("cbo", this) as bcComboBox;
            if (val != null)
            {
                val.ValueChanged += Val_ValueChanged;
            }
        }
        #endregion

        #region val_ValueChanged
        private void Val_ValueChanged(object sender, RoutedEventArgs e)
        {
            bcComboBox val = this.Template.FindName("cbo", this) as bcComboBox;
            if (val.SelectedIndex != -1)
            {
                RaiseEvent(new RoutedEventArgs(HandlerValueChangedEvent));
            }
        }
        #endregion

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    Edl256.edComboBox oEntity1 = new Edl256.edComboBox();
                    oEntity1.IdStr = "FC";
                    oEntity1.Name = " F A C T U R A";
                    val._oItems.Add(oEntity1);
                    Edl256.edComboBox oEntity2 = new Edl256.edComboBox();
                    oEntity2.IdStr = "NC";
                    oEntity2.Name = " NOTA DE CREDITO";
                    val._oItems.Add(oEntity2);
                    Edl256.edComboBox oEntity3 = new Edl256.edComboBox();
                    oEntity3.IdStr = "ND";
                    oEntity3.Name = " NOTA DE DEBITO";
                    val._oItems.Add(oEntity3);
                    //Edl256.edComboBox oEntity4 = new Edl256.edComboBox();
                    //oEntity4.IdStr = "VC";
                    //oEntity4.Name = " NOTA VENTA AL CONTADO";
                    //val._oItems.Add(oEntity4);
                    val.SelectedValuePath = "IdStr";
                    val.DisplayMemberPath = "Name";
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion
    }

    public class ccCboDoc : Wpf256.CustomControls.ccLblComboBox
    {
        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            bcComboBox val = this.Template.FindName("cbo", this) as bcComboBox;
            if (val != null)
            {
                val.ValueChanged += Val_ValueChanged;
            }
        }
        #endregion

        #region val_ValueChanged
        private void Val_ValueChanged(object sender, RoutedEventArgs e)
        {
            bcComboBox val = this.Template.FindName("cbo", this) as bcComboBox;
            if (val.SelectedIndex != -1)
            {
                RaiseEvent(new RoutedEventArgs(HandlerValueChangedEvent));
            }
        }
        #endregion

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    Edl256.edComboBox oEntity1 = new Edl256.edComboBox();
                    oEntity1.IdStr = "FC";
                    oEntity1.Name = " FC";
                    val._oItems.Add(oEntity1);
                    Edl256.edComboBox oEntity2 = new Edl256.edComboBox();
                    oEntity2.IdStr = "NC";
                    oEntity2.Name = " NC";
                    val._oItems.Add(oEntity2);
                    Edl256.edComboBox oEntity3 = new Edl256.edComboBox();
                    oEntity3.IdStr = "ND";
                    oEntity3.Name = " ND";
                    val._oItems.Add(oEntity3);
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion
    }

    public class ccCboDocsAdj : Wpf256.CustomControls.ccLblComboBox
    {
        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            bcComboBox val = this.Template.FindName("cbo", this) as bcComboBox;
            if (val != null)
            {
                val.ValueChanged += Val_ValueChanged;
            }
        }
        #endregion

        #region val_ValueChanged
        private void Val_ValueChanged(object sender, RoutedEventArgs e)
        {
            bcComboBox val = this.Template.FindName("cbo", this) as bcComboBox;
            if (val.SelectedIndex != -1)
            {
                RaiseEvent(new RoutedEventArgs(HandlerValueChangedEvent));
            }
        }
        #endregion

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    Edl256.edComboBox oEntity2 = new Edl256.edComboBox();
                    oEntity2.IdStr = "NC";
                    oEntity2.Name = " NOTA DE CREDITO";
                    val._oItems.Add(oEntity2);
                    Edl256.edComboBox oEntity3 = new Edl256.edComboBox();
                    oEntity3.IdStr = "ND";
                    oEntity3.Name = " NOTA DE DEBITO";
                    val._oItems.Add(oEntity3);
                    val.SelectedValuePath = "IdStr";
                    val.DisplayMemberPath = "Name";
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion
    }

    public class ccCboConceptos : Wpf256.CustomControls.ccLblComboBox
    {
        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            bcComboBox val = this.Template.FindName("cbo", this) as bcComboBox;
            if (val != null)
            {
                val.ValueChanged += Val_ValueChanged;
            }
        }
        #endregion

        #region val_ValueChanged
        private void Val_ValueChanged(object sender, RoutedEventArgs e)
        {
            bcComboBox val = this.Template.FindName("cbo", this) as bcComboBox;
            if (val.SelectedIndex != -1)
            {
                RaiseEvent(new RoutedEventArgs(HandlerValueChangedEvent));
            }
        }
        #endregion

        #region UpdList
        public void UpdList(int EntityID, bool UpdList)
        {
            BrlERP.brPaymentTypes oBrl = new BrlERP.brPaymentTypes();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    Edl256.edComboBox oEntity1 = new Edl256.edComboBox();
                    oEntity1.IdInt = 1;
                    oEntity1.Name = "PRODUCTOS";
                    val._oItems.Add(oEntity1);
                    Edl256.edComboBox oEntity2 = new Edl256.edComboBox();
                    oEntity2.IdInt = 2;
                    oEntity2.Name = "SERVICIOS";
                    val._oItems.Add(oEntity2);
                    Edl256.edComboBox oEntity3 = new Edl256.edComboBox();
                    oEntity3.IdInt = 3;
                    oEntity3.Name = "PRODUCTOS Y SERVICIOS";
                    val._oItems.Add(oEntity3);
                    val.SelectedValuePath = "IdInt";
                    val.DisplayMemberPath = "Name";
                    if (UpdList)
                    {
                        val.UpdList();
                        if (EntityID != 0)
                        {
                            val.SelectedIndex = -1;
                            for (int i = 0; i < val._oItems.Count; i++)
                            {
                                if (val._oItems[i].IdInt == EntityID)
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

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            UpdList(0, false);
        }
        #endregion
    }

    public class ccCboPriority : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val.IsTabStop = false;
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 0, IdStr = "0", Name = "" });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 1, IdStr = "01", Name = " 01 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 2, IdStr = "02", Name = " 02 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 3, IdStr = "03", Name = " 03 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 4, IdStr = "04", Name = " 04 " });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 5, IdStr = "05", Name = " 05 " });
                    val.SelectedValuePath = "IdInt";
                    val.DisplayMemberPath = "Name";
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion
    }
}
