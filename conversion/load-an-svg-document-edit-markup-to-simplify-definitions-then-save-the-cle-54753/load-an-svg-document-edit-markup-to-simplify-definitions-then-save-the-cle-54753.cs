// Task: Load an SVG document, edit markup to simplify definitions, then save the cleaned file as SVGZ; use
//       documented SVGOptimizer options for cleanup and SVGDocument.Save with SVGSaveFormat.SVGZ for
//       compression.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputFile = "input.svg";
        // Output compressed SVGZ file
        const string outputFile = "cleaned.svgz";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Configure optimization options to simplify definitions and clean up markup
            var options = new SVGOptimizationOptions
            {
                // Collapse unnecessary groups
                CollapseGroups = true,
                // Remove definitions that are not used anywhere in the document
                RemoveUnusedDefs = true,
                // Remove empty containers (e.g., empty <g> elements)
                RemoveEmptyContainers = true,
                // Remove unused namespaces
                RemoveUnusedNamespaces = true
            };

            // Apply the optimization to the document
            SVGOptimizer.Optimize(document, options);

            // Save the optimized document as compressed SVGZ
            document.Save(outputFile, SVGSaveFormat.SVGZ);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
