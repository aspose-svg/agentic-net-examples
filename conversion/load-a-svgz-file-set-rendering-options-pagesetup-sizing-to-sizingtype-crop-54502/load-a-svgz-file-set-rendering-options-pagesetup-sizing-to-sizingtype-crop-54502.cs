// Task: Load a .svgz file, set rendering options PageSetup.Sizing to SizingType.Crop and render to PDF as
//       cropped.pdf; configure the format-specific rendering options before conversion; save the resulting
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
        // Load the compressed SVGZ file.
        using (SVGDocument document = new SVGDocument("input.svgz"))
        {
            // Create PDF-specific save options.
            PdfSaveOptions pdfOptions = new PdfSaveOptions();

            // Configure page sizing to crop the output to the content bounds.
            pdfOptions.PageSetup.Sizing = SizingType.Crop;

            // Convert the SVGZ document to PDF using the configured options.
            Converter.ConvertSVG(document, pdfOptions, "cropped.pdf");
        }

        Console.WriteLine("Saved cropped.pdf");
    }
}
