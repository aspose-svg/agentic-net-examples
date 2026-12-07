// Task: Create a circle element, set its attributes, apply the custom shadow filter, and save; ensure a
//       complete filter in defs is referenced by a visible shape or a locally sourced image, then save the
//       SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svg = document.RootElement;

            // <defs> container for definitions
            SVGDefsElement defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svg.AppendChild(defs);

            // Create a <filter> element with required attributes
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.SetAttribute("id", "shadow");
            filter.SetAttribute("x", "-20%");
            filter.SetAttribute("y", "-20%");
            filter.SetAttribute("width", "140%");
            filter.SetAttribute("height", "140%");
            defs.AppendChild(filter);

            // Add a <feDropShadow> primitive to the filter
            SVGFEDropShadowElement dropShadow = (SVGFEDropShadowElement)document.CreateElementNS(SvgNamespace, "feDropShadow");
            new SVGFEDropShadowElementBuilder()
                .Dx(4)                     // horizontal offset
                .Dy(4)                     // vertical offset
                .StdDeviation(3)           // blur radius
                .Build(dropShadow);
            filter.AppendChild(dropShadow);

            // Create a visible <circle> and apply the filter
            SVGCircleElement circle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");
            circle.Cx.BaseVal.Value = 150;   // center X
            circle.Cy.BaseVal.Value = 100;   // center Y
            circle.R.BaseVal.Value = 50;     // radius
            circle.SetAttribute("fill", "orange");
            circle.SetAttribute("filter", "url(#shadow)");
            svg.AppendChild(circle);

            // Save the SVG file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
