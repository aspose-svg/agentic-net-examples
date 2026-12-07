// Task: Read an SVG, apply the PathOptimizationOptions.ApplyTransforms operation to paths, then call
//       Optimize() and save the transformed SVG; configure SVGOptimizationOptions and its
//       PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument to a
//       local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Load the source SVG file (relative path)
        using (var document = new SVGDocument("input.svg"))
        {
            // Create optimization options
            var options = new SVGOptimizationOptions();

            // Enable path optimization and apply transforms to path data
            options.PathOptimizationOptions = new SVGPathOptimizationOptions
            {
                ApplyTransforms = true
            };

            // Optimize the document with the configured options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG to a new file
            document.Save("optimized.svg");
        }

        Console.WriteLine("Saved optimized.svg");
    }
}
