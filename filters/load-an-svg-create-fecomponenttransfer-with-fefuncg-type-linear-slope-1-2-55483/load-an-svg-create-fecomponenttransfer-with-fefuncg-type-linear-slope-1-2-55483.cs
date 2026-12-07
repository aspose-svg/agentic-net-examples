// Task: Load an SVG, create feComponentTransfer with feFuncG type linear, slope 1.2 and intercept 0, apply
//       it to a pattern-filled rectangle, and save SVG; ensure a complete filter in defs is referenced by a
//       visible shape or a locally sourced image, then save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG file (input.svg must exist in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Root <svg> element
            SVGSVGElement svg = document.RootElement;

            // Create a <defs> element (or reuse an existing one)
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svg.AppendChild(defs);

            // -------------------------------------------------
            // 1. Create a filter with <feComponentTransfer> and <feFuncG>
            // -------------------------------------------------
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "myFilter";
            defs.AppendChild(filter);

            SVGFEComponentTransferElement feComponentTransfer = (SVGFEComponentTransferElement)document.CreateElementNS(SvgNamespace, "feComponentTransfer");
            filter.AppendChild(feComponentTransfer);

            SVGFEFuncGElement feFuncG = (SVGFEFuncGElement)document.CreateElementNS(SvgNamespace, "feFuncG");
            feFuncG.SetAttribute("type", "linear");
            feFuncG.SetAttribute("slope", "1.2");
            feFuncG.SetAttribute("intercept", "0");
            feComponentTransfer.AppendChild(feFuncG);

            // -------------------------------------------------
            // 2. Create a pattern that will be used as fill
            // -------------------------------------------------
            SVGPatternElement pattern = (SVGPatternElement)document.CreateElementNS(SvgNamespace, "pattern");
            pattern.Id = "myPattern";
            pattern.SetAttribute("patternUnits", "userSpaceOnUse");
            pattern.SetAttribute("width", "20");
            pattern.SetAttribute("height", "20");

            // Simple motif inside the pattern – a green circle
            SVGCircleElement patCircle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");
            patCircle.Cx.BaseVal.Value = 10;
            patCircle.Cy.BaseVal.Value = 10;
            patCircle.R.BaseVal.Value = 5;
            patCircle.SetAttribute("fill", "green");
            pattern.AppendChild(patCircle);

            defs.AppendChild(pattern);

            // -------------------------------------------------
            // 3. Create a rectangle, fill it with the pattern and apply the filter
            // -------------------------------------------------
            SVGRectElement rect = new SVGRectElementBuilder()
                .X(50).Y(50).Width(200).Height(100)
                .Fill(p => p.PaintServerId("myPattern"))   // pattern fill via builder
                .Build(document);

            // Apply the filter to the rectangle
            rect.SetAttribute("filter", "url(#myFilter)");

            // Add the rectangle to the SVG document
            svg.AppendChild(rect);

            // -------------------------------------------------
            // 4. Save the modified SVG
            // -------------------------------------------------
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
