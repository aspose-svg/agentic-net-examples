// Task: Modify radialGradient cx and cy attributes to center it within a rectangle, then save SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Load the SVG that contains a rectangle and a radial gradient.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element.
            SVGSVGElement svgRoot = document.RootElement;

            // Rectangle that will use the gradient (id="rect1").
            SVGRectElement rect = svgRoot.QuerySelector("#rect1") as SVGRectElement;
            if (rect == null)
                throw new InvalidOperationException("Rectangle with id 'rect1' not found.");

            // Apply the radial gradient to the rectangle.
            rect.SetAttribute("fill", "url(#radialGradient1)");

            // Radial gradient to modify (id="radialGradient1").
            SVGRadialGradientElement radial = svgRoot.QuerySelector("#radialGradient1") as SVGRadialGradientElement;
            if (radial == null)
                throw new InvalidOperationException("Radial gradient with id 'radialGradient1' not found.");

            // Center the gradient within the shape using percentages.
            radial.SetAttribute("cx", "50%");
            radial.SetAttribute("cy", "50%");

            // Save the modified SVG.
            string outputPath = "modified.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
