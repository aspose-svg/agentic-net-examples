// Task: Build an SVG textPath by linking a <text> element to a PathBuilder baseline; assign
//       PathBuilder.Build() to a path d attribute, attach the path to the SVG root, and save SVG.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build the root <svg> element
            SVGSVGElement svgRoot = new SVGSVGElementBuilder()
                .Width(500).Height(200)
                .ViewBox(0, 0, 500, 200)
                .Build(document.RootElement);

            // -----------------------------------------------------------------
            // 1. Create path data with PathBuilder
            // -----------------------------------------------------------------
            PathBuilder pathBuilder = new PathBuilder();
            // Example curve: move to (50,150) then cubic Bézier to (350,150)
            pathBuilder.M(50, 150)
                       .C(150, 50, 250, 250, 350, 150);
            string dAttribute = pathBuilder.Build();

            // -----------------------------------------------------------------
            // 2. Create a <path> element, assign the generated 'd' attribute
            // -----------------------------------------------------------------
            var pathElement = new SVGPathElementBuilder()
                .Id("myPath")                     // give the path an id for reference
                .Build(document);                 // build the element

            // Set required attributes directly on the created element
            pathElement.SetAttribute("d", dAttribute);
            pathElement.SetAttribute("stroke", "black");
            pathElement.SetAttribute("fill", "none");

            // Attach the path to the SVG root
            svgRoot.AppendChild(pathElement);

            // -----------------------------------------------------------------
            // 3. Create a <text> element with a <textPath> that references the path
            // -----------------------------------------------------------------
            var textElement = new SVGTextElementBuilder()
                .FontSize(30)
                .Fill(Color.Blue)
                .AddTextPath(tp => tp
                    .Href("#myPath")               // link to the path by id
                    .AddContent("Text along a curve") )
                .Build(document);                 // build the <text> element

            // Attach the text element to the SVG root
            svgRoot.AppendChild(textElement);

            // -----------------------------------------------------------------
            // 4. Save the SVG document
            // -----------------------------------------------------------------
            const string outputFile = "textpath.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
