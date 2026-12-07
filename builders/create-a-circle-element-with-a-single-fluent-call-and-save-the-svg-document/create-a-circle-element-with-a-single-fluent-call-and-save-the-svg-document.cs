// Task: Create a circle element with a single fluent call and save the SVG document.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build the root <svg> element, add a circle in a single fluent chain,
            // and attach the result to the document's root element
            new SVGSVGElementBuilder()
                .Width(200).Height(200)                     // set canvas size
                .AddCircle(circle => circle
                    .Cx(100).Cy(100).R(50)                 // circle geometry
                    .Fill(Color.CornflowerBlue))           // fill color
                .Build(document.RootElement);               // add to the document

            // Save the SVG file
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
