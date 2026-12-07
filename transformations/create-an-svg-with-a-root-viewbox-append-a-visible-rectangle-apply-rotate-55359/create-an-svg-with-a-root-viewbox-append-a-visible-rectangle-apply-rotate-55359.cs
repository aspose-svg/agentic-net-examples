// Task: Create an SVG with a root viewBox, append a visible rectangle, apply rotate(45) to the rectangle's
//       transform attribute, and save SVG; attach the rectangle to the SVG root and save a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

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

            // Define a viewBox that includes negative coordinates so the rotated rectangle stays visible
            svgRoot.SetAttribute("viewBox", "-200 -200 400 400");

            // Create a <rect> element
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 0;          // X position
            rect.Y.BaseVal.Value = 0;          // Y position
            rect.Width.BaseVal.Value = 100;    // Width
            rect.Height.BaseVal.Value = 100;   // Height
            rect.SetAttribute("fill", "orange");          // Make the rectangle visible
            rect.SetAttribute("transform", "rotate(45)"); // Apply the required rotation

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file
            const string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
