// Task: Read SVG, enable CleanListOfValues for three‑decimal rounding, enable RemoveEmptyContainers,
//       Optimize(), and output refined SVG; configure SVGOptimizationOptions and its
//       PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a
//       local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputPath = "input.svg";
        // Output SVG file
        const string outputPath = "optimized.svg";

        // Load the SVG document
        using (var document = new SVGDocument(inputPath))
        {
            // Create optimization options
            var options = new SVGOptimizationOptions
            {
                // Round numeric list values to three decimal places
                CleanListOfValues = true,
                // Remove empty container elements
                RemoveEmptyContainers = true
            };

            // Configure path‑specific optimization (example: set float precision)
            options.PathOptimizationOptions = new SVGPathOptimizationOptions
            {
                FloatPrecision = 3
            };

            // Optimize the document with the configured options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
