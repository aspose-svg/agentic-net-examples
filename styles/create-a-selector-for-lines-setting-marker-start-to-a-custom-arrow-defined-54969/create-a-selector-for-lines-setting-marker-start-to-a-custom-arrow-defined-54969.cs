// Task: Create a selector for lines setting marker-start to a custom arrow defined in defs, then save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // SVG namespace constant
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Output file name
        string outputPath = "output.svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Access the root <svg> element
            SVGSVGElement root = document.RootElement;

            // -------------------------------------------------
            // 1. Define a custom arrow marker in <defs>
            // -------------------------------------------------
            // <defs> container
            var defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
            root.AppendChild(defs);

            // Build the <marker> element using the builder API
            var markerBuilder = new SVGMarkerElementBuilder()
                .MarkerWidth(10)                     // marker width
                .MarkerHeight(10)                    // marker height
                .MarkerUnits(MarkerUnits.StrokeWidth) // size relative to stroke width
                .Orient(Orient.Auto);                // auto orientation

            // Build the marker and set its id
            SVGMarkerElement marker = markerBuilder.Build(document);
            marker.Id = "arrow";

            // Arrow shape – a simple path
            var arrowPath = (SVGPathElement)document.CreateElementNS(SvgNamespace, "path");
            arrowPath.SetAttribute("d", "M0,0 L10,5 L0,10 L2,5 Z"); // triangle shape
            arrowPath.SetAttribute("fill", "#000");               // black fill
            marker.AppendChild(arrowPath);

            // Add the marker to <defs>
            defs.AppendChild(marker);

            // -------------------------------------------------
            // 2. Create a CSS selector that applies the marker to all lines
            // -------------------------------------------------
            var style = (SVGStyleElement)document.CreateElementNS(SvgNamespace, "style");
            // The CSS rule sets marker-start to reference the arrow marker defined above
            style.InnerHTML = "line { marker-start: url(#arrow); }";
            root.AppendChild(style);

            // -------------------------------------------------
            // 3. Add a sample line (the selector will style it)
            // -------------------------------------------------
            var line = (SVGLineElement)document.CreateElementNS(SvgNamespace, "line");
            line.SetAttribute("x1", "20");
            line.SetAttribute("y1", "20");
            line.SetAttribute("x2", "180");
            line.SetAttribute("y2", "120");
            line.SetAttribute("stroke", "#555");
            line.SetAttribute("stroke-width", "2");
            root.AppendChild(line);

            // Save the SVG document
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
