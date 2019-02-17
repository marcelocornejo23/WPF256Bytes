using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Edl256
{
    public class edTemplate
    {
        public int TemplateID { get; set; }
        public int PageNo { get; set; }
        public int OrdNum { get; set; }
        public string Field { get; set; }
        public string Label { get; set; }
        public string AssemblyName { get; set; }
        public string ClassName { get; set; }
        public string StyleName { get; set; }
        public bool CntAddRow { get; set; }
        public bool CntVerticalOrientation { get; set; }
        public bool CntIsRequired { get; set; }
        public bool CntIsGridQuery { get; set; }
        public string CntTipNote { get; set; }
        public bool CntIsReadOnly { get; set; }
        public int LblWidth { get; set; }
        public int LblFontSize { get; set; }
        public string LblAlignment { get; set; }
        public string LblFontStyle { get; set; }
        public string LblForeGround { get; set; }
        public string LblBackGround { get; set; }
        public int ValWidth { get; set; }
        public int ValFontSize { get; set; }
        public bool ValBinding { get; set; }
        public string TxtAlignment { get; set; }
        public string TxtCharacterCasing { get; set; }
        public string TxtDataType { get; set; }
        public string TxtMask { get; set; }
        public int TxtMaxLength { get; set; }
        public string TxtStringFormatEnabled { get; set; }
        public string TxtStringFormatDisabled { get; set; }
        public string TxtValidationRule { get; set; }
    }
}
