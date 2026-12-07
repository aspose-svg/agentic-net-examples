// Task: Load an SVG, select path.dashed with QuerySelectorAll, set stroke-dasharray to 5 3, and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        const string svgNs = "http://www.w3.org/2000/svg";

        // -----------------------------------------------------------------
        // 1. Create a small SVG file (source.svg) that contains some paths,
        //    some of which have the class "dashed".
        // -----------------------------------------------------------------
        using (SVGDocument doc = new SVGDocument())
        {
            SVGSVGElement root = doc.RootElement;

            // Path with class "dashed"
            Element dashedPath1 = doc.CreateElementNS(svgNs, "path");
            dashedPath1.SetAttribute("d", "M10 10 L90 10");
            dashedPath1.SetAttribute("stroke", "black");
            dashedPath1.SetAttribute("class", "dashed");
            root.AppendChild(dashedPath1);

            // Another path with class "dashed"
            Element dashedPath2 = doc.CreateElementNS(svgNs, "path");
            dashedPath2.SetAttribute("d", "M10 20 L90 20");
            dashedPath2.SetAttribute("stroke", "black");
            dashedPath2.SetAttribute("class", "dashed");
            root.AppendChild(dashedPath2);

            // Path without the class (should stay unchanged)
            Element solidPath = doc.CreateElementNS(svgNs, "path");
            solidPath.SetAttribute("d", "M10 30 L90 30");
            solidPath.SetAttribute("stroke", "black");
            root.AppendChild(solidPath);

            // Save the source SVG
            doc.Save("source.svg");
        }

        // -----------------------------------------------------------------
        // 2. Load the SVG, select all path elements with class "dashed",
        //    set their stroke-dasharray attribute, and save the result.
        // -----------------------------------------------------------------
        using (SVGDocument document = new SVGDocument("source.svg"))
        {
            // Select all <path class="dashed"> elements
            NodeList dashedPaths = document.QuerySelectorAll("path.dashed");

            // Apply the dash pattern to each selected path
            foreach (Node node in dashedPaths)
            {
                if (node is Element element)
                {
                    element.SetAttribute("stroke-dasharray", "5 3");
                }
            }

            // Save the edited SVG
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
