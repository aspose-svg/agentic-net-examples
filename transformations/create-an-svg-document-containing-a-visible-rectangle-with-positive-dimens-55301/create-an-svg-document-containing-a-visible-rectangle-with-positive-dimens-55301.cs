// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply skewX of -20
//       degrees via SetAttribute on the rectangle's transform attribute, then save; attach the rectangle to
//       the SVG root and save a local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 20;      // x position
            rect.Y.BaseVal.Value = 20;      // y position
            rect.Width.BaseVal.Value = 150; // positive width
            rect.Height.BaseVal.Value = 80; // positive height
            rect.SetAttribute("fill", "orange"); // make it visible

            // Apply a skewX of -20 degrees using SetAttribute on the transform attribute
            rect.SetAttribute("transform", "skewX(-20)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file locally
            const string outputFile = "output.svg";
            document.Save(outputFile);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
