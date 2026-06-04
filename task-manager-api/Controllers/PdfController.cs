
  using Microsoft.AspNetCore.Mvc;
  using task_manager_api.PDF;

  namespace task_manager_api.Controllers
  {
      [ApiController]
      [Route("api/[controller]")]
      public class PdfController : ControllerBase
      {
          [HttpGet("extract")]
          public IActionResult ExtractText([FromQuery] string filePath)
          {
              if (!System.IO.File.Exists(filePath))
                  return NotFound("PDF file not found at that path");

              var extractor = new PdfExtractor();
              string text = extractor.ExtractText(filePath);

              var parser = new PdfParser(text);

              var result = new
              {
                  rawText = text,
                  dates = parser.FindDates(),
                  moneyAmounts = parser.FindMoneyAmounts(),
                  taxIds = parser.FindTaxIds(),
                  emails = parser.FindEmails()
              };

              return Ok(result);
          }

          [HttpGet("find")]
          public IActionResult FindLabel([FromQuery] string filePath, [FromQuery]
  string label)
          {
              if (!System.IO.File.Exists(filePath))
                  return NotFound("PDF file not found at that path");

              var extractor = new PdfExtractor();
              string text = extractor.ExtractText(filePath);

              var parser = new PdfParser(text);
              string value = parser.FindValueAfterLabel(label);

              return Ok(new { label, value });
          }
      }
  }
