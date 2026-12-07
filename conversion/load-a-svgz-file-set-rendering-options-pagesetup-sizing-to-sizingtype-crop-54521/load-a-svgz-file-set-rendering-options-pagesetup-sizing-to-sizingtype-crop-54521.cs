// Task: Load a .svgz file, set rendering options PageSetup.Sizing to SizingType.Crop, render to PDF as
//       fitcrop.pdf; configure the format-specific rendering options before conversion; save the resulting
//       artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Input SVGZ file (compressed SVG) and output PDF file names
        const string inputPath = "input.svgz";
        const string outputPath = "fitcrop.pdf";

        // Load the SVGZ document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Create PDF save options and set the page sizing to Crop
            PdfSaveOptions options = new PdfSaveOptions();
            options.PageSetup.Sizing = SizingType.Crop;

            // Convert the SVGZ document to PDF using the configured options
            Converter.ConvertSVG(document, options, outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
