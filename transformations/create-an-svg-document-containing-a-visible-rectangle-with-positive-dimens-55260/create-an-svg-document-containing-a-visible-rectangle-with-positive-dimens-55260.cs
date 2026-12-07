// Task: Create an SVG document containing a visible rectangle with positive dimensions, set position and
//       size attributes, apply rotate transformation with center via SetAttribute, then save; attach the
//       rectangle to the SVG root and save a local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 50;    // x-coordinate
            rect.Y.BaseVal.Value = 30;    // y-coordinate
            rect.Width.BaseVal.Value = 200;  // width > 0
            rect.Height.BaseVal.Value = 100; // height > 0

            // Make the rectangle visible
            rect.SetAttribute("fill", "orange");

            // Compute the centre of the rectangle
            double cx = rect.X.BaseVal.Value + rect.Width.BaseVal.Value / 2;
            double cy = rect.Y.BaseVal.Value + rect.Height.BaseVal.Value / 2;

            // Apply a rotate transformation around the centre using SetAttribute
            rect.SetAttribute("transform", $"rotate(45, {cx}, {cy})");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG document to a local file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
