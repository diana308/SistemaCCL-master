using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;
//using Org.BouncyCastle.Math;

namespace CCL.BusinessLogic
{
    public class NumerosALetraBL
    {

        private String getNumEntre1y19(int num)
        {
            String txt = "";
            switch (num)
            {
                case 1:
                    txt = "UN";
                    break;
                case 2:
                    txt = "DOS";
                    break;
                case 3:
                    txt = "TRES";
                    break;
                case 4:
                    txt = "CUATRO";
                    break;
                case 5:
                    txt = "CINCO";
                    break;
                case 6:
                    txt = "SEIS";
                    break;
                case 7:
                    txt = "SIETE";
                    break;
                case 8:
                    txt = "OCHO";
                    break;
                case 9:
                    txt = "NUEVE";
                    break;
                case 10:
                    txt = "DIEZ";
                    break;
                case 11:
                    txt = "ONCE";
                    break;
                case 12:
                    txt = "DOCE";
                    break;
                case 13:
                    txt = "TRECE";
                    break;
                case 14:
                    txt = "CATORCE";
                    break;
                case 15:
                    txt = "QUINCE";
                    break;
                case 16:
                    txt = "DIECISEIS";
                    break;
                case 17:
                    txt = "DIECISIETE";
                    break;
                case 18:
                    txt = "DIECIOCHO";
                    break;
                case 19:
                    txt = "DIECINUEVE";
                    break;
            }
            return txt;
        }

        private String getDecenas(int decena, int unidad)
        {
            String rsp = "";
            switch (decena)
            {
                case 1:
                    rsp = unidad > 0 ? "DIECI" : "DIEZ";
                    break;
                case 2:
                    rsp = unidad > 0 ? "VEINTI" : "VEINTE";
                    break;
                case 3:
                    rsp = "TREINTA";
                    break;
                case 4:
                    rsp = "CUARENTA";
                    break;
                case 5:
                    rsp = "CINCUENTA";
                    break;
                case 6:
                    rsp = "SESENTA";
                    break;
                case 7:
                    rsp = "SETENTA";
                    break;
                case 8:
                    rsp = "OCHENTA";
                    break;
                case 9:
                    rsp = "NOVENTA";
                    break;
            }
            if ((decena > 2) && (unidad > 0))
            {   //se agrego condición (unidad >0 )
                rsp += " Y ";
            }
            return rsp;
        }

        private String getDecenasUnidades(int decena, int unidad)
        {
            String txt = "";
            int numero = decena * 10 + unidad;
            if (numero > 1 && numero < 20)
            {
                txt = getNumEntre1y19(numero);
            }
            else
            {
                txt = getDecenas(decena, unidad) + getNumEntre1y19(unidad);
            }
            return txt;
        }

        private String getCentenas(int numero)
        {
            String rsp = "";
            switch (numero)
            {
                case 1:
                    rsp = "CIEN";
                    break;
                case 2:
                    rsp = "DOSCIENTOS";
                    break;
                case 3:
                    rsp = "TRESCIENTOS";
                    break;
                case 4:
                    rsp = "CUATROCIENTOS";
                    break;
                case 5:
                    rsp = "QUINIENTOS";
                    break;
                case 6:
                    rsp = "SEISCIENTOS";
                    break;
                case 7:
                    rsp = "SETECIENTOS";
                    break;
                case 8:
                    rsp = "OCHOCIENTOS";
                    break;
                case 9:
                    rsp = "NOVECIENTOS";
                    break;
            }
            return rsp;
        }

