using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO.AlfaBeta
{
    public class enAlfaBetaCommon
    {
        public int Code { get; set; }
        public string Description { get; set; }
    }

    public class enAlfaBetaBarextra
    {
        public int AlfaBetaID { get; set; }
        public string BarCode { get; set; }
    }

    public class enAlfaBetaGtin
    {
        public int AlfaBetaID { get; set; }
        public string Gtin { get; set; }
    }

    public class enAlfaBetaManextra
    {
        public string FileName { get; set; }
        public int AlfaBetaID { get; set; }
        public int ZTypeID { get; set; }
        public int TClassID { get; set; }
        public int DrugID { get; set; }
        public int DosageID { get; set; }
        public string Power { get; set; }
        public int MUnitID { get; set; }
        public int UTypeID { get; set; }
        public int AMethID { get; set; }
    }

    public class enAlfaBetaManualDat
    {
        public string FileName { get; set; }
        public string Troquel { get; set; }
        public string Name { get; set; }
        public string Detail { get; set; }
        public decimal IomaMontoFijo { get; set; }
        public string IomaUso { get; set; }
        public bool IomaCobertura { get; set; }
        public string LaboratoryName { get; set; }
        public decimal PPrice { get; set; }
        public DateTime PPriceDate { get; set; }
        /// <summary>
        /// Codigo de Tipo de Control
        /// 01-0-controlado
        /// 02-2-psicotropico lista II
        /// 03-3-psicotropico lista III
        /// 04-4-psicotropico lista IV
        /// 05-6-estupefaciente lista I
        /// 06-7-estupefaciente lista II
        /// 07-8-estupefactiente lista III
        /// 08-9-succinilcolina
        /// 09-A-venta vigilada
        /// </summary>
        public int CTypeID { get; set; }
        public bool Imported { get; set; }
        /// <summary>
        /// Codigo Tipo de Venta
        /// </summary>
        public int STypeID { get; set; }
        public bool IvaFcia { get; set; }
        public string PamiCodigoDcto { get; set; }
        public int LaboratoryID { get; set; }
        public int AlfaBetaID { get; set; }
        public bool Discontinued { get; set; }
        public string BarCode { get; set; }
        public int Units { get; set; }
        /// <summary>
        /// Codigo de Tamaño
        /// </summary>
        public int ZTypeID { get; set; }
        public bool Cold { get; set; }
        public bool Sifar { get; set; }
        public bool Gravamen { get; set; }
    }

    public class enAlfaBetaRegNueva
    {
        public int AlfaBetaID { get; set; }
        public int MDrugID { get; set; }
        public string Power { get; set; }
        public int MUnitID { get; set; }
    }
}
