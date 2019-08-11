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
    public class ccCboEventTypes : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brEventTypes oBrl = new BrlDRO.brEventTypes();
            try
            {
                List<EdlDRO.enEventType> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enEventType oEntity in oEntities.OrderBy(x => x.EventTypeID))
                    {
                        bool IsValid = true;
                        switch (cboParameter)
                        {
                            case "PV":
                            case "RV":
                            case "FV":
                                // 01 DISTRIBUCION DEL PRODUCTO A UN ESLABON POSTERIOR                                                    
                                IsValid = oEntity.EventTypeID == 1 ? true : false;
                                break;
                            case "IC":
                                // 02 RECEPCION DE PRODUCTO DESDE UN ESLABON ANTERIOR   
                                // 25 RECEPCION INICIO TRAZABILIDAD DROGUERIA                                                             
                                IsValid = oEntity.EventTypeID == 2 || oEntity.EventTypeID == 25 ? true : false;
                                break;
                            case "OD":
                            case "DC":
                                // 05 ENVIO DE PRODUCTO EN CARACTER DEVOLUCION                                                            
                                // 18 ENVIO DE PRODUCTO EN CARACTER DEVOLUCION POR VENCIMIENTO                                            
                                // 20 ENVIO DE PRODUCTO EN CARACTER DEVOLUCION POR PROHIBICION                                            
                                IsValid = oEntity.EventTypeID == 5 || oEntity.EventTypeID == 18 || oEntity.EventTypeID == 20? true : false;
                                break;
                            case "PD":
                            case "DV":
                                // 06 RECEPCION DE PRODUCTO EN CARACTER DE DEVOLUCION                                                                                                                
                                // 19 RECEPCION DE PRODUCTO EN CARACTER DE DEVOLUCION POR VENCIMIENTO                                                                               
                                // 21 RECEPCION DE PRODUCTO EN CARACTER DE DEVOLUCION POR PROHIBICION                                                                                
                                IsValid = oEntity.EventTypeID == 6 || oEntity.EventTypeID == 19 || oEntity.EventTypeID == 21 ? true : false;
                                break;
                            case "PE":
                                // 09 PRODUCTO ROBADO EXTRAVIADO                                                                          
                                IsValid = oEntity.EventTypeID == 9 ? true : false;
                                break;
                            case "OT":
                            case "DE":
                                // 07 CODIGO DETERIORADO DESTRUIDO                                                                                                                                                                                        
                                // 22 DESTRUCCION DE MEDICAMENTO POR PROHIBICION                                                                                                                                        
                                // 23 DESTRUCCION DE MEDICAMENTO POR VENCIMIENTO                                                                                                                                         
                                IsValid = oEntity.EventTypeID == 7 || oEntity.EventTypeID == 22 || oEntity.EventTypeID == 23 ? true : false;
                                break;
                        }
                        if (IsValid)
                        {
                            val._oItems.Add(new Edl256.edComboBox()
                            {
                                IdInt = oEntity.EventTypeID,
                                Name = oEntity.Name.ToString(),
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
