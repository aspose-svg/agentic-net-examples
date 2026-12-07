// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply scaling of 2 2
//       then translation of -50 -50 using combined SetAttribute string, then save; attach the rectangle to
//       the SVG root and save a local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element with positive dimensions
            const string svgNs = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(svgNs, "rect");
            rect.X.BaseVal.Value = 60;      // initial X
            rect.Y.BaseVal.Value = 60;      // initial Y
            rect.Width.BaseVal.Value = 50;  // width > 0
            rect.Height.BaseVal.Value = 30; // height > 0
            rect.SetAttribute("fill", "red"); // give it a visible fill

            // Apply scaling (2,2) then translation (-50,-50) in a single attribute string
            rect.SetAttribute("transform", "scale(2,2) translate(-50,-50)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG document locally
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
