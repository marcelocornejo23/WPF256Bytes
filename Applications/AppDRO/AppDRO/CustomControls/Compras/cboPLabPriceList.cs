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
    public class ccCboPLabListTypes : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brPLabListTypes oBrl = new BrlDRO.brPLabListTypes();
            try
            {
                List<EdlDRO.cmPLabListType> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                oEntities.OrderBy(x => x.LTypeID);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.cmPLabListType oEntity in oEntities)
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.LTypeID,
                            Name = oEntity.Name.ToString(),
                        });
                    }
                    val.SelectedValuePath = "IdInt";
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
    public class ccCboPLabPriceList : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brPLabPriceList oBrl = new BrlDRO.brPLabPriceList();
            try
            {
                List<EdlDRO.enPLabPriceList> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                oEntities.OrderBy(x => x.LListID);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enPLabPriceList oEntity in oEntities)
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.LListID,
                            Name = oEntity.Name.ToString(),
                            Active = oEntity.Active,
                        });
                    }
                    val.SelectedValuePath = "IdInt";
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

    #region dgCboPLabPriceListCol
    public class dgCboPLabPriceListCol : ComboBox
    {
        public dgCboPLabPriceListCol()
        {
            try
            {
                this.Items.Add(new Edl256.edComboBox() { IdInt = 00, Name = "  ", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 01, Name = "A", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 02, Name = "B", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 03, Name = "C", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 04, Name = "D", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 05, Name = "E", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 06, Name = "F", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 07, Name = "G", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 08, Name = "H", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 09, Name = "I", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 10, Name = "J", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 11, Name = "K", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 12, Name = "L", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 13, Name = "M", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 14, Name = "N", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 15, Name = "O", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 16, Name = "P", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 17, Name = "Q", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 18, Name = "R", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 19, Name = "S", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 20, Name = "T", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 21, Name = "U", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 22, Name = "V", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 23, Name = "W", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 24, Name = "X", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 25, Name = "Y", });
                this.Items.Add(new Edl256.edComboBox() { IdInt = 26, Name = "Z", });
                this.SelectedValuePath = "IdInt";
                this.DisplayMemberPath = "Name";
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }

        #region Prueba
        //private void OnGotFocus(object sender, RoutedEventArgs e)
        //{
        //    LoadItems();
        //}

        //private void LoadItems()
        //{
        //    Items.Clear();
        //    int EntityID = -1;
        //    List<EdlDRO.dgPLabPriceListCol> oItems = new List<EdlDRO.dgPLabPriceListCol>();
        //    Wpf256.CustomControls.bcDataGrid dgParent = Wpf256.ControlsHelper.FindParentbcDataGrid(this);
        //    if (dgParent != null)
        //    {
        //        if (dgParent.SelectedIndex >= 0)
        //        {
        //            EdlDRO.dgPLabPriceListCol obj = (EdlDRO.dgPLabPriceListCol)dgParent.Items[dgParent.SelectedIndex];
        //            EntityID = obj.ColID;
        //        }
        //        foreach (EdlDRO.dgPLabPriceListCol oEntity in dgParent.Items)
        //        {
        //            oItems.Add(oEntity);
        //        }
        //    }
        //    for (int j = 0; j < 27; j++)
        //    {
        //        bool additem = true;
        //        for (int i = 0; i < oItems.Count; i++)
        //        {
        //            if (j == oItems[i].ColID & j!=EntityID)
        //            {
        //                additem = false;
        //                break;
        //            }
        //        }
        //        if (additem)
        //        {
        //            string name = "";
        //            switch (j)
        //            {
        //                case 1:
        //                    name = "A";
        //                    break;
        //                case 2:
        //                    name = "B";
        //                    break;
        //                case 3:
        //                    name = "C";
        //                    break;
        //                case 4:
        //                    name = "D";
        //                    break;
        //                case 5:
        //                    name = "E";
        //                    break;
        //                case 6:
        //                    name = "F";
        //                    break;
        //                case 7:
        //                    name = "G";
        //                    break;
        //                case 8:
        //                    name = "H";
        //                    break;
        //                case 9:
        //                    name = "I";
        //                    break;
        //                case 10:
        //                    name = "J";
        //                    break;
        //                case 11:
        //                    name = "K";
        //                    break;
        //                case 12:
        //                    name = "L";
        //                    break;
        //                case 13:
        //                    name = "M";
        //                    break;
        //                case 14:
        //                    name = "N";
        //                    break;
        //                case 15:
        //                    name = "O";
        //                    break;
        //                case 16:
        //                    name = "P";
        //                    break;
        //                case 17:
        //                    name = "Q";
        //                    break;
        //                case 18:
        //                    name = "R";
        //                    break;
        //                case 19:
        //                    name = "S";
        //                    break;
        //                case 20:
        //                    name = "T";
        //                    break;
        //                case 21:
        //                    name = "U";
        //                    break;
        //                case 22:
        //                    name = "V";
        //                    break;
        //                case 23:
        //                    name = "W";
        //                    break;
        //                case 24:
        //                    name = "X";
        //                    break;
        //                case 25:
        //                    name = "Y";
        //                    break;
        //                case 26:
        //                    name = "Z";
        //                    break;
        //            }
        //            Items.Add(new Edl256.edComboBox() { IdInt = j, Name = name, });
        //        }
        //    }
        //}
        #endregion
    }
    #endregion

    public class ccCboPLabPriceListLab : Wpf256.CustomControls.ccLblComboBox
    {
        List<EdlDRO.enPLabPriceListLab> oEntities;
        public EdlDRO.enPLabPriceListLab oEntity = new EdlDRO.enPLabPriceListLab();

        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboPLabPriceListLab));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }

        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
            int EntityID = val.SelectedValue == null || val.SelectedIndex == -1 ? 0 : Convert.ToInt32(val.SelectedValue.ToString());
            if (ucParent != null)
            {
                EdlDRO.Compras.cmDocPLabPricesList obj = (EdlDRO.Compras.cmDocPLabPricesList)ucParent._oEntContext;
                EntityID = obj.LListID;
            }
            if (EntityID == 0 & val.SelectedIndex != -1)
            {
                for (int i = 0; i < oEntities.Count; i++)
                {
                    if (i == val.SelectedIndex)
                    {
                        EntityID = oEntities[i].LListID;
                    }
                }
            }
            if (EntityID == 0 || oEntities.Count == 0)
                oEntity = new EdlDRO.enPLabPriceListLab();
            else
                oEntity = oEntities.Where(x => x.LListID == EntityID).First();
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region UpdList
        public void UpdList(int LaboratoryID, int LListID, bool UpdList)
        {
            BrlDRO.brPLabPriceListLab oBrl = new BrlDRO.brPLabPriceListLab();
            try
            {
                if (oEntities != null)
                    oEntities.Clear();
                oEntities = oBrl.GetList(LaboratoryID, LListID);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (EdlDRO.enPLabPriceListLab oEntity in oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.Name))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.LListID,
                            Name = oEntity.Name.ToString(),
                            Active = oEntity.Active,
                        });
                    }
                    val.SelectedValuePath = "IdInt";
                    val.DisplayMemberPath = "Name";
                    if (UpdList)
                    {
                        val.UpdList();
                        val.SelectedIndex = val._oItems.Where(x => x.Active == true).Count() == 1 ? 0 : -1;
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
            UpdList(0, 0, false);
        }
        #endregion
    }

    public class ccCboLaboratoriesList : Wpf256.CustomControls.ccLblComboBox
    {

        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboLaboratoriesList));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }

        #region ValueChanged
        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.Compras.brDocsPLabPricesList oBrl = new BrlDRO.Compras.brDocsPLabPricesList();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    if (!String.IsNullOrEmpty(val.SearchText))
                    {
                        List<EdlDRO.AlfaBeta.enLaboratory> oEntities = oBrl.GetLaboratoriesList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                        if (val.Text == "LIS") val.Text = "";
                        foreach (EdlDRO.AlfaBeta.enLaboratory oEntity in oEntities.OrderBy(x => x.Name))
                        {
                            val._oItems.Add(new Edl256.edComboBox()
                            {
                                IdInt = oEntity.LaboratoryID,
                                Name = oEntity.Name.ToString(),
                                Active = oEntity.Active,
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
