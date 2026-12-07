// Task: Create an SVG document containing a visible rectangle with positive dimensions, set transform
//       attribute with rotate function only via SetAttribute, then save; attach the rectangle to the SVG
//       root and save a local SVG file.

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

            // Create a <rect> element with positive size
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 50;   // x position
            rect.Y.BaseVal.Value = 30;   // y position
            rect.Width.BaseVal.Value = 100; // width > 0
            rect.Height.BaseVal.Value = 80; // height > 0
            rect.SetAttribute("fill", "orange"); // visible fill

            // Rotate about the rectangle's centre so it stays on canvas
            // centre = (x + width/2, y + height/2) = (100, 70)
            rect.SetAttribute("transform", "rotate(45, 100, 70)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file in the working directory
            string outputFile = "output.svg";
            document.Save(outputFile);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
