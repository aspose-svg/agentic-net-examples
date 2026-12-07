// Task: Open SVG, configure both Path Optimization Options and SVG Optimization Options, run Optimize(), and
//       save the result; configure SVGOptimizationOptions and its PathOptimizationOptions, call
//       SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file; set
//       PathOptimizationOptions.FloatPrecision to 3.

using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        const string inputFile = "input.svg";

        // Load the SVG document, configure optimization options, run optimization, and save the result
        using (var document = new SVGDocument(inputFile))
        {
            var options = new SVGOptimizationOptions
            {
                // Keep groups separate (do not collapse them)
                CollapseGroups = false,
                // Configure path‑specific optimization
                PathOptimizationOptions = new SVGPathOptimizationOptions
                {
                    FloatPrecision = 3
                    // Other path options retain their defaults
                }
            };

            // Apply the configured optimization
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG
            const string outputFile = "optimized_custom.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
