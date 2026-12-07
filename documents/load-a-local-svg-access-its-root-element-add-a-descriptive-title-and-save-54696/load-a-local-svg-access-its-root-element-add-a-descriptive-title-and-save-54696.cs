// Task: Load a local SVG, access its root element, add a descriptive title, and save the updated SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the sandbox)
        const string inputPath = "input.svg";
        // Path for the modified SVG output
        const string outputPath = "output.svg";
        // SVG namespace required for creating new elements
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Access the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Create a <title> element in the SVG namespace
            Element titleElement = document.CreateElementNS(SvgNamespace, "title");
            // Set the title text
            titleElement.InnerHTML = "Descriptive SVG Title";

            // Append the title as the first child of the root element
            root.InsertBefore(titleElement, root.FirstChild);

            // Save the updated SVG document
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
