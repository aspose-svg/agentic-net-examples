// Task: Set base-level styling using presentation attributes like fill and stroke, and save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the existing SVG file (present in the working directory)
        const string inputFile = "input.svg";

        // Load the SVG document from the file
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Get the root <svg> element
            Element root = document.RootElement;

            // Apply base-level presentation attributes
            // These attributes are inherited by child elements unless they override them
            root.SetAttribute("fill", "#ff0000");   // Red fill
            root.SetAttribute("stroke", "#0000ff"); // Blue stroke

            // Save the modified SVG to a new file
            const string outputFile = "styled.svg";
            document.Save(outputFile);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
