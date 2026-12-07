// Task: Create an SVG document containing a visible rectangle with positive dimensions positioned at 10 10,
//       apply translate of 0 100 via SetAttribute, then save; attach the rectangle to the SVG root and save
//       a local SVG file.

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
            var svgRoot = document.RootElement;

            // Create a <rect> element in the SVG namespace
            var rect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");

            // Set position (10,10) and positive size (100x50)
            rect.X.BaseVal.Value = 10;
            rect.Y.BaseVal.Value = 10;
            rect.Width.BaseVal.Value = 100;
            rect.Height.BaseVal.Value = 50;

            // Make the rectangle visible
            rect.SetAttribute("fill", "orange");

            // Apply a translate(0,100) transformation via SetAttribute
            rect.SetAttribute("transform", "translate(0,100)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG to a local file
            const string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
