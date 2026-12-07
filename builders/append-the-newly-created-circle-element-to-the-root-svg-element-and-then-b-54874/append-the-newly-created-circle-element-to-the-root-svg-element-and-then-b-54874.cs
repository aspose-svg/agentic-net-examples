// Task: Append the newly created <circle> element to the root <svg> element and then build the document;
//       attach the constructed elements and save a local SVG document.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Path for the output SVG file
        const string outputPath = "output.svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build a <circle> element with geometry attributes
            SVGCircleElement circle = new SVGCircleElementBuilder()
                .Cx(150)          // center X
                .Cy(100)          // center Y
                .R(80)            // radius
                .Build(document); // construct the element within the document

            // Append the newly created <circle> to the root <svg> element
            document.RootElement.AppendChild(circle);

            // Save the modified SVG document
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
