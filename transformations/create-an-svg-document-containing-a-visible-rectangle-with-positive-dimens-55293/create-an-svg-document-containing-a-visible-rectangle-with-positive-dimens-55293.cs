// Task: Create an SVG document containing a visible rectangle with positive dimensions, set id attribute,
//       apply matrix via SetAttribute on the rectangle's transform attribute, then save; attach the
//       rectangle to the SVG root and save a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 10;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 100;

            // Set the id attribute
            rect.SetAttribute("id", "myRect");

            // Create an identity matrix and apply a translation (e, f)
            SVGMatrix matrix = svgRoot.CreateSVGMatrix();
            matrix.E = 50; // translate X
            matrix.F = 30; // translate Y

            // Build the transform attribute string and set it via SetAttribute
            string transform = $"matrix({matrix.A},{matrix.B},{matrix.C},{matrix.D},{matrix.E},{matrix.F})";
            rect.SetAttribute("transform", transform);

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
