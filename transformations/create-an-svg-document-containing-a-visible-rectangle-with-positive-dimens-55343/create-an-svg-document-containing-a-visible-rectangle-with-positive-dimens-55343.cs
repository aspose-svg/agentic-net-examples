// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply rotate
//       function only via SetAttribute on the rectangle's transform attribute, then save; attach the
//       rectangle to the SVG root and save a local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";
        const string OutputFile = "output.svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element with positive dimensions
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 50;      // X position
            rect.Y.BaseVal.Value = 30;      // Y position
            rect.Width.BaseVal.Value = 200; // width > 0
            rect.Height.BaseVal.Value = 100; // height > 0

            // Make the rectangle visible
            rect.SetAttribute("fill", "orange");

            // Apply rotation using the transform attribute via SetAttribute
            rect.SetAttribute("transform", "rotate(30)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file
            document.Save(OutputFile);
        }

        Console.WriteLine($"Saved {OutputFile}");
    }
}
