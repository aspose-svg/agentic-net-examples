// Task: Apply a non‑uniform scaling matrix "matrix(1,0,0,2,0,0)" to stretch a shape vertically; load or
//       create the SVG document, apply the change to an attached shape, and save a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the existing SVG file (input.svg is in the working directory)
        string inputPath = "input.svg";
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Find the first element with class "shape"
            Element shape = document.QuerySelector(".shape");
            if (shape == null)
            {
                Console.WriteLine("No element with class \"shape\" was found.");
                return;
            }

            // Apply a non‑uniform scaling matrix that stretches vertically
            shape.SetAttribute("transform", "matrix(1,0,0,2,0,0)");

            // Save the modified SVG
            string outputPath = "scaled.svg";
            document.Save(outputPath);
            Console.WriteLine("Saved scaled.svg");
        }
    }
}
