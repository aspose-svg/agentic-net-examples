// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply only matrix
//       function via SetAttribute on the rectangle's transform attribute, then save; attach the rectangle to
//       the SVG root and save a local SVG file.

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
            const string svgNs = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(svgNs, "rect");

            // Set position and positive dimensions
            rect.X.BaseVal.Value = 10;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 150;
            rect.Height.BaseVal.Value = 80;

            // Make the rectangle visible
            rect.SetAttribute("fill", "orange");

            // Apply a matrix transform using SetAttribute (matrix(a,b,c,d,e,f))
            rect.SetAttribute("transform", "matrix(1,0,0,1,30,40)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG to a local file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
