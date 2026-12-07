// Task: Load an SVG file, configure custom fonts then render to PDF, and save the PDF.

using System;
using System.IO;
using System.Linq;
using Aspose.Svg;
using Aspose.Svg.Services;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        const string svgPath = "input.svg";
        const string pdfPath = "output.pdf";

        // Ensure a fonts folder exists and contains at least one font.
        string fontsFolder = "fonts";
        Directory.CreateDirectory(fontsFolder);
        bool hasFont = Directory.EnumerateFiles(fontsFolder, "*.ttf").Any() ||
                       Directory.EnumerateFiles(fontsFolder, "*.otf").Any();

        if (!hasFont)
        {
            string systemFonts = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
            string firstFont = Directory.GetFiles(systemFonts, "*.ttf").FirstOrDefault()
                               ?? Directory.GetFiles(systemFonts, "*.otf").FirstOrDefault();

            if (firstFont != null)
            {
                string dest = Path.Combine(fontsFolder, Path.GetFileName(firstFont));
                File.Copy(firstFont, dest, overwrite: true);
            }
        }

        // Configure custom fonts folder.
        using (Configuration configuration = new Configuration())
        {
            IUserAgentService userAgentService = configuration.GetService<IUserAgentService>();
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder);

            // Load SVG with the configured environment.
            using (SVGDocument document = new SVGDocument(svgPath, configuration))
            {
                // Convert to PDF.
                Converter.ConvertSVG(document, new PdfSaveOptions(), pdfPath);
            }
        }

        Console.WriteLine($"Saved {pdfPath}");
    }
}
