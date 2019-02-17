using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Edl256
{
    public class edScreenResolution: cmBaseINPC
    {
        private double _winleftmargin = 10;
        private double _winrightmargin = 10;
        private double _wintopmargin = 10;
        private double _winbottommargin = 50;
        private double _repformheightmargin = 125;
        private double _repformwidthmargin = 60;
        private double _repviewmaxheight = 890;
        private double _repviewvmaxwidth = 850;
        private double _repviewhmaxwidth = 1170;


        public string Name { get; set; }
        public double WinWidth { get; set; }
        public double WinHeight { get; set; }

        public double WinLeftMargin
        {
            get { return _winleftmargin; }
            set
            {
                _winleftmargin = value; RaisePropertyChanged("WinLeftMargin");
            }
        }
        public double WinRightMargin
        {
            get { return _winrightmargin; }
            set
            {
                _winrightmargin = value; RaisePropertyChanged("WinRightMargin");
            }
        }
        public double WinTopMargin
        {
            get { return _wintopmargin; }
            set
            {
                _wintopmargin = value; RaisePropertyChanged("WinTopMargin");
            }
        }
        public double WinBottomMargin
        {
            get { return _winbottommargin; }
            set
            {
                _winbottommargin = value; RaisePropertyChanged("WinBottomMargin");
            }
        }
        public double RepViewHeight
        {
            get
            {
                return WinHeight-WinTopMargin-WinBottomMargin-_repformheightmargin>=_repviewmaxheight?_repviewmaxheight:
                     WinHeight - WinTopMargin - WinBottomMargin - _repformheightmargin;
            }
        }
        public double RepViewVWidth
        {
            get
            {
                return WinWidth - WinLeftMargin - WinRightMargin - _repformwidthmargin >= _repviewvmaxwidth ? _repviewvmaxwidth :
                     WinWidth - WinLeftMargin - WinRightMargin - _repformwidthmargin;
            }
        }
        public double RepViewHWidth
        {
            get
            {
                return WinWidth - WinLeftMargin - WinRightMargin - _repformwidthmargin >= _repviewhmaxwidth ? _repviewhmaxwidth :
                     WinWidth - WinLeftMargin - WinRightMargin - _repformwidthmargin;
            }
        }
        public int RepViewVZoomFactor
        {
            get
            {
                double RepViewVWidt= WinWidth - WinLeftMargin - WinRightMargin - _repformwidthmargin >= _repviewhmaxwidth ? _repviewhmaxwidth :
                     WinWidth - WinLeftMargin - WinRightMargin - _repformwidthmargin;
                int RetVal = (int)Math.Floor(RepViewVWidth * 100 / _repviewvmaxwidth);
                return RetVal;
            }
        }

        public int RepViewHZoomFactor
        {
            get
            {
                double RepViewHWidth= WinWidth - WinLeftMargin - WinRightMargin - _repformwidthmargin >= _repviewhmaxwidth ? _repviewhmaxwidth :
                     WinWidth - WinLeftMargin - WinRightMargin - _repformwidthmargin;
                int RetVal= (int)Math.Floor(RepViewHWidth * 100 / _repviewhmaxwidth);
                return RetVal==61?60:RetVal;

            }
        }
    }
}
