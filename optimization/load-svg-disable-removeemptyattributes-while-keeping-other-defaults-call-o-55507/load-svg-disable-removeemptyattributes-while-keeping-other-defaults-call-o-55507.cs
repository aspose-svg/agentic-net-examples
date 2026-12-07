// Task: Load SVG, disable RemoveEmptyAttributes while keeping other defaults, call Optimize(), and store the
//       partially optimized SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call
//       SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Load the SVG document from the local file
        using (var document = new SVGDocument("input.svg"))
        {
            // Configure optimization options:
            // - Disable removal of empty attributes
            // - Configure path optimization (float precision set to 3, other path options remain default)
            var options = new SVGOptimizationOptions
            {
                RemoveEmptyAttributes = false,
                PathOptimizationOptions = new SVGPathOptimizationOptions
                {
                    FloatPrecision = 3
                }
            };

            // Apply the optimization with the configured options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG
            const string outputPath = "optimized.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
