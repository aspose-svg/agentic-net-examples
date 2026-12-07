// Task: Open SVG, enable CollapseGroups and RemoveEmptyText, run Optimize(), then save the streamlined SVG
//       document; configure SVGOptimizationOptions and its PathOptimizationOptions, call
//       SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Input SVG file (present in the working directory)
        const string inputFile = "input.svg";
        // Output SVG file after optimization
        const string outputFile = "optimized.svg";

        // Load the SVG document
        using (var document = new SVGDocument(inputFile))
        {
            // Create and configure optimization options
            var options = new SVGOptimizationOptions
            {
                // Enable collapsing of redundant groups
                CollapseGroups = true,
                // Remove empty <text> elements
                RemoveEmptyText = true,
                // Configure path‑specific options (e.g., float precision)
                PathOptimizationOptions = new SVGPathOptimizationOptions
                {
                    FloatPrecision = 2
                }
            };

            // Optimize the document with the specified options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
