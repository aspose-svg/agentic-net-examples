// Task: Load design.svg, create linear gradient #lgMulti and set first stop offset 0 color #111111 via
//       SetAttribute, save design_step1.svg; create stop children at offsets 0 and 1, give them different
//       colors, and reference the gradient from a visible shape's fill before saving.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Paths (relative to the working directory)
        const string inputFile = "design.svg";
        const string step1File = "design_step1.svg";
        const string finalFile = "design_step2.svg";

        // Ensure the source SVG exists; create a minimal one if it does not.
        if (!File.Exists(inputFile))
        {
            string minimalSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200""></svg>";
            File.WriteAllText(inputFile, minimalSvg);
        }

        // SVG namespace constant
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Ensure a <defs> element exists
            Element defs = document.QuerySelector("defs");
            if (defs == null)
            {
                defs = document.CreateElementNS(SvgNamespace, "defs");
                document.RootElement.AppendChild(defs);
            }

            // Create a new linear gradient with id "lgMulti"
            Element gradient = document.CreateElementNS(SvgNamespace, "linearGradient");
            gradient.SetAttribute("id", "lgMulti");
            gradient.SetAttribute("x1", "0%");
            gradient.SetAttribute("y1", "0%");
            gradient.SetAttribute("x2", "100%");
            gradient.SetAttribute("y2", "0%");

            // First stop: offset 0, color #111111 (using SetAttribute as required)
            Element firstStop = document.CreateElementNS(SvgNamespace, "stop");
            firstStop.SetAttribute("offset", "0%");
            firstStop.SetAttribute("stop-color", "#111111");
            gradient.AppendChild(firstStop);

            // Append the gradient to <defs>
            defs.AppendChild(gradient);

            // Save the intermediate file (step 1)
            document.Save(step1File);
            Console.WriteLine($"Saved {step1File}");

            // ---- Continue editing for the final version ----

            // Second stop: offset 100%, a different color
            Element secondStop = document.CreateElementNS(SvgNamespace, "stop");
            secondStop.SetAttribute("offset", "100%");
            secondStop.SetAttribute("stop-color", "#ff6600");
            gradient.AppendChild(secondStop);

            // Create a visible rectangle that uses the new gradient as its fill
            Element rect = document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "200");
            rect.SetAttribute("height", "150");
            rect.SetAttribute("fill", "url(#lgMulti)");
            rect.SetAttribute("stroke", "#000000");
            rect.SetAttribute("stroke-width", "2");

            // Append the rectangle to the root <svg> element
            document.RootElement.AppendChild(rect);

            // Save the final SVG file
            document.Save(finalFile);
            Console.WriteLine($"Saved {finalFile}");
        }
    }
}
