
  using System.Text.RegularExpressions;

  namespace task_manager_api.PDF
  {
      public class PdfParser
      {
          private readonly string _text;

          public PdfParser(string text)
          {
              _text = text;
          }

          public List<string> FindDates()
          {
              var pattern = @"\d{2}/\d{2}/\d{4}";
              return FindAll(pattern);
          }

          public List<string> FindMoneyAmounts()
          {
              var pattern = @"\$[\d,]+\.\d{2}";
              return FindAll(pattern);
          }

          public List<string> FindTaxIds()
          {
              var pattern = @"\d{2}-\d{7}";
              return FindAll(pattern);
          }

          public List<string> FindEmails()
          {
              var pattern = @"\w+@\w+\.\w+";
              return FindAll(pattern);
          }

          public string FindValueAfterLabel(string label)
          {
              var pattern = $@"{label}\s*[:\-]?\s*(.+)";
              var match = Regex.Match(_text, pattern, RegexOptions.IgnoreCase);
              return match.Success ? match.Groups[1].Value.Trim() : "Not found";
          }

          private List<string> FindAll(string pattern)
          {
              var matches = Regex.Matches(_text, pattern);
              return matches.Select(m => m.Value).ToList();
          }
      }
  }
