// Task: Load an SVG, create filter with <feFuncA>, <feFuncB>, <feFuncG> to modify channels, apply to shape,
//       and save; nest linear channel functions inside feComponentTransfer: feFuncA slope 0.5 intercept 0,
//       feFuncB slope 0.8 intercept 0, feFuncG slope 1.2 intercept 0; ensure a complete filter in defs is
//       referenced by a visible shape or a locally sourced image, then save the SVG.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // SVG namespace used for element creation
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG file (must exist in the working directory)
        string inputPath = "input.svg";
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Ensure a <defs> element exists
            Element defs = document.QuerySelector("defs");
            if (defs == null)
            {
                defs = (SVGDefsElement)document.CreateElementNS(SvgNamespace, "defs");
                svgRoot.AppendChild(defs);
            }

            // Create the <filter> element and add it to <defs>
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS(SvgNamespace, "filter");
            filter.Id = "myFilter";
            defs.AppendChild(filter);

            // Create <feComponentTransfer> and add it to the filter
            SVGFEComponentTransferElement componentTransfer =
                (SVGFEComponentTransferElement)document.CreateElementNS(SvgNamespace, "feComponentTransfer");
            filter.AppendChild(componentTransfer);

            // Helper to create a <feFunc*> element
            void AddFunc(string name, string type, string slope)
            {
                // Create the appropriate element type
                Element funcElement = name switch
                {
                    "feFuncA" => (SVGFEFuncAElement)document.CreateElementNS(SvgNamespace, "feFuncA"),
                    "feFuncB" => (SVGFEFuncBElement)document.CreateElementNS(SvgNamespace, "feFuncB"),
                    "feFuncG" => (SVGFEFuncGElement)document.CreateElementNS(SvgNamespace, "feFuncG"),
                    _ => throw new InvalidOperationException("Unsupported function element")
                };
                funcElement.SetAttribute("type", type);
                funcElement.SetAttribute("slope", slope);
                componentTransfer.AppendChild(funcElement);
            }

            // Add linear functions for A, B, and G channels
            AddFunc("feFuncA", "linear", "0.5"); // Alpha channel
            AddFunc("feFuncB", "linear", "0.8"); // Blue channel
            AddFunc("feFuncG", "linear", "1.2"); // Green channel

            // Find a visible shape to apply the filter to (first <rect> in the document)
            Element shape = document.QuerySelector("rect");
            if (shape == null)
            {
                // If no <rect> exists, create a simple rectangle as a fallback
                shape = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
                shape.SetAttribute("x", "10");
                shape.SetAttribute("y", "10");
                shape.SetAttribute("width", "100");
                shape.SetAttribute("height", "100");
                shape.SetAttribute("fill", "#ff0000");
                svgRoot.AppendChild(shape);
            }

            // Apply the filter to the selected shape
            shape.SetAttribute("filter", "url(#myFilter)");

            // Save the modified SVG
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
