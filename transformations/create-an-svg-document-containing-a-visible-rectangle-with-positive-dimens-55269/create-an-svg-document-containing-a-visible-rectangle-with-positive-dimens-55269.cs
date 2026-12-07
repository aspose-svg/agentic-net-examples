// Task: Create an SVG document containing a visible rectangle with positive dimensions, set position and
//       size attributes, combine translate and rotate using the rectangle's transform attribute, then save;
//       attach the rectangle to the SVG root and save a local SVG file.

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
            rect.X.BaseVal.Value = 20;      // x position
            rect.Y.BaseVal.Value = 30;      // y position
            rect.Width.BaseVal.Value = 150; // width
            rect.Height.BaseVal.Value = 100; // height

            // Make the rectangle visible
            rect.SetAttribute("fill", "orange");

            // Combine translate and rotate in the transform attribute
            rect.SetAttribute("transform", "translate(50,20) rotate(30)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file to the working directory
            const string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
