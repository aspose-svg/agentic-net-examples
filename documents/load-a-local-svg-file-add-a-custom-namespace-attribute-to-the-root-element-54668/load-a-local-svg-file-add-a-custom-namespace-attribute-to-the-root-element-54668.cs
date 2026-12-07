// Task: Load a local SVG file, add a custom namespace attribute to the root element, and save.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to the SVG file to edit (present in the working directory)
        string inputPath = "input.svg";
        // Path for the edited SVG output
        string outputPath = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Add a custom namespace declaration (xmlns:custom="http://example.com/custom")
            // XML namespace for xmlns attributes is "http://www.w3.org/2000/xmlns/"
            root.SetAttributeNS(
                "http://www.w3.org/2000/xmlns/",
                "xmlns:custom",
                "http://example.com/custom");

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
