// Task: Create an SVG document containing a visible rectangle with positive dimensions, set position and
//       size attributes, apply rotate transformation with center via SetAttribute on the rectangle's
//       transform attribute, then save; attach the rectangle to the SVG root and save a local SVG file.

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

            // Create a <rect> element
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 50;
            rect.Y.BaseVal.Value = 50;
            rect.Width.BaseVal.Value = 100;
            rect.Height.BaseVal.Value = 100;

            // Make the rectangle visible
            rect.SetAttribute("fill", "orange");

            // Apply rotate transformation around the rectangle's centre (100,100)
            rect.SetAttribute("transform", "rotate(45, 100, 100)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file
            document.Save(OutputFile);
        }

        Console.WriteLine($"Saved {OutputFile}");
    }
}
