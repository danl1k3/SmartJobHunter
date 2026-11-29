using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
// Потрібно додати Reference: Microsoft Word Object Library
using Word = Microsoft.Office.Interop.Word;

namespace SmartJobHunter.Interop
{
    /// <summary>
    /// Клас для генерації резюме на базі шаблону Word (Етап 5.1).
    /// </summary>
    public class WordGenerator
    {
        public void CreateResume(string templatePath, string outputPath, Dictionary<string, string> tagsToReplace)
        {
            if (!File.Exists(templatePath))
                throw new FileNotFoundException($"Шаблон не знайдено за шляхом: {templatePath}");

            Word.Application wordApp = null;
            Word.Document wordDoc = null;

            try
            {
                wordApp = new Word.Application
                {
                    Visible = false,
                    DisplayAlerts = Word.WdAlertLevel.wdAlertsNone
                };

                wordDoc = wordApp.Documents.Open(templatePath, ReadOnly: true);

                // Заміна закладок (Bookmarks)
                foreach (var tag in tagsToReplace)
                {
                    if (wordDoc.Bookmarks.Exists(tag.Key))
                    {
                        Word.Bookmark bookmark = wordDoc.Bookmarks[tag.Key];
                        Word.Range range = bookmark.Range;
                        range.Text = tag.Value;
                    }
                }

                // Збереження нового файлу
                wordDoc.SaveAs2(outputPath);
            }
            finally
            {
                // Важливо: закриття та звільнення ресурсів COM, щоб уникнути витоку пам'яті (Етап 7.2)
                if (wordDoc != null)
                {
                    wordDoc.Close(Word.WdSaveOptions.wdDoNotSaveChanges);
                    Marshal.ReleaseComObject(wordDoc);
                }

                if (wordApp != null)
                {
                    wordApp.Quit();
                    Marshal.ReleaseComObject(wordApp);
                }
            }
        }
    }
}