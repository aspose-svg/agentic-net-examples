// Task: Create an SVGDocument, call SVGSVGElementBuilder.Build(document) to construct a root containing a
//       circle, attach the returned element when needed, and save SVG.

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
            // Build the root <svg> element
            SVGSVGElement svgRoot = new SVGSVGElementBuilder()
                .Width(200)
                .Height(200)
                .Build(document.RootElement);

            // Build a <circle> element
            SVGCircleElement circle = new SVGCircleElementBuilder()
                .Cx(100)
                .Cy(100)
                .R(80)
                .Fill(Color.Red)
                .Build(document);

            // Attach the circle to the root element
            svgRoot.AppendChild(circle);

            // Save the resulting SVG file
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
