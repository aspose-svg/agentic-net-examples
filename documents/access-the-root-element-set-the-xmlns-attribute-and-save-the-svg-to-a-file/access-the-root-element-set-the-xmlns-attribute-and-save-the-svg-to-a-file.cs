// Task: Access the root element, set the xmlns attribute, and save the SVG to a file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Paths to the input SVG and the output SVG.
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";

        // Load the existing SVG document.
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Access the root <svg> element.
            SVGSVGElement root = document.RootElement;

            // Set the xmlns attribute explicitly.
            root.SetAttribute("xmlns", "http://www.w3.org/2000/svg");

            // Save the modified SVG to a new file.
            document.Save(outputPath);
        }

        // Inform the user about the result.
        Console.WriteLine($"Saved {outputPath}");
    }
}
