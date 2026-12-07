// Task: Load an SVG file, normalize styling then convert to PDF with configurable save options, and save the
//       PDF.

// Program.cs
using System;
using System.Drawing;                     // For System.Drawing.Color used in PdfSaveOptions
using Aspose.Svg;                         // SVGDocument and related types
using Aspose.Svg.Converters;              // Converter
using Aspose.Svg.Saving;                  // PdfSaveOptions
using Aspose.Svg.Dom;                     // Element and SVGSVGElement

class Program
{
    static void Main()
    {
        // Load the SVG file (must exist in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // --------- Normalize styling ----------
            // List of common presentation attributes to move into the "style" attribute
            string[] presentationAttrs = new[]
            {
                "fill", "stroke", "stroke-width", "stroke-opacity",
                "fill-opacity", "opacity", "font-size", "font-family"
            };

            // Process the root element and all its descendants
            NormalizeElement(document.RootElement, presentationAttrs);
            foreach (Element descendant in document.RootElement.GetElementsByTagName("*"))
            {
                NormalizeElement(descendant, presentationAttrs);
            }

            // --------- Convert to PDF ----------
            // Create PDF save options (you can configure them here)
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            // Example: set a white background (optional, not part of styling)
            pdfOptions.BackgroundColor = Color.White;

            // Perform the conversion and save the PDF
            Converter.ConvertSVG(document, pdfOptions, "output.pdf");
        }

        Console.WriteLine("Saved output.pdf");
    }

    // Moves presentation attributes into a single "style" attribute and removes the originals
    private static void NormalizeElement(Element element, string[] attrs)
    {
        // Build a style string from existing presentation attributes
        var styleParts = new System.Collections.Generic.List<string>();
        foreach (string attr in attrs)
        {
            string value = element.GetAttribute(attr);
            if (!string.IsNullOrEmpty(value))
            {
                styleParts.Add($"{attr}: {value}");
                element.RemoveAttribute(attr);
            }
        }

        // If any style parts were collected, set or append to the existing style attribute
        if (styleParts.Count > 0)
        {
            string existingStyle = element.GetAttribute("style");
            string newStyle = string.Join("; ", styleParts);
            string combinedStyle = string.IsNullOrEmpty(existingStyle)
                ? newStyle
                : $"{existingStyle}; {newStyle}";
            element.SetAttribute("style", combinedStyle);
        }
    }
}
