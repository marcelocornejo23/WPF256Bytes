using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    public class dgParIngBrutos : Edl256.dgRow
    {
        #region Validation Unique
        private string _provinceid;
        public string ProvinceID
        {
            get { return _provinceid; }
            set
            {
                _provinceid = value;
                RaisePropertyChanged("ProvinceID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return ProvinceID;
            }
        }
        #endregion
        public string ProvinceName { get; set; }
        public string AccVtaID { get; set; }
        public string AccVtaName { get; set; }
        public bool AgentPer { get; set; }
        public bool AgentRet { get; set; }
        public bool ExentPer { get; set; }
        public bool ExentRet { get; set; }
        public int TaxPerID { get; set; }
        public string TaxPerName { get; set; }
        public int TaxRetID { get; set; }
        public string TaxRetName { get; set; }
        public decimal Tasa1Per { get; set; }
        public decimal IMin1Per { get; set; }
        public decimal Tasa2Per { get; set; }
        public decimal IMin2Per { get; set; }
        public decimal Tasa1Ret { get; set; }
        public decimal IMin1Ret { get; set; }
        public decimal Tasa2Ret { get; set; }
        public decimal IMin2Ret { get; set; }
        public bool Adelanto { get; set; }
        public decimal TasaAdel { get; set; }
        public decimal CoefAdel { get; set; }
    }
}
