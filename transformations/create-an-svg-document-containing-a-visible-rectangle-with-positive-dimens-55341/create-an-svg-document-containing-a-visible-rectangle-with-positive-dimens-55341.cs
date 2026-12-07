// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply reflection
//       matrix "-1 0 0 1 0 0" via SetAttribute on the rectangle's transform attribute, then save; attach the
//       rectangle to the SVG root and save a local SVG file.

using Aspose.Svg;
using System;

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
            var svgRoot = document.RootElement;

            // Create a <rect> element
            var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            // Position the rectangle so that after horizontal flip it stays visible
            rect.X.BaseVal.Value = -100;   // negative X becomes positive after the matrix
            rect.Y.BaseVal.Value = 20;     // Y unchanged by the matrix
            rect.Width.BaseVal.Value = 80; // positive width
            rect.Height.BaseVal.Value = 60; // positive height
            rect.SetAttribute("fill", "green");

            // Apply the reflection matrix using the transform attribute
            rect.SetAttribute("transform", "matrix(-1,0,0,1,0,0)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file
            document.Save(OutputFile);
        }

        Console.WriteLine($"Saved {OutputFile}");
    }
}
