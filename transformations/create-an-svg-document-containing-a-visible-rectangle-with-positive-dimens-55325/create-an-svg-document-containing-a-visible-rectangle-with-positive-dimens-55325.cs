// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply rotation of
//       120 degrees around 100 100 then matrix translation via SetAttribute, then save; attach the rectangle
//       to the SVG root and save a local SVG file.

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
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element with positive size and a visible fill
            const string svgNs = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(svgNs, "rect");
            rect.X.BaseVal.Value = 20;      // X position
            rect.Y.BaseVal.Value = 20;      // Y position
            rect.Width.BaseVal.Value = 120; // Width > 0
            rect.Height.BaseVal.Value = 80; // Height > 0
            rect.SetAttribute("fill", "orange");

            // 1) Apply rotation of 120° around point (100,100)
            rect.SetAttribute("transform", "rotate(120,100,100)");

            // 2) Apply a translation using a matrix via SetAttribute
            // Retrieve the current transform string, append a translation matrix (e.g., translate by 30,40)
            string currentTransform = rect.GetAttribute("transform");
            string matrixTranslation = " matrix(1,0,0,1,30,40)"; // identity matrix with translation components
            rect.SetAttribute("transform", currentTransform + matrixTranslation);

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file locally
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
