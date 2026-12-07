// Task: Load a local SVG file, clone an existing element, insert the clone, and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Paths (relative to the sandbox working directory)
        const string inputFile = "input.svg";
        const string outputFile = "cloned-output.svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Get the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Find the first <rect> element to clone (adjust selector if needed)
            Element elementToClone = root.QuerySelector("rect");
            if (elementToClone == null)
                throw new InvalidOperationException("No <rect> element found to clone.");

            // Deep‑clone the element (including its children and attributes)
            Element clonedElement = (Element)elementToClone.CloneNode(true);

            // Insert the cloned element as the last child of the root <svg>
            root.AppendChild(clonedElement);

            // Save the modified SVG document
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
