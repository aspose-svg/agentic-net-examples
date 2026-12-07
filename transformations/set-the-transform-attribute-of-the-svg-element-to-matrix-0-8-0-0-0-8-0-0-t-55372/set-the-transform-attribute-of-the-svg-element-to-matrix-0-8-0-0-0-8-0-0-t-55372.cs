// Task: Set the transform attribute of the <svg> element to "matrix(0.8,0,0,0.8,0,0)" to uniformly shrink
//       its contents; load or create the SVG document, apply the change to an attached shape, and save a
//       local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to the source SVG (exists in the sandbox)
        string inputPath = "input.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Apply a uniform scaling transform via a matrix attribute
            svgRoot.SetAttribute("transform", "matrix(0.8,0,0,0.8,0,0)");

            // Save the modified SVG to a new file
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine("Saved output.svg");
        }
    }
}
