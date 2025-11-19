using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
//using iTextSharp.text;
//using iTextSharp.text.pdf;
using Application = Microsoft.Office.Interop.Word.Application;
using Microsoft.Office.Interop.Word;
using Police_Station.Services;
using System.Web.UI.WebControls;
using System.Threading.Tasks;
using System.Linq;
using System.Runtime.InteropServices;

// Alternative: If you want to use the constants, add this using statement
using Word = Microsoft.Office.Interop.Word;

public class PdfPrint
{
    /*  public static void GenerateAndPrintCriminalReport(
          string criminalName,
          string nationalId,
          List<List<string>> tableData,
          List<List<string>> secondTableData
      )
      {
          try
          {
              // Create a memory stream to store the PDF
              using (MemoryStream memoryStream = new MemoryStream())
              {
                  // Create a document with A4 page size
                  Document document = new Document(PageSize.A4, 50, 50, 50, 50);
                  PdfWriter writer = PdfWriter.GetInstance(document, memoryStream);
                  document.Open();

                  // Set Arabic font

                  Font baseFont = FontFactory.GetFont("Cairo", 16.0f, 8,BaseColor.BLACK);
                  Font arabicFont = FontFactory.GetFont("Cairo", 16.0f,8, BaseColor.BLACK); 
                  Font arabicBoldFont = FontFactory.GetFont("Cairo", 14.0f,12, BaseColor.BLACK);

                  // Add the header on the top right
                  Paragraph header = new Paragraph("مديرية أمن أسيوط\nقسم أول أسيوط\nوحدة المباحث", arabicFont);
                  header.Alignment = Element.ALIGN_RIGHT;
                  document.Add(header);

                  // Add space
                  document.Add(new Paragraph("\n"));

                  // Add the title in the center
                  Paragraph title = new Paragraph("السيد المستشار رئيس نيابة أول أسيوط", arabicBoldFont);
                  title.Alignment = Element.ALIGN_CENTER;
                  document.Add(title);

                  // Add space
                  document.Add(new Paragraph("\n"));

                  // Add the paragraph on the right
                  string paragraphText = $"مرسل إليكم المحكوم عليه/{criminalName}\n" +
                                         $"المقيم ش ناصر حي السادات - يحمل قومي رقم {nationalId}";
                  Paragraph criminalInfo = new Paragraph(paragraphText, arabicFont);
                  criminalInfo.Alignment = Element.ALIGN_RIGHT;
                  document.Add(criminalInfo);

                  // Add space
                  document.Add(new Paragraph("\n"));

                  // Add the first table (5 columns)
                  PdfPTable firstTable = new PdfPTable(5);
                  firstTable.RunDirection = PdfWriter.RUN_DIRECTION_RTL; // Set right-to-left direction
                  firstTable.WidthPercentage = 100;

                  // Add headers to the first table
                  string[] firstTableHeaders = { "الترتيب", "X", "Y", "Z", "C" };
                  foreach (string headerText in firstTableHeaders)
                  {
                      PdfPCell cell = new PdfPCell(new Phrase(headerText, arabicBoldFont))
                      {
                          HorizontalAlignment = Element.ALIGN_CENTER,
                          VerticalAlignment = Element.ALIGN_MIDDLE
                      };
                      firstTable.AddCell(cell);
                  }

                  // Add rows to the first table
                  for (int i = 0; i < tableData.Count; i++)
                  {
                      firstTable.AddCell(new PdfPCell(new Phrase((i + 1).ToString(), arabicFont)) { HorizontalAlignment = Element.ALIGN_CENTER });
                      foreach (var item in tableData[i])
                      {
                          firstTable.AddCell(new PdfPCell(new Phrase(item, arabicFont)) { HorizontalAlignment = Element.ALIGN_CENTER });
                      }
                  }
                  document.Add(firstTable);

                  // Add space
                  document.Add(new Paragraph("\n"));

                  // Add the second table (3 columns and 2 rows)
                  PdfPTable secondTable = new PdfPTable(3);
                  secondTable.RunDirection = PdfWriter.RUN_DIRECTION_RTL; // Set right-to-left direction
                  secondTable.WidthPercentage = 100;

                  // Add rows to the second table
                  foreach (var row in secondTableData)
                  {
                      foreach (var item in row)
                      {
                          PdfPCell cell = new PdfPCell(new Phrase(item, arabicFont))
                          {
                              HorizontalAlignment = Element.ALIGN_CENTER,
                              VerticalAlignment = Element.ALIGN_MIDDLE
                          };
                          secondTable.AddCell(cell);
                      }
                  }
                  document.Add(secondTable);

                  // Close the document
                  document.Close();

                  // Print the document
                  PrintFile(memoryStream.ToArray());
                  MessageBox.Show("Success: ");

              }
          }
          catch (Exception ex)
          {
              MessageBox.Show("Error: " + ex.Message);
          }
      }
      */
    public static void GenerateAndPrintCriminalReportWord(
        string criminalName,
        string nationalId,
        string address,
        string target,
        List<List<string>> tableData,
        List<List<string>> secondTableData,
        int index)
    {
        dynamic wordApp = null;
        dynamic wordDoc = null;

        try
        {
            // Create Word Application and Document
            wordApp = new Microsoft.Office.Interop.Word.Application();
            wordApp.Visible = false;
            wordApp.DisplayAlerts = 0; // wdAlertsNone = 0
            wordDoc = wordApp.Documents.Add();

            // Set document's orientation to portrait and margins
            //wordDoc.PageSetup.Orientation = 1; // wdOrientPortrait = 0
            wordDoc.PageSetup.Orientation = 0;
            wordDoc.PageSetup.TopMargin = wordApp.CentimetersToPoints(2);
            wordDoc.PageSetup.BottomMargin = wordApp.CentimetersToPoints(2);
            wordDoc.PageSetup.LeftMargin = wordApp.CentimetersToPoints(2);
            wordDoc.PageSetup.RightMargin = wordApp.CentimetersToPoints(2);
            wordDoc.Paragraphs.Alignment = 2; // wdAlignParagraphRight = 2
            wordDoc.PageSetup.PaperSize = WdPaperSize.wdPaperA4;            // wdPaperA4 = 6
            //wordDoc.PageSetup.PageWidth = wordApp.CentimetersToPoints(21.0f);  // A4 width
            //wordDoc.PageSetup.PageHeight = wordApp.CentimetersToPoints(29.7f); // A4 height

            // Add the header sections
            AddHeaderParagraphDynamic(wordDoc, "مديرية أمن أسيوط", 13, 12, 0);
            AddHeaderParagraphDynamic(wordDoc, "مركز شرطة ديروط", 13, 0, 0);
            AddHeaderParagraphDynamic(wordDoc, "وحدة المباحث", 13, 0, 12);

            // Add the title in the center
            dynamic titleParagraph = wordDoc.Content.Paragraphs.Add();
            titleParagraph.Range.Text = target;
            titleParagraph.Range.Font.NameBi = "Cairo";
            titleParagraph.Range.Font.SizeBi = 16;
            titleParagraph.Range.Font.Bold = 8;
            titleParagraph.Alignment = 1; // wdAlignParagraphCenter = 1
            titleParagraph.Range.ParagraphFormat.SpaceBefore = 0.0f;
            titleParagraph.Range.ParagraphFormat.SpaceAfter = 0.0f;
            titleParagraph.Range.InsertParagraphAfter();

            // Add criminal information
            AddInfoParagraphDynamic(wordDoc, $"مرسل إليكم المحكوم عليه/{criminalName}", 0);
            AddInfoParagraphDynamic(wordDoc, $"المقيم {address} - يحمل رقم قومي {nationalId}", 12);

            // Only create table if we have data
            if (tableData != null && tableData.Count > 0)
            {
                CreateMainDataTableDynamic(wordDoc, wordApp, tableData, index);
            }

            // Add spacing and signature table
            if (secondTableData != null && secondTableData.Count > 0)
            {
                CreateSignatureTableDynamic(wordDoc, wordApp, secondTableData);
            }

            // Print the document - simplified approach
            try
            {
                //wordDoc.PrintOut(false, false, 0, Type.Missing, Type.Missing, Type.Missing, Type.Missing, 1);
                // Correct call: don't pass PrintToFile=1
                //wordDoc.PrintOut(
                //    Background: false,
                //    Append: false,
                //    Range: 0, // wdPrintAllDocument
                //    Item: Type.Missing,
                //    Copies: 1,
                //    Pages: Type.Missing,
                //    PageType: Type.Missing,
                //    PrintToFile: false
                //);

                
                wordDoc.PrintOut();


            }
            catch (Exception printEx)
            {
                // Fallback: Save to desktop if printing fails
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string fileName = $"Criminal_Report_{criminalName?.Replace(" ", "_") ?? "Unknown"}_{DateTime.Now:yyyyMMdd_HHmmss}.docx";
                string fullPath = Path.Combine(desktopPath, fileName);

                wordDoc.SaveAs2(fullPath);
                MessageBox.Show($"فشلت الطباعة. تم حفظ المستند في: {fullPath}", "حفظ المستند", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error generating document: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void AddHeaderParagraphDynamic(dynamic wordDoc, string text, int fontSize, float spaceBefore, float spaceAfter)
    {
        dynamic headerParagraph = wordDoc.Content.Paragraphs.Add();
        headerParagraph.Range.Text = text;
        headerParagraph.Range.Font.NameBi = "Cairo";
        headerParagraph.Range.Font.SizeBi = fontSize;
        headerParagraph.Range.Font.BoldBi = 1;
        headerParagraph.Alignment = 2; // wdAlignParagraphRight = 2
        headerParagraph.SpaceBefore = spaceBefore;
        headerParagraph.SpaceAfter = spaceAfter;
        headerParagraph.Range.InsertParagraphAfter();
    }

    private static void AddInfoParagraphDynamic(dynamic wordDoc, string text, float spaceAfter)
    {
        dynamic infoParagraph = wordDoc.Content.Paragraphs.Add();
        infoParagraph.Range.Text = text;
        infoParagraph.Range.Font.NameBi = "Cairo";
        infoParagraph.Range.Font.SizeBi = 12;
        infoParagraph.Range.Font.BoldBi = 4;
        infoParagraph.Alignment = 2; // wdAlignParagraphRight = 2
        infoParagraph.SpaceAfter = spaceAfter;
        infoParagraph.Range.InsertParagraphAfter();
    }

    private static void CreateMainDataTableDynamic(dynamic wordDoc, dynamic wordApp, List<List<string>> tableData, int index)
    {
        // إنشاء الجدول الأساسي (6 أعمدة)
        dynamic firstTable = wordDoc.Tables.Add(wordDoc.Paragraphs.Add().Range, tableData.Count + 1, 6);
        firstTable.Range.Font.NameBi = "Cairo";
        firstTable.Range.Font.SizeBi = 12;
        firstTable.Columns[1].Width = 50;
        firstTable.Columns[4].Width += 30;
        firstTable.Columns[5].Width += 30;
        firstTable.TableDirection = WdTableDirection.wdTableDirectionRtl;
        firstTable.Rows.Alignment = WdRowAlignment.wdAlignRowCenter;
        firstTable.Borders.InsideLineStyle = WdLineStyle.wdLineStyleSingle;
        firstTable.Borders.OutsideLineStyle = WdLineStyle.wdLineStyleSingle;
        firstTable.Borders.InsideLineWidth = WdLineWidth.wdLineWidth150pt;
        firstTable.Borders.OutsideLineWidth = WdLineWidth.wdLineWidth150pt;
        firstTable.Range.ParagraphFormat.SpaceBefore = wordApp.CentimetersToPoints(0.0f);
        firstTable.Range.ParagraphFormat.SpaceAfter = wordApp.CentimetersToPoints(0.0f);

        // عناوين الأعمدة
        string[] firstTableHeaders = { "م", "الحصر/السنة", "القضية/السنة", "الرقم الكلي/السنة", "الحكم", "التهمة" };
        for (int col = 0; col < firstTableHeaders.Length; col++)
        {
            firstTable.Cell(1, col + 1).Range.Text = firstTableHeaders[col];
            firstTable.Cell(1, col + 1).Shading.BackgroundPatternColor = WdColor.wdColorGray10;
            firstTable.Cell(1, col + 1).Range.Font.BoldBi = 4;
            firstTable.Cell(1, col + 1).Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;
            firstTable.Cell(1, col + 1).VerticalAlignment = WdCellVerticalAlignment.wdCellAlignVerticalCenter;
            firstTable.Cell(1, col + 1).Range.Font.SizeBi = 12;
            firstTable.Cell(1, col + 1).Range.ParagraphFormat.SpaceBefore = 1.5f;
            firstTable.Cell(1, col + 1).Range.ParagraphFormat.SpaceAfter = 1.5f;
            firstTable.Cell(1, col + 1).Range.Font.NameBi = "Cairo";
        }

        // إضافة الصفوف (البيانات)
        for (int i = 0; i < tableData.Count; i++)
        {
            // العمود الأول: رقم تسلسلي
            firstTable.Cell(i + 2, 1).Range.Text = (index + i).ToString();
            firstTable.Cell(i + 2, 1).Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;
            firstTable.Cell(i + 2, 1).VerticalAlignment = WdCellVerticalAlignment.wdCellAlignVerticalCenter;
            firstTable.Cell(i + 2, 1).Range.Font.SizeBi = 9;
            firstTable.Cell(i + 2, 1).Range.Font.BoldBi = 4;
            firstTable.Cell(i + 2, 1).Range.Font.NameBi = "Cairo";

            // استدعاء القيم بالترتيب الجديد
            string hasr = tableData[i].ElementAtOrDefault(0) ?? "";
            string qadia = tableData[i].ElementAtOrDefault(1) ?? "";
            string totalCombined = tableData[i].ElementAtOrDefault(2) ?? "";
            string hokm = tableData[i].ElementAtOrDefault(3) ?? "";
            string tohma = tableData[i].ElementAtOrDefault(4) ?? "";

            // تعبئة الخلايا
            firstTable.Cell(i + 2, 2).Range.Text = hasr;             // الحصر/السنة
            firstTable.Cell(i + 2, 3).Range.Text = qadia;            // القضية/السنة
            firstTable.Cell(i + 2, 4).Range.Text = totalCombined;    // الرقم الكلي/السنة (جاهز من المصدر)
            firstTable.Cell(i + 2, 5).Range.Text = hokm;             // الحكم
            firstTable.Cell(i + 2, 6).Range.Text = tohma;            // التهمة

            // تنسيق الأعمدة من 2 إلى 6
            for (int c = 2; c <= 6; c++)
            {
                var cell = firstTable.Cell(i + 2, c);
                cell.Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;
                cell.VerticalAlignment = WdCellVerticalAlignment.wdCellAlignVerticalCenter;
                cell.Range.Font.SizeBi = 9;
                cell.Range.Font.BoldBi = 4;
                cell.Range.Font.NameBi = "Cairo";
                cell.Range.ParagraphFormat.SpaceBefore = 1.5f;
                cell.Range.ParagraphFormat.SpaceAfter = 1.5f;
            }
        }
    }


    private static void CreateSignatureTableDynamic(dynamic wordDoc, dynamic wordApp, List<List<string>> secondTableData)
    {
        // Add spacing paragraph
        dynamic par = wordDoc.Paragraphs.Add();
        par.Range.Text = "";
        par.Range.Font.NameBi = "Cairo";
        par.Range.Font.SizeBi = 1;
        par.Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphRight;  // Align center
        par.Range.BoldBi = 8;
        par.Range.ParagraphFormat.SpaceBefore = 0.0f;
        par.Range.ParagraphFormat.SpaceAfter = 0.0f;
        par.Range.InsertParagraphAfter();

        // Create signature table
        dynamic secondTable = wordDoc.Tables.Add(par.Range, secondTableData.Count, 4);
        secondTable.Range.Font.NameBi = "Cairo";
        secondTable.Range.Font.SizeBi = 12;
        secondTable.Borders.InsideLineStyle = WdLineStyle.wdLineStyleNone;
        secondTable.Borders.OutsideLineStyle = WdLineStyle.wdLineStyleNone;
        secondTable.TableDirection = WdTableDirection.wdTableDirectionRtl;
        secondTable.Range.ParagraphFormat.SpaceBefore = wordApp.CentimetersToPoints(0.0f);

        // Fill signature table data
        for (int i = 0; i < secondTableData.Count; i++)
        {
            for (int j = 0; j < Math.Min(secondTableData[i].Count, 4); j++)
            {
                secondTable.Cell(i + 1, j + 1).Range.Text = secondTableData[i][j] ?? "";
                secondTable.Cell(i + 1, j + 1).Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;
                secondTable.Cell(i + 1, j + 1).VerticalAlignment = WdCellVerticalAlignment.wdCellAlignVerticalCenter;
                secondTable.Cell(i + 1, j + 1).Range.Font.NameBi = "Cairo";

                // Different formatting for different rows
                if (i == 0) // Title row
                {
                    secondTable.Cell(i + 1, j + 1).Range.Font.SizeBi = 12;
                    secondTable.Cell(i + 1, j + 1).Range.Font.BoldBi = true;
                }
                else if (i == 1) // Rank row
                {
                    secondTable.Cell(i + 1, j + 1).Range.Font.SizeBi = 12;
                    secondTable.Cell(i + 1, j + 1).Range.Font.BoldBi = false;
                }
                else // Name row
                {
                    secondTable.Cell(i + 1, j + 1).Range.Font.SizeBi = 12;
                    secondTable.Cell(i + 1, j + 1).Range.Font.BoldBi = true;
                }
            }
        }
    }

    public void WriteTableToWordInterop(string filePath, List<List<string>> data, DateTime time)
    {
        dynamic wordApp = null;
        dynamic wordDoc = null;

        try
        {
            // Initialize Word application
            wordApp = new Application();
            wordDoc = wordApp.Documents.Add();

            wordDoc.Paragraphs.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;
            wordDoc.PageSetup.TopMargin = wordApp.CentimetersToPoints(5f); // Adjust as needed
            wordDoc.PageSetup.BottomMargin = wordApp.CentimetersToPoints(1.5f); // Adjust as needed
            wordDoc.PageSetup.LeftMargin = wordApp.CentimetersToPoints(1f); // Adjust as needed
            wordDoc.PageSetup.RightMargin = wordApp.CentimetersToPoints(1f); // Adjust as needed

            wordDoc.PageSetup.PaperSize = WdPaperSize.wdPaperB5;
            wordDoc.PageSetup.Orientation = WdOrientation.wdOrientPortrait;

            string[] headers = { "جملة الثمن", "الوزن", "الفئة", "العيار", "العدد", "الصنف" };

            // Create a table for the first two paragraphs, with two columns
            dynamic headerTable = wordDoc.Tables.Add(wordDoc.Paragraphs.Add().Range, 2, 2);
            headerTable.Rows.Alignment = WdRowAlignment.wdAlignRowCenter;
            headerTable.Borders.InsideLineStyle = WdLineStyle.wdLineStyleNone;
            headerTable.Borders.OutsideLineStyle = WdLineStyle.wdLineStyleNone;

            // Add content for the first column (first paragraph)
            headerTable.Cell(1, 1).Range.Text = time.ToString("dd/MM/yyyy") + " :تاريخ الفاتورة";
            headerTable.Cell(1, 1).Range.Font.NameBi = "Cairo";
            headerTable.Cell(1, 1).Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphLeft;
            headerTable.Cell(1, 1).Range.Font.Bold = 8;
            headerTable.Cell(1, 1).Range.ParagraphFormat.SpaceBefore = 0f;
            headerTable.Cell(1, 1).Range.ParagraphFormat.SpaceAfter = 0f;


            headerTable.Cell(1, 2).Range.Text = "";
            headerTable.Cell(1, 2).Range.Font.NameBi = "Cairo";
            headerTable.Cell(1, 2).Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphLeft;
            headerTable.Cell(1, 2).Range.Font.Bold = 8;
            headerTable.Cell(1, 2).Range.ParagraphFormat.SpaceBefore = 0f;
            headerTable.Cell(1, 2).Range.ParagraphFormat.SpaceAfter = 0f;
            // headerTable.Cell(1, 1).Range.ParagraphFormat.ReadingOrder = Word.WdReadingOrder.wdReadingOrderRtl; // Right to left

            // Add content for the second column (second paragraph)
            headerTable.Cell(2, 1).Range.Text = " :رقم الفاتورة ";
            headerTable.Cell(2, 1).Range.Font.NameBi = "Cairo";
            headerTable.Cell(2, 1).Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphLeft;
            headerTable.Cell(2, 1).Range.Font.Bold = 8;
            headerTable.Cell(2, 1).Range.ParagraphFormat.SpaceBefore = 0f;
            headerTable.Cell(2, 1).Range.ParagraphFormat.SpaceAfter = 0f;

            headerTable.Cell(2, 2).Range.Text = "الاسم: ";
            headerTable.Cell(2, 2).Range.Font.NameBi = "Cairo";
            headerTable.Cell(2, 2).Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphRight;
            headerTable.Cell(2, 2).Range.Font.BoldBi = 8;
            headerTable.Cell(2, 2).Range.Font.SizeBi = 15;
            headerTable.Cell(2, 2).Range.ParagraphFormat.SpaceBefore = 1f;
            headerTable.Cell(2, 2).Range.ParagraphFormat.SpaceAfter = 0f;

            headerTable.Range.ParagraphFormat.SpaceAfter = wordApp.CentimetersToPoints(0.0f); // Set space after header table

            //  headerTable.Cell(1, 2).Range.ParagraphFormat.ReadingOrder = Word.WdReadingOrder.wdReadingOrderRtl; // Right to left

            // Add third paragraph with a larger font (Arabic text)
            dynamic par = wordDoc.Paragraphs.Add();
            par.Range.Text = "";
            par.Range.Font.NameBi = "Cairo";  // Apply the font for Bi-Directional (Arabic) text
            par.Range.Font.SizeBi = 1;  // Set font size for Arabic text
            par.Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphRight;  // Align center
            par.Range.BoldBi = 8;
            par.Range.ParagraphFormat.SpaceBefore = 0.0f;
            par.Range.ParagraphFormat.SpaceAfter = 0.0f;

            // par.Range.ParagraphFormat.ReadingOrder = Word.WdReadingOrder.wdReadingOrderRtl;  // Ensure it's right-to-left
            par.Range.InsertParagraphAfter();

            // Add bill number paragraph
            // Add table
            dynamic table = wordDoc.Tables.Add(par.Range, data.Count + 1, data[0].Count);
            table.TableDirection = WdTableDirection.wdTableDirectionRtl;
            table.Rows.Alignment = WdRowAlignment.wdAlignRowCenter;
            table.Borders.InsideLineStyle = WdLineStyle.wdLineStyleSingle;
            table.Borders.OutsideLineStyle = WdLineStyle.wdLineStyleSingle;
            table.Borders.InsideLineWidth = WdLineWidth.wdLineWidth150pt;
            table.Borders.OutsideLineWidth = WdLineWidth.wdLineWidth150pt;
            table.Range.ParagraphFormat.SpaceBefore = wordApp.CentimetersToPoints(0.0f); // Move body table up by half a centimeter
                                                                                         // Set header row
            for (int i = 0; i < headers.Length; i++)
            {
                table.Cell(1, i + 1).Range.Text = headers[i];
                table.Cell(1, i + 1).Range.Font.BoldBi = 4; // Set bold for headers
                table.Cell(1, i + 1).Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;
                table.Cell(1, i + 1).VerticalAlignment = WdCellVerticalAlignment.wdCellAlignVerticalCenter;
                // table.Cell(1, i + 1).Range.ParagraphFormat.ReadingOrder = Word.WdReadingOrder.wdReadingOrderLtr;
                table.Cell(1, i + 1).Range.Font.SizeBi = 12;

                table.Cell(1, i + 1).Range.ParagraphFormat.SpaceBefore = 1.5f;
                table.Cell(1, i + 1).Range.ParagraphFormat.SpaceAfter = 1.5f;
                table.Cell(1, i + 1).Range.Font.NameBi = "Cairo";

            }

            // Set data rows
            for (int i = 0; i < data.Count; i++)
            {
                for (int j = 0; j < data[i].Count; j++)
                {
                    table.Cell(i + 2, j + 1).Range.Text = data[i][j];
                    table.Cell(i + 2, j + 1).Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;
                    table.Cell(i + 2, j + 1).VerticalAlignment = WdCellVerticalAlignment.wdCellAlignVerticalCenter;
                    table.Cell(i + 2, j + 1).Range.Font.SizeBi = 9;
                    table.Cell(i + 2, j + 1).Range.Font.Size = 12;
                    table.Cell(i + 2, j + 1).Range.Font.Bold = 8;
                    table.Cell(i + 2, j + 1).Range.Font.NameBi = "Cairo";
                    table.Cell(i + 2, j + 1).Range.ParagraphFormat.SpaceBefore = 1.5f;
                    table.Cell(i + 2, j + 1).Range.ParagraphFormat.SpaceAfter = 1.5f;



                }
            }

            // Add additional paragraphs in one row
            dynamic additionalTable = wordDoc.Tables.Add(wordDoc.Paragraphs.Add().Range, 1, 4); // Create a table with 1 row and 4 columns
            additionalTable.Rows.Alignment = WdRowAlignment.wdAlignRowRight;
            additionalTable.Borders.InsideLineStyle = WdLineStyle.wdLineStyleNone;
            additionalTable.Borders.OutsideLineStyle = WdLineStyle.wdLineStyleNone;



            // Set the correct printer tray and print
            wordDoc.PageSetup.FirstPageTray = WdPaperTray.wdPrinterDefaultBin;
            wordDoc.PageSetup.OtherPagesTray = WdPaperTray.wdPrinterDefaultBin;
            wordDoc.PrintOut();

            // Save as PDF
            wordDoc.SaveAs2(filePath, WdSaveFormat.wdFormatPDF);
        }
        catch (Exception ex)
        {
            // Handle exceptions
            Console.WriteLine("Exception: " + ex.Message);
        }
        finally
        {
            // Clean up
            if (wordDoc != null)
            {
                wordDoc.Close(false);
                // Marshal.ReleaseComObject(wordDoc);
            }
            if (wordApp != null)
            {
                wordApp.Quit(false);
                // Marshal.ReleaseComObject(wordApp);
            }
        }
    }

    private static void PrintFile(byte[] pdfData)
    {
        // Create a temporary file for printing
        using (SaveFileDialog saveFileDialog = new SaveFileDialog())
        {

            saveFileDialog.Filter = "Pdf Files|*.pdf"; // Allow saving as any file type
            saveFileDialog.Title = "Save the file";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Save file to selected path
                File.WriteAllBytes(saveFileDialog.FileName, pdfData);

                MessageBox.Show($"تم حفظ الملف بنجاح في:\n{saveFileDialog.FileName}",
                                "تمت العملية",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

            }

        }
    }
}
