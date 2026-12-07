// Task: Load a local SVG with local font references, configure a local fonts lookup folder before loading,
//       and convert the document to PDF; save the resulting artifact to a local file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;
using Aspose.Svg.Services;

class Program
{
    static void Main()
    {
        // Determine a fonts folder that actually contains font files.
        // Prefer the system fonts directory if it exists; otherwise use a local "fonts" folder.
        string fontsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
        if (string.IsNullOrEmpty(fontsFolder) || !Directory.Exists(fontsFolder))
        {
            fontsFolder = "fonts";
            Directory.CreateDirectory(fontsFolder);
        }

        // Create a configuration and point it to the fonts folder.
        using (Configuration configuration = new Configuration())
        {
            IUserAgentService userAgent = configuration.GetService<IUserAgentService>();
            userAgent.FontsSettings.SetFontsLookupFolder(fontsFolder);

            // Load the SVG document with the configured settings.
            using (SVGDocument document = new SVGDocument("input.svg", configuration))
            {
                // Prepare PDF save options (default settings are sufficient).
                var pdfOptions = new PdfSaveOptions();

                // Convert the SVG to PDF.
                Converter.ConvertSVG(document, pdfOptions, "output.pdf");
            }
        }

        Console.WriteLine("Saved output.pdf");
    }
}
