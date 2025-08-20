using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using OfficeOpenXml;
using OfficeOpenXml.Style;


namespace CongressSystem.Services
{
    public class ExportService
    {

        public byte[] ExportToExcel(IEnumerable data, List<string> propiedades, string nombreHoja = "Datos")
        {
            ExcelPackage.License.SetNonCommercialPersonal("CongresosUdeo");

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add(nombreHoja);

                // Encabezados
                for (int i = 0; i < propiedades.Count; i++)
                {
                    worksheet.Cells[1, i + 1].Value = propiedades[i];
                    worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                    worksheet.Cells[1, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                }

                // Datos
                int row = 2;
                foreach (var item in data)
                {
                    for (int col = 0; col < propiedades.Count; col++)
                    {
                        object valor = null;

                        // Soporta objetos anónimos y modelos
                        var propInfo = item.GetType().GetProperty(propiedades[col]);
                        if (propInfo != null)
                        {
                            valor = propInfo.GetValue(item);
                        }

                        worksheet.Cells[row, col + 1].Value = valor;
                    }
                    row++;
                }

                worksheet.Cells.AutoFitColumns();
                return package.GetAsByteArray();
            }
        }


    }
}
