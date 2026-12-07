// Task: Chain multiple scaling operations by setting the transform attribute to "scale(0.8) scale(1.2)" on a
//       shape; load or create the SVG document, apply the change to an attached shape, and save a local SVG
//       file.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the source SVG (already present in the sandbox)
        string inputPath = "input.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Find the first element that has the CSS class "shape"
            // (the sample input.svg contains several such elements)
            Element shape = document.QuerySelector(".shape");

            if (shape == null)
            {
                Console.WriteLine("No element with class \"shape\" was found.");
                return;
            }

            // Apply two consecutive scaling operations via the transform attribute
            shape.SetAttribute("transform", "scale(0.8) scale(1.2)");

            // Save the modified SVG to a new file
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine("Saved output.svg");
        }
    }
}
