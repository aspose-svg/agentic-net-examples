// Task: Load map_step1.svg, add second stop to linear gradient #lgNew with color #222222 offset 1 using
//       SetAttribute, save map_with_gradient.svg.

// Program.cs
using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";
        const string InputFile = "map_step1.svg";
        const string OutputFile = "map_with_gradient.svg";

        // Ensure the source SVG exists; create a minimal one if it does not.
        if (!File.Exists(InputFile))
        {
            using (var doc = new SVGDocument())
            {
                // <svg> root element is created automatically.
                // Create <defs> container.
                var defs = (SVGDefsElement)doc.CreateElementNS(SvgNamespace, "defs");
                doc.RootElement.AppendChild(defs);

                // Create a linear gradient with id="lgNew" and a single stop.
                var gradient = (SVGLinearGradientElement)doc.CreateElementNS(SvgNamespace, "linearGradient");
                gradient.Id = "lgNew";
                defs.AppendChild(gradient);

                var firstStop = (SVGStopElement)doc.CreateElementNS(SvgNamespace, "stop");
                firstStop.SetAttribute("offset", "0");
                firstStop.SetAttribute("stop-color", "#111111");
                gradient.AppendChild(firstStop);

                doc.Save(InputFile);
            }
        }

        // Load the existing SVG file.
        using (SVGDocument document = new SVGDocument(InputFile))
        {
            // Locate the linear gradient with id="lgNew".
            Element gradient = document.QuerySelector("#lgNew");
            if (gradient == null)
                throw new InvalidOperationException("Linear gradient with id 'lgNew' not found.");

            // Create a new <stop> element.
            Element newStop = document.CreateElementNS(SvgNamespace, "stop");
            newStop.SetAttribute("offset", "1");
            newStop.SetAttribute("stop-color", "#222222");

            // Append the new stop to the gradient.
            gradient.AppendChild(newStop);

            // Save the modified SVG.
            document.Save(OutputFile);
        }

        Console.WriteLine($"Saved {OutputFile}");
    }
}
