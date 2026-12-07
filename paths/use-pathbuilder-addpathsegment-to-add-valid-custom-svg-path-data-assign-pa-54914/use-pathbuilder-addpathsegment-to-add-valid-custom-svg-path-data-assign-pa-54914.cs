// Task: Use PathBuilder.AddPathSegment to add valid custom SVG path data, assign PathBuilder.Build() to a
//       path's d attribute, and save SVG; assign PathBuilder.Build() to a path d attribute, attach the path
//       to the SVG root, and save SVG.

// Program.cs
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
            // Build the root <svg> element (200x200 canvas)
            SVGSVGElement svgRoot = new SVGSVGElementBuilder()
                .Width(200).Height(200)
                .ViewBox(0, 0, 200, 200)
                .Build(document.RootElement); // attaches to the document

            // ------------------------------------------------------------
            // 1. Use PathBuilder.AddPathSegment, assign its Build() result
            //    to a <path> element's d attribute and add it to the SVG.
            // ------------------------------------------------------------
            PathBuilder builder1 = new PathBuilder();
            builder1.AddPathSegment("M20 20 L180 20 L180 180 Z"); // custom path data
            string d1 = builder1.Build(); // get the path data string

            // Create a <path> element via its builder, set the d attribute,
            // give it a fill colour and attach it to the root <svg>.
            var pathBuilder1 = new SVGPathElementBuilder()
                .D(d => d.AddPathSegment(d1))
                .Fill(Color.Green);
            SVGPathElement pathElem1 = pathBuilder1.Build(document);
            svgRoot.AppendChild(pathElem1);

            // ------------------------------------------------------------
            // 2. Build path data with fluent commands, assign Build() result
            //    to a <path> element's d attribute, attach the path to the root,
            //    and save the document.
            // ------------------------------------------------------------
            PathBuilder builder2 = new PathBuilder();
            builder2.M(50, 150).L(150, 150).L(100, 50).Z(); // triangle shape
            string d2 = builder2.Build();

            // Create another <path> element, set its d attribute and style,
            // and attach it directly to the document's root element.
            var pathBuilder2 = new SVGPathElementBuilder()
                .D(d => d.AddPathSegment(d2))
                .Fill(Color.Blue);
            SVGPathElement pathElem2 = pathBuilder2.Build(document);
            svgRoot.AppendChild(pathElem2);

            // Save the SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
