using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Estadisticas
{
    #region rpSttBase
    public class rpSttBase : Edl256.cmBaseINot
    {
        public string ParentID = "";
        public string ParentName { get; set; }
        public string EntityID = "";
        public string EntityName { get; set; }
        public string EntityDet = "";
    }
    #endregion

    #region rpSttSum
    public class rpSttSum : rpSttBase
    {
        public decimal TOT { get; set; }
        public decimal TCOST { get; set; }
        public decimal TVTAS { get; set; }
        public decimal TRENT { get; set; }
    }
    #endregion

    #region rpSttMen
    public class rpSttMen : rpSttBase
    {
        #region Fields
        private int _yeanum;
        private decimal _ene;
        private decimal _feb;
        private decimal _mar;
        private decimal _abr;
        private decimal _may;
        private decimal _jun;
        private decimal _jul;
        private decimal _ago;
        private decimal _sep;
        private decimal _oct;
        private decimal _nov;
        private decimal _dic;
        #endregion

        #region Properties
        public int YeaNum
        {
            get { return _yeanum; }
            set
            {
                _yeanum = value;
                RaisePropertyChanged("YeaNum");
                RaisePropertyChanged("PeriodOrd");
                RaisePropertyChanged("PeriodNom");
            }
        }
        public string PeriodOrd
        {
            get { return _yeanum.ToString(); }
        }
        public string PeriodNom
        {
            get { return "PERIODO: " + _yeanum.ToString(); }
        }
        public decimal ENE
        {
            get { return _ene; }
            set
            {
                _ene = value;
                RaisePropertyChanged("ENE");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal FEB
        {
            get { return _feb; }
            set
            {
                _feb = value;
                RaisePropertyChanged("FEB");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal MAR
        {
            get { return _mar; }
            set
            {
                _mar = value;
                RaisePropertyChanged("MAR");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal ABR
        {
            get { return _abr; }
            set
            {
                _abr = value;
                RaisePropertyChanged("ABR");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal MAY
        {
            get { return _may; }
            set
            {
                _may = value;
                RaisePropertyChanged("MAY");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal JUN
        {
            get { return _jun; }
            set
            {
                _jun = value;
                RaisePropertyChanged("JUN");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal JUL
        {
            get { return _jul; }
            set
            {
                _jul = value;
                RaisePropertyChanged("JUL");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal AGO
        {
            get { return _ago; }
            set
            {
                _ago = value;
                RaisePropertyChanged("AGO");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal SEP
        {
            get { return _sep; }
            set
            {
                _sep = value;
                RaisePropertyChanged("SEP");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal OCT
        {
            get { return _oct; }
            set
            {
                _oct = value;
                RaisePropertyChanged("OCT");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal NOV
        {
            get { return _nov; }
            set
            {
                _nov = value;
                RaisePropertyChanged("NOV");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal DIC
        {
            get { return _dic; }
            set
            {
                _dic = value;
                RaisePropertyChanged("DIC");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal TOT
        {
            get { return _ene + _feb + _mar + _abr + _may + _jun + _jul + _ago + _sep + _oct + _nov + _dic; }
        }
        #endregion
    }
    #endregion

    #region rpSttWek
    public class rpSttWek : rpSttBase
    {
        #region Fields
        private int _yeanum;
        private int _mesnum;
        private decimal _s01;
        private decimal _s02;
        private decimal _s03;
        private decimal _s04;
        private decimal _s05;
        #endregion

        #region Properties
        public int YeaNum
        {
            get { return _yeanum; }
            set
            {
                _yeanum = value;
                RaisePropertyChanged("YeaNum");
                RaisePropertyChanged("PeriodOrd");
                RaisePropertyChanged("PeriodNom");
            }
        }
        public int MesNum
        {
            get { return _mesnum; }
            set
            {
                _mesnum = value;
                RaisePropertyChanged("MesNum");
                RaisePropertyChanged("PeriodOrd");
                RaisePropertyChanged("PeriodNom");
            }
        }

        public string PeriodOrd
        {
            get { return _yeanum.ToString() + "*" + Edl256.Helper.StrZero(_mesnum, 2); }
        }
        public string PeriodNom
        {
            get { return "PERIODO: " + _yeanum.ToString() + "/" + Edl256.Helper.GetMes(_mesnum); }
        }
        public decimal S01
        {
            get { return _s01; }
            set
            {
                _s01 = value;
                RaisePropertyChanged("S01");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal S02
        {
            get { return _s02; }
            set
            {
                _s02 = value;
                RaisePropertyChanged("S02");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal S03
        {
            get { return _s03; }
            set
            {
                _s03 = value;
                RaisePropertyChanged("S03");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal S04
        {
            get { return _s04; }
            set
            {
                _s04 = value;
                RaisePropertyChanged("S04");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal S05
        {
            get { return _s05; }
            set
            {
                _s05 = value;
                RaisePropertyChanged("S05");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal TOT
        {
            get { return _s01 + _s02 + _s03 + _s04 + _s05; }
        }
        #endregion
    }
    #endregion

    #region rpSttWed
    public class rpSttWed : rpSttBase
    {
        #region Fields
        private int _yeanum;
        private int _mesnum;
        private int _semnum;
        private decimal _lun;
        private decimal _mar;
        private decimal _mie;
        private decimal _jue;
        private decimal _vie;
        private decimal _sab;
        #endregion

        #region Properties
        public int YeaNum
        {
            get { return _yeanum; }
            set
            {
                _yeanum = value;
                RaisePropertyChanged("YeaNum");
                RaisePropertyChanged("PeriodOrd");
                RaisePropertyChanged("PeriodNom");
            }
        }
        public int MesNum
        {
            get { return _mesnum; }
            set
            {
                _mesnum = value;
                RaisePropertyChanged("MesNum");
                RaisePropertyChanged("PeriodOrd");
                RaisePropertyChanged("PeriodNom");
            }
        }
        public int SemNum
        {
            get { return _semnum; }
            set
            {
                _semnum = value;
                RaisePropertyChanged("SemNum");
                RaisePropertyChanged("PeriodOrd");
                RaisePropertyChanged("PeriodNom");
            }
        }
        public string PeriodOrd
        {
            get { return _yeanum.ToString() + "*" + Edl256.Helper.StrZero(_mesnum, 2) + _semnum.ToString(); }
        }
        public string PeriodNom
        {
            get { return "PERIODO: " + _yeanum.ToString() + "/" + Edl256.Helper.GetMes(_mesnum) + " SEMANA " + _semnum.ToString(); }
        }
        public decimal LUN
        {
            get { return _lun; }
            set
            {
                _lun = value;
                RaisePropertyChanged("LUN");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal MAR
        {
            get { return _mar; }
            set
            {
                _mar = value;
                RaisePropertyChanged("MAR");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal MIE
        {
            get { return _mie; }
            set
            {
                _mie = value;
                RaisePropertyChanged("MIE");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal JUE
        {
            get { return _jue; }
            set
            {
                _jue = value;
                RaisePropertyChanged("JUE");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal VIE
        {
            get { return _vie; }
            set
            {
                _vie = value;
                RaisePropertyChanged("VIE");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal SAB
        {
            get { return _sab; }
            set
            {
                _sab = value;
                RaisePropertyChanged("SAB");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal TOT
        {
            get { return _lun + _mar + _mie + _jue + _vie + _sab; }
        }
        #endregion
    }
    #endregion

    #region rpSttDay
    public class rpSttDay : rpSttBase
    {
        #region Fields
        private int _yeanum;
        private int _mesnum;
        private decimal _d01;
        private decimal _d02;
        private decimal _d03;
        private decimal _d04;
        private decimal _d05;
        private decimal _d06;
        private decimal _d07;
        private decimal _d08;
        private decimal _d09;
        private decimal _d10;
        private decimal _d11;
        private decimal _d12;
        private decimal _d13;
        private decimal _d14;
        private decimal _d15;
        private decimal _d16;
        private decimal _d17;
        private decimal _d18;
        private decimal _d19;
        private decimal _d20;
        private decimal _d21;
        private decimal _d22;
        private decimal _d23;
        private decimal _d24;
        private decimal _d25;
        private decimal _d26;
        private decimal _d27;
        private decimal _d28;
        private decimal _d29;
        private decimal _d30;
        private decimal _d31;
        #endregion

        #region Properties
        public int YeaNum
        {
            get { return _yeanum; }
            set
            {
                _yeanum = value;
                RaisePropertyChanged("YeaNum");
                RaisePropertyChanged("PeriodOrd");
                RaisePropertyChanged("PeriodNom");
            }
        }
        public int MesNum
        {
            get { return _mesnum; }
            set
            {
                _mesnum = value;
                RaisePropertyChanged("MesNum");
                RaisePropertyChanged("PeriodOrd");
                RaisePropertyChanged("PeriodNom");
            }
        }
        public string PeriodOrd
        {
            get { return _yeanum.ToString() + "*" + Edl256.Helper.StrZero(_mesnum, 2); }
        }
        public string PeriodNom
        {
            get { return "PERIODO: " + _yeanum.ToString() + "/" + Edl256.Helper.GetMes(_mesnum); }
        }
        public decimal D01
        {
            get { return _d01; }
            set
            {
                _d01 = value;
                RaisePropertyChanged("D01");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D02
        {
            get { return _d02; }
            set
            {
                _d02 = value;
                RaisePropertyChanged("D02");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D03
        {
            get { return _d03; }
            set
            {
                _d03 = value;
                RaisePropertyChanged("D03");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D04
        {
            get { return _d04; }
            set
            {
                _d04 = value;
                RaisePropertyChanged("D04");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D05
        {
            get { return _d05; }
            set
            {
                _d05 = value;
                RaisePropertyChanged("D05");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D06
        {
            get { return _d06; }
            set
            {
                _d06 = value;
                RaisePropertyChanged("D06");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D07
        {
            get { return _d07; }
            set
            {
                _d07 = value;
                RaisePropertyChanged("D07");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D08
        {
            get { return _d08; }
            set
            {
                _d08 = value;
                RaisePropertyChanged("D08");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D09
        {
            get { return _d09; }
            set
            {
                _d09 = value;
                RaisePropertyChanged("D09");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D10
        {
            get { return _d10; }
            set
            {
                _d10 = value;
                RaisePropertyChanged("D10");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D11
        {
            get { return _d11; }
            set
            {
                _d11 = value;
                RaisePropertyChanged("D11");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D12
        {
            get { return _d12; }
            set
            {
                _d12 = value;
                RaisePropertyChanged("D12");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D13
        {
            get { return _d13; }
            set
            {
                _d13 = value;
                RaisePropertyChanged("D13");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D14
        {
            get { return _d14; }
            set
            {
                _d14 = value;
                RaisePropertyChanged("D14");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D15
        {
            get { return _d15; }
            set
            {
                _d15 = value;
                RaisePropertyChanged("D15");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D16
        {
            get { return _d16; }
            set
            {
                _d16 = value;
                RaisePropertyChanged("D16");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D17
        {
            get { return _d17; }
            set
            {
                _d17 = value;
                RaisePropertyChanged("D17");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D18
        {
            get { return _d18; }
            set
            {
                _d18 = value;
                RaisePropertyChanged("D18");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D19
        {
            get { return _d19; }
            set
            {
                _d19 = value;
                RaisePropertyChanged("D19");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D20
        {
            get { return _d20; }
            set
            {
                _d20 = value;
                RaisePropertyChanged("D10");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D21
        {
            get { return _d21; }
            set
            {
                _d21 = value;
                RaisePropertyChanged("D21");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D22
        {
            get { return _d22; }
            set
            {
                _d22 = value;
                RaisePropertyChanged("D22");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D23
        {
            get { return _d23; }
            set
            {
                _d23 = value;
                RaisePropertyChanged("D23");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D24
        {
            get { return _d24; }
            set
            {
                _d24 = value;
                RaisePropertyChanged("D24");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D25
        {
            get { return _d25; }
            set
            {
                _d25 = value;
                RaisePropertyChanged("D25");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D26
        {
            get { return _d26; }
            set
            {
                _d26 = value;
                RaisePropertyChanged("D26");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D27
        {
            get { return _d27; }
            set
            {
                _d27 = value;
                RaisePropertyChanged("D27");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D28
        {
            get { return _d28; }
            set
            {
                _d28 = value;
                RaisePropertyChanged("D28");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D29
        {
            get { return _d29; }
            set
            {
                _d29 = value;
                RaisePropertyChanged("D29");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D30
        {
            get { return _d30; }
            set
            {
                _d30 = value;
                RaisePropertyChanged("D30");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal D31
        {
            get { return _d31; }
            set
            {
                _d31 = value;
                RaisePropertyChanged("D31");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal TOT
        {
            get
            {
                return _d01 + _d02 + _d03 + _d04 + _d05 + _d06 + _d07 + _d08 + _d09 + _d10 +
                  _d11 + _d12 + _d13 + _d14 + _d15 + _d16 + _d17 + _d18 + _d19 + _d20 + _d21 +
                  _d22 + _d23 + _d24 + _d25 + _d26 + _d27 + _d28 + _d29 + _d30 + _d31;
            }
        }
        #endregion
    }
    #endregion

    #region rpSttHou
    public class rpSttHou : rpSttBase
    {
        #region Fields
        private decimal _h00;
        private decimal _h01;
        private decimal _h02;
        private decimal _h03;
        private decimal _h04;
        private decimal _h05;
        private decimal _h06;
        private decimal _h07;
        private decimal _h08;
        private decimal _h09;
        private decimal _h10;
        private decimal _h11;
        private decimal _h12;
        private decimal _h13;
        private decimal _h14;
        private decimal _h15;
        private decimal _h16;
        private decimal _h17;
        private decimal _h18;
        private decimal _h19;
        private decimal _h20;
        private decimal _h21;
        private decimal _h22;
        private decimal _h23;
        #endregion

        #region Properties
        public decimal H00
        {
            get { return _h00; }
            set
            {
                _h00 = value;
                RaisePropertyChanged("H00");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal H01
        {
            get { return _h01; }
            set
            {
                _h01 = value;
                RaisePropertyChanged("H01");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal H02
        {
            get { return _h02; }
            set
            {
                _h02 = value;
                RaisePropertyChanged("H02");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal H03
        {
            get { return _h03; }
            set
            {
                _h03 = value;
                RaisePropertyChanged("H03");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal H04
        {
            get { return _h04; }
            set
            {
                _h04 = value;
                RaisePropertyChanged("H04");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal H05
        {
            get { return _h05; }
            set
            {
                _h05 = value;
                RaisePropertyChanged("H05");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal H06
        {
            get { return _h06; }
            set
            {
                _h06 = value;
                RaisePropertyChanged("H06");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal H07
        {
            get { return _h07; }
            set
            {
                _h07 = value;
                RaisePropertyChanged("H07");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal H08
        {
            get { return _h08; }
            set
            {
                _h08 = value;
                RaisePropertyChanged("H08");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal H09
        {
            get { return _h09; }
            set
            {
                _h09 = value;
                RaisePropertyChanged("H09");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal H10
        {
            get { return _h10; }
            set
            {
                _h10 = value;
                RaisePropertyChanged("H10");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal H11
        {
            get { return _h11; }
            set
            {
                _h11 = value;
                RaisePropertyChanged("H11");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal H12
        {
            get { return _h12; }
            set
            {
                _h12 = value;
                RaisePropertyChanged("H12");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal H13
        {
            get { return _h13; }
            set
            {
                _h13 = value;
                RaisePropertyChanged("H13");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal H14
        {
            get { return _h14; }
            set
            {
                _h14 = value;
                RaisePropertyChanged("H14");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal H15
        {
            get { return _h15; }
            set
            {
                _h15 = value;
                RaisePropertyChanged("H15");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal H16
        {
            get { return _h16; }
            set
            {
                _h16 = value;
                RaisePropertyChanged("H16");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal H17
        {
            get { return _h17; }
            set
            {
                _h17 = value;
                RaisePropertyChanged("H17");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal H18
        {
            get { return _h18; }
            set
            {
                _h18 = value;
                RaisePropertyChanged("H18");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal H19
        {
            get { return _h19; }
            set
            {
                _h19 = value;
                RaisePropertyChanged("H19");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal H20
        {
            get { return _h20; }
            set
            {
                _h20 = value;
                RaisePropertyChanged("H10");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal H21
        {
            get { return _h21; }
            set
            {
                _h21 = value;
                RaisePropertyChanged("H21");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal H22
        {
            get { return _h22; }
            set
            {
                _h22 = value;
                RaisePropertyChanged("H22");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal H23
        {
            get { return _h23; }
            set
            {
                _h23 = value;
                RaisePropertyChanged("H23");
                RaisePropertyChanged("TOT");
            }
        }
        public decimal TOT
        {
            get
            {
                return _h00 + _h01 + _h02 + _h03 + _h04 + _h05 + _h06 + _h07 + _h08 + _h09 + _h10 +
                  _h11 + _h12 + _h13 + _h14 + _h15 + _h16 + _h17 + _h18 + _h19 + _h20 + _h21 +
                  _h22 + _h23;
            }
        }
        #endregion
    }
    #endregion
}
