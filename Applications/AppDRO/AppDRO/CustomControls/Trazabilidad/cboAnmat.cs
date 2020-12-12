using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace AppDRO
{
    public class ccCboAnmatEstadoStock : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brAnmatEstadoStock oBrl = new BrlDRO.brAnmatEstadoStock();
            try
            {
                List<EdlDRO.enAnmatEstadoStock> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enAnmatEstadoStock oEntity in oEntities.OrderBy(x => x.EstadoID))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.EstadoID,
                            Name = oEntity.Descripcion.ToString(),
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
    public class ccCboAnmatProvincias : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brAnmatProvincias oBrl = new BrlDRO.brAnmatProvincias();
            try
            {
                List<EdlDRO.enAnmatProvincias> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enAnmatProvincias oEntity in oEntities.OrderBy(x => x.Nombre))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.ProvinciaID,
                            Name = oEntity.Nombre.ToString(),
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
    public class ccCboAnmatLocalidades : Wpf256.CustomControls.ccLblComboMul
    {
        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboAnmatLocalidades));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }

        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brAnmatLocalidades oBrl = new BrlDRO.brAnmatLocalidades();
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    if (!String.IsNullOrEmpty(val.SearchText))
                    {
                        List<EdlDRO.enAnmatLocalidades> oEntities = oBrl.GetList(val.SearchText, val.SearchByID, Wpf256.bcApplication._UserLog);
                        foreach (EdlDRO.enAnmatLocalidades oEntity in oEntities.OrderBy(x => x.Nombre))
                        {
                            val._oItems.Add(new Edl256.edComboBox()
                            {
                                IdInt = oEntity.LocalidadID,
                                Name = oEntity.Nombre.ToString(),
                                Active = true,
                                ValStr0 = oEntity.Nombre,
                                ValStr1 = oEntity.ProvCode,
                                ValStr2 = oEntity.CodigoPostal,
                                ValStr3 = oEntity.Provincia,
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
    public class ccCboAnmatLaboratorios : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brAnmatLaboratorios oBrl = new BrlDRO.brAnmatLaboratorios();
            try
            {
                List<EdlDRO.enAnmatLaboratorios> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enAnmatLaboratorios oEntity in oEntities.OrderBy(x => x.Laboratorio))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdStr = oEntity.GLN.ToString(),
                            Name = oEntity.Laboratorio.ToString(),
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
    public class ccCboAnmatMonodrogas : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brAnmatMonodrogas oBrl = new BrlDRO.brAnmatMonodrogas();
            try
            {
                List<EdlDRO.enAnmatMonodrogas> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enAnmatMonodrogas oEntity in oEntities.OrderBy(x => x.Descripcion))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.MonodrogaID,
                            Name = oEntity.Descripcion.ToString(),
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

    public class ccCboAnmatFormasFarmaceuticas : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brAnmatFormasFarmaceuticas oBrl = new BrlDRO.brAnmatFormasFarmaceuticas();
            try
            {
                List<EdlDRO.enAnmatFormasFarmaceuticas> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enAnmatFormasFarmaceuticas oEntity in oEntities.OrderBy(x => x.Descripcion))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.FormaID,
                            Name = oEntity.Descripcion.ToString(),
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
    public class ccCboAnmatDisposiciones : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brAnmatDisposiciones oBrl = new BrlDRO.brAnmatDisposiciones();
            try
            {
                List<EdlDRO.enAnmatDisposiciones> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enAnmatDisposiciones oEntity in oEntities.OrderBy(x => x.Descripcion))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.DisposicionID,
                            Name = oEntity.Descripcion.ToString(),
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
    public class ccCboAnmatAlertaEstado : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 1, IdStr = "01", Name = "INFORMADA" });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 2, IdStr = "02", Name = "ALERTADA" });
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

    public class ccCboAnmataEstado : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 1, IdStr = "01", Name = "INFORMADA" });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 2, IdStr = "02", Name = "ANULADA" });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 3, IdStr = "03", Name = "CONFIRMADA" });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 4, IdStr = "04", Name = "ALERTADA" });
                    val._oItems.Add(new Edl256.edComboBox() { IdInt = 5, IdStr = "05", Name = "CARGADA" });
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
