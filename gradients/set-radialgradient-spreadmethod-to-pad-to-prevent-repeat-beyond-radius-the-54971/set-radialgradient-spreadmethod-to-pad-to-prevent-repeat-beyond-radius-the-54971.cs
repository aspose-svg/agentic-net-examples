// Task: Set radialGradient spreadMethod to pad to prevent repeat beyond radius, then save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the existing SVG file that contains a radial gradient.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Locate the radial gradient element by its ID.
            Element element = document.QuerySelector("radialGradient#radialGradient1");
            if (element == null)
                throw new InvalidOperationException("Radial gradient with ID 'radialGradient1' not found.");

            // Cast to the specific radial gradient type.
            SVGRadialGradientElement radialGradient = (SVGRadialGradientElement)element;

            // Set the spreadMethod to 'pad' to prevent repeating beyond the radius.
            radialGradient.SpreadMethod.BaseVal = SVGGradientElement.SVG_SPREADMETHOD_PAD;

            // Save the modified SVG.
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
