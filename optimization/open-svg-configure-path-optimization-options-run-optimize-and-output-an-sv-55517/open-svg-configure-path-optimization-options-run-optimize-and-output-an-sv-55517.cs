// Task: Open SVG, configure Path Optimization Options, run Optimize(), and output an SVG with simplified
//       paths; configure SVGOptimizationOptions and its PathOptimizationOptions, call
//       SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file; set
//       PathOptimizationOptions.FloatPrecision to 3.

using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Load the SVG document from the input file (relative path)
        using (var document = new SVGDocument("input.svg"))
        {
            // Create optimization options
            var options = new SVGOptimizationOptions();

            // Configure path optimization: set float precision to 3
            options.PathOptimizationOptions.FloatPrecision = 3;

            // Optimize the document with the specified options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG to a new file (relative path)
            document.Save("optimized.svg");

            // Inform the user
            Console.WriteLine("Saved optimized.svg");
        }
    }
}
