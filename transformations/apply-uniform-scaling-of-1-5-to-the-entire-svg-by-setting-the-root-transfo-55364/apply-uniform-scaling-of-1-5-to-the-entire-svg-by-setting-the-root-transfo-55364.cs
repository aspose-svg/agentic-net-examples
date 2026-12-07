// Task: Apply uniform scaling of 1.5 to the entire SVG by setting the root transform attribute to
//       "scale(1.5)"; load or create the SVG document, apply the change to an attached shape, and save a
//       local SVG file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the source SVG (exists in the sandbox)
        string inputPath = "input.svg";
        // Path for the scaled output SVG
        string outputPath = "scaled.svg";

        // Load the SVG document (or create a new one if the file is missing)
        using (SVGDocument document = File.Exists(inputPath)
            ? new SVGDocument(inputPath)
            : new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Ensure the document contains at least one shape.
            // Try to find any element with a visual geometry; if none, add a simple rectangle.
            Element shape = document.QuerySelector("rect, circle, ellipse, line, polygon, polyline, path");
            if (shape == null)
            {
                // Create a rectangle and attach it to the root.
                var rect = (SVGRectElement)document.CreateElementNS(
                    "http://www.w3.org/2000/svg", "rect");
                rect.X.BaseVal.Value = 20;
                rect.Y.BaseVal.Value = 20;
                rect.Width.BaseVal.Value = 100;
                rect.Height.BaseVal.Value = 60;
                rect.SetAttribute("fill", "steelblue");
                svgRoot.AppendChild(rect);
            }

            // Apply uniform scaling of 1.5 to the whole SVG via the root transform attribute.
            svgRoot.SetAttribute("transform", "scale(1.5)");

            // Save the modified SVG.
            document.Save(outputPath);
        }

        Console.WriteLine("Saved scaled.svg");
    }
}
