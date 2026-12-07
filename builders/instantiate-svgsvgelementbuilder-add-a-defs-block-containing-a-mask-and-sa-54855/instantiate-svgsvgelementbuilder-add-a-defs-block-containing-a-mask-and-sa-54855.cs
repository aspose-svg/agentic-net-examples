// Task: Instantiate SVGSVGElementBuilder, add a defs block containing a mask, and save the SVG; use element-
//       builder Build(document), attach returned children to the SVG root, and save the document.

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
            // Build the root <svg> element, add a <defs> block with a mask definition
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(200).Height(200)                     // set canvas size
                .ViewBox(0, 0, 200, 200)                    // set viewBox
                .AddDefs(def => def
                    .AddMask(m => m
                        .Id("myMask")                       // mask identifier
                        // simple rectangle inside the mask (white = visible)
                        .AddRect(r => r
                            .Rect(0, 0, 200, 200)
                            .Fill(Color.White))))
                .Build(document.FirstChild as SVGSVGElement); // build into the document root

            // Create a child circle element using its own builder
            var circle = new SVGCircleElementBuilder()
                .Cx(100).Cy(100).R(50)                     // geometry
                .Fill(Color.Red)                           // fill color
                .Build(document);                          // build the element

            // Attach the circle to the root <svg> element
            svg.AppendChild(circle);

            // Save the resulting SVG file
            document.Save("output.svg");
            Console.WriteLine("Saved output.svg");
        }
    }
}
