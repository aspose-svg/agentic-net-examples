// Task: Create a filter with width attribute set to 120% and apply to complex group, then save SVG; ensure a
//       complete filter in defs is referenced by a visible shape or a locally sourced image, then save the
//       SVG.

using System;
using Aspose.Svg;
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

            // ---------- defs and filter ----------
            // <defs>
            var defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            svg.AppendChild(defs);

            // <filter id="myFilter" width="120%">
            var filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "myFilter";
            filter.SetAttribute("width", "120%");
            defs.AppendChild(filter);

            // Add a simple primitive to make the filter complete (feGaussianBlur)
            var feBlur = (SVGFEGaussianBlurElement)document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            feBlur.SetAttribute("in", "SourceGraphic");
            feBlur.SetAttribute("stdDeviation", "4");
            filter.AppendChild(feBlur);

            // ---------- complex group ----------
            // <g id="complexGroup" filter="url(#myFilter)">
            var group = (SVGGElement)document.CreateElementNS(SvgNamespace, "g");
            group.SetAttribute("id", "complexGroup");
            group.SetAttribute("filter", "url(#myFilter)");
            svg.AppendChild(group);

            // Add a rectangle to the group
            var rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.SetAttribute("x", "10");
            rect.SetAttribute("y", "10");
            rect.SetAttribute("width", "100");
            rect.SetAttribute("height", "50");
            rect.SetAttribute("fill", "orange");
            group.AppendChild(rect);

            // Add a circle to the group
            var circle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");
            circle.SetAttribute("cx", "200");
            circle.SetAttribute("cy", "30");
            circle.SetAttribute("r", "30");
            circle.SetAttribute("fill", "green");
            group.AppendChild(circle);

            // ---------- image referencing the filter ----------
            // <image href="image.png" x="10" y="100" width="96" height="64" filter="url(#myFilter)"/>
            var image = (SVGImageElement)document.CreateElementNS(SvgNamespace, "image");
            image.Href.BaseVal = "image.png";
            image.X.BaseVal.Value = 10;
            image.Y.BaseVal.Value = 100;
            image.Width.BaseVal.Value = 96;
            image.Height.BaseVal.Value = 64;
            image.SetAttribute("filter", "url(#myFilter)");
            svg.AppendChild(image);

            // Save the SVG document
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
