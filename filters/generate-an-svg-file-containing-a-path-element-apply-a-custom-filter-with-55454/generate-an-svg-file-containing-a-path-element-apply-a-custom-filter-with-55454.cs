// Task: Generate an SVG file containing a path element, apply a custom filter with multiple primitives, and
//       save; ensure a complete filter in defs is referenced by a visible shape or a locally sourced image,
//       then save the SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element – set basic size
            var svg = document.RootElement;
            svg.SetAttribute("width", "400");
            svg.SetAttribute("height", "200");
            svg.SetAttribute("viewBox", "0 0 400 200");

            // <defs> container for definitions
            var defs = document.CreateElementNS(SvgNamespace, "defs");
            svg.AppendChild(defs);

            // Define a custom filter with several primitives
            var filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.SetAttribute("id", "customFilter");
            filter.SetAttribute("x", "0");
            filter.SetAttribute("y", "0");
            filter.SetAttribute("width", "200%");
            filter.SetAttribute("height", "200%");
            defs.AppendChild(filter);

            // feOffset primitive
            var feOffset = document.CreateElementNS(SvgNamespace, "feOffset");
            feOffset.SetAttribute("in", "SourceAlpha");
            feOffset.SetAttribute("dx", "5");
            feOffset.SetAttribute("dy", "5");
            feOffset.SetAttribute("result", "offsetOut");
            filter.AppendChild(feOffset);

            // feGaussianBlur primitive
            var feBlur = document.CreateElementNS(SvgNamespace, "feGaussianBlur");
            feBlur.SetAttribute("in", "offsetOut");
            feBlur.SetAttribute("stdDeviation", "3");
            feBlur.SetAttribute("result", "blurOut");
            filter.AppendChild(feBlur);

            // feColorMatrix primitive
            var feColor = document.CreateElementNS(SvgNamespace, "feColorMatrix");
            feColor.SetAttribute("in", "blurOut");
            feColor.SetAttribute("type", "matrix");
            feColor.SetAttribute("values", "1 0 0 0 0 0 1 0 0 0 0 0 1 0 0 0 0 0 0.5 0");
            feColor.SetAttribute("result", "colorOut");
            filter.AppendChild(feColor);

            // feBlend primitive
            var feBlend = document.CreateElementNS(SvgNamespace, "feBlend");
            feBlend.SetAttribute("in", "SourceGraphic");
            feBlend.SetAttribute("in2", "colorOut");
            feBlend.SetAttribute("mode", "normal");
            filter.AppendChild(feBlend);

            // Create a visible <path> that references the filter
            var path = (SVGPathElement)document.CreateElementNS(SvgNamespace, "path");
            path.SetAttribute("d", "M50 150 L150 50 L250 150 Z");
            path.SetAttribute("fill", "orange");
            path.SetAttribute("stroke", "black");
            path.SetAttribute("stroke-width", "2");
            path.SetAttribute("filter", "url(#customFilter)");
            svg.AppendChild(path);

            // Save the SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
