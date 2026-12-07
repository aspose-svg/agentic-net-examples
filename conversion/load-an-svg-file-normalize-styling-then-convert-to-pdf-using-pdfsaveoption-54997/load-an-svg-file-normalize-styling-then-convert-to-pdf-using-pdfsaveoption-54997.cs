// Task: Load an SVG file, normalize styling then convert to PDF using PdfSaveOptions, and save the PDF.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the SVG file (input.svg must exist in the working directory)
        using (var document = new SVGDocument("input.svg"))
        {
            // List of presentation attributes to move into the "style" attribute
            string[] presentationAttrs = new[]
            {
                "fill", "stroke", "stroke-width", "stroke-linecap",
                "stroke-linejoin", "stroke-miterlimit", "stroke-dasharray",
                "stroke-dashoffset", "opacity", "fill-opacity", "stroke-opacity"
            };

            // Get every element in the document
            var allElements = document.RootElement.GetElementsByTagName("*");

            foreach (Element element in allElements)
            {
                // Preserve any existing style attribute
                string existingStyle = element.GetAttribute("style");
                var styleBuilder = new System.Text.StringBuilder();

                if (!string.IsNullOrEmpty(existingStyle))
                {
                    // Ensure it ends with a semicolon for easy concatenation
                    styleBuilder.Append(existingStyle.Trim());
                    if (!existingStyle.Trim().EndsWith(";"))
                        styleBuilder.Append(";");
                }

                // Move each presentation attribute into the style string
                foreach (string attr in presentationAttrs)
                {
                    string value = element.GetAttribute(attr);
                    if (!string.IsNullOrEmpty(value))
                    {
                        styleBuilder.Append($"{attr}:{value};");
                        element.RemoveAttribute(attr);
                    }
                }

                // If we added any style information, set the new style attribute
                if (styleBuilder.Length > 0)
                {
                    element.SetAttribute("style", styleBuilder.ToString());
                }
            }

            // Prepare PDF save options (no background color – we only need the options object)
            var pdfOptions = new PdfSaveOptions();

            // Convert the normalized SVG document to PDF
            Converter.ConvertSVG(document, pdfOptions, "output.pdf");
        }

        Console.WriteLine("Saved output.pdf");
    }
}