        private String getCifra(int numero, String unidadDeMedidaSingular, String unidadDeMedidaPlural)
        {
            String txt = "";

            if (numero > 1)
            {
                String strNum = numero + "";
                char[] ch = strNum.ToCharArray();    //.toCharArray();
                int digito = 0;
                int indiceAuxiliar = 0;
                //ciclo para recorrer la cantidad desde UNIDADES - (PRIMER NUMERO DE DERECHA A IZQUIERDA)
                int uni = 0;
                int dec = 0;
                int cent = 0;
                for (int i = ch.Length - 1; i >= 0; i--)
                {
                    indiceAuxiliar++;
                    digito = int.Parse(ch[i].ToString()); // digito = int.Parse (string(ch[i])); //String.valueOf()

                    switch (indiceAuxiliar)
                    {
                        case 1:
                            uni = digito;
                            break;
                        case 2:
                            dec = digito;
                            break;
                        case 3:
                            cent = digito;
                            break;
                    }
                }
                if (cent == 1 && (dec > 0 || uni > 0))
                {
                    txt = getCentenas(cent) + "TO ";
                }
                else
                {
                    txt = getCentenas(cent) + " ";
                }
                txt += getDecenasUnidades(dec, uni);
            }
            if (txt.Length == 0)
            {
                if (numero == 1)   //CIRP, Se agrego para validar que si es el número es cero no concatene la palabra MIL ya que en el if anterior solo se comprueba si es mayor a 1 no si es cero
                {
                    txt = unidadDeMedidaSingular;
                }

            }
            else
            {
                txt += " " + unidadDeMedidaPlural;
            }
            return txt;
        }

        private String separarConComas(BigInteger numero)
        {
            String txt = "";
            String strNum = Convert.ToString(numero); //String.valueOf
            char[] ch = strNum.ToCharArray();
            int c = 0;
            for (int i = ch.Length - 1; i >= 0; i--)
            {
                c++;
                txt = ch[i] + txt;
                if (c > 0 && c % 3 == 0)
                {
                    txt = "," + txt;
                }
            }
            if (txt.StartsWith(","))
            {
                txt = txt.Substring(1, txt.Length - 1);  //cirp le quite un caracter del length ya que es base 0
            }
            // System.out.println("COMAS: " + txt);
            return txt;
        }

        private String arreglarExcepciones(String txt)
        {
            //QUITAR ESPACIOS EN BLANCO
            txt = txt.Trim();
            txt = txt.Replace("   ", " ");
            txt = txt.Replace("  ", " ");
            //EXCEPCIONES
            txt = txt.EndsWith(" UN") ? txt + "O" : txt;
            return txt;
        }

        public String cambiar(System.Numerics.BigInteger numero)
        {
            String strNum = separarConComas(numero);
            int n = 0;
            String[] splitCifras = strNum.Split(',');
            int c = 0;
            String cifra = "";
            for (int i = splitCifras.Length - 1; i >= 0; i--)
            {
                c++;
                switch (c)
                {
                    case 1:
                        n = int.Parse(splitCifras[i]);   //Integer.parseInt
                        cifra += getCifra(n, "", "");
                        break;
                    case 2:
                        n = int.Parse(splitCifras[i]);
                        cifra = getCifra(n, "MIL ", "MIL ") + cifra;
                        break;
                    case 3:
                        n = int.Parse(splitCifras[i]);
                        cifra = getCifra(n, "UN MILLÓN ", "MILLONES ") + cifra;
                        break;
                    case 4://es como el dos  2
                        n = int.Parse(splitCifras[i]);
                        cifra = getCifra(n, "MIL ", "MIL ") + cifra;
                        break;
                    case 5:// es como el 3
                        n = int.Parse(splitCifras[i]);
                        cifra = getCifra(n, "UN BILLÓN ", "BILLONES ") + cifra;
                        break;
                    case 6:
                        n = int.Parse(splitCifras[i]);
                        cifra = getCifra(n, "MIL ", "MIL ") + cifra;
                        break;
                    case 7:// es como el 5
                        n = int.Parse(splitCifras[i]);
                        cifra = getCifra(n, "UN TRILLÓN ", "TRILLONES ") + cifra;
                        break;
                }
            }
            cifra = arreglarExcepciones(cifra);
            return cifra;
        }

    }
}
