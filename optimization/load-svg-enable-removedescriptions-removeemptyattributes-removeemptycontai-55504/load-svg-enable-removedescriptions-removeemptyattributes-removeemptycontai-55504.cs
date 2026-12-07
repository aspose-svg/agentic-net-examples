// Task: Load SVG, enable RemoveDescriptions, RemoveEmptyAttributes, RemoveEmptyContainers, and
//       RemoveEmptyText, then Optimize() and save minimal SVG; configure SVGOptimizationOptions and its
//       PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a
//       local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Load the SVG document from the working directory
        using (var document = new SVGDocument("input.svg"))
        {
            // Create optimization options and enable the required removals
            var options = new SVGOptimizationOptions
            {
                RemoveDescriptions = true,
                RemoveEmptyAttributes = true,
                RemoveEmptyContainers = true,
                RemoveEmptyText = true
            };

            // Configure path‑specific optimization (example: set float precision)
            if (options.PathOptimizationOptions != null)
            {
                options.PathOptimizationOptions.FloatPrecision = 2;
            }

            // Optimize the SVG document using the configured options
            SVGOptimizer.Optimize(document, options);

            // Save the minimized SVG to a local file
            const string outputFile = "optimized.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
