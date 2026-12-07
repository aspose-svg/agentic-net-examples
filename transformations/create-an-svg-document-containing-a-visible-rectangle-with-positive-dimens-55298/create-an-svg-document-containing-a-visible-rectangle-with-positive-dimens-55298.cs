// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply negative
//       translation of -30 -40 via SetAttribute, then save; attach the rectangle to the SVG root and save a
//       local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element in the SVG namespace
            const string SvgNamespace = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set geometry so the rectangle is fully visible before translation
            rect.X.BaseVal.Value = 50;      // x position
            rect.Y.BaseVal.Value = 50;      // y position
            rect.Width.BaseVal.Value = 100; // width > 0
            rect.Height.BaseVal.Value = 80; // height > 0

            // Set a fill colour (any colour will do)
            rect.SetAttribute("fill", "green");

            // Apply a negative translation using SetAttribute as required
            rect.SetAttribute("transform", "translate(-30,-40)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG document to a local file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
