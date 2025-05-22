using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppDRO.Reports.Logistica
{
    public class zplPackage : Wpf256.ZPLHelper
    {
        #region CreateZplCommand
        public override string CreateZplCommand(Edl256.cmBaseINPC Label, int CopNum)
        {
            string RetVal = "";
            try
            {
                // setear etiqueta
                RetVal += "^XA";        // inicializar
                RetVal += "^PW1000";    // ancho 10cm
                RetVal += "^CI27";      // letra ñ
                RetVal += "^FWN";       // rotacion normal, orientacion horizonal
                RetVal += "~SD30";      // darknes 30
                RetVal += "^LH0,0";     // label home
                RetVal += "^LS0";       // label shift, margen izquierdo=0
                RetVal += " ^ LT0";     // label top, margen superior=0
                RetVal += "^LL600";     // label length, 6cm
                // datos
                EdlDRO.cmPackage obj = (EdlDRO.cmPackage)Label;
                string sBultos = Edl256.Helper.StrZero(CopNum, 3) + "/" + Edl256.Helper.StrZero(obj.Boxes, 3);
                string sBarCode = obj.PackCode + Edl256.Helper.StrZero(CopNum, 3);
                string sPrioridad = Edl256.Helper.StrZero(obj.Priority, 1);
                string sGuia = obj.PackCode;
                string sDestino = obj.AgentName;
                string sDomicilio = obj.Address;
                string sLocalidad = obj.ProvCode + " " + obj.CityName.Trim() + (String.IsNullOrEmpty(obj.PostalCode) ? "" : " (CP: " + obj.PostalCode + ")");
                string sOperativa = obj.ServiceCode;
                string sTransporte = obj.CarrierName.Trim();
                int nSepTrans = ((30 - sTransporte.Length) / 2) * 26;
                string sTransSep = nSepTrans > 0 ? Edl256.Helper.StrZero(50 + nSepTrans, 3) : "50";
                string sZona = obj.CarrierZoneName;
                string sShipNote = obj.Note.Trim();
                bool lShipNote = sShipNote.Length > 0 ? true : false;
                bool lContraReembolso = obj.DeliveryPayment != null && obj.DeliveryPayment == true ? true : false;
                bool lCold = obj.ColdType > 1 ? true : false;
                string sDocsNum = obj.Docs;
                // transporte
                RetVal += "^CF0,45";
                RetVal += "^FO" + sTransSep + ",015^FD" + sTransporte + "^FS";
                // guia
                RetVal += "^CFA,15";
                RetVal += "^FO050,60^GB190,70,2^FS";
                RetVal += "^CFA,22";
                RetVal += "^FO110,70^FDGUIA^FS";
                RetVal += "^CFO,24";
                RetVal += "^FO052,95^FD" + sGuia + "^FS";
                RetVal += "^BY2,0,70";
                RetVal += "^FO255,60^BC,N,Y^FD" + sBarCode + "^FS";
                RetVal += "^CFA,15STM";
                RetVal += "^FO630,60^GB180,70,2^FS";
                RetVal += "^CFA,22";
                RetVal += "^FO680,70^FDBULTOS^FS";
                RetVal += "^CFA,24";
                RetVal += "^FO660,95^FD" + sBultos + "^FS";
                RetVal += "^CFA,20";
                RetVal += "^FO050,160^FDREMITOS:" + sDocsNum + "^FS";
                RetVal += "^FO050,180^GB755,1,3^FS";
                // destino
                RetVal += "^CF0,50";
                RetVal += "^FO050,200^FD" + sDestino + "^FS";
                RetVal += "^CFA,15";
                RetVal += "^FO755,200^GB50,90,2^FS";
                RetVal += "^CFA,50";
                RetVal += "^FO765,220^FD" + sPrioridad + "^FS";
                RetVal += "^CFA,24";
                RetVal += "^FO050,260^FD" + sDomicilio + "^FS";
                RetVal += "^FO050,290^FD" + sLocalidad + "^FS";
                RetVal += "^FO050,360^GB755,1,3^FS";
                if (lShipNote)
                {
                    RetVal += "^CFA,15";
                    if (sShipNote.Length > 60)
                    {
                        RetVal += "^FO050,320^FDOBS:" + sShipNote.Substring(0, 60) + "^FS";
                        RetVal += "^FO050,340^FD    " + sShipNote.Substring(60, sShipNote.Length - 60) + "^FS";
                    }
                    else RetVal += "^FO050,330^FDOBS:" + sShipNote + "^FS";
                }
                // drogueria
                RetVal += "^FO150,380^GFA,3200,3200,32" + GetImage1();
                RetVal += "^FO050,380^GFA,1300,1300,13" + GetImage2();
                RetVal += "^CFA,15";
                RetVal += "^FO475,410^FDBv. 27 DE FEBRERO 1152^FS";
                RetVal += "^FO405,430^FDTel:(341) 4822727-4815353-4852511^FS";
                RetVal += "^FO435,450^FD(S2000FAY) ROSARIO-SANTA FE^FS";
                // finalizar impresion
                RetVal += "^XZ";
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region Image
        private string GetImage1()
        {
            string RetVal = "";
            RetVal += ",,:::01FL0FEL07CL07EJ0380EJ07F8I01F8J038J01C,03FFK0FFCJ03FFK03FF8I0381EJ0FFCI03FFJ03CJ03E,03FFCJ0FFEJ07FF8J07FF8I0381EJ0FFCI03FF8I03CJ03F,03CFEJ0F7EJ0FC7CJ0FC18I0381EJ0FK03CFCI03CJ03F,03C3EJ0F1EJ0F03EI01FL";
            RetVal += "'0381EJ0FK03C7CI03CJ07F8,03C1FJ0F1EI01F01EI01FL0381EJ0FK03C3CI03CJ07F8,03C0FJ0F1EI01E01EI01EL0381EJ0FK03C78I03CJ0F78,03C0FJ0FFEI01E01EI01E3F8I0381EJ0FF8I03FF8I03CJ0F3C,03C0FJ0FF8I01E01EI01E3F8I0381EJ0FF8I03FFJ03CJ0F3";
            RetVal += "C,03C0FJ0FF8I01E01EI01E3F8I0381EJ0FF8I03FFJ03CI01E3C,03C0FJ0F7CI01E01EI01E078I0381EJ0FK03CFJ03CI01FFE,03C1FJ0F3CI01F01EI01E078I03C1EJ0FK03CF8I03CI03FFE,03C3EJ0F1EJ0F03EI01F078I03C1EJ0FK03C78I03CI03IF,03C7EJ0F1EJ0F87";
            RetVal += "CJ0F878I03E3EJ0FK03C78I03CI03C0F,03FFCJ0F1FJ07FFCJ0IF8I03FFCJ0FFCI03C3CI03CI0780F,03FF8J0F0FJ03FF8J03FF8I01FFCJ0FFCI03C3CI03CI078078,03FCK0F0FK0FEL0FFK07FK0FFCI03C3CI038I078078,,::::::03hXFE,03hYF,::,::::W03IFO07FEO";
            RetVal += "0IF8,03LFEM03KFM07IFCM0KF8I0F1EK078E,03MFEK01LFCK03KFL07KFEI0FFEK0IF,03NF8J07MFK07KF8J01MF800FFEK0IF,03NFEI01NFCI01LFCJ07FFE007FC00FFEK0IF,03IFE7JFI03IF007FFEI03FFE01FEJ0IFJ0FF00FFEK0IF,03IF007IF8007FF8001IFI07FF800";
            RetVal += "7FI03FFEJ03F80FFEK0IF,03IF001IF800IFJ07FF800IFI03FI07FF8J01FC0FFEK0IF,03IF001IFC01FFEJ03FFC00IFI01F800IFL0FE0FFEK0IF,03IFI0IFC03FFCJ01FFE01IFI01FI0IFL07E0FFEK0IF,03IFI07FFC07FF8K0IF01FFEJ0E001FFEL0380FFEK0IF,03IFI07";
            RetVal += "FFE0IFL0IF01FFEM03FFCO0FFEK0IF,03IFI07FFE0IFL07FF81FFEM07FFCO0FFEK0IF,03IFI07FFE1FFEL07FF81IFM07FF8O0FFEK0IF,03IFI07FFC1FFEL03FFC1IFM0IF8O0FFEK0IF,03IFI07FFC3FFEL03FFC1IF8L0IF8O0FFEK0IF,03IFI0IFC3FFCL03FFC1IFCL0IFP0";
            RetVal += "FFEK0IF,03IFI0IF83FFCL01FFE1JFK01IFP0FFEK0IF,03IF001IF07FFCL01FFE1JFCJ01IFP0FFEK0IF,03IF001FFE07FFCL01FFE0KFJ01FFEP0FFEK0IF,03IF007FFC07FF8L01FFE0KFCI01FFEP0FFEK0IF,03IF00IF807FF8L01IF07KFI03FFEP0QF,03MFE00IF8L01IF0";
            RetVal += "3KFC003FFEP0QF,03LFEI0IF8L01IF01KFE003FFEP0QF,03LFCI0IF8L01IF00LF803FFEP0QF,03MFE00IF8L01IF007KFC03FFEP0QF,03NF80IF8L01IF003KFE03FFEP0QF,03IF01IFE0IF8L01IFI0LF03FFEP0FFEK0IF,03IF003IF0IF8L01IFI03KF83FFEP0FFEK0IF,03I";
            RetVal += "F001IF8IF8L01IFJ0KFC3FFEP0FFEK0IF,03IFI0IFC7FF8L01IFJ03JFC3FFEP0FFEK0IF,03IFI07FFE7FF8L01FFEK0JFE3FFEP0FFEK0IF,03IFI07FFE7FF8L03FFEK03IFE3FFEP0FFEK0IF,03IFI07IF7FF8L03FFEL0IFE1FFEP0FFEK0IF,03IFI03IF7FF8L03FFEL07FFE1";
            RetVal += "IFP0FFEK0IF,03IFI03IF3FFCL03FFCL03FFE1IFP0FFEK0IF,03IFI03IF3FFCL07FFCL01FFE0IFN060FFEK0IF,03IFI03IF3FFCL07FF8L01FFE0IF8M0F8FFEK0IF,03IFI03IF1FFEL0IF8M0FFE0IF8M0FCFFEK0IF,03IFI07IF1FFEL0IFN0FFE07FFCL01F8FFEK0IF,03IFI";
            RetVal += "07FFE0IFK01IFN0FFE03FFCL03F8FFEK0IF,03IFI0IFE0IFK01FFE0038J0FFC03FFEL07F0FFEK0IF,03IFI0IFC07FF8J03FFC007CI01FFC01IFL0FE0FFEK0IF,03IF001IFC03FFCJ07FF800FEI01FF800IF8J03FC0FFEK0IF,03IF007IF801FFEJ0IFI0FFI03FFI07FFCJ07";
            RetVal += "F80FFEK0IF,03IF01JFI0IF8003FFEI07F8007FFI03IFI01FF00FFEK0IF,03NFEI07FFE00IFCI03FE01FFEI01IFC00FFE00FFEK0IF,03NF8I03NFJ01LF8J07MF800FFEK0IF,03MFEK0MFEK0LFK03LFEI0FFEK0IF,03MFL03LF8K03JFCL0LF8I0FFEK0IF,01LFN07JFCM0JFM";
            RetVal += "01JFCJ0FFEK07FF,W07FFCN03FFO01FFC,,::::::::::^FS";
            return RetVal;
        }
        private string GetImage2()
        {
            string RetVal = "";
            RetVal += ",,P01F,N01KF,M03MF,L01OF,L07FF8I07FFC,K03FFL07FF8,K0FF8M0FFE,J03FEN01FF,J07FP07FC,I01FCP01FF,I03F8Q07F8,I0FER03FC,001FCS0FF,003FT07F8,007ET03FC,00FCT01FE,01F8U0FF,03FV07F8,07EV03FC,0FCV01FE,1F8W0FE,1F8W07F,";
            RetVal += "3FJ03PFC003F8,7EJ07QF803FC,7CJ07QFE01FC,FK07RF00FE,V07FF00FE,V03FF807F,:N0FF1FFI03FF003F8,:N0FF1FFI03FE001FC,N0FF1FFI03FC001FC,N0FF1FFI07F8001FC,N0FF1FFI0FFJ0FE,N0FF1FF001FEJ0FE,N0FF1FF007F8J0FE,N0FF1FF01FEK07F,N0FF1";
            RetVal += "FF07FCK07F,N0FF1FF1FFL07F,K0KF1JFC0FJ07F,J07KF1JF03F8I07F,I01LF1IFC03FEI07F,I03FF87FF1FFE003FFI03F,I0FFC01FF1FFI01FF8003F8,001FFI0FF1FFJ0FFC003F8,003FEI0FF1FFJ07FE003F8,003FCI0FF1FFJ03FF003F8,007F8I0FF1FFJ01FF003F8,0";
            RetVal += "0FF8I0FF1FFJ01FF803F8,00FFJ0FF1FFK0FF803F8,00FFJ0FF1FFK0FF803F,01FFJ0FF1FFK07FC07F,01FEJ0FF1FFK07FC07F,::01FEJ0FF1FFK0FF807F,01FEJ0FF1FFK0FF80FF,01FEJ0FF1FFJ01FF80FE,01FFJ0FF1FFJ03FF80FE,01FFJ0FF1FFJ07FF00FE,00FFJ0FF";
            RetVal += "1FFJ0IF01FC,00FF8I0FF1FFI01FFE01FC,00FFCI0FF1FFI07FFC03FC,007FEI0FF1NF803F8,003FF001FF0MFE003F8,003FFC01FF0MF8007F,001IF83FF87KF8I0FF,I0MF8P0FE,I03LFEO01FE,I01MFI0CK01FC,J07OFCK03FC,K07NFCK07F8,g0FF,:Y01FE,Y03FC,Y07F";
            RetVal += "8,Y0FF,X01FE,X07FC,X0FF8,W01FF,W07FE,W0FF8,V03FF,V0FFC,U07FF8,T01FFE,N04J01IF8,M01FF807IFC,M07NF,M01MF,N01KF,,::::^FS";
            return RetVal;
        }
        #endregion
    }
}
