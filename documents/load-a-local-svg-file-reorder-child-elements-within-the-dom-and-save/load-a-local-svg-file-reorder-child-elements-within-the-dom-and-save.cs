// Task: Load a local SVG file, reorder child elements within the DOM, and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the working directory)
        string inputPath = "input.svg";
        // Path for the reordered output SVG
        string outputPath = "output.svg";

        // Load the SVG document from file
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Find the element with id="rect1"
            Element rect = document.QuerySelector("#rect1");

            if (rect != null)
            {
                // Move the element to the end of the root's child list.
                // AppendChild automatically re‑parents the node, removing it from its
                // previous position and placing it as the last child.
                root.AppendChild(rect);
            }

            // Save the modified document
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
