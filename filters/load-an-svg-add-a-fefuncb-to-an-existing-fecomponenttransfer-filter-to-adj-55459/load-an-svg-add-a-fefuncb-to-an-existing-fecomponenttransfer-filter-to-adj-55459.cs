// Task: Load an SVG, add a <feFuncB> to an existing <feComponentTransfer> filter to adjust blue channel,
//       then save; nest linear channel functions inside feComponentTransfer: feFuncB slope 0.8 intercept 0;
//       ensure a complete filter in defs is referenced by a visible shape or a locally sourced image, then
//       save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        const string svgNs = "http://www.w3.org/2000/svg";

        // ---------- Step 1: Create a source SVG that contains a filter with <feComponentTransfer> ----------
        using (SVGDocument sourceDoc = new SVGDocument())
        {
            SVGSVGElement root = sourceDoc.RootElement;

            // <defs>
            SVGDefsElement defs = (SVGDefsElement)sourceDoc.CreateElementNS(svgNs, "defs");
            root.AppendChild(defs);

            // <filter id="myFilter">
            SVGFilterElement filter = (SVGFilterElement)sourceDoc.CreateElementNS(svgNs, "filter");
            filter.Id = "myFilter";
            defs.AppendChild(filter);

            // <feComponentTransfer>
            SVGFEComponentTransferElement feComp = (SVGFEComponentTransferElement)sourceDoc.CreateElementNS(svgNs, "feComponentTransfer");
            filter.AppendChild(feComp);

            // Existing <feFuncR> (linear, slope 1.2)
            SVGFEFuncRElement feFuncR = (SVGFEFuncRElement)sourceDoc.CreateElementNS(svgNs, "feFuncR");
            feFuncR.SetAttribute("type", "linear");
            feFuncR.SetAttribute("slope", "1.2");
            feComp.AppendChild(feFuncR);

            // Existing <feFuncG> (linear, slope 1.0)
            SVGFEFuncGElement feFuncG = (SVGFEFuncGElement)sourceDoc.CreateElementNS(svgNs, "feFuncG");
            feFuncG.SetAttribute("type", "linear");
            feFuncG.SetAttribute("slope", "1.0");
            feComp.AppendChild(feFuncG);

            // A visible rectangle that uses the filter
            SVGRectElement rect = (SVGRectElement)sourceDoc.CreateElementNS(svgNs, "rect");
            rect.SetAttribute("x", "10");
            rect.SetAttribute("y", "10");
            rect.SetAttribute("width", "200");
            rect.SetAttribute("height", "100");
            rect.SetAttribute("fill", "#88ccff");
            rect.SetAttribute("filter", "url(#myFilter)");
            root.AppendChild(rect);

            // Save the source SVG
            sourceDoc.Save("source.svg");
        }

        // ---------- Step 2: Load the source SVG and add <feFuncB> ----------
        using (SVGDocument doc = new SVGDocument("source.svg"))
        {
            // Find the existing <feComponentTransfer> element
            Element feCompTransfer = doc.QuerySelector("feComponentTransfer");
            if (feCompTransfer == null)
            {
                Console.WriteLine("No <feComponentTransfer> element found.");
                return;
            }

            // Create <feFuncB> with linear type, slope 0.8, intercept 0
            SVGFEFuncBElement feFuncB = (SVGFEFuncBElement)doc.CreateElementNS(svgNs, "feFuncB");
            feFuncB.SetAttribute("type", "linear");
            feFuncB.SetAttribute("slope", "0.8");
            feFuncB.SetAttribute("intercept", "0");
            feCompTransfer.AppendChild(feFuncB);

            // Save the modified SVG
            doc.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
