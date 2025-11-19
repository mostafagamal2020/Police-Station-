using OfficeOpenXml;
using Police_Station.Data;
using Police_Station.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Police_Station.Services
{
    public class ExcelFileReader
    {
        //public static void ReadDataFromExcelFile()
        //{
        //    using (var context = new AppDbContext())
        //    {
        //        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        //        using (ExcelPackage package = new ExcelPackage("F:\\الحبس و الغرامات.xlsx"))
        //        {

        //            ExcelWorksheet worksheet = package.Workbook.Worksheets[1];
        //            var list = new List<Cases>();
        //            var rows = worksheet.Rows.Count();
        //            for (int j = 0; j < 4; j += 3)
        //                for (int i = 70; i < 144; i++)
        //                {
        //                    if (worksheet.Cells[i + 3, 2 + j].Value == null) continue;

        //                    var CrimeCase = new Cases()
        //                    {
        //                        // InventoryNum ="بداية المراقبة "+ (worksheet.Cells[i + 3, 4].Value!=null? worksheet.Cells[i + 3, 4].Value.ToString():""),
        //                        // AppellantNum ="نهاية المراقبة" + (worksheet.Cells[i + 3, 5].Value!=null? worksheet.Cells[i + 3, 5].Value.ToString():""),
        //                        //  CaseNum = worksheet.Cells[i + 3, 3 ].Value!=null? worksheet.Cells[i + 3, 3].Value.ToString() : "",
        //                        Name = worksheet.Cells[i + 3, 2 + j].Value != null ? worksheet.Cells[i + 3, 2 + j].Value.ToString() : "",
        //                        Address = worksheet.Cells[i + 3, 3 + j].Value != null ? worksheet.Cells[i + 3, 3 + j].Value.ToString() : "",
        //                        // CaseDescision = worksheet.Cells[i + 3, 6 ].Value!=null? worksheet.Cells[i + 3, 6].Value.ToString():"",
        //                        // Charge = (worksheet.Cells[i + 3, 7].Value!=null? worksheet.Cells[i + 3, 7].Value.ToString() : "")+" "+ "احكام الحبس الجزئي مرور",
        //                        Charge = "أحكام الاسرة",
        //                        File = new CasesFiles(),
        //                        Type = "أخرى",
        //                    };
        //                    list.Add(CrimeCase);
        //                }
        //            context.Cases.AddRange(list);
        //            context.SaveChanges();


        //        }

        //    }

        //}


        public static void ReadDataFromExcelFile()
        {
            using (var context = new AppDbContext())
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                string filePath = @"D:\Police-Station first\Police Station\Services\Test.xlsx";

                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"Excel file not found at: {filePath}");
                    return;
                }

                using (ExcelPackage package = new ExcelPackage(filePath))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                    var list = new List<Cases>();
                    var rows = worksheet.Dimension?.Rows ?? 0;

                    for (int i = 2; i <= rows; i++) // Start from row 2, skip header
                    {
                        var crimeCase = new Cases()
                        {
                            
                            InventoryNum = worksheet.Cells[i, 2].Value?.ToString() ?? "",
                            InventoryYear = worksheet.Cells[i, 3].Value?.ToString() ?? "",
                            CaseNum = worksheet.Cells[i, 4].Value?.ToString() ?? "",
                            CaseYear = worksheet.Cells[i, 5].Value?.ToString() ?? "",
                            Name = worksheet.Cells[i, 6].Value?.ToString() ?? "",
                            Address = worksheet.Cells[i, 7].Value?.ToString() ?? "",
                            CaseDescision = worksheet.Cells[i, 8].Value?.ToString() ?? "",
                            DateDescision = worksheet.Cells[i, 9].Value?.ToString() ?? "",
                            Charge = worksheet.Cells[i, 10].Value?.ToString() ?? "",
                            Type = worksheet.Cells[i, 11].Value?.ToString() ?? "",
                            File = new CasesFiles(),                         //   Charge = worksheet.Cells[i, 12].Value?.ToString() ?? "",
                            IsActive = true,
                            MotherName = "",
                        };
                            //NormalizedName = !string.IsNullOrWhiteSpace(worksheet.Cells[i, 6].Value?.ToString()) ? Helper.NormalizeArabic(worksheet.Cells[i, 6].Value.ToString())
                            //    : ""

                        list.Add(crimeCase);
                    }

                    if (list.Any())
                    {
                        context.Cases.AddRange(list);
                        context.SaveChanges();
                        Console.WriteLine($"Successfully imported {list.Count} cases from Excel file.");
                    }
                    else
                    {
                        Console.WriteLine("No valid data found in the Excel file.");
                    }
                }
            }
        }

        

    }
}
