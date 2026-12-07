// Task: Apply directional scaling of 2 horizontally and 0.5 vertically by setting the root transform
//       attribute to "scale(2,0.5)"; load or create the SVG document, apply the change to an attached shape,
//       and save a local SVG file.

// Program.cs
// Applies a directional scale (2 horizontally, 0.5 vertically) to the root <svg> element
// by setting its transform attribute to "scale(2,0.5)". The document is loaded from
// input.svg, the change affects all attached shapes, and the result is saved as output.svg.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to the source SVG (already present in the sandbox)
        string inputPath = "input.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Apply directional scaling by setting the transform attribute
            root.SetAttribute("transform", "scale(2,0.5)");

            // Save the modified SVG to a new file
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
