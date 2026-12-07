// Task: Load an SVG document, enable RemoveDescriptions and RemoveEmptyAttributes, run Optimize(), then
//       write the optimized SVG to disk; configure SVGOptimizationOptions and its PathOptimizationOptions,
//       call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        string inputPath = "input.svg";
        // Output file for the optimized SVG
        string outputPath = "optimized.svg";

        // Load the SVG document
        using (var document = new SVGDocument(inputPath))
        {
            // Create optimization options
            var options = new SVGOptimizationOptions
            {
                // Explicitly enable the required options
                RemoveDescriptions = true,
                RemoveEmptyAttributes = true
            };

            // Configure path optimization (example: set float precision)
            options.PathOptimizationOptions = new SVGPathOptimizationOptions
            {
                FloatPrecision = 2
            };

            // Optimize the document with the configured options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG back to disk
            document.Save(outputPath);
        }

        Console.WriteLine("Saved optimized.svg");
    }
}
