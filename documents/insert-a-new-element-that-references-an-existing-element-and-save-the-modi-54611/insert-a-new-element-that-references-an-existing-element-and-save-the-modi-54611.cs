// Task: Insert a new element that references an existing element, and save the modified SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the sandbox).
        const string inputPath = "input.svg";
        // Path for the modified SVG output.
        const string outputPath = "output.svg";

        // SVG namespace required for creating new SVG elements.
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG document.
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Access the root <svg> element.
            SVGSVGElement root = document.RootElement;

            // Create a <use> element that references an existing element by its id.
            // Here we reference the rectangle with id="rect1" from the original SVG.
            Element useElement = document.CreateElementNS(SvgNamespace, "use");
            useElement.SetAttribute("href", "#rect1");   // Reference the existing element.
            useElement.SetAttribute("x", "10");          // Optional positioning.
            useElement.SetAttribute("y", "10");

            // Append the <use> element to the document tree.
            root.AppendChild(useElement);

            // Save the modified SVG.
            document.Save(outputPath);
        }

        Console.WriteLine("Saved " + outputPath);
    }
}
