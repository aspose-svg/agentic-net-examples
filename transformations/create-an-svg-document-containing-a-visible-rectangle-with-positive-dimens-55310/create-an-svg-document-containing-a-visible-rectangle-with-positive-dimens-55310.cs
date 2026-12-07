// Task: Create an SVG document containing a visible rectangle with positive dimensions, set width and
//       height, apply translate via SetAttribute, then save; attach the rectangle to the SVG root and save a
//       local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set rectangle attributes using SetAttribute
            rect.SetAttribute("x", "10");               // position X
            rect.SetAttribute("y", "20");               // position Y
            rect.SetAttribute("width", "200");          // positive width
            rect.SetAttribute("height", "100");         // positive height
            rect.SetAttribute("fill", "green");         // make it visible
            rect.SetAttribute("transform", "translate(30,40)"); // translate via SetAttribute

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG to a local file
            string outputFile = "output.svg";
            document.Save(outputFile);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
