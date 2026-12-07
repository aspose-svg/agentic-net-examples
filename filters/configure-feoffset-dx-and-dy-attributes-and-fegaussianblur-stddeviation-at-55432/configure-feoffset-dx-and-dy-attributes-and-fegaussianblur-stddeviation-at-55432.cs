// Task: Configure feOffset dx and dy attributes, and feGaussianBlur stdDeviation attribute via SetAttribute;
//       ensure a complete filter in defs is referenced by a visible shape or a locally sourced image, then
//       save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string svgNs = "http://www.w3.org/2000/svg";

        // Create an empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element – set canvas size
            SVGSVGElement root = document.RootElement;
            root.SetAttribute("width", "200");
            root.SetAttribute("height", "200");

            // <defs> container for definitions
            Element defs = (Element)document.CreateElementNS(svgNs, "defs");
            root.AppendChild(defs);

            // <filter> element with an id
            Element filter = (Element)document.CreateElementNS(svgNs, "filter");
            filter.SetAttribute("id", "myFilter");
            filter.SetAttribute("x", "-20");
            filter.SetAttribute("y", "-20");
            filter.SetAttribute("width", "150");
            filter.SetAttribute("height", "150");
            defs.AppendChild(filter);

            // <feOffset> – configure dx, dy via SetAttribute
            Element feOffset = (Element)document.CreateElementNS(svgNs, "feOffset");
            feOffset.SetAttribute("in", "SourceAlpha");
            feOffset.SetAttribute("dx", "10");
            feOffset.SetAttribute("dy", "10");
            feOffset.SetAttribute("result", "offset");
            filter.AppendChild(feOffset);

            // <feGaussianBlur> – configure stdDeviation via SetAttribute
            Element feBlur = (Element)document.CreateElementNS(svgNs, "feGaussianBlur");
            feBlur.SetAttribute("in", "offset");
            feBlur.SetAttribute("stdDeviation", "3");
            feBlur.SetAttribute("result", "blur");
            filter.AppendChild(feBlur);

            // Optional blend to combine blurred shadow with original graphic
            Element feBlend = (Element)document.CreateElementNS(svgNs, "feBlend");
            feBlend.SetAttribute("in", "SourceGraphic");
            feBlend.SetAttribute("in2", "blur");
            feBlend.SetAttribute("mode", "normal");
            filter.AppendChild(feBlend);

            // Visible shape that uses the filter
            Element rect = (Element)document.CreateElementNS(svgNs, "rect");
            rect.SetAttribute("x", "40");
            rect.SetAttribute("y", "40");
            rect.SetAttribute("width", "100");
            rect.SetAttribute("height", "100");
            rect.SetAttribute("fill", "orange");
            rect.SetAttribute("filter", "url(#myFilter)");
            root.AppendChild(rect);

            // Save the SVG file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
