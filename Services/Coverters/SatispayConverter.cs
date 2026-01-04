using AllinWallet.Models;
using CsvHelper;
using CsvHelper.Configuration;
using OfficeOpenXml;
using System.Globalization;
using System.Text;

namespace AllinWallet.Services.Coverters
{
    public class SatispayConverter
    {

        public List<CsvSatispay> ReadExcel(string filePath)
        {
            var righe = new List<CsvSatispay>();

            ExcelPackage.License.SetNonCommercialPersonal("Fabio Vassura");

            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                var worksheet = package.Workbook.Worksheets.FirstOrDefault();
                if (worksheet == null)
                    throw new Exception("Il file Excel non contiene fogli di lavoro");

                var rowCount = worksheet.Dimension?.Rows ?? 0;
                if (rowCount <= 1)
                    return righe; // Solo header o file vuoto

                for (int row = 2; row <= rowCount; row++)
                {
                    var record = new CsvSatispay
                    {
                        Id = Guid.NewGuid(),
                        Date = ParseDateTime(worksheet.Cells[row, 1].Value),
                        Name = worksheet.Cells[row, 2].Value?.ToString() ?? string.Empty,
                        Kind = worksheet.Cells[row, 3].Value?.ToString() ?? string.Empty,
                        Amount = ParseDecimal(worksheet.Cells[row, 4].Value),
                        Currency = worksheet.Cells[row, 5].Value?.ToString() ?? string.Empty,
                        State = worksheet.Cells[row, 6].Value?.ToString() ?? string.Empty,
                        ExtraInfo = string.Empty
                    };

                    righe.Add(record);
                }
            }

            return righe;
        }

        public void WriteCsvModified(string filePath, List<CsvSatispay> righe)
        {
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                using (var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)))
                {
                    csv.WriteRecords(righe);
                    writer.Flush();
                }
            }
        }

        private DateTime ParseDateTime(object dateValue)
        {
            if (dateValue == null)
                return DateTime.MinValue;

            // Se è già un DateTime (tipico per Excel)
            if (dateValue is DateTime dt)
                return dt;

            // Se è un double (data Excel seriale)
            if (dateValue is double serialDate)
            {
                try
                {
                    return DateTime.FromOADate(serialDate);
                }
                catch
                {
                    return DateTime.MinValue;
                }
            }

            // Se è una stringa, usa la cultura italiana
            var dateString = dateValue.ToString();
            if (string.IsNullOrWhiteSpace(dateString))
                return DateTime.MinValue;

            var italianCulture = new CultureInfo("it-IT");

            // Prova diversi formati comuni
            var formats = new[]
            {
                "dd/MM/yyyy HH:mm:ss",
                "dd/MM/yyyy",
                "dd-MM-yyyy HH:mm:ss",
                "dd-MM-yyyy",
                "dd.MM.yyyy HH:mm:ss",
                "dd.MM.yyyy",
                "yyyy-MM-dd HH:mm:ss",
                "yyyy-MM-dd"
            };

            foreach (var format in formats)
            {
                if (DateTime.TryParseExact(dateString, format, italianCulture, DateTimeStyles.None, out var result))
                    return result;
            }

            // Fallback su parsing automatico con cultura italiana
            if (DateTime.TryParse(dateString, italianCulture, DateTimeStyles.None, out var fallbackResult))
                return fallbackResult;

            return DateTime.MinValue;
        }

        private decimal ParseDecimal(object amountValue)
        {
            if (amountValue == null)
                return 0m;

            // Se è già un numero
            if (amountValue is decimal d)
                return d;
            if (amountValue is double db)
                return (decimal)db;
            if (amountValue is float f)
                return (decimal)f;
            if (amountValue is int i)
                return (decimal)i;

            // Se è una stringa, puliscila e parsala
            var amountString = amountValue.ToString();
            if (string.IsNullOrWhiteSpace(amountString))
                return 0m;

            // Rimuove caratteri non numerici eccetto punto, virgola e segno meno/più
            var cleanAmount = amountString
                .Replace("€", "")
                .Replace("EUR", "")
                .Replace("$", "")
                .Replace(" ", "")
                .Trim();

            // Gestisce sia virgola che punto come separatore decimale
            // Nel formato italiano Excel usa la virgola come separatore decimale
            if (cleanAmount.Contains(",") && !cleanAmount.Contains("."))
            {
                cleanAmount = cleanAmount.Replace(",", ".");
            }
            else if (cleanAmount.Contains(",") && cleanAmount.Contains("."))
            {
                // Se contiene entrambi, rimuove i punti (separatori migliaia) e sostituisce virgola con punto
                cleanAmount = cleanAmount.Replace(".", "").Replace(",", ".");
            }

            if (decimal.TryParse(cleanAmount, NumberStyles.Number | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var result))
                return result;

            return 0m;
        }

    }
}
