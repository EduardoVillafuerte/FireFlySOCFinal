using ClosedXML.Excel;
using FireFlySOC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace FireFlySOC.Controllers
{
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Generación de Reportes Avanzados";

            var empresas = await _context.Empresas.ToListAsync();

            var model = new ReportesIndexViewModel
            {
                TotalActivos = await _context.Assets.CountAsync(),
                TotalRiesgos = await _context.Risks.CountAsync(),
                TotalControles = await _context.Controls.CountAsync(),
                TotalEmpresas = empresas.Count,
                EmpresasDisponibles = empresas.Select(e => new SelectListItem
                {
                    Value = e.Id,
                    Text = e.Nombre
                }).ToList()
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> GenerateExecutiveReport(string periodo, string formato, string tipoArchivo = "PDF")
        {
            var activos = await _context.Assets.ToListAsync();
            var empresas = await _context.Empresas.ToListAsync();
            var riesgos = await _context.Risks.ToListAsync();
            var controles = await _context.Controls.ToListAsync();

            foreach (var riesgo in riesgos)
            {
                var activo = activos.FirstOrDefault(a => a.Id == riesgo.AssetId);
                riesgo.AssetNombre = activo != null ? activo.Nombre : "Activo no encontrado";
            }

            var riesgosCriticos = riesgos.Where(r => r.NivelRiesgoCalculado >= 20).OrderByDescending(r => r.NivelRiesgoCalculado).ToList();
            var riesgosAltos = riesgos.Count(r => r.NivelRiesgoCalculado >= 10 && r.NivelRiesgoCalculado < 20);
            var riesgosMedios = riesgos.Count(r => r.NivelRiesgoCalculado >= 5 && r.NivelRiesgoCalculado < 10);
            var riesgosBajos = riesgos.Count(r => r.NivelRiesgoCalculado < 5);
            double sumaResidualEjecutivo = 0;
            if (riesgos.Any())
            {
                foreach (var r in riesgos)
                {
                    double factor = 1.0;
                    foreach (var c in controles.Where(c => c.RiesgoId == r.Id))
                    {
                        if (c.Estado == "Implementado") factor *= 0.5;
                        else if (c.Estado == "En curso") factor *= 0.8;
                    }
                    sumaResidualEjecutivo += Math.Round(r.NivelRiesgoCalculado * factor);
                }
            }
            double residualPromedioEjecutivo = riesgos.Any() ? Math.Round(sumaResidualEjecutivo / riesgos.Count, 1) : 0;
            int controlesImplementados = controles.Count(c => c.Estado == "Implementado");
            int controlesVencidos = controles.Count(c => c.TratamientoVencido);

            if (EsExcel(tipoArchivo))
            {
                using var workbook = new XLWorkbook();

                var wsResumen = workbook.Worksheets.Add("Resumen Ejecutivo");
                wsResumen.Cell(1, 1).Value = "FireFlySOC — Reporte Ejecutivo de Riesgos";
                wsResumen.Cell(1, 1).Style.Font.Bold = true;
                wsResumen.Cell(1, 1).Style.Font.FontSize = 14;
                wsResumen.Cell(2, 1).Value = $"Marco de referencia: ISO/IEC 27005  ·  Periodo: {periodo}  ·  Generado: {DateTime.Now:dd/MM/yyyy HH:mm}";

                wsResumen.Cell(4, 1).Value = "Indicador";
                wsResumen.Cell(4, 2).Value = "Valor";
                wsResumen.Range(4, 1, 4, 2).Style.Font.Bold = true;
                var kpis = new (string, object)[]
                {
                    ("Empresas", empresas.Count),
                    ("Activos", activos.Count),
                    ("Riesgos Críticos", riesgosCriticos.Count),
                    ("Controles Registrados", controles.Count),
                    ("Riesgos Altos (10-19)", riesgosAltos),
                    ("Riesgos Medios (5-9)", riesgosMedios),
                    ("Riesgos Bajos (<5)", riesgosBajos),
                    ("Controles Implementados", controlesImplementados),
                    ("Tratamientos Vencidos", controlesVencidos),
                    ("Riesgo Residual Promedio", residualPromedioEjecutivo),
                };
                int fResumen = 5;
                foreach (var (nombre, valor) in kpis)
                {
                    wsResumen.Cell(fResumen, 1).Value = nombre;
                    wsResumen.Cell(fResumen, 2).Value = valor.ToString();
                    fResumen++;
                }
                wsResumen.Columns().AdjustToContents();

                var wsCriticos = workbook.Worksheets.Add("Riesgos Críticos");
                var encabezadosCriticos = new[] { "ID", "Activo", "Amenaza", "Vulnerabilidad", "Nivel", "Estado" };
                for (int j = 0; j < encabezadosCriticos.Length; j++)
                {
                    wsCriticos.Cell(1, j + 1).Value = encabezadosCriticos[j];
                }
                wsCriticos.Range(1, 1, 1, encabezadosCriticos.Length).Style.Font.Bold = true;
                wsCriticos.Range(1, 1, 1, encabezadosCriticos.Length).Style.Fill.BackgroundColor = XLColor.LightGray;
                int fCriticos = 2;
                foreach (var r in riesgosCriticos)
                {
                    wsCriticos.Cell(fCriticos, 1).Value = r.Id;
                    wsCriticos.Cell(fCriticos, 2).Value = r.AssetNombre;
                    wsCriticos.Cell(fCriticos, 3).Value = r.TipoAmenaza;
                    wsCriticos.Cell(fCriticos, 4).Value = r.Vulnerabilidad;
                    wsCriticos.Cell(fCriticos, 5).Value = r.NivelRiesgoCalculado;
                    wsCriticos.Cell(fCriticos, 6).Value = r.Estado;
                    fCriticos++;
                }
                wsCriticos.Columns().AdjustToContents();

                string fileNameExcel = $"Reporte_Ejecutivo_{periodo?.Replace(" ", "_")}.xlsx";
                return DevolverExcel(workbook, fileNameExcel);
            }

            var documento = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("FireFlySOC — Reporte Ejecutivo de Riesgos").FontSize(18).Bold();
                        col.Item().Text($"Marco de referencia: ISO/IEC 27005  ·  Periodo: {periodo}  ·  Generado: {DateTime.Now:dd/MM/yyyy HH:mm}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                        col.Item().PaddingTop(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                    });

                    page.Content().PaddingTop(15).Column(col =>
                    {
                        col.Item().Text("1. Resumen Ejecutivo").FontSize(13).Bold();
                        col.Item().PaddingTop(5).Row(row =>
                        {
                            row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(c =>
                            {
                                c.Item().Text("Empresas").FontSize(8).FontColor(Colors.Grey.Darken1);
                                c.Item().Text(empresas.Count.ToString()).FontSize(16).Bold();
                            });
                            row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(c =>
                            {
                                c.Item().Text("Activos").FontSize(8).FontColor(Colors.Grey.Darken1);
                                c.Item().Text(activos.Count.ToString()).FontSize(16).Bold();
                            });
                            row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(c =>
                            {
                                c.Item().Text("Riesgos Críticos").FontSize(8).FontColor(Colors.Grey.Darken1);
                                c.Item().Text(riesgosCriticos.Count.ToString()).FontSize(16).Bold().FontColor(Colors.Red.Medium);
                            });
                            row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(c =>
                            {
                                c.Item().Text("Controles Registrados").FontSize(8).FontColor(Colors.Grey.Darken1);
                                c.Item().Text(controles.Count.ToString()).FontSize(16).Bold();
                            });
                        });

                        col.Item().PaddingTop(18).Text("2. Distribución de Riesgos por Criticidad").FontSize(13).Bold();
                        col.Item().PaddingTop(5).Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn();
                                c.RelativeColumn();
                            });
                            table.Header(h =>
                            {
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Nivel").Bold();
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Cantidad").Bold();
                            });
                            table.Cell().Padding(4).Text("Crítico (≥20)");
                            table.Cell().Padding(4).Text(riesgosCriticos.Count.ToString());
                            table.Cell().Padding(4).Text("Alto (10-19)");
                            table.Cell().Padding(4).Text(riesgosAltos.ToString());
                            table.Cell().Padding(4).Text("Medio (5-9)");
                            table.Cell().Padding(4).Text(riesgosMedios.ToString());
                            table.Cell().Padding(4).Text("Bajo (<5)");
                            table.Cell().Padding(4).Text(riesgosBajos.ToString());
                        });

                        col.Item().PaddingTop(18).Text("3. Detalle de Riesgos Críticos").FontSize(13).Bold();
                        col.Item().PaddingTop(5).Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.ConstantColumn(40);
                                c.RelativeColumn(2);
                                c.RelativeColumn(2);
                                c.RelativeColumn(2);
                                c.ConstantColumn(50);
                                c.ConstantColumn(60);
                            });
                            table.Header(h =>
                            {
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("ID").Bold();
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Activo").Bold();
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Amenaza").Bold();
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Vulnerabilidad").Bold();
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Nivel").Bold();
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Estado").Bold();
                            });

                            if (!riesgosCriticos.Any())
                            {
                                table.Cell().ColumnSpan(6).Padding(6).Text("No hay riesgos críticos registrados en este periodo.").Italic();
                            }

                            foreach (var r in riesgosCriticos)
                            {
                                table.Cell().Padding(4).Text(r.Id);
                                table.Cell().Padding(4).Text(r.AssetNombre);
                                table.Cell().Padding(4).Text(r.TipoAmenaza);
                                table.Cell().Padding(4).Text(r.Vulnerabilidad);
                                table.Cell().Padding(4).Text(r.NivelRiesgoCalculado.ToString()).FontColor(Colors.Red.Medium).Bold();
                                table.Cell().Padding(4).Text(r.Estado);
                            }
                        });

                        col.Item().PaddingTop(18).Text("4. Conclusiones").FontSize(13).Bold();
                        col.Item().PaddingTop(5).Column(concl =>
                        {
                            concl.Spacing(4);

                            concl.Item().Text($"• Gestión de activos: se identificaron, clasificaron y valoraron (Confidencialidad, Integridad, Disponibilidad) {activos.Count} activo(s) distribuidos en {empresas.Count} empresa(s), lo que permitió priorizar su protección según el nivel de criticidad resultante.");

                            concl.Item().Text($"• Identificación y evaluación de riesgos: se registraron y evaluaron {riesgos.Count} riesgo(s), cruzando amenazas del catálogo MAGERIT con vulnerabilidades propias de cada activo, obteniendo {riesgosCriticos.Count} riesgo(s) crítico(s), {riesgosAltos} alto(s), {riesgosMedios} medio(s) y {riesgosBajos} bajo(s).");

                            concl.Item().Text($"• Tratamiento del riesgo: se implementó una gestión centralizada del tratamiento mediante {controles.Count} control(es) del Anexo A de ISO/IEC 27001, de los cuales {controlesImplementados} se encuentran implementados" +
                                (controlesVencidos > 0
                                    ? $" y {controlesVencidos} presentan vencimiento en su fecha esperada de resolución, por lo que requieren seguimiento inmediato."
                                    : ", sin tratamientos vencidos a la fecha de este reporte."));

                            concl.Item().Text($"• Riesgo residual: como resultado de los controles aplicados, el riesgo residual promedio se ubica en {residualPromedioEjecutivo}, lo que evidencia una reducción medible frente al riesgo inherente original y permite verificar el cumplimiento del objetivo de disminuir la exposición de la organización.");

                            concl.Item().Text("• Monitoreo continuo: se estableció una estructura de monitoreo (frecuencia, responsable y umbral de aceptación configurables desde el módulo de Configuración) que da seguimiento permanente a la vigencia de los controles y a la evolución del riesgo residual en el tiempo.");

                            concl.Item().PaddingTop(6).Text(
                                riesgosCriticos.Any()
                                    ? "En conjunto, estos resultados evidencian el cumplimiento del objetivo de implementar una gestión centralizada y automatizada del riesgo cibernético; sin embargo, persisten riesgos críticos que deben tratarse de forma prioritaria en el siguiente periodo."
                                    : "En conjunto, estos resultados evidencian el cumplimiento del objetivo de implementar una gestión centralizada y automatizada del riesgo cibernético, sin riesgos críticos pendientes de tratamiento a la fecha de este reporte."
                            ).Italic();
                        });
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.CurrentPageNumber();
                        text.Span(" / ");
                        text.TotalPages();
                    });
                });
            });

            byte[] pdfBytes = documento.GeneratePdf();
            string fileName = $"Reporte_Ejecutivo_{periodo?.Replace(" ", "_")}.pdf";

            return File(pdfBytes, "application/pdf", fileName);
        }

        [HttpGet]
        public async Task<IActionResult> GenerateAssetsReport(string empresaId, string tipoArchivo = "PDF")
        {
            var empresas = await _context.Empresas.ToListAsync();
            var activos = await _context.Assets.ToListAsync();

            if (!string.IsNullOrEmpty(empresaId))
            {
                activos = activos.Where(a => a.EmpresaId == empresaId).ToList();
            }

            foreach (var activo in activos)
            {
                var empresa = empresas.FirstOrDefault(e => e.Id == activo.EmpresaId);
                activo.EmpresaNombre = empresa != null ? empresa.Nombre : "Sin empresa asignada";
            }

            var empresaSeleccionada = empresas.FirstOrDefault(e => e.Id == empresaId);
            var subtitulo = empresaSeleccionada != null ? $"Empresa: {empresaSeleccionada.Nombre}" : "Todas las empresas";

            if (EsExcel(tipoArchivo))
            {
                using var workbook = new XLWorkbook();
                var ws = workbook.Worksheets.Add("Inventario de Activos");
                ws.Cell(1, 1).Value = "FireFlySOC — Reporte de Inventario de Activos";
                ws.Cell(1, 1).Style.Font.Bold = true;
                ws.Cell(1, 1).Style.Font.FontSize = 14;
                ws.Cell(2, 1).Value = $"{subtitulo}  ·  Generado: {DateTime.Now:dd/MM/yyyy HH:mm}";
                ws.Cell(3, 1).Value = $"Total de activos: {activos.Count}";

                var encabezados = new[] { "ID", "Nombre", "Empresa", "Propietario", "Responsable", "Confidencialidad", "Integridad", "Disponibilidad", "Criticidad" };
                for (int j = 0; j < encabezados.Length; j++)
                {
                    ws.Cell(5, j + 1).Value = encabezados[j];
                }
                ws.Range(5, 1, 5, encabezados.Length).Style.Font.Bold = true;
                ws.Range(5, 1, 5, encabezados.Length).Style.Fill.BackgroundColor = XLColor.LightGray;

                int fila = 6;
                foreach (var a in activos.OrderByDescending(a => a.ValorCia))
                {
                    ws.Cell(fila, 1).Value = a.Id;
                    ws.Cell(fila, 2).Value = a.Nombre;
                    ws.Cell(fila, 3).Value = a.EmpresaNombre;
                    ws.Cell(fila, 4).Value = a.Propietario;
                    ws.Cell(fila, 5).Value = a.Responsable;
                    ws.Cell(fila, 6).Value = a.Confidencialidad;
                    ws.Cell(fila, 7).Value = a.Integridad;
                    ws.Cell(fila, 8).Value = a.Disponibilidad;
                    ws.Cell(fila, 9).Value = a.Criticidad;
                    fila++;
                }
                ws.Columns().AdjustToContents();

                string nombreEmpresaExcel = empresaSeleccionada != null ? empresaSeleccionada.Nombre.Replace(" ", "_") : "Todas";
                return DevolverExcel(workbook, $"Reporte_Activos_{nombreEmpresaExcel}.xlsx");
            }

            var documento = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(9));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("FireFlySOC — Reporte de Inventario de Activos").FontSize(18).Bold();
                        col.Item().Text($"{subtitulo}  ·  Generado: {DateTime.Now:dd/MM/yyyy HH:mm}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                        col.Item().PaddingTop(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                    });

                    page.Content().PaddingTop(15).Column(col =>
                    {
                        col.Item().Text($"Total de activos: {activos.Count}").FontSize(11).Bold();

                        col.Item().PaddingTop(10).Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.ConstantColumn(40);
                                c.RelativeColumn(2);
                                c.RelativeColumn(2);
                                c.RelativeColumn(2);
                                c.RelativeColumn(2);
                                c.ConstantColumn(50);
                                c.ConstantColumn(55);
                            });
                            table.Header(h =>
                            {
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("ID").Bold();
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Nombre").Bold();
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Empresa").Bold();
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Propietario").Bold();
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Responsable").Bold();
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("CIA").Bold();
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Criticidad").Bold();
                            });

                            if (!activos.Any())
                            {
                                table.Cell().ColumnSpan(7).Padding(6).Text("No hay activos registrados para este filtro.").Italic();
                            }

                            foreach (var a in activos.OrderByDescending(a => a.ValorCia))
                            {
                                var colorCriticidad = a.Criticidad switch
                                {
                                    "Crítico" => Colors.Red.Medium,
                                    "Alto" => Colors.Orange.Medium,
                                    "Medio" => Colors.Amber.Medium,
                                    _ => Colors.Green.Medium
                                };

                                table.Cell().Padding(4).Text(a.Id);
                                table.Cell().Padding(4).Text(a.Nombre);
                                table.Cell().Padding(4).Text(a.EmpresaNombre);
                                table.Cell().Padding(4).Text(a.Propietario);
                                table.Cell().Padding(4).Text(a.Responsable);
                                table.Cell().Padding(4).Text($"{a.Confidencialidad}/{a.Integridad}/{a.Disponibilidad}");
                                table.Cell().Padding(4).Text(a.Criticidad).FontColor(colorCriticidad).Bold();
                            }
                        });
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.CurrentPageNumber();
                        text.Span(" / ");
                        text.TotalPages();
                    });
                });
            });

            byte[] pdfBytesActivos = documento.GeneratePdf();
            string nombreEmpresaArchivo = empresaSeleccionada != null ? empresaSeleccionada.Nombre.Replace(" ", "_") : "Todas";
            string fileNameActivos = $"Reporte_Activos_{nombreEmpresaArchivo}.pdf";

            return File(pdfBytesActivos, "application/pdf", fileNameActivos);
        }

        [HttpGet]
        public async Task<IActionResult> GenerateControlsReport(string estrategia, string tipoArchivo = "PDF")
        {
            var controles = await _context.Controls.ToListAsync();
            var riesgos = await _context.Risks.ToListAsync();
            var activos = await _context.Assets.ToListAsync();

            if (!string.IsNullOrEmpty(estrategia))
            {
                controles = controles.Where(c => c.Estrategia == estrategia).ToList();
            }

            string ActivoDeControl(Control c)
            {
                var riesgo = riesgos.FirstOrDefault(r => r.Id == c.RiesgoId);
                var activo = riesgo != null ? activos.FirstOrDefault(a => a.Id == riesgo.AssetId) : null;
                return activo != null ? activo.Nombre : "Sin activo asociado";
            }

            var vencidos = controles.Count(c => c.TratamientoVencido);
            var subtitulo = string.IsNullOrEmpty(estrategia) ? "Todas las estrategias" : $"Estrategia: {estrategia}";

            if (EsExcel(tipoArchivo))
            {
                using var workbook = new XLWorkbook();
                var ws = workbook.Worksheets.Add("Tratamiento de Riesgos");
                ws.Cell(1, 1).Value = "FireFlySOC — Reporte de Tratamiento de Riesgos";
                ws.Cell(1, 1).Style.Font.Bold = true;
                ws.Cell(1, 1).Style.Font.FontSize = 14;
                ws.Cell(2, 1).Value = $"{subtitulo}  ·  Generado: {DateTime.Now:dd/MM/yyyy HH:mm}";
                ws.Cell(3, 1).Value = $"Controles: {controles.Count}  ·  Implementados: {controles.Count(x => x.Estado == "Implementado")}  ·  Tratamientos vencidos: {vencidos}";

                var encabezados = new[] { "Código ISO", "Control", "Activo", "Estrategia", "Estado", "Responsable", "Fecha Inicio", "Fecha Esperada Resolución", "Vencido", "Resultado Esperado" };
                for (int j = 0; j < encabezados.Length; j++)
                {
                    ws.Cell(5, j + 1).Value = encabezados[j];
                }
                ws.Range(5, 1, 5, encabezados.Length).Style.Font.Bold = true;
                ws.Range(5, 1, 5, encabezados.Length).Style.Fill.BackgroundColor = XLColor.LightGray;

                int fila = 6;
                foreach (var c in controles.OrderBy(c => c.FechaEsperadaResolucion))
                {
                    ws.Cell(fila, 1).Value = c.CodigoISO;
                    ws.Cell(fila, 2).Value = c.Nombre;
                    ws.Cell(fila, 3).Value = ActivoDeControl(c);
                    ws.Cell(fila, 4).Value = c.Estrategia;
                    ws.Cell(fila, 5).Value = c.Estado;
                    ws.Cell(fila, 6).Value = c.Responsable;
                    ws.Cell(fila, 7).Value = c.FechaInicio.ToString("dd/MM/yyyy");
                    ws.Cell(fila, 8).Value = c.FechaEsperadaResolucion.ToString("dd/MM/yyyy");
                    ws.Cell(fila, 9).Value = c.TratamientoVencido ? "Sí" : "No";
                    if (c.TratamientoVencido)
                    {
                        ws.Range(fila, 1, fila, 9).Style.Font.FontColor = XLColor.Red;
                    }
                    ws.Cell(fila, 10).Value = c.ResultadoEsperado;
                    fila++;
                }
                ws.Columns().AdjustToContents();

                string nombreEstrategiaExcel = string.IsNullOrEmpty(estrategia) ? "Todas" : estrategia;
                return DevolverExcel(workbook, $"Reporte_Tratamiento_{nombreEstrategiaExcel}.xlsx");
            }

            var documento = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(9));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("FireFlySOC — Reporte de Tratamiento de Riesgos").FontSize(18).Bold();
                        col.Item().Text($"{subtitulo}  ·  Generado: {DateTime.Now:dd/MM/yyyy HH:mm}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                        col.Item().PaddingTop(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                    });

                    page.Content().PaddingTop(15).Column(col =>
                    {
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(c =>
                            {
                                c.Item().Text("Controles").FontSize(8).FontColor(Colors.Grey.Darken1);
                                c.Item().Text(controles.Count.ToString()).FontSize(16).Bold();
                            });
                            row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(c =>
                            {
                                c.Item().Text("Implementados").FontSize(8).FontColor(Colors.Grey.Darken1);
                                c.Item().Text(controles.Count(x => x.Estado == "Implementado").ToString()).FontSize(16).Bold();
                            });
                            row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(c =>
                            {
                                c.Item().Text("Tratamientos vencidos").FontSize(8).FontColor(Colors.Grey.Darken1);
                                c.Item().Text(vencidos.ToString()).FontSize(16).Bold().FontColor(vencidos > 0 ? Colors.Red.Medium : Colors.Green.Medium);
                            });
                        });

                        col.Item().PaddingTop(15).Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn(2); 
                                c.RelativeColumn(1.4f); 
                                c.RelativeColumn(1); 
                                c.RelativeColumn(1); 
                                c.RelativeColumn(1); 
                                c.RelativeColumn(2); 
                            });
                            table.Header(h =>
                            {
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Control (ISO)").Bold();
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Activo").Bold();
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Estrategia / Estado").Bold();
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Responsable").Bold();
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Inicio → Resolución").Bold();
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Resultado esperado").Bold();
                            });

                            if (!controles.Any())
                            {
                                table.Cell().ColumnSpan(6).Padding(6).Text("No hay controles registrados para este filtro.").Italic();
                            }

                            foreach (var c in controles.OrderBy(c => c.FechaEsperadaResolucion))
                            {
                                table.Cell().Padding(4).Text($"{c.CodigoISO} — {c.Nombre}");
                                table.Cell().Padding(4).Text(ActivoDeControl(c));
                                table.Cell().Padding(4).Text($"{c.Estrategia} / {c.Estado}");
                                table.Cell().Padding(4).Text(c.Responsable);

                                var celdaFecha = table.Cell().Padding(4)
                                    .Text($"{c.FechaInicio:dd/MM/yy} → {c.FechaEsperadaResolucion:dd/MM/yy}")
                                    .FontColor(c.TratamientoVencido ? Colors.Red.Medium : Colors.Black);
                                if (c.TratamientoVencido)
                                {
                                    celdaFecha.Bold();
                                }

                                table.Cell().Padding(4).Text(c.ResultadoEsperado);
                            }
                        });
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.CurrentPageNumber();
                        text.Span(" / ");
                        text.TotalPages();
                    });
                });
            });

            byte[] pdfBytesControles = documento.GeneratePdf();
            string nombreEstrategiaArchivo = string.IsNullOrEmpty(estrategia) ? "Todas" : estrategia;
            string fileNameControles = $"Reporte_Tratamiento_{nombreEstrategiaArchivo}.pdf";

            return File(pdfBytesControles, "application/pdf", fileNameControles);
        }

        [HttpGet]
        public async Task<IActionResult> GenerateRiskMatrixReport(string tipoArchivo = "PDF")
        {
            var riesgos = await _context.Risks.ToListAsync();
            var activos = await _context.Assets.ToListAsync();
            var controles = await _context.Controls.ToListAsync();
            var config = await _context.SystemSettings.FirstOrDefaultAsync();
            int umbral = config?.UmbralAceptacion ?? 4;

            foreach (var riesgo in riesgos)
            {
                var activo = activos.FirstOrDefault(a => a.Id == riesgo.AssetId);
                riesgo.AssetNombre = activo != null ? activo.Nombre : "Activo no encontrado";
            }

            var filas = riesgos.Select(r =>
            {
                double factor = 1.0;
                foreach (var c in controles.Where(c => c.RiesgoId == r.Id))
                {
                    if (c.Estado == "Implementado") factor *= 0.5;
                    else if (c.Estado == "En curso") factor *= 0.8;
                }

                int inherente = r.NivelRiesgoCalculado;
                int residual = (int)Math.Round(inherente * factor);
                if (residual < 1) residual = 1;

                return new
                {
                    Riesgo = r,
                    Inherente = inherente,
                    Residual = residual,
                    BajoUmbral = residual <= umbral
                };
            }).OrderByDescending(f => f.Inherente).ToList();

            if (EsExcel(tipoArchivo))
            {
                using var workbook = new XLWorkbook();
                var ws = workbook.Worksheets.Add("Matriz de Riesgos");
                ws.Cell(1, 1).Value = "FireFlySOC — Matriz de Riesgos Completa";
                ws.Cell(1, 1).Style.Font.Bold = true;
                ws.Cell(1, 1).Style.Font.FontSize = 14;
                ws.Cell(2, 1).Value = $"Nivel inherente vs. residual  ·  Umbral de aceptación: {umbral}  ·  Generado: {DateTime.Now:dd/MM/yyyy HH:mm}";
                ws.Cell(3, 1).Value = $"Riesgos registrados: {filas.Count}  ·  Bajo el umbral: {filas.Count(f => f.BajoUmbral)}  ·  Sobre el umbral: {filas.Count(f => !f.BajoUmbral)}";

                var encabezados = new[] { "ID", "Activo", "Amenaza", "Vulnerabilidad", "Inherente", "Residual", "Bajo Umbral", "Estado" };
                for (int j = 0; j < encabezados.Length; j++)
                {
                    ws.Cell(5, j + 1).Value = encabezados[j];
                }
                ws.Range(5, 1, 5, encabezados.Length).Style.Font.Bold = true;
                ws.Range(5, 1, 5, encabezados.Length).Style.Fill.BackgroundColor = XLColor.LightGray;

                int fila = 6;
                foreach (var f in filas)
                {
                    ws.Cell(fila, 1).Value = f.Riesgo.Id;
                    ws.Cell(fila, 2).Value = f.Riesgo.AssetNombre;
                    ws.Cell(fila, 3).Value = f.Riesgo.TipoAmenaza;
                    ws.Cell(fila, 4).Value = f.Riesgo.Vulnerabilidad;
                    ws.Cell(fila, 5).Value = f.Inherente;
                    ws.Cell(fila, 6).Value = f.Residual;
                    ws.Cell(fila, 6).Style.Font.FontColor = f.BajoUmbral ? XLColor.Green : XLColor.Red;
                    ws.Cell(fila, 7).Value = f.BajoUmbral ? "Sí" : "No";
                    ws.Cell(fila, 8).Value = f.Riesgo.Estado;
                    fila++;
                }
                ws.Columns().AdjustToContents();

                return DevolverExcel(workbook, "Reporte_Matriz_Riesgos.xlsx");
            }

            var documento = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(9));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("FireFlySOC — Matriz de Riesgos Completa").FontSize(18).Bold();
                        col.Item().Text($"Nivel inherente vs. residual  ·  Umbral de aceptación: {umbral}  ·  Generado: {DateTime.Now:dd/MM/yyyy HH:mm}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                        col.Item().PaddingTop(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                    });

                    page.Content().PaddingTop(15).Column(col =>
                    {
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(c =>
                            {
                                c.Item().Text("Riesgos registrados").FontSize(8).FontColor(Colors.Grey.Darken1);
                                c.Item().Text(filas.Count.ToString()).FontSize(16).Bold();
                            });
                            row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(c =>
                            {
                                c.Item().Text("Bajo el umbral (residual)").FontSize(8).FontColor(Colors.Grey.Darken1);
                                c.Item().Text(filas.Count(f => f.BajoUmbral).ToString()).FontSize(16).Bold().FontColor(Colors.Green.Medium);
                            });
                            row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(c =>
                            {
                                c.Item().Text("Sobre el umbral (residual)").FontSize(8).FontColor(Colors.Grey.Darken1);
                                c.Item().Text(filas.Count(f => !f.BajoUmbral).ToString()).FontSize(16).Bold().FontColor(Colors.Red.Medium);
                            });
                        });

                        col.Item().PaddingTop(15).Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.ConstantColumn(35);
                                c.RelativeColumn(2);
                                c.RelativeColumn(2);
                                c.RelativeColumn(2);
                                c.ConstantColumn(45);
                                c.ConstantColumn(45);
                                c.ConstantColumn(60);
                            });
                            table.Header(h =>
                            {
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("ID").Bold();
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Activo").Bold();
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Amenaza").Bold();
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Vulnerabilidad").Bold();
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Inherente").Bold();
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Residual").Bold();
                                h.Cell().Background(Colors.Grey.Lighten3).Padding(4).Text("Estado").Bold();
                            });

                            if (!filas.Any())
                            {
                                table.Cell().ColumnSpan(7).Padding(6).Text("No hay riesgos registrados.").Italic();
                            }

                            foreach (var f in filas)
                            {
                                table.Cell().Padding(4).Text(f.Riesgo.Id);
                                table.Cell().Padding(4).Text(f.Riesgo.AssetNombre);
                                table.Cell().Padding(4).Text(f.Riesgo.TipoAmenaza);
                                table.Cell().Padding(4).Text(f.Riesgo.Vulnerabilidad);
                                table.Cell().Padding(4).Text(f.Inherente.ToString()).Bold();
                                table.Cell().Padding(4).Text(f.Residual.ToString())
                                    .FontColor(f.BajoUmbral ? Colors.Green.Medium : Colors.Red.Medium).Bold();
                                table.Cell().Padding(4).Text(f.Riesgo.Estado);
                            }
                        });
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.CurrentPageNumber();
                        text.Span(" / ");
                        text.TotalPages();
                    });
                });
            });

            byte[] pdfBytesMatriz = documento.GeneratePdf();
            return File(pdfBytesMatriz, "application/pdf", "Reporte_Matriz_Riesgos.pdf");
        }

        private static bool EsExcel(string? tipoArchivo)
        {
            return string.Equals(tipoArchivo, "Excel", StringComparison.OrdinalIgnoreCase)
                || string.Equals(tipoArchivo, "XLSX", StringComparison.OrdinalIgnoreCase);
        }

        private FileContentResult DevolverExcel(XLWorkbook workbook, string fileName)
        {
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }
    }
}
