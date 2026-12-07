// Task: Configure feDropShadow dx and dy attributes to 5, set stdDeviation to 3, and save SVG; ensure a
//       complete filter in defs is referenced by a visible shape or a locally sourced image, then save the
//       SVG.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document.
        using (var document = new SVGDocument())
        {
            // Shortcut to the root <svg> element.
            var svgRoot = document.RootElement;

            // ---------- <defs> ----------
            // Create a <defs> container and add it to the root.
            var defs = (Element)document.CreateElementNS("http://www.w3.org/2000/svg", "defs");
            svgRoot.AppendChild(defs);

            // ---------- <filter> ----------
            // Create a <filter> element, give it an id and basic size attributes.
            var filter = (SVGFilterElement)document.CreateElementNS("http://www.w3.org/2000/svg", "filter");
            filter.Id = "myShadow";
            filter.SetAttribute("x", "-20");
            filter.SetAttribute("y", "-20");
            filter.SetAttribute("width", "150");
            filter.SetAttribute("height", "150");
            defs.AppendChild(filter);

            // ---------- <feDropShadow> ----------
            // Create the drop‑shadow primitive and configure its attributes.
            var dropShadow = (SVGFEDropShadowElement)document.CreateElementNS("http://www.w3.org/2000/svg", "feDropShadow");
            dropShadow.SetAttribute("dx", "5");               // horizontal offset
            dropShadow.SetAttribute("dy", "5");               // vertical offset
            dropShadow.SetAttribute("stdDeviation", "3");    // blur amount
            // (optional) set the input source; default is SourceAlpha.
            dropShadow.In1.BaseVal = "SourceAlpha";
            filter.AppendChild(dropShadow);

            // ---------- <rect> ----------
            // Create a visible rectangle that uses the filter.
            var rect = (Element)document.CreateElementNS("http://www.w3.org/2000/svg", "rect");
            rect.SetAttribute("x", "40");
            rect.SetAttribute("y", "40");
            rect.SetAttribute("width", "100");
            rect.SetAttribute("height", "100");
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#myShadow)");
            svgRoot.AppendChild(rect);

            // Save the resulting SVG.
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
