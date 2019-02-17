using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AppDRO
{
    public partial class ucPanelProducts : UserControl
    {
        public ucPanelProducts()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            //Wpf256.cnChildForm cnChild = Wpf256.ControlsHelper.FindParentcnChildForm(this);
            //if (cnChild != null)
            //{
            //    if (cnChild.FormID.Contains("PreDispatch"))
            //    {
            //        EdlDRO.cmPreDispatch obj = (EdlDRO.cmPreDispatch)cnChild._oEntContext;
            //        if (obj != null)
            //            dtgPackagesReEnt.ItemsSource = obj.PackagesReEnt;
            //    }
            //    else
            //    {
            //        if (cnChild.FormID.Contains("Dispatch"))
            //        {
            //            EdlDRO.cmDispatch obj = (EdlDRO.cmDispatch)cnChild._oEntContext;
            //            if (obj != null)
            //                dtgPackagesReEnt.ItemsSource = obj.PackagesReEnt;
            //        }
            //        else
            //        {
            //            EdlDRO.cmReEntries obj = (EdlDRO.cmReEntries)cnChild._oEntContext;
            //            if (obj != null)
            //                dtgPackagesReEnt.ItemsSource = obj.PackagesReEnt;
            //        }
            //    }
            //}
        }
        #endregion

        #region dtgProducts
        private void dtgProducts_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            Wpf256.cnChildForm cnChild = Wpf256.ControlsHelper.FindParentcnChildForm(this);
            //if (cnChild != null)
            //{
            //    if (cnChild.FormID.Contains("PreDispatch"))
            //    {
            //        EdlDRO.cmPreDispatch obj = (EdlDRO.cmPreDispatch)cnChild._oEntContext;
            //        #region Packages
            //        if (obj != null)
            //        {
            //            string PackCode = obj.PackagesReEnt[obj.PackagesReEnt.Count - 1].PackCode.ToString();
            //            dtgPackagesReEnt.ValidErrorMsg = "EL ENVIO " + PackCode.Substring(0, 10) + " NO ESTA SOLICITADO EN ESTE DESPACHO";
            //            int PackID = Convert.ToInt32(PackCode.Substring(1, 9));
            //            for (int i = 0; i < obj.PackagesDetail.Count; i++)
            //            {
            //                if (PackID == obj.PackagesDetail[i].PackID)
            //                {
            //                    dtgPackagesReEnt.ValidErrorMsg = "";
            //                }
            //            }
            //            if (dtgPackagesReEnt.ValidErrorMsg == "")
            //            {
            //                dtgPackagesReEnt.ValidErrorMsg = "ESTE ENVIO " + PackCode + " NO HA SIDO INGRESADO";
            //                for (int i = 0; i < obj.PackagesBoxCod.Count; i++)
            //                {
            //                    if (PackCode == obj.PackagesBoxCod[i].PackCode.ToString())
            //                    {
            //                        string LogAgentName = obj.PackagesBoxCod[i].LogAgentName;
            //                        obj.PackagesBoxCod.RemoveAt(i);
            //                        for (int j = 0; j < obj.PackagesDetail.Count; j++)
            //                        {
            //                            if (PackID == obj.PackagesDetail[j].PackID)
            //                            {
            //                                obj.PackagesDetail[j].BoxDes -= 1;
            //                                obj.UpdateSum();
            //                                break;
            //                            }
            //                        }
            //                        dtgPackagesReEnt.ValidErrorMsg = "";
            //                        obj.PackagesReEnt[obj.PackagesReEnt.Count - 1].LogAgentName = LogAgentName;
            //                        obj.PackagesReEnt[obj.PackagesReEnt.Count - 1].IsLocked = true;
            //                        break;
            //                    }
            //                }
            //            }
            //        }
            //        #endregion
            //    }
            //    else
            //    {
            //        if (cnChild.FormID.Contains("Dispatch"))
            //        {
            //            EdlDRO.cmDispatch obj = (EdlDRO.cmDispatch)cnChild._oEntContext;
            //            #region Packages
            //            if (obj != null)
            //            {
            //                string PackCode = obj.PackagesReEnt[obj.PackagesReEnt.Count - 1].PackCode.ToString();
            //                dtgPackagesReEnt.ValidErrorMsg = "EL ENVIO " + PackCode.Substring(0, 10) + " NO ESTA SOLICITADO EN ESTE DESPACHO";
            //                int PackID = Convert.ToInt32(PackCode.Substring(1, 9));
            //                for (int i = 0; i < obj.PackagesDetail.Count; i++)
            //                {
            //                    if (PackID == obj.PackagesDetail[i].PackID)
            //                    {
            //                        dtgPackagesReEnt.ValidErrorMsg = "";
            //                    }
            //                }
            //                if (dtgPackagesReEnt.ValidErrorMsg == "")
            //                {
            //                    dtgPackagesReEnt.ValidErrorMsg = "ESTE ENVIO " + PackCode + " NO HA SIDO INGRESADO";
            //                    for (int i = 0; i < obj.PackagesBoxCod.Count; i++)
            //                    {
            //                        if (PackCode == obj.PackagesBoxCod[i].PackCode.ToString())
            //                        {
            //                            string LogAgentName = obj.PackagesBoxCod[i].LogAgentName;
            //                            obj.PackagesBoxCod.RemoveAt(i);
            //                            for (int j = 0; j < obj.PackagesDetail.Count; j++)
            //                            {
            //                                if (PackID == obj.PackagesDetail[j].PackID)
            //                                {
            //                                    obj.PackagesDetail[j].BoxDes -= 1;
            //                                    obj.UpdateSum();
            //                                    break;
            //                                }
            //                            }
            //                            dtgPackagesReEnt.ValidErrorMsg = "";
            //                            obj.PackagesReEnt[obj.PackagesReEnt.Count - 1].LogAgentName = LogAgentName;
            //                            obj.PackagesReEnt[obj.PackagesReEnt.Count - 1].IsLocked = true;
            //                            break;
            //                        }
            //                    }
            //                }
            //            }
            //            #endregion
            //        }
            //        else
            //        {
            //            EdlDRO.cmReEntries obj = (EdlDRO.cmReEntries)cnChild._oEntContext;
            //            #region Packages
            //            if (obj != null)
            //            {
            //                string PackCode = obj.PackagesReEnt[obj.PackagesReEnt.Count - 1].PackCode.ToString();
            //                dtgPackagesReEnt.ValidErrorMsg = "EL ENVIO " + PackCode.Substring(0, 10) + " NO ESTA SOLICITADO EN ESTE DESPACHO";
            //                int PackID = Convert.ToInt32(PackCode.Substring(1, 9));
            //                for (int i = 0; i < obj.PackagesDetail.Count; i++)
            //                {
            //                    if (PackID == obj.PackagesDetail[i].PackID)
            //                    {
            //                        dtgPackagesReEnt.ValidErrorMsg = "";
            //                    }
            //                }
            //                if (dtgPackagesReEnt.ValidErrorMsg == "")
            //                {
            //                    dtgPackagesReEnt.ValidErrorMsg = "ESTE ENVIO " + PackCode + " NO HA SIDO INGRESADO";
            //                    for (int i = 0; i < obj.PackagesBoxCod.Count; i++)
            //                    {
            //                        if (PackCode == obj.PackagesBoxCod[i].PackCode.ToString())
            //                        {
            //                            string LogAgentName = obj.PackagesBoxCod[i].LogAgentName;
            //                            obj.PackagesBoxCod.RemoveAt(i);
            //                            for (int j = 0; j < obj.PackagesDetail.Count; j++)
            //                            {
            //                                if (PackID == obj.PackagesDetail[j].PackID)
            //                                {
            //                                    obj.PackagesDetail[j].BoxDes -= 1;
            //                                    obj.UpdateSum();
            //                                    break;
            //                                }
            //                            }
            //                            dtgPackagesReEnt.ValidErrorMsg = "";
            //                            obj.PackagesReEnt[obj.PackagesReEnt.Count - 1].LogAgentName = LogAgentName;
            //                            obj.PackagesReEnt[obj.PackagesReEnt.Count - 1].IsLocked = true;
            //                            break;
            //                        }
            //                    }
            //                }
            //            }
            //            #endregion
            //        }
            //    }
            //}
        }
        #endregion
    }
}
