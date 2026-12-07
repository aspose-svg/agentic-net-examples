// Task: Load an SVG, set font-size presentation attributes on text elements and use Converter.ConvertSVG
//       with PdfSaveOptions to save PDF.

using System;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Load the SVG document from the working directory
        using (var document = new SVGDocument("input.svg"))
        {
            // Retrieve all <text> elements in the document
            HTMLCollection textElements = document.RootElement.GetElementsByTagName("text");

            // Set a font-size presentation attribute on each text element
            foreach (Element element in textElements)
            {
                element.SetAttribute("font-size", "24px");
            }

            // Prepare PDF save options
            var pdfOptions = new PdfSaveOptions();

            // Convert the modified SVG to PDF
            Converter.ConvertSVG(document, pdfOptions, "output.pdf");
        }

        // Inform the user about the generated file
        Console.WriteLine("Saved output.pdf");
    }
}
