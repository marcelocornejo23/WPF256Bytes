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

namespace AppDRO
{
    public class ccCboSNTDocs : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Add(new Edl256.edComboBox() { IdStr = "IC", Name = "INGRESOS" });
                    val._oItems.Add(new Edl256.edComboBox() { IdStr = "RV", Name = "REMITOS DE VENTA" });
                    val._oItems.Add(new Edl256.edComboBox() { IdStr = "FV", Name = "FACTURAS DE VENTA" });
                    val._oItems.Add(new Edl256.edComboBox() { IdStr = "DC", Name = "DEVOLUCIONES DE COMPRA" });
                    val._oItems.Add(new Edl256.edComboBox() { IdStr = "DV", Name = "DEVOLUCIONES DE VENTA" });
                    val._oItems.Add(new Edl256.edComboBox() { IdStr = "DE", Name = "DESTRUCCIONES" });
                    val._oItems.Add(new Edl256.edComboBox() { IdStr = "PE", Name = "PERDIDAS" });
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

    public class ccCboSNTFilt : Wpf256.CustomControls.ccLblComboBox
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
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 1, Name = "AGENTE SANITARIO VENTAS" });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 2, Name = "AGENTE SANITARIO COMPRAS" });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 3, Name = "PRODUCTO" });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 4, Name = "SERIE" });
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

    public class ccCboSNTFind : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Add(new Edl256.edComboBox() { IdStr = " ", Name = "PENDIENTES" });
                    val._oItems.Add(new Edl256.edComboBox() { IdStr = "G", Name = "GESTIONADOS" });
                    val._oItems.Add(new Edl256.edComboBox() { IdStr = "F", Name = "FINALIZADOS" });
                    val._oItems.Add(new Edl256.edComboBox() { IdStr = "A", Name = "ANULADOS" });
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
    public class ccCboSNTProc : Wpf256.CustomControls.ccLblComboBox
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
                    val._oItems.Add(new Edl256.edComboBox() { IdStr = "R", Name = "REINFORMAR" });
                    val._oItems.Add(new Edl256.edComboBox() { IdStr = "G", Name = "GESTIONAR" });
                    val._oItems.Add(new Edl256.edComboBox() { IdStr = "F", Name = "FINALIZAR" });
                    val._oItems.Add(new Edl256.edComboBox() { IdStr = "C", Name = "CORREGIR" });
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

    public class ccCboSNTAnnul : Wpf256.CustomControls.ccLblComboBox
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
                    val._oItems.Add(new Edl256.edComboBox() { IdStr = "T", Name = "TRANSMITIR" });
                    val._oItems.Add(new Edl256.edComboBox() { IdStr = "C", Name = "CORREGIR" });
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
    public class ccCboSNTError : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Add(new Edl256.edComboBox() { IdStr = " ", Name = "PENDIENTES" });
                    val._oItems.Add(new Edl256.edComboBox() { IdStr = "G", Name = "GESTIONADOS" });
                    val._oItems.Add(new Edl256.edComboBox() { IdStr = "C", Name = "CANCELADOS" });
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

}
