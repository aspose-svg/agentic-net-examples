// Task: Use SetAttribute to assign filter id and reference it on both rectangle and text elements; ensure a
//       complete filter in defs is referenced by a visible shape or a locally sourced image, then save the
//       SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // -------------------------------------------------
            // 1. Create <defs> and a filter definition inside it
            // -------------------------------------------------
            Element defs = document.CreateElementNS(SvgNamespace, "defs");
            svgRoot.AppendChild(defs);

            // <filter id="myFilter" x="0" y="0" width="200%" height="200%">
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.SetAttribute("id", "myFilter");
            filter.SetAttribute("x", "0");
            filter.SetAttribute("y", "0");
            filter.SetAttribute("width", "200%");
            filter.SetAttribute("height", "200%");
            defs.AppendChild(filter);

            // Add a simple color matrix primitive to the filter
            // <feColorMatrix in="SourceGraphic" type="hueRotate" values="150" />
            SVGFEColorMatrixElement feColorMatrix = (SVGFEColorMatrixElement)document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColorMatrix.In1.BaseVal = "SourceGraphic";
            feColorMatrix.SetAttribute("type", "hueRotate");
            feColorMatrix.SetAttribute("values", "150");
            filter.AppendChild(feColorMatrix);

            // -------------------------------------------------
            // 2. Create a rectangle and reference the filter
            // -------------------------------------------------
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 100;
            rect.SetAttribute("fill", "#ffa500"); // orange fill
            // Assign the filter using SetAttribute
            rect.SetAttribute("filter", "url(#myFilter)");
            svgRoot.AppendChild(rect);

            // -------------------------------------------------
            // 3. Create a text element and reference the same filter
            // -------------------------------------------------
            SVGTextElement text = (SVGTextElement)document.CreateElementNS(SvgNamespace, "text");
            text.SetAttribute("x", "30");
            text.SetAttribute("y", "80");
            text.SetAttribute("fill", "black");
            text.TextContent = "Filtered Text";
            // Assign the filter using SetAttribute
            text.SetAttribute("filter", "url(#myFilter)");
            svgRoot.AppendChild(text);

            // -------------------------------------------------
            // 4. Save the SVG document
            // -------------------------------------------------
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
