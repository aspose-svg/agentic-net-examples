// Task: Load an SVG file, set PathOptimizationOptions.FloatPrecision to 2, enable CollapseGroups, call
//       Optimize(), and save the result; configure SVGOptimizationOptions and its PathOptimizationOptions,
//       call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        const string inputFile = "input.svg";
        const string outputFile = "optimized_custom.svg";

        using (var document = new SVGDocument(inputFile))
        {
            var options = new SVGOptimizationOptions
            {
                CollapseGroups = true
            };
            options.PathOptimizationOptions.FloatPrecision = 2;

            SVGOptimizer.Optimize(document, options);
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
