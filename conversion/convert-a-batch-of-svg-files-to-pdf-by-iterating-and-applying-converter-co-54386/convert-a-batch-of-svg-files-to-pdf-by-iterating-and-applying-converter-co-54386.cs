// Task: Convert a batch of SVG files to PDF by iterating and applying Converter.ConvertSVG; save the
//       resulting artifact to a local file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Get all SVG files in the current working directory.
        string[] svgFiles = Directory.GetFiles(Directory.GetCurrentDirectory(), "*.svg", SearchOption.TopDirectoryOnly);

        foreach (string svgPath in svgFiles)
        {
            // Determine the output PDF file name (same base name, .pdf extension).
            string pdfPath = Path.ChangeExtension(svgPath, ".pdf");

            // Load the SVG document.
            using (SVGDocument document = new SVGDocument(svgPath))
            {
                // Create default PDF save options.
                PdfSaveOptions saveOptions = new PdfSaveOptions();

                // Convert the SVG to PDF and save the result.
                Converter.ConvertSVG(document, saveOptions, pdfPath);
            }

            Console.WriteLine($"Saved {Path.GetFileName(pdfPath)}");
        }
    }
}
