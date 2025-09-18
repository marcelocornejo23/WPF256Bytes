using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bdl256.ApiCamoyte
{
    #region LoginResponse
    public class LoginResponse : Bdl256.LoginResponse
    {
        public int CodDrog { get; set; }
    }
    #endregion

    #region AutorizacionRequest
    public class AutorizacionRequest
    {
        public int oper { get; set; }
        public string fcomu { get; set; }
    }
    #endregion

    #region AutorizacionResponse
    public class AutorizacionResponse
    {
        public int ID { get; set; }
        public string Estado { get; set; }
        public string Convenio { get; set; }
        public int Cod_Drog { get; set; }
        public string NroAfiliado { get; set; }
        public string Afiliado { get; set; }
        public string CodFar { get; set; }
        public string Farmacia { get; set; }
        public string Receta { get; set; }
        public string CodAuto { get; set; }
        public string Fcomu { get; set; }
        public string Freceta { get; set; }
        public int Troquel1 { get; set; }
        public int Cantidad1 { get; set; }
        public string Medicamento1 { get; set; }
        public int Troquel2 { get; set; }
        public int Cantidad2 { get; set; }
        public string Medicamento2 { get; set; }
        public string GTIN1 { get; set; }
        public string GTIN2 { get; set; }
        public string AlfaBeta1 { get; set; }
        public string AlfaBeta2 { get; set; }
        public string RecetaCompleta { get; set; }
        public string IdRef { get; set; }
        public string Archivo { get; set; }
        public int TotalLinea { get; set; }
    }
    #endregion

    #region AutorizacionConfirmarRequest
    public class AutorizacionConfirmarRequest
    {
        public int[] ids { get; set; }
    }
    #endregion

    #region AutorizacionConfirmadaResponse
    public class AutorizacionConfirmadaResponse
    {
        public int ID { get; set; }
        public string Receta { get; set; }
        public string Estado { get; set; }
    }
    #endregion

    #region RemitoEntregaRequest
    public class RemitoEntregaRequest
    {
        public string Coddrog { get; set; }
        public string Oper { get; set; }
        public string NroAfiliado { get; set; }
        public string Afiliado { get; set; }
        public string CodFar { get; set; }
        public string Farmacia { get; set; }
        public string Receta { get; set; }
        public string CodAuto { get; set; }
        public string Freceta { get; set; }
        public string Fcomu { get; set; }
        public string Troquel1 { get; set; }
        public string Cantidad1 { get; set; }
        public string Medicamento1 { get; set; }
        public string Troquel2 { get; set; }
        public string Cantidad2 { get; set; }
        public string Medicamento2 { get; set; }
        public string FEntrega { get; set; }
        public string Remito { get; set; }
        public string CodAlfaRP1 { get; set; }
        public string CodAlfaRP2 { get; set; }
        public string IdRef { get; set; }
        public string RecetaComp { get; set; }
        public string RecetaString { get; set; }
    }
    #endregion

    #region RemitoEntregaResponse
    public class RemitoEntregaResponse
    {
        public string Estado { get; set; }
        public string Receta { get; set; }

        [JsonProperty("Remito")]
        public string Remito { get; set; } // Evito chocar con el nombre de la clase "Remito"

        public List<RemitoEntregaResponseErrorDetalle> Errores { get; set; }
    }

    public class RemitoEntregaResponseErrorDetalle
    {
        public int NroError { get; set; }
        public string Error { get; set; }
        public string Valor { get; set; }

        // Algunos errores devuelven "Campo", otros "Medicamento" y "AlfaBeta"
        public string Campo { get; set; }
        public string Medicamento { get; set; }
        public string AlfaBeta { get; set; }
    }
    #endregion

    #region AnulacionRequest
    public class AnulacionRequest
    {
        public int Oper { get; set; }
        public int CodDrog { get; set; }
        public string Receta { get; set; }   
        public string Remito { get; set; }
        public string Abeta1 { get; set; }
        public string Abeta2 { get; set; }
        public string FEntrega { get; set; } // formato "yyyyMMdd"
    }
    #endregion

    #region AnulacionResponse
    public class AnulacionResponse
    {
        public string Estado { get; set; }
        public string Receta { get; set; }
        public string RemitoAnulado { get; set; }
        public int Oper { get; set; }
        public int CodDrog { get; set; }
        public string FEntrega { get; set; }
        public string Abeta1 { get; set; }
        public string Abeta2 { get; set; }
    }
    #endregion

    #region TrazabilidadRequest
    public class TrazabilidadRequest
    {
        public int Oper { get; set; }
        public int Coddrog { get; set; }
        public string Receta { get; set; }
        public string Serie { get; set; }
        public string Gtin { get; set; }
        public string Lote { get; set; }
        public string CodFarGLN { get; set; }
        public string Alfabeta { get; set; }
        public string Troquel { get; set; }
        public string Medicamento { get; set; }
        public string CodFar { get; set; }
        public string Farmacia { get; set; }
        public string Comprobante { get; set; }
        public string Fcomprobante { get; set; }
        public string TipoComprobante { get; set; }
        public string FVencimiento { get; set; }
        public string FCompOrigen { get; set; }
        public string ComprobanteOrigen { get; set; }
    }

    #endregion

    #region TrazabilidadResponse
    public class TrazabilidadResponse
    {
        public string Estado { get; set; }
        public string Receta { get; set; }
        public string Serie { get; set; }
        public string Comprobante { get; set; }
        public long IdRespuesta { get; set; }
        public List<string> Errores { get; set; }  // Puede ser null si Estado es "OK"
    }
    #endregion

    #region RemitoPendienteRequest
    public class RemitoPendienteRequest
    {
        public int Oper { get; set; }
        public int CodDrog { get; set; }
        public string FechaComunicacionDesde { get; set; }
        public string FechaComunicacionHasta { get; set; }
    }
    #endregion

    #region RemitoPendienteResponse
    public class RemitoPendienteResponse
    {
        public int Oper { get; set; }
        public int CodDrog { get; set; }
        public DateTime FechaComunicacion { get; set; }
        public string Receta { get; set; }
        public string NroAfiliado { get; set; }
        public string Afiliado { get; set; }
        public string CodFar { get; set; }
        public string Farmacia { get; set; }
        public string CodAuto { get; set; }
        public DateTime Freceta { get; set; }
        public string Medicamento1 { get; set; }
        public string Troquel1 { get; set; }
        public int Cantidad1 { get; set; }
        public string Medicamento2 { get; set; }
        public string Troquel2 { get; set; }
        public int Cantidad2 { get; set; }
        public string Remito { get; set; }
        public int DiasAtraso { get; set; }
    }
    #endregion

    #region TrazabilidadPendienteRequest
    public class TrazabilidadPendienteRequest
    {
        public int Oper { get; set; }
        public int CodDrog { get; set; }
        public string FechaComunicacionDesde { get; set; }
        public string FechaComunicacionHasta { get; set; }
    }
    #endregion

    #region TrazabililidadPendienteResponse
    public class TrazabilidadPendienteResponse
    {
        public string Convenio { get; set; }
        public string Drogueria { get; set; }
        public int Oper { get; set; }
        public int CodDrog { get; set; }
        public long Receta { get; set; }
        public DateTime Fcomu { get; set; }

        public int AlfaBeta1 { get; set; }
        public string Medicamento1 { get; set; }
        public string Laboratorio1 { get; set; }
        public int Cantidad1 { get; set; }

        public int AlfaBeta2 { get; set; }
        public string Medicamento2 { get; set; }
        public string Laboratorio2 { get; set; }
        public int Cantidad2 { get; set; }

        public int DiasAtraso { get; set; }
    }
    #endregion

    #region ImagenRequest
    public class ImagenRequest
    {
        public int CodDrog { get; set; }
        public int Oper { get; set; }
        public string Receta { get; set; }
        public string NroComprobante { get; set; }
        public string TipoComprobante { get; set; }
        public string Imagen { get; set; } // Imagen en base64
    }
    #endregion

    #region ImagenResponse
    public class ImagenItemResponse
    {
        public string Estado { get; set; }
        public string Receta { get; set; }
        public string NroComprobante { get; set; }
    }
    public class ImagenResponse
    {
        public List<ImagenItemResponse> Respuesta { get; set; }
    }
    #endregion

    #region NotificacionRequest
    public class NotificacionRequest
    {
        public int IdAutorizacion { get; set; }
        public int Oper { get; set; }
        public int CodDrog { get; set; }
        public string Receta { get; set; }
        public int RP { get; set; }
        public int AlfaBeta { get; set; }
        public int Cantidad { get; set; }
        public string FechaTope { get; set; } // Formato: "yyyyMMdd"
    }
    #endregion

    #region NotificacionResponse
    public class NotificacionResponse
    {
        public string Estado { get; set; }
        public int Id { get; set; }
    }
    #endregion

    #region MedicamentoResponse
    public class MedicamentoResponse
    {
        public string Medicamento { get; set; }
        public string Presentacion { get; set; }
        public string Troquel { get; set; }
        public string IdAlfaBeta { get; set; }
        public string GTIN { get; set; }
    }
    #endregion

    #region FarmaciaResponse
    public class FarmaciaResponse
    {
        public string codFar { get; set; }
        public string convenio { get; set; }
        public string gln { get; set; }
        public string cuit { get; set; }
        public string farmacia { get; set; }
        public string direccion { get; set; }
        public string nroDir { get; set; }
        public string cp { get; set; }
        public string provinciaFar { get; set; }
        public string localidadFar { get; set; }
        public string telefonoFar { get; set; }
    }
    #endregion

    #region ConvenioResponse
    public class ConvenioResponse
    {
        public int cod_Oper { get; set; }
        public string convenio { get; set; }
    }
    #endregion


    #region Data
    public class Data
    {
        #region GetRemitosEntregas
        public List<RemitoEntregaRequest> GetRemitosEntregas(string CodDrog, string Oper)
        {
            List<RemitoEntregaRequest> oCollection = new List<RemitoEntregaRequest>();
            oCollection.Add(new RemitoEntregaRequest()
            {
                Coddrog = CodDrog,
                Oper = Oper,
                NroAfiliado = "15021387310100",
                Afiliado = "AYALA ZULEMA CARMEN",
                CodFar = "9991456100004",
                Farmacia = "BARRIENTOS",
                Receta = "8252024131723",
                CodAuto = "27240099",
                Freceta = "20250717",
                Fcomu = "20250811",
                Troquel1 = "596455",
                Cantidad1 = "3",
                Medicamento1 = "IDELARA 2.5 mg comp.rec.x 30",
                Troquel2 = "",
                Cantidad2 = "",
                Medicamento2 = "",
                FEntrega = "20250811",
                Remito = "0000503243978",
                CodAlfaRP1 = "45709",
                CodAlfaRP2 = "",
                IdRef = "5471672",
                RecetaComp = "",
                RecetaString = "8252024131723"
            });
            oCollection.Add(new RemitoEntregaRequest()
            {
                Coddrog = CodDrog,
                Oper = Oper,
                NroAfiliado = "",
                Afiliado = "XX",
                CodFar = "9991513500006",
                Farmacia = "AGUIRRE",
                Receta = "8251823668133",
                CodAuto = "28960005",
                Freceta = "20250729",
                Fcomu = "20250811",
                Troquel1 = "6554131",
                Cantidad1 = "1",
                Medicamento1 = "BIKTARVY comp.rec.x 30",
                Troquel2 = "",
                Cantidad2 = "",
                Medicamento2 = "",
                FEntrega = "20250811",
                Remito = "0000503243980",
                CodAlfaRP1 = "56051",
                CodAlfaRP2 = "",
                IdRef = "5471674",
                RecetaComp = "",
                RecetaString = "8251823668133"
            });
            oCollection.Add(new RemitoEntregaRequest()
            {
                Coddrog = CodDrog,
                Oper = Oper,
                NroAfiliado = "14025104240401",
                Afiliado = "BARRETO SANDRA PATRICIA",
                CodFar = "9990981300002",
                Farmacia = "VIANO",
                Receta = "8252103362307",
                CodAuto = "29000432",
                Freceta = "20250806",
                Fcomu = "20250811",
                Troquel1 = "3186431",
                Cantidad1 = "1",
                Medicamento1 = "CICLOFOSFAMIDA MARTIAN 1000 mg iny.f.a.x 1",
                Troquel2 = "3385841",
                Cantidad2 = "3",
                Medicamento2 = "DOXTIE 50 mg iny.f.a.x 1",
                FEntrega = "20250811",
                Remito = "0000503244001",
                CodAlfaRP1 = "16931",
                CodAlfaRP2 = "12995",
                IdRef = "5471695",
                RecetaComp = "",
                RecetaString = "8252103362307  "
            });
            return oCollection;
        }
        #endregion

        #region GetAnulaciones
        public List<AnulacionRequest> GetAnulaciones(int CodDrog, int Oper)
        {
            List<AnulacionRequest> oCollection = new List<AnulacionRequest>();
            oCollection.Add(new AnulacionRequest()
            {
                CodDrog = CodDrog,
                Oper = Oper,
                Receta = "8252024131723",
                Remito = "0000503243978",
                Abeta1 = "45709",
                Abeta2 = "",
                FEntrega = "20250811"
            });
            oCollection.Add(new AnulacionRequest()
            {
                CodDrog = CodDrog,
                Oper = Oper,
                Receta = "8252103362307",
                Remito = "0000503244001",
                Abeta1 = "16931",
                Abeta2 = "12995",
                FEntrega = "20250811"
            });
            return oCollection;
        }
        #endregion

        #region GetTrazabilidad
        public List<TrazabilidadRequest> GetTrazabilidad(int CodDrog, int Oper)
        {
            List<TrazabilidadRequest> oCollection = new List<TrazabilidadRequest>();
            oCollection.Add(new TrazabilidadRequest()
            {
                Oper = Oper,
                Coddrog = CodDrog,
                Receta = "8252024131723",
            });
            return oCollection;
        }
        #endregion

        #region GetImagenesRemitos
        public List<ImagenRequest> GetImagenesRemitos(int CodDrog, int Oper)
        {
            List<ImagenRequest> oCollection = new List<ImagenRequest>();
            oCollection.Add(new ImagenRequest()
            {
                Oper = Oper,
                Receta = "8252024131723",
            });
            return oCollection;
        }
        #endregion

        #region GetNotificaciones
        public List<NotificacionRequest> GetNotificaciones(int CodDrog, int Oper)
        {
            List<NotificacionRequest> oCollection = new List<NotificacionRequest>();
            oCollection.Add(new NotificacionRequest()
            {
                IdAutorizacion= 5471672,
                CodDrog = CodDrog,
                Oper = Oper,
                Receta = "8252024131723",
                RP=1,
                AlfaBeta = 45709,
                Cantidad =3,
                FechaTope = "20250811"
            });
            oCollection.Add(new NotificacionRequest()
            {
                IdAutorizacion = 5471674,
                CodDrog = CodDrog,
                Oper = Oper,
                Receta = "8251823668133",
                RP = 1,
                AlfaBeta = 56051,
                Cantidad = 1,
                FechaTope = "20250811"
            });
            return oCollection;
        }
        #endregion
    }
    #endregion
}
