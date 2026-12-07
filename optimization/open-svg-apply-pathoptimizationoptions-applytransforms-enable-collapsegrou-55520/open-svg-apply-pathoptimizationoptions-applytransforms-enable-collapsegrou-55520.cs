// Task: Open SVG, apply PathOptimizationOptions.ApplyTransforms, enable CollapseGroups, Optimize(), and save
//       the transformed and collapsed SVG; configure SVGOptimizationOptions and its PathOptimizationOptions,
//       call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.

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
            // Create optimization options.
            var options = new SVGOptimizationOptions();

            // Apply transformations to path segments.
            options.PathOptimizationOptions.ApplyTransforms = true;

            // Collapse excess groups.
            options.CollapseGroups = true;

            // Optimize the document with the configured options.
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG to the output file.
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
