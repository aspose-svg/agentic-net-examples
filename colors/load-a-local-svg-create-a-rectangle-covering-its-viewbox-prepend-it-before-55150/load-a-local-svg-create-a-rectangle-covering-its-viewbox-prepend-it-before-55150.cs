// Task: Load a local SVG, create a rectangle covering its viewBox, prepend it before painted content, set
//       its fill to #00bfff using an inline style, and save the updated SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Load the existing SVG file (input.svg) from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element in the SVG namespace
            const string SvgNs = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNs, "rect");

            // Position the rectangle at (0,0) and make it cover the whole viewport
            rect.X.BaseVal.Value = 0;
            rect.Y.BaseVal.Value = 0;
            rect.SetAttribute("width", "100%");
            rect.SetAttribute("height", "100%");

            // Set the fill colour using an inline style
            rect.Style.SetProperty("fill", "#00bfff");

            // Insert the rectangle as the first child so it appears behind existing content
            svgRoot.InsertBefore(rect, svgRoot.FirstChild);

            // Save the modified SVG to a new file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
