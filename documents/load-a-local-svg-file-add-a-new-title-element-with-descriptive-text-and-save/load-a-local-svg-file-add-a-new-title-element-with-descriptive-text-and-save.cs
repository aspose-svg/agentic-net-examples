// Task: Load a local SVG file, add a new <title> element with descriptive text, and save.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Paths to the input and output SVG files (relative to the working directory)
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";

        // SVG namespace URI required for creating new SVG elements
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Access the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Create a new <title> element in the SVG namespace
            SVGElement titleElement = (SVGElement)document.CreateElementNS(SvgNamespace, "title");
            titleElement.TextContent = "Descriptive title for the SVG";

            // Insert the <title> as the first child of the root element
            root.InsertBefore(titleElement, root.FirstChild);

            // Save the modified document
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
