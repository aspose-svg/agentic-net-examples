// Task: Read illustration.svg, add radialGradient element id radialNew inside <defs> via AppendChild, save
//       radial_added.svg; create stop children at offsets 0 and 1, give them different colors, and reference
//       the gradient from a visible shape's fill before saving.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string svgNamespace = "http://www.w3.org/2000/svg";

        // -----------------------------------------------------------------
        // 1. Create a simple illustration.svg if it does not exist.
        // -----------------------------------------------------------------
        const string illustrationPath = "illustration.svg";
        if (!File.Exists(illustrationPath))
        {
            string sampleSvg = @"<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <defs></defs>
  <rect id=""myRect"" x=""20"" y=""20"" width=""160"" height=""160"" fill=""red""/>
</svg>";
            File.WriteAllText(illustrationPath, sampleSvg);
        }

        // -----------------------------------------------------------------
        // 2. Load the SVG document.
        // -----------------------------------------------------------------
        using (SVGDocument document = new SVGDocument(illustrationPath))
        {
            // -----------------------------------------------------------------
            // 3. Locate the <defs> element (create one if missing).
            // -----------------------------------------------------------------
            Element defs = document.QuerySelector("defs");
            if (defs == null)
            {
                defs = (Element)document.CreateElementNS(svgNamespace, "defs");
                document.RootElement.AppendChild(defs);
            }

            // -----------------------------------------------------------------
            // 4. Create a new <radialGradient> with id="radialNew".
            // -----------------------------------------------------------------
            SVGRadialGradientElement radialGradient = (SVGRadialGradientElement)document.CreateElementNS(svgNamespace, "radialGradient");
            radialGradient.Id = "radialNew";
            // Optional: set radius so the gradient is visible
            radialGradient.R.BaseVal.ValueAsString = "0.5";

            // Append the gradient to <defs> using AppendChild (required by task)
            defs.AppendChild(radialGradient);

            // -----------------------------------------------------------------
            // 5. Add two <stop> children at offsets 0% and 100% with different colors.
            // -----------------------------------------------------------------
            SVGStopElement stopStart = (SVGStopElement)document.CreateElementNS(svgNamespace, "stop");
            stopStart.SetAttribute("offset", "0%");
            stopStart.SetAttribute("stop-color", "blue");
            radialGradient.AppendChild(stopStart);

            SVGStopElement stopEnd = (SVGStopElement)document.CreateElementNS(svgNamespace, "stop");
            stopEnd.SetAttribute("offset", "100%");
            stopEnd.SetAttribute("stop-color", "green");
            radialGradient.AppendChild(stopEnd);

            // -----------------------------------------------------------------
            // 6. Reference the new gradient from a visible shape's fill attribute.
            // -----------------------------------------------------------------
            Element rect = document.QuerySelector("#myRect");
            if (rect != null)
            {
                rect.SetAttribute("fill", "url(#radialNew)");
            }

            // -----------------------------------------------------------------
            // 7. Save the modified SVG.
            // -----------------------------------------------------------------
            const string outputPath = "radial_added.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
