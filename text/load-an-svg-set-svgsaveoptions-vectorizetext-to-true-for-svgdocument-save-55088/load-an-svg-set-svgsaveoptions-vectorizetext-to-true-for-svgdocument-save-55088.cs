// Task: Load an SVG, set SVGSaveOptions.VectorizeText to true for SVGDocument.Save, scale the text using a
//       transform attribute, and save the scaled SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load the SVG file that contains text (e.g., text.svg)
        using (SVGDocument document = new SVGDocument("text.svg"))
        {
            // Find the first <text> element in the document
            var textElement = document.RootElement.QuerySelector("text");
            if (textElement == null)
                throw new InvalidOperationException("No <text> element found in the SVG.");

            // Apply a scaling transform that keeps the text within the canvas
            // Using a factor of 0.5 reduces the size, preventing it from being clipped.
            textElement.SetAttribute("transform", "scale(0.5)");

            // Configure save options to vectorize text elements
            var saveOptions = new SVGSaveOptions
            {
                VectorizeText = true
            };

            // Save the modified SVG with vectorized text
            document.Save("scaled_vectorized.svg", saveOptions);
        }

        Console.WriteLine("Saved scaled_vectorized.svg");
    }
}
