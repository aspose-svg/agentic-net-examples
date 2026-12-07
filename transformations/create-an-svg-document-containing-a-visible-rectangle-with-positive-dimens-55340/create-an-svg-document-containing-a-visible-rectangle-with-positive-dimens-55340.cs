// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply shear matrix
//       "1 0.5 0 1 0 0" via SetAttribute, then save; attach the rectangle to the SVG root and save a local
//       SVG file.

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

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 150;
            rect.Height.BaseVal.Value = 100;

            // Give the rectangle a visible fill
            rect.SetAttribute("fill", "orange");

            // Apply a shear matrix via the transform attribute
            // matrix(a,b,c,d,e,f) => a=1, b=0.5, c=0, d=1, e=0, f=0
            rect.SetAttribute("transform", "matrix(1,0.5,0,1,0,0)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file to the working directory
            const string outputFile = "output.svg";
            document.Save(outputFile);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
