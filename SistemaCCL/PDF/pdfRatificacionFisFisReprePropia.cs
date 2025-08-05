using System;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using CCL.BusinessEntities;
using CCL.BusinessLogic;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
namespace SistemaCCL.PDF
{
    public class pdfRatificacionFisFisReprePropia
    {
        //Entre dos personas físicas
        public static void RatificacionAsync(Document pdf, PdfWriter writer, Ratificacion r, RamaEmpresa rama, GiroEmpresa giro, CCL.Core.BusinessEntities.Sede Sede, string NombreUsuario)
        {
            try
            {
                #region Declaracion de variables

                //string QrCodeRuta = @"C:\CCLArchivos\IMG\";
                DateTime hoy = DateTime.Now;
                string HoraActualTexto = UtileriasBL.GetHoraTexto(hoy.Hour);
                string MinutoActualTexto = UtileriasBL.GetMinutoTexto(hoy.Minute);
                string DiaActualTexto = UtileriasBL.ObtieneDiaATexto(hoy.Day);
                string MesActualTexto = UtileriasBL.GetNombreMes(hoy.Month);
                string AnioActualTexto = UtileriasBL.ObtieneAnioATexto(hoy.Year);

                string NombreConciliador = r != null ? r.Conciliador.Nombre + " " + r.Conciliador.PrimerApellido + " " + r.Conciliador.SegundoApellido : "";
                string NombreTrabajador = r.PersonaEmpleado.PersonaID != Guid.Empty ? r.PersonaEmpleado.Nombre + " " + r.PersonaEmpleado.PrimerApellido + " " + r.PersonaEmpleado.SegundoApellido : "";
                string NombreIdentificacionTrabajador = UtileriasBL.GetNombreIdentificacion(r.PersonaEmpleado.TipoIdentificacion.TipoIdentificacionID);
                string ExpedidaPorTrabajador = UtileriasBL.IdentificacionExpedidaPor(r.PersonaEmpleado.TipoIdentificacion.TipoIdentificacionID);
                string NumIdentificacionTrabajador = r != null && r.PersonaEmpleado != null && r.PersonaEmpleado.NumeroIdentificacion != null ? r.PersonaEmpleado.NumeroIdentificacion : "";

                string NombrePatron = r.LstPatron != null && r.LstPatron[0] != null ? r.LstPatron[0].Nombre + " " + r.LstPatron[0].PrimerApellido + " " + r.LstPatron[0].SegundoApellido : "";
                string NombreIdentificacionPatron = UtileriasBL.GetNombreIdentificacion(r.LstPatron[0].TipoIdentificacion.TipoIdentificacionID);
                string ExpedidaPorPatron = UtileriasBL.IdentificacionExpedidaPor(r.LstPatron[0].TipoIdentificacion.TipoIdentificacionID);
                string NumIdentificacionPatron = r != null && r.LstPatron[0] != null && r.LstPatron[0].NumeroIdentificacion != null ? r.LstPatron[0].NumeroIdentificacion : "";

                string NombrePersonaConfianza = r.PersonaEmpleado != null && r.PersonaEmpleado.Representante != null ? r.PersonaEmpleado.Representante.Nombre + " " + r.PersonaEmpleado.Representante.PrimerApellido + " " + r.PersonaEmpleado.Representante.SegundoApellido : "";
                string NombreIdentificacionPersonaConfianza = UtileriasBL.GetNombreIdentificacion(r.PersonaEmpleado.Representante.TipoIdentificacion.TipoIdentificacionID);

                double CantidadEfectivo = Convert.ToDouble(r.LstPatron[0].Pago.Monto);
                string CantidadEfectivoLetra = UtileriasBL.GenerarCantidadALetra(r.LstPatron[0].Pago.Monto);

                double SalarioDiario = Convert.ToDouble(r.LstPatron[0].Pago.SalarioDiario);
                string SalarioDiarioLetra = UtileriasBL.GenerarCantidadALetra(r.LstPatron[0].Pago.SalarioDiario);

                string iniciales = string.Empty;
                #endregion

                //Iniciales del usuario
                try
                {
                    if (NombreUsuario != null && NombreUsuario != string.Empty && NombreUsuario != "")
                    {
                        iniciales = string.Empty;
                        var datos = (from inic in NombreUsuario.Split(' ') where Char.IsUpper(Convert.ToChar(inic.Substring(0, 1))) select inic.Substring(0, 1));
                        foreach (string inic in datos)
                        {
                            iniciales += inic != string.Empty && inic != null && inic != "" ? inic : "";
                        }
                    }
                }
                catch (Exception ex)
                {
                }

                pdf.SetPageSize(PageSize.Letter);//Tamaño de página-carta
                pdf.AddAuthor("Centro de Conciliación Laboral");
                pdf.AddTitle("Ratificación de convenio");

                BaseFont _titulo = BaseFont.CreateFont(BaseFont.COURIER, BaseFont.CP1252, false);
                iTextSharp.text.Font titulo = new iTextSharp.text.Font(_titulo, 16f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

                BaseFont _subtitulo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
                iTextSharp.text.Font subtitulo = new iTextSharp.text.Font(_subtitulo, 12f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

                BaseFont _parrafo = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
                iTextSharp.text.Font parrafo = new iTextSharp.text.Font(_parrafo, 10f, iTextSharp.text.Font.NORMAL, new BaseColor(0, 0, 0));

                BaseFont _italic = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
                iTextSharp.text.Font italic = new iTextSharp.text.Font(_italic, 10f, iTextSharp.text.Font.ITALIC, new BaseColor(0, 0, 0));

                BaseFont _detalle = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
                iTextSharp.text.Font detalle = new iTextSharp.text.Font(_detalle, 10f, iTextSharp.text.Font.BOLD, new BaseColor(0, 0, 0));

                Paragraph parag1 = new Paragraph{Alignment = Element.ALIGN_RIGHT};
                parag1.Add(new Chunk("DELEGACIÓN REGIONAL " + (Sede != null && Sede.Nombre != null && Sede.Nombre != string.Empty && Sede.Nombre != "" ? Sede.Nombre.ToUpper() : ""), detalle));
                parag1.Add(new Chunk("\n"));
                parag1.Add(new Chunk("NÚMERO DE IDENTIFICACIÓN ÚNICO: " + r.NumeroExpediente, detalle));
                parag1.Add(new Chunk("\n"));
                parag1.Add(new Chunk("TRABAJADOR: " + NombreTrabajador.ToUpper(), detalle));
                parag1.Add(new Chunk("\n"));
                parag1.Add(new Chunk("PATRÓN: " + NombrePatron.ToUpper(), detalle));
                parag1.Add(new Chunk("\n"));
                parag1.SpacingAfter = 20F;
                pdf.Add(parag1);

                Paragraph parag2 = new Paragraph { Alignment = Element.ALIGN_CENTER };
                parag2.Add(new Paragraph("RATIFICACIÓN DE CONVENIO", subtitulo));
                parag2.SpacingAfter = 20F;
                pdf.Add(parag2);

                Paragraph parag3 = new Paragraph { Alignment = Element.ALIGN_JUSTIFIED };
                parag3.Add(new Chunk("En la Ciudad de " + Sede.Nombre + ", Guanajuato, siendo las " + hoy.Hour.ToString("00") + ":" + hoy.Minute.ToString("00") + " " + HoraActualTexto + " horas con " +
                                        MinutoActualTexto + " minutos, del día " + hoy.Day.ToString("00") + " " + DiaActualTexto + " de " + MesActualTexto + " de " + hoy.Year.ToString() + " " + AnioActualTexto.ToLower() + ", y bajo la Fe Pública de la ", parrafo));
                parag3.Add(new Chunk("AUTORIDAD CONCILIADORA, C. LIC " + NombreConciliador.ToUpper(), detalle));
                parag3.Add(new Chunk(", con adscripción al Centro de Conciliación Laboral del Estado de Guanajuato, Delegación " + Sede.Nombre + ", que se encuentra legalmente en funciones, se hace constar que comparece ", parrafo));
                parag3.Add(new Chunk(NombreTrabajador, detalle));
                parag3.Add(new Chunk(" en calidad de parte ", parrafo));
                parag3.Add(new Chunk("TRABAJADORA", detalle));
                parag3.Add(new Chunk(" quien se identifica con el documento consistente en ", parrafo));
                parag3.Add(new Chunk(NombreIdentificacionTrabajador, detalle));
                parag3.Add(new Chunk(" con clave de registro (folio) " + NumIdentificacionTrabajador + "; asimismo comparece por la parte ", parrafo));

                //PatronPersona física con representación propia
                parag3.Add(new Chunk("PATRONAL " + NombrePatron.ToUpper(), detalle));
                parag3.Add(new Chunk(", quien se identifica con el documento consistente en ", parrafo));
                parag3.Add(new Chunk(NombreIdentificacionPatron, detalle));
                parag3.Add(new Chunk(" con clave de registro (folio) " + NumIdentificacionPatron + ", documentos que se tienen a la vista para su certificación y glosa en el expediente que se formule con motivo del presente acto de conformidad con el artículo 684-I fracción I de la Ley Federal del Trabajo.", parrafo));
                parag3.SpacingAfter = 10f; // espacio después
                pdf.Add(parag3);

                Paragraph parag4 = new Paragraph { Alignment = Element.ALIGN_JUSTIFIED };
                parag4.Add(new Chunk("Manifiestan los comparecientes que el motivo de la presente es ratificar en todas y cada una de sus partes el convenio presentado en forma individual ante esta ", parrafo));
                parag4.Add(new Chunk("Delegación Regional " + Sede.Nombre + " del Centro de Conciliación Laboral del Estado de Guanajuato, ", detalle));
                parag4.Add(new Chunk("reconociendo y ratificando las firmas que aparecen asentadas en sus respectivos nombres.", parrafo));
                parag4.SpacingAfter = 10f; // espacio después
                pdf.Add(parag4);

                if (r.PersonaEmpleado != null && r.PersonaEmpleado.Representante != null && r.PersonaEmpleado.Representante.RepresentanteID > 0)
                {
                    Paragraph parag5 = new Paragraph { Alignment = Element.ALIGN_JUSTIFIED };
                    //Persona de confianza del trabajador
                    parag5.Add(new Chunk("La parte ", parrafo));
                    parag5.Add(new Chunk("TRABAJADORA ", detalle));
                    parag5.Add(new Chunk("comparece en el presente acto asistida por ", parrafo));
                    parag5.Add(new Chunk(r.PersonaEmpleado.Representante.Observacion, detalle));
                    parag5.Add(new Chunk(" de nombre ", parrafo));
                    parag5.Add(new Chunk(NombrePersonaConfianza, detalle));
                    parag5.Add(new Chunk(", quien se identifica con " + r.PersonaEmpleado.Representante.TipoIdentificacion.Nombre.ToLower(), parrafo));
                    parag5.Add(new Chunk(", en términos de lo dispuesto por el artículo 684-E fracción VII.", parrafo));
                    //Persona de confianza del trabajador
                    parag5.SpacingAfter = 10f; // espacio después
                    pdf.Add(parag5);
                }
                Paragraph parag6 = new Paragraph { Alignment = Element.ALIGN_JUSTIFIED };
                parag6.Add(new Chunk("EL FUNCIONARIO PÚBLICO CONCILIADOR CERTIFICA. - ", detalle));
                parag6.Add(new Chunk(" Tener a las partes comparecientes por hechas sus manifestaciones y al encontrarse en pleno ejercicio de sus derechos y en plena manifestación de su libre voluntad ratifican el contenido del convenio celebrado en " +
                                       "todas y cada de sus partes, mismo que conocen en cuanto alcances y efectos. De la misma manera, se les tiene a ambas partes por identificándose a satisfacción del Centro de Conciliación Laboral del Estado de Guanajuato, " +
                                       "Delegación Regional " + Sede.Nombre + ", integrando al expediente que se forme con motivo de la presente ratificación copia de las identificaciones y documentos presentados. Así mismo, ", parrafo));
                parag6.Add(new Chunk("LA AUTORIDAD CONCILIADORA ", detalle));
                parag6.Add(new Chunk("al no contener cláusulas que afecten derechos del trabajador y no existir renuncia de derechos, aprueba en todas y cada una de sus partes el convenio que forma parte de la presente, por no ser contrario a derecho y " +
                                      "encontrarse en apego de lo dispuesto por los artículos 33, 684-E Fracción XIV párrafo primero, penúltimo, 684-F fracciones VI, VII, IX y 987 de la Ley Federal del Trabajo, elevándose a la categoría de sentencia " +
                                      "ejecutoriada obligándose las partes a estar y pasar por él en todo tiempo.", parrafo));
                parag6.SpacingAfter = 10f; // espacio después
                pdf.Add(parag6);
               
                Paragraph parag7 = new Paragraph { Alignment = Element.ALIGN_JUSTIFIED };
                string number;
                if (r.LstPatron[0].TipoPago != null && r.LstPatron[0].TipoPago.TipoPagoID > 0)
                {
                    switch (r.LstPatron[0].TipoPago.TipoPagoID)
                    {
                        case 1://Efectivo
                            parag7.Add(new Chunk("Se hace constar que la parte ", parrafo));
                            parag7.Add(new Chunk("PATRONAL " + NombrePatron.ToUpper(), detalle));
                            parag7.Add(new Chunk(", hace entrega en el presente acto a la parte ", parrafo));
                            parag7.Add(new Chunk("TRABAJADORA, C. " + NombreTrabajador, detalle));
                            parag7.Add(new Chunk(" la cantidad de $", parrafo));
                            parag7.Add(new Chunk(CantidadEfectivo.ToString("0.00") + " (" + CantidadEfectivoLetra + ")", detalle));
                            parag7.Add(new Chunk(" en ", parrafo));
                            parag7.Add(new Chunk("EFECTIVO ", detalle));
                            parag7.Add(new Chunk(", misma que recibe de conformidad y a su entera satisfacción. Firmando al margen y al calce para debida constancia. Se ordena el archivo del presente expediente. Con lo anterior se da por terminada la presente comparecencia levantándose constancia que firman en ella los que intervinieron" +
                                                    " y quisieron hacerlo. Se ordena agregar las presentes constancias al expediente con número de identificación único ", parrafo));
                            parag7.Add(new Chunk(r.NumeroExpediente + ". DOY FE.", detalle));                            

                            break;
                        case 2://Cheque
                            parag7.Add(new Chunk("Se hace constar que la parte ", parrafo));
                            parag7.Add(new Chunk("PATRONAL " + NombrePatron.ToUpper(), detalle));
                            parag7.Add(new Chunk(", hace entrega a la parte ", parrafo));
                            parag7.Add(new Chunk("TRABAJADORA, C. " + NombreTrabajador, detalle));
                            parag7.Add(new Chunk(" un título de crédito de los denominados ", parrafo));
                            parag7.Add(new Chunk("CHEQUE ", detalle));
                            parag7.Add(new Chunk("suscrito por la cantidad de $", parrafo));
                            parag7.Add(new Chunk(CantidadEfectivo.ToString("0.00") + " (" + CantidadEfectivoLetra + ")", detalle));
                            parag7.Add(new Chunk(" exhibido con número " + r.LstPatron[0].Pago.Cheque + " de la cuenta " + r.LstPatron[0].Pago.Cuenta + ", expedido por la Institución Bancaria denominada " + r.LstPatron[0].Pago.Banco + ", título de crédito que se encuentra llenado en su totalidad y en favor a parte ", parrafo));
                            parag7.Add(new Chunk("TRABAJADORA ", detalle));
                            parag7.Add(new Chunk("y del cual consta su entrega, misma que recibe el beneficiario salvo buen cobro.", parrafo));
                            parag7.Add(new Chunk(" Así mismo se señala en este acto que las partes convienen como clausula convencional, el pago de $" + SalarioDiario.ToString("0.00") + " (" + SalarioDiarioLetra + ") por cada día de imposibilidad de cobro equivalente a incumplimiento de convenio por causas imputables a la patronal.", detalle));
                            parag7.Add(new Chunk(" Firmando al margen y al calce para debida constancia. Se ordena el archivo del presente expediente. Con lo anterior se da por terminada la presente comparecencia levantándose constancia que firman en ella los que intervinieron y quisieron hacerlo. Se ordena agregar las presentes constancias al expediente con número de identificación único ", parrafo));
                            parag7.Add(new Chunk(r.NumeroExpediente + ". DOY FE.", detalle));
                            break;

                        case 3: //Transferencia 1
                            parag7.Add(new Chunk("Se hace constar que la parte ", parrafo));
                            parag7.Add(new Chunk("TRABAJADORA, C. " + NombreTrabajador, detalle));
                            parag7.Add(new Chunk(", manifiesta que la parte ", parrafo));
                            parag7.Add(new Chunk("PATRONAL " + NombrePatron, detalle));
                            parag7.Add(new Chunk("realizó a su favor una ", parrafo));
                            parag7.Add(new Chunk("TRANSFERENCIA ELECTRONICA ", detalle));
                            parag7.Add(new Chunk("por la cantidad de $", parrafo));
                            parag7.Add(new Chunk(CantidadEfectivo.ToString("0.00") + " (" + CantidadEfectivoLetra + ") ", detalle));
                            parag7.Add(new Chunk(" a su cuenta bancaria, la cual la parte ", parrafo));
                            parag7.Add(new Chunk("TRABAJADORA, C. " + NombreTrabajador, detalle));
                            parag7.Add(new Chunk(", recibe de conformidad y a su entera satisfacción. Firmando al margen y al calce para debida constancia. Se ordena el archivo del presente expediente. Con lo anterior se da por terminada la presente comparecencia levantándose constancia que firman en ella los que intervinieron y quisieron hacerlo. Se ordena agregar las presentes constancias al expediente con número de" +
                                                 " identificación único ", parrafo));
                            parag7.Add(new Chunk(r.NumeroExpediente + ". DOY FE.", detalle));
                            break;

                        case 4: // Diferido
                            Paragraph parFist = new Paragraph();
                            parFist.Add(new Chunk("Se hace constar que la parte ", parrafo));
                            parFist.Add(new Chunk("PATRONAL " + NombrePatron, detalle));
                            parFist.Add(new Chunk(" se obliga a realizar el pago a la parte ", parrafo));
                            parFist.Add(new Chunk("TRABAJADORA, C. " + NombreTrabajador, detalle));
                            parFist.Add(new Chunk(", de la cantidad de $", parrafo));
                            parFist.Add(new Chunk(CantidadEfectivo.ToString("0.00"), detalle));
                            parFist.Add(new Chunk(" (", parrafo));
                            parFist.Add(new Chunk(CantidadEfectivoLetra, detalle));
                            parFist.Add(new Chunk("), la cual se obliga a realizar en las siguientes fechas:", parrafo));
                            pdf.Add(parFist);
                            // Lista de pagos diferidos con viñetas
                            for (int i = 0; i < r.LstPatron[0].LstPD.Count; i++)
                            {
                                PagoDiferido p = r.LstPatron[0].LstPD[i];
                                p.NumeroOrdinal = UtileriasBL.ObtieneNumeroOrdinal(p.Numero);
                                string MontoLetra = UtileriasBL.GenerarCantidadALetra(p.Monto);

                                Paragraph parViñeta = new Paragraph();
                                parViñeta.Alignment = Element.ALIGN_JUSTIFIED;
                                parViñeta.IndentationLeft = 20f; // sangría
                                parViñeta.SpacingBefore = 5f;    // espacio antes
                                parViñeta.SpacingAfter = 5f;     // espacio después

                                parViñeta.Add(new Chunk("• ", titulo));
                                parViñeta.Add(new Chunk($"{p.NumeroOrdinal} pago por la cantidad de ", parrafo));
                                parViñeta.Add(new Chunk("$"+p.Monto.ToString("0.00"), detalle));
                                parViñeta.Add(new Chunk(" (", parrafo));
                                parViñeta.Add(new Chunk(MontoLetra, detalle));
                                parViñeta.Add(new Chunk("), a realizarse el día " + p.FechaPago.ToString("D", CultureInfo.CreateSpecificCulture("es-MX")) + ", " + p.Detalle + ".", parrafo));

                                pdf.Add(parViñeta);
                            }
                            Paragraph parEnd = new Paragraph();
                            parEnd.Add(new Chunk("Así mismo se señala en este acto que las partes convienen como clausula convencional, el pago de $", parrafo));
                            parEnd.Add(new Chunk(SalarioDiario.ToString("0.00"), detalle));
                            parEnd.Add(new Chunk(" (", parrafo));
                            parag4.Add(new Chunk(SalarioDiarioLetra, detalle));
                            parag4.Add(new Chunk(") por cada día de incumplimiento de cualquiera de los pagos pactados de convenio por causas imputables a la patronal. Firmando al margen y al calce para debida constancia. Se ordena el archivo del presente expediente. Con lo anterior se da por terminada la presente comparecencia levantándose constancia que firman en ella los que intervinieron y quisieron hacerlo. Se ordena agregar las presentes constancias al expediente con número de identificación único " + r.NumeroExpediente + ". DOY FE.", parrafo));
                            pdf.Add(parEnd); 
                            break;
                        //case 5: //En especie
                        //    pdf.Add(new Paragraph(r.Objeto + "Firmando al margen y al calce para debida constancia. Concluido el convenio se ordena el archivo definitivo del presente expediente.Se ordena agregar las presentes constancias al expediente con número " + r.NumeroExpediente + ".- DOY FE.--------------------------------------------------", parrafo)
                        //    { Alignment = Element.ALIGN_JUSTIFIED });

                        //    break;

                        //case 6: //Pagado con antelación
                        //    pdf.Add(new Paragraph("Pagado con antelación. Firmando al margen y al calce para debida constancia.Concluido el convenio se ordena el archivo definitivo del presente expediente. Se ordena agregar las presentes constancias al expediente con número " + r.NumeroExpediente + ".- DOY FE.--------------------------------------------------", parrafo)
                        //    { Alignment = Element.ALIGN_JUSTIFIED });

                        //    break;

                        //case 7: //Otro
                        //    pdf.Add(new Paragraph(r.Especifique + ". Firmando al margen y al calce para debida constancia.Concluido el convenio se ordena el archivo definitivo del presente expediente. Se ordena agregar las presentes constancias al expediente con número " + r.NumeroExpediente + ".- DOY FE.--------------------------------------------------", parrafo)
                        //    { Alignment = Element.ALIGN_JUSTIFIED });

                        //    break;
                        default:
                            number = "Error";
                            break;
                    }
                }
                parag7.SpacingAfter = 60f; // Espacio antes del párrafo
                pdf.Add(parag7);

                var tbl = new PdfPTable(new float[] { 1, 1, 1 }) { WidthPercentage = 100 };
                tbl.HorizontalAlignment = Element.ALIGN_RIGHT;
                tbl.AddCell(new PdfPCell(new Phrase("C. " + NombreTrabajador.ToUpper(), detalle)) { Border = 0, Colspan = 1, HorizontalAlignment = Element.ALIGN_CENTER, VerticalAlignment = Element.ALIGN_BOTTOM, BorderWidthTop = 1 });
                tbl.AddCell(new PdfPCell(new Phrase(" ", parrafo)) { Border = 0, Rowspan = 1, HorizontalAlignment = Element.ALIGN_CENTER });
                tbl.AddCell(new PdfPCell(new Phrase("C. " + NombrePatron.ToUpper(), detalle)) { Border = 0, Rowspan = 1, HorizontalAlignment = Element.ALIGN_CENTER, VerticalAlignment = Element.ALIGN_BOTTOM, BorderWidthTop = 1 });

                tbl.AddCell(new PdfPCell(new Phrase("PARTE TRABAJADORA", detalle)) { Border = 0, Rowspan = 1, HorizontalAlignment = Element.ALIGN_CENTER });
                tbl.AddCell(new PdfPCell(new Phrase(" ", parrafo)) { Border = 0, Rowspan = 1, HorizontalAlignment = Element.ALIGN_CENTER });
                tbl.AddCell(new PdfPCell(new Phrase("PARTE PATRONAL", detalle)) { Border = 0, Rowspan = 1, HorizontalAlignment = Element.ALIGN_CENTER });

                tbl.AddCell(new PdfPCell(new Phrase("              ", detalle)) { Border = 0, Rowspan = 1, HorizontalAlignment = Element.ALIGN_CENTER });
                tbl.AddCell(new PdfPCell(new Phrase("              ", detalle)) { Border = 0, Rowspan = 1, HorizontalAlignment = Element.ALIGN_CENTER });
                tbl.AddCell(new PdfPCell(new Phrase("              ", detalle)) { Border = 0, Rowspan = 1, HorizontalAlignment = Element.ALIGN_CENTER });

                tbl.AddCell(new PdfPCell(new Phrase("              ", detalle)) { Border = 0, Rowspan = 1, HorizontalAlignment = Element.ALIGN_CENTER });
                tbl.AddCell(new PdfPCell(new Phrase("              ", detalle)) { Border = 0, Rowspan = 1, HorizontalAlignment = Element.ALIGN_CENTER });
                tbl.AddCell(new PdfPCell(new Phrase("              ", detalle)) { Border = 0, Rowspan = 1, HorizontalAlignment = Element.ALIGN_CENTER });

                tbl.AddCell(new PdfPCell(new Phrase("              ", detalle)) { Border = 0, Rowspan = 1, HorizontalAlignment = Element.ALIGN_CENTER });
                tbl.AddCell(new PdfPCell(new Phrase("              ", detalle)) { Border = 0, Rowspan = 1, HorizontalAlignment = Element.ALIGN_CENTER });
                tbl.AddCell(new PdfPCell(new Phrase("              ", detalle)) { Border = 0, Rowspan = 1, HorizontalAlignment = Element.ALIGN_CENTER });

                tbl.AddCell(new PdfPCell(new Phrase("              ", detalle)) { Border = 0, Rowspan = 1, HorizontalAlignment = Element.ALIGN_CENTER });
                tbl.AddCell(new PdfPCell(new Phrase("LIC. " + NombreConciliador.ToUpper(), detalle)) { Border = 0, Colspan = 1, HorizontalAlignment = Element.ALIGN_CENTER, BorderWidthTop = 1 });
                tbl.AddCell(new PdfPCell(new Phrase("              ", detalle)) { Border = 0, Colspan = 1, HorizontalAlignment = Element.ALIGN_CENTER });

                tbl.AddCell(new PdfPCell(new Phrase("              ", detalle)) { Border = 0, Colspan = 1, HorizontalAlignment = Element.ALIGN_CENTER });
                tbl.AddCell(new PdfPCell(new Phrase("AUTORIDAD CONCILIADORA", detalle)) { Border = 0, Colspan = 1, HorizontalAlignment = Element.ALIGN_CENTER });
                tbl.AddCell(new PdfPCell(new Phrase("              ", detalle)) { Border = 0, Colspan = 1, HorizontalAlignment = Element.ALIGN_CENTER });
                tbl.SpacingAfter = 30f;
                pdf.Add(tbl);

                if (NombreUsuario != null && NombreUsuario != string.Empty && NombreUsuario != "")
                {
                    Paragraph parag8 = new Paragraph { Alignment = Element.ALIGN_LEFT};
                    parag8.Add(new Chunk("Capturó: " + iniciales, italic));
                    pdf.Add(parag8);
                }
            }
            catch (Exception ex)
            {

            }
        }
    }
}