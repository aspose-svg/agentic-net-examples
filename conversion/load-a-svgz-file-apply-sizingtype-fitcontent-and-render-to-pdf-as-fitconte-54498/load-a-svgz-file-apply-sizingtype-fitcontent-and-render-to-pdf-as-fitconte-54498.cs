// Task: Load a .svgz file, apply SizingType.FitContent and render to PDF as fitcontent.pdf; configure the
//       format-specific rendering options before conversion; save the resulting artifact to a local file.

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
        using (var document = new SVGDocument("input.svgz"))
        {
            // Create PDF save options and set the page sizing to fit the content.
            var options = new PdfSaveOptions();
            options.PageSetup.Sizing = SizingType.FitContent;

            // Convert the SVG document to PDF using the configured options.
            Converter.ConvertSVG(document, options, "fitcontent.pdf");
        }

        Console.WriteLine("Saved fitcontent.pdf");
    }
}
