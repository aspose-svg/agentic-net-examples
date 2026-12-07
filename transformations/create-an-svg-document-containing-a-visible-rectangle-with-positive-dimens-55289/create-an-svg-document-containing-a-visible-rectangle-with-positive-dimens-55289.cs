// Task: Create an SVG document containing a visible rectangle with positive dimensions, chain translate,
//       rotate, and scale using the rectangle's transform attribute, then save; attach the rectangle to the
//       SVG root and save a local SVG file.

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

            // Create a <rect> element in the SVG namespace
            const string SvgNamespace = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set geometry: position (50,40) and size (120x80)
            rect.X.BaseVal.Value = 50;
            rect.Y.BaseVal.Value = 40;
            rect.Width.BaseVal.Value = 120;
            rect.Height.BaseVal.Value = 80;

            // Give the rectangle a visible fill colour
            rect.SetAttribute("fill", "orange");

            // Chain translate, rotate and scale transformations via the "transform" attribute
            // Translate by (30,20), rotate 45° around the rectangle centre (110,80), then scale by 1.5
            rect.SetAttribute("transform", "translate(30,20) rotate(45,110,80) scale(1.5)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file to the working directory
            string outputPath = "output.svg";
            document.Save(outputPath);

            // Inform the user
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
