using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Edl256
{
    public class Class1
    {
        private static int Asc(string str)
        {
            char src = Convert.ToChar(str);
            return (System.Text.Encoding.GetEncoding("iso-8859-1").GetBytes(src +
            "")[0]);
        }

        public static char Chr(byte src)
        {
            return (System.Text.Encoding.GetEncoding("iso-8859-1").GetChars(new byte[]
            {src})[0]);
        }
        private static int CodigoBarra(string Codigo, int i, int mini)
        {
            int RetVal = 0;
            mini = mini - 1;
            if (i + mini < Codigo.Length)
            {
                while (mini > 0)
                {
                    string value = Codigo.Substring(i + mini, 1);
                    if (Asc(value) < 48 || Asc(value) > 57)
                    {

                    }
                    else mini = mini - 1;

                }
            }
            RetVal = mini;
            return RetVal;
        }

        public static string GetBarCodeEAN128(string Codigo)
        {
            string RetVal = "";
            int mini; int checksum = 0; int dummy;
            string code128 = "";
            bool tableB;
            // verificar si los caracteres son validos
            if (Codigo.Length > 0)
            {
                for (int i = 0; i < Codigo.Length; i++)
                {
                    int value = Asc(Codigo.Substring(i - 1, 1));
                    if ((value >= 32 & value <= 126) || value == 203)
                    {

                    }
                    else Codigo = "";
                }
            }
            if (Codigo.Length > 0)
            {
                // Calcular de la cadena de código optimizando el uso de las tablas B y C
                tableB = true;
                int i = 1;
                while (i <= Codigo.Length - 1)
                {
                    if (tableB)
                    {
                        mini = i == 1 || i + 3 == Codigo.Length ? 4 : 6;
                        mini = CodigoBarra(Codigo, i, mini);
                        if (mini < 0)
                        {
                            // Cambiando a la tabla C
                            if (i == 1)
                            {
                                // Iniciando la tabla C
                                code128 = Chr(210).ToString();
                            }
                            else
                            {
                                code128 = code128 + Chr(204).ToString();
                            }
                            tableB = false;
                        }
                        else
                        {
                            if (i == 1)
                            {
                                // iniciando la tabla B
                                code128 = Chr(209).ToString();
                            }
                        }
                    }
                    if (!tableB)
                    {
                        mini = 2;
                        mini = CodigoBarra(Codigo, i, mini);
                        if (mini < 0)
                        {
                            // procesa dos digitos
                            dummy = Convert.ToInt32(Codigo.Substring(i, 2));
                            dummy = dummy < 95 ? dummy + 32 : dummy + 105;
                            code128 = code128 + Chr((byte)dummy).ToString();
                            i = i + 2;
                        }
                        else
                        {
                            // sino tiene dos digitos se cambia a la tabla B
                            code128 = code128 + Chr(205).ToString();
                            tableB = true;
                        }
                    }
                    if (tableB)
                    {
                        // procesar 1 digito con tabla B
                        code128 = code128 + Codigo.Substring(i, 1);
                        i = i + 1;
                    }
                }
                for (int j = 0; j < code128.Length; j++)
                {
                    dummy = Asc(code128.Substring(j, 1));
                    dummy = dummy < 127 ? dummy - 32 : dummy - 105;
                    if (j == 1)
                    {
                        checksum = dummy;
                    }
                    checksum = (checksum + (j - 1) * dummy) % 103;
                }
                checksum = checksum < 95 ? checksum + 32 : checksum + 105;
                RetVal = code128 + Chr((byte)checksum).ToString() + Chr(211).ToString();
            }
            return RetVal;
        }
    }
}

