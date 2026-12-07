// Task: Create a root <svg> element using SVGSVGElementBuilder and save the SVG file; use element-builder
//       Build(document), attach returned children to the SVG root, and save the document.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (var document = new SVGDocument())
        {
            // Build the root <svg> element and add it to the document
            SVGSVGElement svgRoot = new SVGSVGElementBuilder()
                .Width(400)               // optional size
                .Height(300)
                .Build(document.RootElement);        // returns the created root element

            // Create a child <circle> element using its builder
            var circle = new SVGCircleElementBuilder()
                .Cx(200).Cy(150).R(80)   // position and radius
                .Fill(Color.CornflowerBlue) // fill color
                .Build(document);        // build the element in the same document

            // Attach the circle to the root <svg> element
            svgRoot.AppendChild(circle);

            // Save the SVG file to the working directory
            const string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
