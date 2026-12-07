// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply skewY of 45
//       degrees, then save as max_skewY.svg; attach the rectangle to the SVG root and save a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element with positive dimensions and a visible fill
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");
            rect.X.BaseVal.Value = 20;      // X position
            rect.Y.BaseVal.Value = 20;      // Y position
            rect.Width.BaseVal.Value = 150; // Width > 0
            rect.Height.BaseVal.Value = 80; // Height > 0
            rect.SetAttribute("fill", "orange");

            // Append the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Apply a skewY transformation of 45 degrees using the builder API
            new SVGRectElementBuilder()
                .Transform(t => t.SkewY(45))
                .Build(rect);

            // Save the SVG document
            const string outputFile = "max_skewY.svg";
            document.Save(outputFile);

            // Inform the user
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
