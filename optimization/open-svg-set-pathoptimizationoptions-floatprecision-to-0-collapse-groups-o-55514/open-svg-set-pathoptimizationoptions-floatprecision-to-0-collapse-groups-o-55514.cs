// Task: Open SVG, set PathOptimizationOptions.FloatPrecision to 0, collapse groups, Optimize(), and produce
//       a highly compressed SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call
//       SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Load the source SVG file (input.svg) from the current working directory.
        using (var document = new SVGDocument("input.svg"))
        {
            // Create optimization options.
            var options = new SVGOptimizationOptions();

            // Ensure groups are collapsed.
            options.CollapseGroups = true;

            // Configure path optimization: set float precision to 0.
            options.PathOptimizationOptions = new SVGPathOptimizationOptions
            {
                FloatPrecision = 0
            };

            // Apply the optimization with the configured options.
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG to a new file.
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
