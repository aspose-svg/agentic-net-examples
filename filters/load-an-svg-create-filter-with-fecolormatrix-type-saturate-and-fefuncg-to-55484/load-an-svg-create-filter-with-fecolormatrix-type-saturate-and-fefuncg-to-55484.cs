// Task: Load an SVG, create filter with <feColorMatrix type="saturate"> and <feFuncG> to change green, apply
//       to graphic, and save; nest linear channel functions inside feComponentTransfer: feFuncG slope 1.2
//       intercept 0; ensure a complete filter in defs is referenced by a visible shape or a locally sourced
//       image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the existing SVG file (input.svg must exist in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // ------------------------------------------------------------
            // Create <defs> element (if not already present, we create a new one)
            // ------------------------------------------------------------
            Element defs = document.CreateElementNS("http://www.w3.org/2000/svg", "defs");
            svgRoot.AppendChild(defs);

            // ------------------------------------------------------------
            // Build the filter definition
            // ------------------------------------------------------------
            // <filter id="myFilter">
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS("http://www.w3.org/2000/svg", "filter");
            filter.SetAttribute("id", "myFilter");
            defs.AppendChild(filter);

            // <feColorMatrix type="saturate" values="2" in="SourceGraphic" result="cm"/>
            Element feColorMatrix = document.CreateElementNS("http://www.w3.org/2000/svg", "feColorMatrix");
            feColorMatrix.SetAttribute("type", "saturate");
            feColorMatrix.SetAttribute("values", "2");
            feColorMatrix.SetAttribute("in", "SourceGraphic");
            feColorMatrix.SetAttribute("result", "cm");
            filter.AppendChild(feColorMatrix);

            // <feComponentTransfer in="cm" result="final">
            Element feComponentTransfer = document.CreateElementNS("http://www.w3.org/2000/svg", "feComponentTransfer");
            feComponentTransfer.SetAttribute("in", "cm");
            feComponentTransfer.SetAttribute("result", "final");
            filter.AppendChild(feComponentTransfer);

            // <feFuncG type="linear" slope="1.2" intercept="0"/>
            Element feFuncG = document.CreateElementNS("http://www.w3.org/2000/svg", "feFuncG");
            feFuncG.SetAttribute("type", "linear");
            feFuncG.SetAttribute("slope", "1.2");
            feFuncG.SetAttribute("intercept", "0");
            feComponentTransfer.AppendChild(feFuncG);

            // ------------------------------------------------------------
            // Create a visible shape that uses the filter
            // ------------------------------------------------------------
            // <rect x="20" y="20" width="200" height="150" fill="orange" filter="url(#myFilter)"/>
            Element rect = document.CreateElementNS("http://www.w3.org/2000/svg", "rect");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "200");
            rect.SetAttribute("height", "150");
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#myFilter)");
            svgRoot.AppendChild(rect);

            // ------------------------------------------------------------
            // Save the modified SVG
            // ------------------------------------------------------------
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
