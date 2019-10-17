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
    public class ccCboFixPrices : Wpf256.CustomControls.ccLblComboBox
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
                    oEntity1.IdInt = 1;
                    oEntity1.Name = "EN LA EMISION DE LA FACTURA";
                    val._oItems.Add(oEntity1);
                    Edl256.edComboBox oEntity2 = new Edl256.edComboBox();
                    oEntity2.IdInt = 2;
                    oEntity2.Name = "EN LA EMISION DEL REMITO";
                    val._oItems.Add(oEntity2);
                    Edl256.edComboBox oEntity3 = new Edl256.edComboBox();
                    oEntity3.IdInt = 3;
                    oEntity3.Name = "EN EL REGISTRO DEL PEDIDO";
                    val._oItems.Add(oEntity3);
                    Edl256.edComboBox oEntity4 = new Edl256.edComboBox();
                    oEntity4.IdInt = 4;
                    oEntity4.Name = "EN EL REGISTRO DEL PRESUPUESTO";
                    val._oItems.Add(oEntity4);
                    //Edl256.edComboBox oEntity5 = new Edl256.edComboBox();
                    //oEntity5.IdInt = 5;
                    //oEntity5.Name = "EN EL REGISTRO DE LA LICITACION";
                    //val._oItems.Add(oEntity5);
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
