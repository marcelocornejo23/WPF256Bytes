using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace wsAlfaBeta
{
    public class Brl
    {
        #region GetServiceParams
        public string GetServiceParams(Service obj)
        {
            string RetVal = "";
            try
            {
                Dal oDal = new Dal();
                DataTable dt = oDal.GetServiceParams(obj.ServiceID);
                foreach (DataRow dr in dt.Rows)
                {
                    obj.ServiceName = dr["Name"].ToString().Trim();
                    obj.LogResponse = dr["LogResponse"].ToString().Trim();
                    obj.Notifications.Add(new Notification()
                    {
                        Email = dr["Email"].ToString().Trim(),
                        NotifyOk = Convert.ToBoolean(dr["NotifyOk"]),
                        NotifyErr = Convert.ToBoolean(dr["NotifyErr"])
                    });
                }
            }
            catch (Exception ex)
            {
                RetVal = ex.Message;
            }
            return RetVal;
        }
        #endregion

        #region UpdServiceLogs
        public string UpdServiceLog(ServiceLog Obj)
        {
            string RetVal = "";
            try
            {
                string XmlPath = "ServiceLog";
                string XmlData = HelperBase.SerializeObjectToXML(Obj);
                Dal oDal = new Dal();
                RetVal = oDal.UpdServiceLogs(XmlPath, XmlData);
            }
            catch (Exception ex)
            {
                RetVal = ex.Message;
            }
            return RetVal;
        }
        #endregion

        #region UpdAlfaBeta
        public string UpdAlfaBAeta(bool BaseCompleta, string FilePath, string PathNode, string UserLog)
        {
            string RetVal = "";
            try
            {
                XmlDocument XmlDoc = null;
                string XmlPathProd = "ArrayOfArticulo/articulo";
                string XmlPathList = "ArrayOfRegistro/registro";
                string XmlArticulos = ""; string XmlLaborato = ""; string XmlTipoVen = "";
                string XmlTamanio = ""; string XmlFormas = ""; string XmlVia = "";
                string XmlMonodro = ""; string XmlAcciones = ""; string XmlNuevaDro = "";
                string XmlPotencia = ""; string XmlCantidad = ""; string XmlControl = "";

                #region ObjRegs
                XmlDoc = new XmlDocument();
                XmlDoc.Load(FilePath);
                if (BaseCompleta)
                {
                    XmlArticulos = ObjProdToXml(BaseCompleta, XmlDoc, PathNode, "articulos");
                    XmlLaborato = ObjRegsToXml(XmlDoc, PathNode, "Laborato");
                    XmlTipoVen = ObjRegsToXml(XmlDoc, PathNode, "TipoVen");
                    XmlTamanio = ObjRegsToXml(XmlDoc, PathNode, "Tamanio");
                    XmlFormas = ObjRegsToXml(XmlDoc, PathNode, "Formas");
                    XmlVia = ObjRegsToXml(XmlDoc, PathNode, "Via");
                    XmlMonodro = ObjRegsToXml(XmlDoc, PathNode, "Monodro");
                    XmlAcciones = ObjRegsToXml(XmlDoc, PathNode, "Acciones");
                    XmlNuevaDro = ObjRegsToXml(XmlDoc, PathNode, "NuevaDro");
                    XmlPotencia = ObjRegsToXml(XmlDoc, PathNode, "Potencia");
                    XmlCantidad = ObjRegsToXml(XmlDoc, PathNode, "Cantidad");
                    XmlControl = ObjRegsToXml(XmlDoc, PathNode, "Control");
                }
                else
                {
                    XmlPathProd = "ArrayOfLog/log";
                    DataSet ds = new dsLogMF();
                    XmlArticulos = ObjProdToXml(BaseCompleta, XmlDoc, PathNode, "logsMF", ds.Tables[0]);
                }
                #endregion

                Dal oDal = new Dal();
                RetVal = oDal.UpdAlfaBeta(BaseCompleta, XmlPathProd, XmlPathList,
                    XmlArticulos, XmlLaborato, XmlTipoVen,
                    XmlTamanio, XmlFormas, XmlVia,
                    XmlMonodro, XmlAcciones, XmlNuevaDro,
                    XmlPotencia, XmlCantidad, XmlControl,
                    UserLog);
            }
            catch (Exception ex)
            {
                RetVal = ex.Message;
            }
            return RetVal;
        }
        #endregion

        #region ObjProdToXml
        /// <summary>
        /// Valor del Campo Tipo
        /// P       - modificacion de precio
        /// A,M,R   - alta, modificacion o rehabilitacion
        /// B       - baja
        /// T,C,D   - alta, modificacion, baja de tablas adicionales
        /// </summary>
        /// <param name="BaseCompleta"></param>
        /// <param name="XmlDoc"></param>
        /// <param name="PathNode"></param>
        /// <param name="Node"></param>
        /// <param name="dtLog"></param>
        /// <returns></returns>
        private string ObjProdToXml(bool BaseCompleta, XmlDocument XmlDoc, string PathNode, string Node, DataTable dtLog=null)
        {
            string Xml = "";
            try
            {
                List<articulo> ObjRegs = new List<articulo>();
                string XmlData = XmlDoc.SelectSingleNode(PathNode + Node).InnerXml;
                DataTable dt = HelperBase.XmlSingleNodeToDataTable(XmlData, dtLog);
                foreach (DataRow dr in dt.Rows)
                {
                    string tipo = "X";
                    string log = "";
                    if (!BaseCompleta)
                    {
                        tipo = dr["tipo"].ToString();
                        log = dr["log"].ToString();
                    }
                    if (tipo == "T" || tipo == "C" || tipo == "D")
                    {

                    }
                    else
                    {
                        articulo art = new articulo()
                        {
                            log = log,
                            tipo = tipo,
                            id = Convert.ToInt32(dr["reg"].ToString().Trim()),
                        };
                        if (tipo == "X" || tipo == "A" || tipo == "M" || tipo == "R" || tipo == "P")
                        {
                            art.vigencia = Convert.ToDateTime(dr["vig"].ToString().Trim());
                            art.preciopublico = Convert.ToDecimal(dr["prc"].ToString().Trim()) / 100;
                            art.troquel = "";
                            art.codigobarras = "";
                            art.gtin = "";
                        }
                        if (tipo == "X" || tipo == "A" || tipo == "M" || tipo == "R")
                        {
                            art.producto = dr["nom"].ToString().Trim().ToUpper();
                            art.presentacion = dr["pres"].ToString().Trim().ToUpper();
                            art.troquel = dr["tro"].ToString().Trim().ToUpper();
                            art.codigobarras = dr["bar"].ToString().Trim().ToUpper();
                            art.gtin = dr["gtin"].ToString().Trim().ToUpper();
                            art.idlaboratorio = Convert.ToInt32(dr["labo"].ToString().Trim());
                            art.idtipoven = Convert.ToInt32(dr["tipov"].ToString().Trim());
                            art.idcontrol = Convert.ToInt32(dr["salud"].ToString().Trim());
                            art.idtamanio = Convert.ToInt32(dr["tam"].ToString().Trim());
                            art.idforma = Convert.ToInt32(dr["for"].ToString().Trim());
                            art.idvia = Convert.ToInt32(dr["via"].ToString().Trim());
                            art.idmonodroga = Convert.ToInt32(dr["dro"].ToString().Trim());
                            art.idaccion = Convert.ToInt32(dr["acc"].ToString().Trim());
                            art.potencia = dr["pot"].ToString().Trim().ToUpper();
                            art.idpotencia = Convert.ToInt32(dr["upot"].ToString().Trim());
                            art.unidades = Convert.ToInt32(dr["uni"].ToString().Trim());
                            art.idcantidad = Convert.ToInt32(dr["uuni"].ToString().Trim());
                            art.activo = dr["est"].ToString().Trim().ToUpper() == "I" ? false : true;
                            art.importado = dr["imp"].ToString().Trim().ToUpper() == "N" ? false : true;
                            art.frio = dr["hel"].ToString().Trim().ToUpper() == "N" ? false : true;
                            art.iva = dr["iva"].ToString().Trim().ToUpper() == "N" ? false : true;
                            art.gravamen = dr["grav"].ToString().Trim().ToUpper() == "N" ? false : true;
                            art.celiaco = dr["cel"].ToString().Trim().ToUpper() == "N" ? false : true;
                        }
                        ObjRegs.Add(art);
                    }
                }
                Xml = HelperBase.SerializeObjectToXML(ObjRegs);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Xml;
        }
        #endregion

        #region ObjRegsToXml
        private string ObjRegsToXml(XmlDocument XmlDoc, string PathNode, string Node)
        {
            string Xml = "";
            try
            {
                List<registro> ObjRegs = new List<registro>();
                string XmlData = XmlDoc.SelectSingleNode(PathNode + Node).InnerXml;
                DataTable dt = HelperBase.XmlSingleNodeToDataTable(XmlData);
                foreach (DataRow dr in dt.Rows)
                {
                    registro reg = new registro()
                    {
                        id = Convert.ToInt32(dr["id"].ToString().Trim()),
                        des = dr["des"].ToString().Trim().ToUpper()
                    };
                    ObjRegs.Add(reg);
                }
                Xml = HelperBase.SerializeObjectToXML(ObjRegs);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Xml;
        }
        #endregion
    }
}
