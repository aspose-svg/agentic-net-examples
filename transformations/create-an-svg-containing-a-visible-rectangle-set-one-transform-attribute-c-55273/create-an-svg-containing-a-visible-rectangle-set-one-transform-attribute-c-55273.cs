// Task: Create an SVG containing a visible rectangle, set one transform attribute containing translate(20
//       30) rotate(45), and save SVG without overwriting earlier transforms; attach the rectangle to the SVG
//       root and save a local SVG file.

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

            // Namespace for SVG elements
            const string SvgNamespace = "http://www.w3.org/2000/svg";

            // Create a <rect> element
            var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 10;      // position X
            rect.Y.BaseVal.Value = 10;      // position Y
            rect.Width.BaseVal.Value = 100; // width
            rect.Height.BaseVal.Value = 50; // height
            rect.SetAttribute("fill", "green"); // make it visible

            // Build the transform string, preserving any existing transform
            string existingTransform = rect.GetAttribute("transform");
            string newTransform = "translate(20 30) rotate(45)";
            string finalTransform = string.IsNullOrEmpty(existingTransform)
                ? newTransform
                : existingTransform + " " + newTransform;
            rect.SetAttribute("transform", finalTransform);

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
