// Task: Open SVG, set PathOptimizationOptions.FloatPrecision to 3, enable path compression heuristics, run
//       Optimize(), and write the optimized file; configure SVGOptimizationOptions and its
//       PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a
//       local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Load the SVG document from the input file.
        using (var document = new SVGDocument("input.svg"))
        {
            // Create optimization options with default settings.
            var options = new SVGOptimizationOptions();

            // Enable path optimization and set float precision to 3.
            options.PathOptimizationOptions = new SVGPathOptimizationOptions();
            options.PathOptimizationOptions.FloatPrecision = 3;

            // Optimize the document using the configured options.
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG to a new file.
            document.Save("optimized.svg");
        }

        // Inform the user about the output.
        Console.WriteLine("Saved optimized.svg");
    }
}
