// Task: Build an SVG document with the builder, convert it to PDF, and save as builder_output.pdf.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (var document = new SVGDocument())
        {
            // Use the SVG builder API to set an attribute on the root <svg> element
            var svgBuilder = new SVGSVGElementBuilder()
                .Version(1.0); // set SVG version via builder

            // Apply the builder configuration to the document's root element
            svgBuilder.Build(document.RootElement);

            // Prepare PDF save options (default options are sufficient)
            var pdfOptions = new PdfSaveOptions();

            // Convert the in‑memory SVG document to PDF and save it
            Converter.ConvertSVG(document, pdfOptions, "builder_output.pdf");
        }

        Console.WriteLine("Saved builder_output.pdf");
    }
}
