// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply translation of
//       200 200 via SetAttribute, then save; attach the rectangle to the SVG root and save a local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            var svgRoot = document.RootElement;

            // Create a <rect> element
            var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 10;
            rect.Y.BaseVal.Value = 10;
            rect.Width.BaseVal.Value = 100;
            rect.Height.BaseVal.Value = 50;

            // Make the rectangle visible
            rect.SetAttribute("fill", "green");

            // Apply translation of 200,200 via SetAttribute
            rect.SetAttribute("transform", "translate(200,200)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
