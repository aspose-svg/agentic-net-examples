// Task: Create an SVG document containing a visible rectangle with positive dimensions positioned at 30 30,
//       apply skewX of 60 degrees via SetAttribute on the rectangle's transform attribute, then save; attach
//       the rectangle to the SVG root and save a local SVG file.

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

            // Set position (x=30, y=30) and size (width=100, height=80)
            rect.X.BaseVal.Value = 30;
            rect.Y.BaseVal.Value = 30;
            rect.Width.BaseVal.Value = 100;
            rect.Height.BaseVal.Value = 80;

            // Make the rectangle visible
            rect.SetAttribute("fill", "orange");

            // Apply a skewX(60) transformation via SetAttribute
            rect.SetAttribute("transform", "skewX(60)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG to a local file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
