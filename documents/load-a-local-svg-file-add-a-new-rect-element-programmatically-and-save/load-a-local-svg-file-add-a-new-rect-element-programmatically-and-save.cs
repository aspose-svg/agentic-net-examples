// Task: Load a local SVG file, add a new <rect> element programmatically, and save.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to the existing SVG file and the output file.
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the SVG document.
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get the root <svg> element.
            SVGSVGElement svgRoot = document.RootElement;

            // Create a new <rect> element in the SVG namespace.
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Define rectangle geometry.
            rect.X.BaseVal.Value = 10;      // X position
            rect.Y.BaseVal.Value = 10;      // Y position
            rect.Width.BaseVal.Value = 100; // Width
            rect.Height.BaseVal.Value = 50; // Height

            // Set a fill color.
            rect.SetAttribute("fill", "#FF0000");

            // Append the rectangle to the root <svg> element.
            svgRoot.AppendChild(rect);

            // Save the modified SVG.
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
