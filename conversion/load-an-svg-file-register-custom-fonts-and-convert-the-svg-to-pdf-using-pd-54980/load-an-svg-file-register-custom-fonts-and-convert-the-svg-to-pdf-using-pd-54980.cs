// Task: Load an SVG file, register custom fonts and convert the SVG to PDF using PdfSaveOptions, and save
//       the PDF.

using System;
using System.IO;
using System.Linq;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Services;

class Program
{
    static void Main()
    {
        // Ensure the custom fonts folder exists (can be empty for this demo)
        Directory.CreateDirectory("fonts");

        // Populate the fonts folder with at least one system font if it is empty
        var systemFontsPath = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
        var firstFont = Directory.GetFiles(systemFontsPath, "*.ttf")
                                 .Concat(Directory.GetFiles(systemFontsPath, "*.otf"))
                                 .FirstOrDefault();

        if (firstFont != null)
        {
            var destPath = Path.Combine("fonts", Path.GetFileName(firstFont));
            if (!File.Exists(destPath))
                File.Copy(firstFont, destPath);
        }

        // Create a configuration and register the custom fonts folder
        using (var configuration = new Configuration())
        {
            var userAgent = configuration.GetService<IUserAgentService>();
            userAgent.FontsSettings.SetFontsLookupFolder("fonts");

            // Load the SVG document with the configured settings
            using (var document = new SVGDocument("input.svg", configuration))
            {
                // Prepare PDF save options
                var pdfOptions = new PdfSaveOptions();

                // Convert SVG to PDF
                Converter.ConvertSVG(document, pdfOptions, "output.pdf");
            }
        }

        Console.WriteLine("Saved output.pdf");
    }
}
