// Task: Read SVG, enable CollapseGroups, remove unused elements, call Optimize(), and save the compacted
//       SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call
//       SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Input SVG file (present in the working directory)
        string inputPath = "input.svg";
        // Output file for the optimized SVG
        string outputPath = "optimized.svg";

        // Load the SVG document
        using (var document = new SVGDocument(inputPath))
        {
            // Create and configure optimization options
            var options = new SVGOptimizationOptions
            {
                // Ensure groups are collapsed
                CollapseGroups = true,
                // Remove unused definitions and hidden elements (defaults are true, set explicitly)
                RemoveUnusedDefs = true,
                RemoveHiddenElements = true
            };

            // Configure path‑specific optimization (e.g., set float precision)
            options.PathOptimizationOptions = new SVGPathOptimizationOptions
            {
                FloatPrecision = 2
            };

            // Optimize the document with the specified options
            SVGOptimizer.Optimize(document, options);

            // Save the compacted SVG
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
