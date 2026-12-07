// Task: Load an SVG, apply a scale(0.4,0.6) transform to the root element, and save the compressed SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load the source SVG file (input.svg) from the working directory.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Get the root <svg> element.
            SVGSVGElement root = document.RootElement;

            // Retrieve the current transformation matrix (CTM) of the root element.
            SVGMatrix matrix = root.GetCTM();

            // Apply a non‑uniform scale: 0.4 on the X axis and 0.6 on the Y axis.
            matrix = matrix.ScaleNonUniform(0.4f, 0.6f);

            // Build the transform attribute string in matrix(a,b,c,d,e,f) form.
            string transformAttribute = $"matrix({matrix.A},{matrix.B},{matrix.C},{matrix.D},{matrix.E},{matrix.F})";

            // Set the transform attribute on the root element.
            root.SetAttribute("transform", transformAttribute);

            // Save the modified document as a compressed SVGZ file.
            document.Save("output.svgz", SVGSaveFormat.SVGZ);
        }

        Console.WriteLine("Saved output.svgz");
    }
}
