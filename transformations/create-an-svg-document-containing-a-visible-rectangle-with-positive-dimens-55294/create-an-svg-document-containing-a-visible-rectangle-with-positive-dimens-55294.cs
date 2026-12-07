// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply translate then
//       rotate then scale sequentially using one ordered transform attribute, then save; attach the
//       rectangle to the SVG root and save a local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Namespace URI for SVG elements
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            var svgRoot = document.RootElement;

            // Create a <rect> element
            var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 10;      // X position
            rect.Y.BaseVal.Value = 20;      // Y position
            rect.Width.BaseVal.Value = 100; // Positive width
            rect.Height.BaseVal.Value = 50; // Positive height
            rect.SetAttribute("fill", "orange"); // Make it visible

            // Apply translate, then rotate, then scale in a single transform attribute
            // Order matters: translate → rotate → scale
            rect.SetAttribute("transform", "translate(30,20) rotate(45,60,40) scale(1.5)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file in the working directory
            const string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
