// Task: Create an SVG document containing a visible rectangle with positive dimensions, set opacity
//       attribute, apply skewX via SetAttribute, then save; attach the rectangle to the SVG root and save a
//       local SVG file.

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
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 100;

            // Set a fill colour so the rectangle is visible
            rect.SetAttribute("fill", "steelblue");

            // Set the opacity attribute using SetAttribute
            rect.SetAttribute("opacity", "0.6");

            // Apply a skewX transformation via the transform attribute using SetAttribute
            rect.SetAttribute("transform", "skewX(30)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG document to a local file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
