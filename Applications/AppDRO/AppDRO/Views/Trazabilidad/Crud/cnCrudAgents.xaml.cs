using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AppDRO
{
    public partial class cnCrudAgents : Wpf256.cnCRUD
    {
        private EdlDRO.cmCrudAgent objDat;
        public cnCrudAgents()
        {
            _UpdateTabDetail = true;
            EdlDRO.cmCrudAgent def = new EdlDRO.cmCrudAgent();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.cmCrudAgent();
            _oBrl = new BrlDRO.brCrudAgents();
            InitializeComponent();
            objDat = (EdlDRO.cmCrudAgent)_oEntContext;
            dtgAdmDocs.ItemsSource = objDat.AdmDocs;
        }

        #region ItemDetails
        public override void ItemDetailNew()
        {
            BrlDRO.brCrudAgents oBrl = new BrlDRO.brCrudAgents();
            try
            {
                oBrl.GetAdmDocs(objDat.AdmDocs, 0, 0, Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        public override void ItemDetailShow()
        {
            if (objDat.AgentID != 0)
            {
                BrlDRO.brCrudAgents oBrl = new BrlDRO.brCrudAgents();
                try
                {
                    if (objDat.AdmDocs.Count == 0)
                    {
                        oBrl.GetAdmDocs(objDat.AdmDocs, objDat.AgentID, objDat.ATypeID, Wpf256.bcApplication._UserLog);
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region ItemSave
        public override bool ItemSave(int Index)
        {
            Boolean Flag = false;
            if (ValidSave())
            {
                BrlDRO.brCrudAgents oBrl = new BrlDRO.brCrudAgents();
                try
                {
                    if (Index > _oEntCollection.Count - 1)
                    {
                        _AddRetVal = oBrl.AddData(_oEntContext, Wpf256.bcApplication._UserLog);
                        AfterAddItem();
                        Type type = _oEntContext.GetType();
                        Edl256.cmBaseINPC obj = (Edl256.cmBaseINPC)Activator.CreateInstance(type);
                        Edl256.InpcHelper.CopyObject(_oEntContext, obj);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        _oEntCollection.Add(obj);
                    }
                    else
                    {
                        int Result = oBrl.UpdData(_oEntContext, Wpf256.bcApplication._UserLog);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        Edl256.InpcHelper.CopyObject(_oEntContext, _oEntCollection[Index]);
                        AfterUpdItem();
                    }
                    Flag = true;
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowException("SE PRODUJO UN ERROR EN EL PROCESO DE GRABACION", exCmd);
                }
            }
            return Flag;
        }
        #endregion

        #region ValidFormSave
        public override string ValidFormSave()
        {
            string RetVal = "";
            if (objDat.ATypeID != 99)
            {
                if (String.IsNullOrEmpty(objDat.Gln) || String.IsNullOrEmpty(objDat.Cuit) || objDat.IvaID == 0)
                {
                    RetVal = "DEBEN ESTAR COMPLETOS LOS SIGUIENTES DATOS" + Environment.NewLine + "(GLN,CUIT,CONDICION DE IVA)";
                }
            }
            return RetVal;
        }
        #endregion

        #region SpecProcess
        public override void SpecProcess()
        {
            if (String.IsNullOrEmpty(objDat.Gln))
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE INGRESAR EL NUMERO DE GLN");
            }
            else
            {
                try
                {
                    string Msg = "";
                    string MsgVig = "GLN VIGENTE";
                    SntDRO.brWebService oBrl = new SntDRO.brWebService();
                    string Gln = objDat.Gln;
                    string Cuit = objDat.Cuit;
                    string Descripcion = "";
                    int LocalidadID = 0;
                    int ProvinciaID = 0;
                    int ATypeID = 0;
                    if (!String.IsNullOrEmpty(Gln))
                    {
                        List<SntDRO.agente> Agentes = oBrl.GetAnmatAgentes(Gln, Cuit, Wpf256.bcApplication._UserLog);
                        if (Agentes.Count >= 1)
                        {
                            LocalidadID = Edl256.Helper.ConvertToInt32(Agentes[0].id_localidad);
                            ProvinciaID = Edl256.Helper.ConvertToInt32(Agentes[0].id_provincia);
                            ATypeID = Edl256.Helper.ConvertToInt32(Agentes[0].id_tipo_agente);
                        }
                        List<SntDRO.agente> Agents = SntDRO.WsSNTHelper.GetCatalogoElectronicoByGLN(Gln, Cuit, Descripcion,
                            ATypeID, ProvinciaID, LocalidadID, Wpf256.bcApplication._UserLog);
                        if (Agents.Count >= 1)
                        {
                            objDat.SNTDateAlta = Edl256.Helper.ConvertToDateTime(Agents[0].fechaalta);
                            objDat.SNTDateModi = Edl256.Helper.ConvertToDateTime(Agents[0].fechamodi);
                            objDat.SNTDateBaja = Edl256.Helper.ConvertToDateTime(Agents[0].fechabaja);
                            objDat.Active = Edl256.Helper.ConvertToBool(objDat.ExcepCompras) || Edl256.Helper.ConvertToBool(objDat.ExcepVentas) ? objDat.Active :
                                (objDat.SNTDateBaja > new DateTime(2001, 01, 01) & objDat.SNTDateBaja < DateTime.Now) ? false : true;
                            if (FormAction == Wpf256.Forms.Action.Insert)
                            {
                                objDat.Name = Agents[0].razon_social.ToUpper();
                                objDat.Cuit = Agents[0].cuit;
                                objDat.TaxName = Agents[0].razon_social.ToUpper();
                                objDat.AddressStreet = Agents[0].direccion.ToUpper();
                                objDat.AddressNumber = Agents[0].numero;
                                objDat.PostalCode = Agents[0].codigo_postal;
                                objDat.AddressNote = (Agents[0].entre_calle_1 + " " + Agents[0].entre_calle_2).Trim();
                                objDat.Email = Agents[0].email;
                                objDat.Phone = Agents[0].telefono;
                                Msg = Agents[0].razon_social.ToUpper() + Environment.NewLine +
                                    Agents[0].nombre_tipo_agente + Environment.NewLine +
                                    Agents[0].nombre_localidad.ToUpper() + Environment.NewLine + Environment.NewLine;
                            }
                            oBrl.UpdAnmatAgente(Agents, Wpf256.bcApplication._UserLog);
                        }
                    }
                    if (objDat.SNTDateBaja > new DateTime(2001, 01, 01))
                    {
                        if (objDat.SNTDateBaja < DateTime.Now)
                            MsgVig = "EL GLN SE ENCUENTRA DADO DE BAJA DESDE EL " + Edl256.Helper.DateToDD_MM_YY(objDat.SNTDateBaja);
                        else
                            MsgVig = "EL GLN AUN SE ENCUENTRA VIGENTE PERO SERA DADO DE BAJA EL " + Edl256.Helper.DateToDD_MM_YY(objDat.SNTDateBaja);
                    }
                    Wpf256.CustomControls.TaskDialog.Show("SE HAN ACTUALIZADO LOS DATOS DEL AGENTE", Msg + MsgVig);
                }
                catch (Exception ex)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning("NO SE PUDO CONTROLAR EL GLN", ex);
                }
            }
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

