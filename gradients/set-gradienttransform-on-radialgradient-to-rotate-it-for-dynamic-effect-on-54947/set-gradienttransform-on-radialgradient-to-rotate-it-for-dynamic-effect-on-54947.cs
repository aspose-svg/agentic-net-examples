// Task: Set gradientTransform on radialGradient to rotate it for dynamic effect on a star, then save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            const string svgNamespace = "http://www.w3.org/2000/svg";

            // Locate the first <radialGradient> element
            SVGRadialGradientElement radialGradient = document.QuerySelector("radialGradient") as SVGRadialGradientElement;
            if (radialGradient == null)
                throw new InvalidOperationException("No <radialGradient> element found in the SVG.");

            // Ensure the gradient has an id (used for the fill reference)
            if (string.IsNullOrWhiteSpace(radialGradient.Id))
                radialGradient.Id = "RadialGradient";

            // Apply a rotation via the gradientTransform attribute (e.g., 45 degrees)
            radialGradient.SetAttribute("gradientTransform", "rotate(45)");

            // Create a star shape (polygon) and fill it with the radial gradient
            Element star = document.CreateElementNS(svgNamespace, "polygon");
            // Simple 5‑point star coordinates; adjust as needed for a 10‑point star
            star.SetAttribute("points", "100,10 40,198 190,78 10,78 160,198");
            star.SetAttribute("fill", $"url(#{radialGradient.Id})");
            // Optional styling for better visibility
            star.SetAttribute("stroke", "#222222");
            star.SetAttribute("stroke-width", "2");

            // Append the star to the root <svg> element
            SVGSVGElement root = document.RootElement;
            root.AppendChild(star);

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
