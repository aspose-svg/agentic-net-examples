// Task: Load a local SVG, replace a group's InnerHTML with a namespaced rectangle of width 80, height 40 and
//       red fill, and save the updated SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the working directory)
        const string inputPath = "input.svg";
        // Path for the updated SVG file
        const string outputPath = "output.svg";

        // SVG namespace required for the rectangle element
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Locate the target <g> element (by its id in the sample file)
            SVGGElement group = document.RootElement.QuerySelector("g#shapesGroup") as SVGGElement;
            if (group == null)
                throw new InvalidOperationException("Target group element not found.");

            // Replace the group's inner markup with a single rectangle
            group.InnerHTML = $"<rect xmlns=\"{SvgNamespace}\" width=\"80\" height=\"40\" fill=\"red\"/>";

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
