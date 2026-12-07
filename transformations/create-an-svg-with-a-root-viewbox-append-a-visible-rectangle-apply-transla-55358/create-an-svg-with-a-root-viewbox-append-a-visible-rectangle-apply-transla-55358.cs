// Task: Create an SVG with a root viewBox, append a visible rectangle, apply translate(20 30) to the
//       rectangle, and save SVG; attach the rectangle to the SVG root and save a local SVG file.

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

            // Define a viewBox for the root element
            svgRoot.SetAttribute("viewBox", "0 0 200 200");

            // Create a <rect> element
            const string svgNamespace = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(svgNamespace, "rect");
            rect.X.BaseVal.Value = 0;
            rect.Y.BaseVal.Value = 0;
            rect.Width.BaseVal.Value = 100;
            rect.Height.BaseVal.Value = 50;
            rect.SetAttribute("fill", "red");

            // Apply a translate(20 30) transformation
            rect.SetAttribute("transform", "translate(20,30)");

            // Append the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG to a local file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
