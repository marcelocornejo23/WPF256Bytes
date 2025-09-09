using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    /// <summary>
    /// Antes le habia puesto a la clase el nombre cmDocs, la podia difenciar de la
    /// clase base por el assembly Edl256.cmDocs y EdlDRO.cmDocs
    /// pero al tener el mismo nombre cmDocs da el error 
    /// There was an error reflecting type
    /// en XmlSerializer xmlSerializer = new XmlSerializer(objectType);
    /// que se utiliza en SerializeINPCToXML
    /// si se consulta en la exception en innerexception
    /// dice que falla por que la clase base y la derivada tienen el mismo nombre
    /// por eso EdlDRO.cmDocs lo cambie a EdlDRO.cmDroDocs
    /// </summary>
    public class cmDroDocs : Edl256.cmDocs
    {
        private int _stockid;
        private int _laboratoryid;
        private int _minexpmonth = 3;
        private int _maxexpmonth = 18;
        private bool _priceunit;
        private bool _pricecost;
        public int StockID
        {
            get { return _stockid; }
            set { _stockid = value; RaisePropertyChanged("StockID"); }
        }
        public int LaboratoryID
        {
            get { return _laboratoryid; }
            set { _laboratoryid = value; RaisePropertyChanged("LaboratoryID"); }
        }
        public int MinExpMonth
        {
            get { return _minexpmonth; }
            set { _minexpmonth = value; RaisePropertyChanged("MinExpMonth"); }
        }
        public int MaxExpMonth
        {
            get { return _maxexpmonth; }
            set { _maxexpmonth = value; RaisePropertyChanged("MaxExpMonth"); }
        }

        [Edl256.Help(HelpText = "NotQuery")]
        public bool PriceUnit
        {
            get { return _priceunit; }
            set { _priceunit = value; RaisePropertyChanged("PriceUnit"); }
        }
        [Edl256.Help(HelpText = "NotQuery")]
        public bool PriceCost
        {
            get { return _pricecost; }
            set { _pricecost = value; RaisePropertyChanged("PriceCost"); }
        }

        #region ReportFileName
        public override string ReportFileName()
        {
            return DocTyp + "_" + Edl256.Helper.StrZero(DocID, 8);
        }
        #endregion
    }
}
