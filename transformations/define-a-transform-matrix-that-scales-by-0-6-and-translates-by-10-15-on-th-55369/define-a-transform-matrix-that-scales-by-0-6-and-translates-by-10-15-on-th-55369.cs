// Task: Define a transform matrix that scales by 0.6 and translates by (10,15) on the SVG root using
//       SetAttribute(); load or create the SVG document, apply the change to an attached shape, and save a
//       local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // -----------------------------------------------------------------
            // Add a simple rectangle so we can see the effect of the transform
            // -----------------------------------------------------------------
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 100;
            rect.Height.BaseVal.Value = 60;
            rect.SetAttribute("fill", "steelblue");
            svgRoot.AppendChild(rect);

            // ---------------------------------------------------------------
            // Build a transformation matrix: scale by 0.6, then translate (10,15)
            // ---------------------------------------------------------------
            SVGMatrix matrix = svgRoot.CreateSVGMatrix();   // identity matrix
            matrix = matrix.Scale(0.6f);                    // uniform scaling
            matrix = matrix.Translate(10f, 15f);            // translation

            // Convert the matrix to the SVG 'matrix(a,b,c,d,e,f)' string
            string transformAttribute = $"matrix({matrix.A},{matrix.B},{matrix.C},{matrix.D},{matrix.E},{matrix.F})";

            // Apply the transform to the root element using SetAttribute
            svgRoot.SetAttribute("transform", transformAttribute);

            // Save the resulting SVG file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
