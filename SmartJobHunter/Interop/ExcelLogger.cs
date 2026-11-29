using System;
using System.IO;
using System.Runtime.InteropServices;
// Потрібно додати Reference: Microsoft Excel Object Library
using Excel = Microsoft.Office.Interop.Excel;

namespace SmartJobHunter.Interop
{
    /// <summary>
    /// Клас для ведення аналітичного журналу в Excel (Етап 5.2).
    /// </summary>
    public class ExcelLogger
    {
        public void LogApplication(string logFilePath, string company, string jobTitle, int score, string url)
        {
            Excel.Application excelApp = null;
            Excel.Workbook workbook = null;
            Excel.Worksheet worksheet = null;

            try
            {
                excelApp = new Excel.Application
                {
                    Visible = false,
                    DisplayAlerts = false
                };

                bool fileExists = File.Exists(logFilePath);

                if (fileExists)
                {
                    workbook = excelApp.Workbooks.Open(logFilePath);
                    worksheet = (Excel.Worksheet)workbook.Sheets[1];
                }
                else
                {
                    workbook = excelApp.Workbooks.Add(Type.Missing);
                    worksheet = (Excel.Worksheet)workbook.ActiveSheet;

                    // Створення заголовків для нового файлу
                    worksheet.Cells[1, 1] = "Дата";
                    worksheet.Cells[1, 2] = "Компанія";
                    worksheet.Cells[1, 3] = "Вакансія";
                    worksheet.Cells[1, 4] = "Score (%)";
                    worksheet.Cells[1, 5] = "Посилання";
                }

                // Пошук першого вільного рядка
                int lastRow = worksheet.Cells.SpecialCells(Excel.XlCellType.xlCellTypeLastCell).Row;
                int newRow = lastRow + 1;

                worksheet.Cells[newRow, 1] = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
                worksheet.Cells[newRow, 2] = company;
                worksheet.Cells[newRow, 3] = jobTitle;
                worksheet.Cells[newRow, 4] = score;
                worksheet.Cells[newRow, 5] = url;

                worksheet.Columns.AutoFit();

                if (fileExists)
                {
                    workbook.Save();
                }
                else
                {
                    workbook.SaveAs(logFilePath);
                }
            }
            finally
            {
                // Гарантоване звільнення EXCEL.EXE
                if (worksheet != null) Marshal.ReleaseComObject(worksheet);
                if (workbook != null)
                {
                    workbook.Close(false);
                    Marshal.ReleaseComObject(workbook);
                }
                if (excelApp != null)
                {
                    excelApp.Quit();
                    Marshal.ReleaseComObject(excelApp);
                }
            }
        }
    }
}