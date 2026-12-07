// Task: Load an SVG, apply opacity to a text element, set SVGSaveOptions.VectorizeText to true for
//       SVGDocument.Save, and save the resulting SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load the source SVG file (must contain a <text> element)
        using (SVGDocument document = new SVGDocument("text.svg"))
        {
            // Select the first <text> element in the document
            Element textElement = document.QuerySelector("text");
            if (textElement == null)
                throw new InvalidOperationException("No <text> element found in the SVG.");

            // Apply whole‑element opacity (0.5 = 50% transparent)
            textElement.SetAttribute("opacity", "0.5");

            // Configure save options to vectorize text elements
            SVGSaveOptions saveOptions = new SVGSaveOptions
            {
                VectorizeText = true
            };

            // Save the modified SVG with vectorized text
            string outputPath = "output.svg";
            document.Save(outputPath, saveOptions);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
