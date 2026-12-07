// Task: Load an SVG, create filter with <feColorMatrix type="saturate"> and <feFuncA> to set opacity, apply
//       to logo, and save; nest linear channel functions inside feComponentTransfer: feFuncA slope 0.5
//       intercept 0; ensure a complete filter in defs is referenced by a visible shape or a locally sourced
//       image, then save the SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Input and output file names (relative to the working directory)
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Ensure a <defs> element exists
            SVGDefsElement defs = null;
            var existingDefs = svgRoot.GetElementsByTagName("defs");
            if (existingDefs.Length > 0)
            {
                defs = (SVGDefsElement)existingDefs[0];
            }
            else
            {
                defs = (SVGDefsElement)document.CreateElementNS("http://www.w3.org/2000/svg", "defs");
                svgRoot.AppendChild(defs);
            }

            // Create a <filter> element with an id
            SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS("http://www.w3.org/2000/svg", "filter");
            filter.Id = "myFilter";
            filter.SetAttribute("x", "0");
            filter.SetAttribute("y", "0");
            filter.SetAttribute("width", "200%");
            filter.SetAttribute("height", "200%");

            // <feColorMatrix type="saturate" values="2"/>
            var feColorMatrix = document.CreateElementNS("http://www.w3.org/2000/svg", "feColorMatrix");
            feColorMatrix.SetAttribute("type", "saturate");
            feColorMatrix.SetAttribute("values", "2");

            // <feComponentTransfer> with nested <feFuncA type="linear" slope="0.5" intercept="0"/>
            var feComponentTransfer = document.CreateElementNS("http://www.w3.org/2000/svg", "feComponentTransfer");
            var feFuncA = document.CreateElementNS("http://www.w3.org/2000/svg", "feFuncA");
            feFuncA.SetAttribute("type", "linear");
            feFuncA.SetAttribute("slope", "0.5");
            feFuncA.SetAttribute("intercept", "0");
            feComponentTransfer.AppendChild(feFuncA);

            // Assemble the filter
            filter.AppendChild(feColorMatrix);
            filter.AppendChild(feComponentTransfer);
            defs.AppendChild(filter);

            // Create a visible shape (a rectangle) and apply the filter
            var rect = (SVGRectElement)document.CreateElementNS("http://www.w3.org/2000/svg", "rect");
            rect.X.BaseVal.Value = 20;
            rect.Y.BaseVal.Value = 20;
            rect.Width.BaseVal.Value = 200;
            rect.Height.BaseVal.Value = 100;
            rect.SetAttribute("fill", "green");
            rect.SetAttribute("filter", "url(#myFilter)");
            svgRoot.AppendChild(rect);

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
