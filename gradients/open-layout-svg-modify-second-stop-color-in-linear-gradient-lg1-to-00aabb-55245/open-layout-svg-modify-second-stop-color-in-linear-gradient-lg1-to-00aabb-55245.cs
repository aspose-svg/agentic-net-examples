// Task: Open layout.svg, modify second stop color in linear gradient #lg1 to #00AABB via SetAttribute, save
//       layout_stop2.svg.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        const string inputFile = "layout.svg";
        const string outputFile = "layout_stop2.svg";
        const string svgNamespace = "http://www.w3.org/2000/svg";

        // Ensure the source SVG exists; create a minimal one if it does not.
        if (!File.Exists(inputFile))
        {
            using (SVGDocument doc = new SVGDocument())
            {
                // Root <svg> element
                SVGSVGElement svgRoot = doc.RootElement;

                // <defs> container
                SVGDefsElement defs = (SVGDefsElement)doc.CreateElementNS(svgNamespace, "defs");
                svgRoot.AppendChild(defs);

                // Linear gradient with id "lg1"
                SVGLinearGradientElement gradient = (SVGLinearGradientElement)doc.CreateElementNS(svgNamespace, "linearGradient");
                gradient.Id = "lg1";
                gradient.X1.BaseVal.ValueAsString = "0%";
                gradient.Y1.BaseVal.ValueAsString = "0%";
                gradient.X2.BaseVal.ValueAsString = "100%";
                gradient.Y2.BaseVal.ValueAsString = "0%";
                defs.AppendChild(gradient);

                // First stop
                SVGStopElement stop1 = (SVGStopElement)doc.CreateElementNS(svgNamespace, "stop");
                stop1.SetAttribute("offset", "0%");
                stop1.SetAttribute("stop-color", "#111111");
                gradient.AppendChild(stop1);

                // Second stop (the one we will later modify)
                SVGStopElement stop2 = (SVGStopElement)doc.CreateElementNS(svgNamespace, "stop");
                stop2.SetAttribute("offset", "100%");
                stop2.SetAttribute("stop-color", "#222222");
                gradient.AppendChild(stop2);

                // A rectangle that uses the gradient (optional, just to make the SVG visible)
                SVGRectElement rect = (SVGRectElement)doc.CreateElementNS(svgNamespace, "rect");
                rect.X.BaseVal.Value = 10;
                rect.Y.BaseVal.Value = 10;
                rect.Width.BaseVal.Value = 200;
                rect.Height.BaseVal.Value = 100;
                rect.SetAttribute("fill", "url(#lg1)");
                svgRoot.AppendChild(rect);

                doc.Save(inputFile);
            }
        }

        // Load the SVG, modify the second stop, and save the result.
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Find the linear gradient with id "lg1".
            Element gradient = document.QuerySelector("linearGradient#lg1");
            if (gradient == null)
                throw new InvalidOperationException("Linear gradient '#lg1' not found.");

            // Get all <stop> elements inside the gradient.
            NodeList stops = gradient.QuerySelectorAll("stop");
            if (stops.Length < 2)
                throw new InvalidOperationException("The gradient does not contain a second stop.");

            // Modify the second stop's stop-color attribute.
            Element secondStop = (Element)stops[1];
            secondStop.SetAttribute("stop-color", "#00AABB");

            // Save the edited SVG.
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
