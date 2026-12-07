// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply scaling of 0.2
//       0.2 via SetAttribute on the rectangle's transform attribute, then save; attach the rectangle to the
//       SVG root and save a local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";
        const string OutputFile = "output.svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element with positive dimensions
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 0;
            rect.Y.BaseVal.Value = 0;
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 100;

            // Make the rectangle visible
            rect.SetAttribute("fill", "orange");

            // Apply scaling of 0.2 0.2 via SetAttribute on the transform attribute
            rect.SetAttribute("transform", "scale(0.2,0.2)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file in the working directory
            document.Save(OutputFile);
        }

        Console.WriteLine($"Saved {OutputFile}");
    }
}
