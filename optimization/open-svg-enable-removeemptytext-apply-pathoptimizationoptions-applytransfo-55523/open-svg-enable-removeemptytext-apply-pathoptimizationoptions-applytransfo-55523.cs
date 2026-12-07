// Task: Open SVG, enable RemoveEmptyText, apply PathOptimizationOptions.ApplyTransforms, Optimize(), then
//       save the SVG with trimmed text nodes; configure SVGOptimizationOptions and its
//       PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a
//       local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        using (var document = new SVGDocument("input.svg"))
        {
            // Create optimization options
            var options = new SVGOptimizationOptions
            {
                // Enable removal of empty text elements
                RemoveEmptyText = true,
                // Configure path optimization options
                PathOptimizationOptions = new SVGPathOptimizationOptions
                {
                    // Apply transforms to path data
                    ApplyTransforms = true
                }
            };

            // Optimize the document with the configured options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG to a new file
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
