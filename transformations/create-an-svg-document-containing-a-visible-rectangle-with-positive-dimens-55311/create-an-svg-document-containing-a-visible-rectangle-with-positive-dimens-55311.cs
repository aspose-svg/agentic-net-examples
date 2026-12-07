// Task: Create an SVG document containing a visible rectangle with positive dimensions, set width and
//       height, apply rotate via SetAttribute on the rectangle's transform attribute, then save; attach the
//       rectangle to the SVG root and save a local SVG file.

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
            var svgRoot = document.RootElement;

            // Create a <rect> element
            var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 50;
            rect.Y.BaseVal.Value = 50;
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 100;

            // Make the rectangle visible
            rect.SetAttribute("fill", "orange");

            // Apply rotation via the transform attribute using SetAttribute
            rect.SetAttribute("transform", "rotate(30,150,100)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
