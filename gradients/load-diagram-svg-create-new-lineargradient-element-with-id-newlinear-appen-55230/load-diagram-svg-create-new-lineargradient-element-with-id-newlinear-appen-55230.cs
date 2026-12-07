// Task: Load diagram.svg, create new linearGradient element with id newLinear, append to <defs> using
//       AppendChild, save newdefs.svg; create stop children at offsets 0 and 1, give them different colors,
//       and reference the gradient from a visible shape's fill before saving.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Create a simple SVG file named diagram.svg if it does not exist.
        const string diagramPath = "diagram.svg";
        if (!File.Exists(diagramPath))
        {
            string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <defs></defs>
  <rect id=""myRect"" x=""10"" y=""10"" width=""180"" height=""180"" fill=""none"" stroke=""black""/>
</svg>";
            File.WriteAllText(diagramPath, svgContent);
        }

        // Load the SVG document.
        using (SVGDocument document = new SVGDocument(diagramPath))
        {
            const string SvgNamespace = "http://www.w3.org/2000/svg";

            // Locate the <defs> element.
            Element defs = document.QuerySelector("defs");
            if (defs == null)
                throw new InvalidOperationException("<defs> element not found.");

            // Create a new <linearGradient> element with id "newLinear".
            Element linearGradient = document.CreateElementNS(SvgNamespace, "linearGradient");
            linearGradient.SetAttribute("id", "newLinear");
            // Optional vector attributes.
            linearGradient.SetAttribute("x1", "0%");
            linearGradient.SetAttribute("y1", "0%");
            linearGradient.SetAttribute("x2", "100%");
            linearGradient.SetAttribute("y2", "0%");

            // First <stop> at offset 0% with color red.
            Element stop1 = document.CreateElementNS(SvgNamespace, "stop");
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "red");

            // Second <stop> at offset 100% with color blue.
            Element stop2 = document.CreateElementNS(SvgNamespace, "stop");
            stop2.SetAttribute("offset", "100%");
            stop2.SetAttribute("stop-color", "blue");

            // Append stops to the gradient.
            linearGradient.AppendChild(stop1);
            linearGradient.AppendChild(stop2);

            // Append the gradient to <defs> using AppendChild (as required).
            defs.AppendChild(linearGradient);

            // Reference the new gradient from a visible shape's fill attribute.
            Element rect = document.QuerySelector("#myRect");
            if (rect == null)
                throw new InvalidOperationException("Target shape not found.");
            rect.SetAttribute("fill", "url(#newLinear)");

            // Save the modified document.
            const string outputPath = "newdefs.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
