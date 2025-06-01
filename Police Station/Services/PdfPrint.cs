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
        List<List<string>> secondTableData,int index)
    {
        dynamic wordApp = null;
        dynamic wordDoc = null;
        try
        {
            // Create Word Application and Document
             wordApp = new Application();
             wordDoc = wordApp.Documents.Add();

            // Set document's orientation to portrait and margins
            wordDoc.PageSetup.Orientation = WdOrientation.wdOrientPortrait;
            wordDoc.PageSetup.TopMargin = wordApp.CentimetersToPoints(2);
            wordDoc.PageSetup.BottomMargin = wordApp.CentimetersToPoints(2);
            wordDoc.PageSetup.LeftMargin = wordApp.CentimetersToPoints(2);
            wordDoc.PageSetup.RightMargin = wordApp.CentimetersToPoints(2);
            wordDoc.Paragraphs.Alignment = WdParagraphAlignment.wdAlignParagraphRight;
            wordDoc.PageSetup.PaperSize = WdPaperSize.wdPaperA4;

            // Add the header in the top-right
            dynamic headerParagraph = wordDoc.Content.Paragraphs.Add();
            headerParagraph.Range.Text = "مديرية أمن أسيوط";
            headerParagraph.Range.Font.NameBi = "Cairo"; // Set the font for all lines
            headerParagraph.Range.Font.SizeBi = 11; // Set the size for all lines
            headerParagraph.Range.Font.BoldBi = 1; // Set bold for all lines
            headerParagraph.Alignment = WdParagraphAlignment.wdAlignParagraphRight;
            headerParagraph.SpaceAfter = 0;
            headerParagraph.SpaceBefore = 12;
            headerParagraph.Range.InsertParagraphAfter();
            dynamic headerParagraph2 = wordDoc.Content.Paragraphs.Add();
            headerParagraph2.Range.Text = "مركز شرطة الفتح";
            headerParagraph2.Range.Font.NameBi = "Cairo"; // Set the font for all lines
            headerParagraph2.Range.Font.SizeBi = 10; // Set the size for all lines
            headerParagraph2.Range.Font.BoldBi = 1; // Set bold for all lines
            headerParagraph2.Alignment = WdParagraphAlignment.wdAlignParagraphRight;
            headerParagraph2.SpaceAfter = 0;
            headerParagraph2.SpaceBefore = 0;
            headerParagraph2.Range.InsertParagraphAfter();
            dynamic headerParagraph3 = wordDoc.Content.Paragraphs.Add();
            headerParagraph3.Range.Text = "وحدة المباحث";
            headerParagraph3.Range.Font.NameBi = "Cairo"; // Set the font for all lines
            headerParagraph3.Range.Font.SizeBi = 9; // Set the size for all lines
            headerParagraph3.Range.Font.BoldBi = 1; // Set bold for all lines
            headerParagraph3.Alignment = WdParagraphAlignment.wdAlignParagraphRight;
            headerParagraph3.SpaceAfter = 12;
            headerParagraph3.SpaceBefore = 0;
            headerParagraph3.Range.InsertParagraphAfter();

            // Add the title in the center
            dynamic titleParagraph = wordDoc.Content.Paragraphs.Add();
            titleParagraph.Range.Text = target;
            titleParagraph.Range.Font.NameBi = "Cairo";
            titleParagraph.Range.Font.SizeBi = 16;
            titleParagraph.Range.Font.Bold = 8;
            titleParagraph.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;
            titleParagraph.Range.InsertParagraphAfter();
            titleParagraph.Range.ParagraphFormat.SpaceBefore = 0.0f;
            titleParagraph.Range.ParagraphFormat.SpaceAfter = 0.0f;

            // Add the paragraph on the right
            dynamic infoParagraph = wordDoc.Content.Paragraphs.Add();
            infoParagraph.Range.Text = $"مرسل إليكم المحكوم عليه/{criminalName}";
            infoParagraph.Range.Font.NameBi = "Cairo";
            infoParagraph.Range.Font.SizeBi = 12;
            infoParagraph.Range.Font.boldBi = 4;
            infoParagraph.Alignment = WdParagraphAlignment.wdAlignParagraphRight;
            infoParagraph.SpaceAfter = 0;
            infoParagraph.Range.InsertParagraphAfter();
            dynamic infoParagraph2 = wordDoc.Content.Paragraphs.Add();
            infoParagraph2.Range.Text = $"المقيم {address} - يحمل قومي رقم {nationalId}";
            infoParagraph2.Range.Font.NameBi = "Cairo";
            infoParagraph2.Range.Font.SizeBi = 12;
            infoParagraph2.Range.Font.boldBi = 4;
            infoParagraph2.Alignment = WdParagraphAlignment.wdAlignParagraphRight;
            infoParagraph2.SpaceAfter = 12;
            infoParagraph2.Range.InsertParagraphAfter();

            // Add the first table (5 columns)
            dynamic firstTable = wordDoc.Tables.Add(wordDoc.Paragraphs.Add().Range, tableData.Count + 1, 5);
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
            firstTable.Range.ParagraphFormat.SpaceBefore = wordApp.CentimetersToPoints(0.0f); // Move body table up by half a centimeter
            firstTable.Range.ParagraphFormat.SpaceAfter = wordApp.CentimetersToPoints(0.0f); // Move body table up by half a centimeter



            // Add headers to the first table
            string[] firstTableHeaders = { "م", "الحصر/السنة", "القضية/السنة", "الحكم", "التهمة" };
            for (int col = 0; col < 5; col++)
            {
                firstTable.Cell(1, col+1).Range.Text = firstTableHeaders[col];
                firstTable.Cell(1, col+1).Shading.BackgroundPatternColor = WdColor.wdColorGray10;
                firstTable.Cell(1, col + 1).Range.Font.BoldBi = 4; // Set bold for headers
                firstTable.Cell(1, col + 1).Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;
                firstTable.Cell(1, col + 1).VerticalAlignment = WdCellVerticalAlignment.wdCellAlignVerticalCenter;
                // table.Cell(1, i + 1).Range.ParagraphFormat.ReadingOrder = Word.WdReadingOrder.wdReadingOrderLtr;
                firstTable.Cell(1, col + 1).Range.Font.SizeBi = 12;
                firstTable.Cell(1, col + 1).Range.ParagraphFormat.SpaceBefore = 1.5f;
                firstTable.Cell(1, col + 1).Range.ParagraphFormat.SpaceAfter = 1.5f;
                firstTable.Cell(1, col + 1).Range.Font.NameBi = "Cairo";

            }

            // Add rows to the first table
            for (int i = 0; i < tableData.Count; i++)
            {
                firstTable.Cell(i + 2, 1).Range.Text = (index).ToString();
                index++;
                firstTable.Cell(i + 2, 1).Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;

                for (int j = 0; j < tableData[i].Count; j++)
                {
                    firstTable.Cell(i + 2, j + 2).Range.Text = tableData[i][j];
                    firstTable.Cell(i + 2, j + 2).Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;
                    firstTable.Cell(i + 2, j + 2).VerticalAlignment = WdCellVerticalAlignment.wdCellAlignVerticalCenter;
                    firstTable.Cell(i + 2, j + 2).Range.Font.SizeBi = 9;
                    firstTable.Cell(i + 2, j + 2).Range.Font.BoldBi = 4;
                    firstTable.Cell(i + 2, j + 2).Range.Font.NameBi = "Cairo";
                    firstTable.Cell(i + 2, j + 2).Range.ParagraphFormat.SpaceBefore = 1.5f;
                    firstTable.Cell(i + 2, j + 2).Range.ParagraphFormat.SpaceAfter = 1.5f;


                }
            }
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
            // Add the second table (3 columns and 2 rows)
            dynamic secondTable = wordDoc.Tables.Add(par.Range, secondTableData.Count, 3);
            secondTable.Range.Font.NameBi = "Cairo";
            secondTable.Range.Font.SizeBi = 12;
            secondTable.Borders.InsideLineStyle = WdLineStyle.wdLineStyleNone;
            secondTable.Borders.OutsideLineStyle = WdLineStyle.wdLineStyleNone;
            secondTable.TableDirection = WdTableDirection.wdTableDirectionRtl;



            secondTable.Range.ParagraphFormat.SpaceBefore = wordApp.CentimetersToPoints(0.0f); // Move body table up by half a centimeter
            // Add rows to the second table
            for (int i = 0; i < secondTableData.Count; i++)
            {
                for (int j = 0; j < secondTableData[i].Count; j++)
                {
                    secondTable.Cell(i + 1, j + 1).Range.Text = secondTableData[i][j];
                    secondTable.Cell(i + 1, j + 1).Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphRight;
                    secondTable.Cell(i + 2, j + 1).VerticalAlignment = WdCellVerticalAlignment.wdCellAlignVerticalCenter;
                    secondTable.Cell(i + 2, j + 1).Range.Font.SizeBi = 9;
                    secondTable.Cell(i + 2, j + 1).Range.Font.BoldBi = 8;
                    secondTable.Cell(i + 2, j + 1).Range.Font.NameBi = "Cairo";
                    secondTable.Cell(i + 2, j + 1).Range.ParagraphFormat.SpaceAfter = 1.5f;

                }
            }

            // Print the document
            wordApp.ActivePrinter = new PrinterSettings().PrinterName;
            wordDoc.PrintOut();

            // Clean up
            wordDoc.Close(false);
            wordApp.Quit();

        }
        catch (Exception ex)
        {
            MessageBox.Show("Error: " + ex.Message);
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
