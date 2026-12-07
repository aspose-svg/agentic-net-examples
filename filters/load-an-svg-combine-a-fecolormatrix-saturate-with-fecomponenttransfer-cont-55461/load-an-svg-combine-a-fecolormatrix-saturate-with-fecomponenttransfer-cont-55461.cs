// Task: Load an SVG, combine a <feColorMatrix saturate> with <feComponentTransfer> containing <feFuncA>,
//       apply to a group, and save; nest linear channel functions inside feComponentTransfer: feFuncA slope
//       0.5 intercept 0; ensure a complete filter in defs is referenced by a visible shape or a locally
//       sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;
using System.Linq;

class Program
{
    // SVG namespace used for element creation
    private const string SvgNamespace = "http://www.w3.org/2000/svg";

    static void Main()
    {
        // Load the existing SVG file (must exist in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Ensure a <defs> element exists
            Element defs = svgRoot.GetElementsByTagName("defs").FirstOrDefault() ??
                           (Element)document.CreateElementNS(SvgNamespace, "defs");
            if (defs.ParentNode == null)
                svgRoot.AppendChild(defs);

            // ---------- Create the filter ----------
            // <filter id="combinedFilter">
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "combinedFilter";
            defs.AppendChild(filter);

            // <feColorMatrix in="SourceGraphic" type="saturate" values="1.5"/>
            Element feColorMatrix = document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColorMatrix.SetAttribute("in", "SourceGraphic");
            feColorMatrix.SetAttribute("type", "saturate");
            feColorMatrix.SetAttribute("values", "1.5");
            filter.AppendChild(feColorMatrix);

            // <feComponentTransfer>
            Element feComponentTransfer = document.CreateElementNS(SvgNamespace, "feComponentTransfer");
            filter.AppendChild(feComponentTransfer);

            // <feFuncA type="linear" slope="0.5" intercept="0"/>
            Element feFuncA = document.CreateElementNS(SvgNamespace, "feFuncA");
            feFuncA.SetAttribute("type", "linear");
            feFuncA.SetAttribute("slope", "0.5");
            feFuncA.SetAttribute("intercept", "0");
            feComponentTransfer.AppendChild(feFuncA);

            // ---------- Create a group that uses the filter ----------
            SVGGElement group = (SVGGElement)document.CreateElementNS(SvgNamespace, "g");
            group.SetAttribute("filter", "url(#combinedFilter)");
            svgRoot.AppendChild(group);

            // Add a visible rectangle inside the group to demonstrate the filter
            Element rect = document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "120");
            rect.SetAttribute("height", "80");
            rect.SetAttribute("fill", "#ff6600"); // orange fill
            group.AppendChild(rect);

            // Save the modified SVG
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
