// Task: Apply scaling after translation by ordering the transform attribute as "matrix(1,0,0,1,30,30)
//       scale(0.8)"; load or create the SVG document, apply the change to an attached shape, and save a
//       local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the source SVG (already present in the sandbox)
        const string inputFile = "input.svg";
        // Path for the modified SVG output
        const string outputFile = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Find a shape to modify – use the rectangle with id "rect1"
            Element shape = svgRoot.GetElementById("rect1");
            if (shape == null)
                throw new InvalidOperationException("Shape with id 'rect1' not found.");

            // Apply the required transform: translate via matrix, then scale
            shape.SetAttribute("transform", "matrix(1,0,0,1,30,30) scale(0.8)");

            // Save the modified document
            document.Save(outputFile);
        }

        Console.WriteLine("Saved output.svg");
    }
}
