using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    #region cmSNTParameters
    public class cmSNTParameters : Edl256.cmBaseINPC
    {
        private string _gln;
        private DateTime _sntdateini;
        private string _sntpassword;
        private int _sntmaxtransmits;
        private bool _sntshipments;
        private bool _sntunlock;
        private string _gs1codepack;
        private string _gs1codecant;
        private string _gs1codeserie;

        public string Gln
        {
            get { return _gln; }
            set { _gln = value; RaisePropertyChanged("Gln"); }
        }
        public DateTime SNTDateIni
        {
            get { return _sntdateini; }
            set { _sntdateini = value; RaisePropertyChanged("SNTDateIni"); }
        }
        public string SNTPassword
        {
            get { return _sntpassword; }
            set { _sntpassword = value; RaisePropertyChanged("SNTPassword"); }
        }
        public int SNTMaxTransmits
        {
            get { return _sntmaxtransmits; }
            set { _sntmaxtransmits = value; RaisePropertyChanged("SNTMaxTransmits"); }
        }
        public bool SNTShipments
        {
            get { return _sntshipments; }
            set { _sntshipments = value; RaisePropertyChanged("SNTShipments"); }
        }
        public bool SNTUnlock
        {
            get { return _sntunlock; }
            set { _sntunlock = value; RaisePropertyChanged("SNTUnlock"); }
        }
        public string GS1CodePack
        {
            get { return _gs1codepack; }
            set { _gs1codepack = value; RaisePropertyChanged("GS1CodePack"); }
        }
        public string GS1CodeCant
        {
            get { return _gs1codecant; }
            set { _gs1codecant = value; RaisePropertyChanged("GS1CodeCant"); }
        }
        public string GS1CodeSerie
        {
            get { return _gs1codeserie; }
            set { _gs1codeserie = value; RaisePropertyChanged("GS1CodeSerie"); }
        }
    }
    #endregion
}
