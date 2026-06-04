using iText.Kernel.Pdf;
  using iText.Kernel.Pdf.Canvas.Parser;
  using iText.Kernel.Pdf.Canvas.Parser.Listener;

  namespace task_manager_api.PDF
  {
      public class PdfExtractor
      {
          public string ExtractText(string filePath)
          {
              var fullText = new System.Text.StringBuilder();

              using (var reader = new PdfReader(filePath))
              using (var pdf = new PdfDocument(reader))
              {
                  int totalPages = pdf.GetNumberOfPages();

                  for (int i = 1; i <= totalPages; i++)
                  {
                      var page = pdf.GetPage(i);
                      var strategy = new SimpleTextExtractionStrategy();
                      string pageText = PdfTextExtractor.GetTextFromPage(page,
  strategy);

                      fullText.AppendLine($"--- Page {i} ---");
                      fullText.AppendLine(pageText);
                  }
              }

              return fullText.ToString();
          }
      }
  }