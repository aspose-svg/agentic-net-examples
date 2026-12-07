// Task: Load artwork.svg, add radial gradient #rgNew with cx="30%" cy="30%" r="20%" via SetAttribute, save
//       artwork_radial.svg; create stop children at offsets 0 and 1, give them different colors, and
//       reference the gradient from a visible shape's fill before saving.

using System;
using System.IO;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";
        const string InputFile = "artwork.svg";
        const string OutputFile = "artwork_radial.svg";

        // Ensure the source SVG exists; create a minimal one if it does not.
        if (!File.Exists(InputFile))
        {
            string minimalSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""400"" height=""300""></svg>";
            File.WriteAllText(InputFile, minimalSvg);
        }

        // Load the existing SVG file
        using (SVGDocument document = new SVGDocument(InputFile))
        {
            SVGSVGElement svgRoot = document.RootElement;

            // Locate an existing <defs> element or create a new one
            SVGDefsElement defs = svgRoot.QuerySelector("defs") as SVGDefsElement;
            if (defs == null)
            {
                defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
                svgRoot.AppendChild(defs);
            }

            // Create a radial gradient and set its attributes via SetAttribute
            SVGRadialGradientElement radial = (SVGRadialGradientElement)document.CreateElementNS(SvgNamespace, "radialGradient");
            radial.Id = "rgNew";
            radial.SetAttribute("cx", "30%");
            radial.SetAttribute("cy", "30%");
            radial.SetAttribute("r", "20%");
            defs.AppendChild(radial);

            // Add stop at offset 0%
            SVGStopElement stop0 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop0.SetAttribute("offset", "0%");
            stop0.SetAttribute("stop-color", "red");
            radial.AppendChild(stop0);

            // Add stop at offset 100%
            SVGStopElement stop1 = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            stop1.SetAttribute("offset", "100%");
            stop1.SetAttribute("stop-color", "blue");
            radial.AppendChild(stop1);

            // Create a visible rectangle that uses the new gradient
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 10;
            rect.Y.BaseVal.Value = 10;
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 150;
            rect.SetAttribute("fill", "url(#rgNew)");
            svgRoot.AppendChild(rect);

            // Save the modified SVG
            document.Save(OutputFile);
        }

        Console.WriteLine($"Saved {OutputFile}");
    }
}
