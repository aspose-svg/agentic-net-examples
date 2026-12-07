// Task: Load SVG, disable CollapseGroups while keeping other defaults, call Optimize(), and produce an SVG
//       without group merging; configure SVGOptimizationOptions and its PathOptimizationOptions, call
//       SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.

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
            // Create optimization options with defaults
            var options = new SVGOptimizationOptions();

            // Disable group collapsing while keeping all other defaults unchanged
            options.CollapseGroups = false;

            // Optimize the document using the configured options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG to a new file
            document.Save("optimized.svg");
        }

        Console.WriteLine("Saved optimized.svg");
    }
}
