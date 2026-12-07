// Task: Read SVG, apply PathOptimizationOptions.ApplyTransforms, then enable CleanListOfValues, Optimize(),
//       and output the refined SVG file; configure SVGOptimizationOptions and its PathOptimizationOptions,
//       call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Input and output file names (relative to the working directory)
        const string inputFile = "input.svg";
        const string outputFile = "optimized.svg";

        // Load the SVG document
        using (var document = new SVGDocument(inputFile))
        {
            // Create optimization options
            var options = new SVGOptimizationOptions();

            // Ensure path optimization options are instantiated
            options.PathOptimizationOptions = new SVGPathOptimizationOptions();

            // Apply transforms to path segments
            options.PathOptimizationOptions.ApplyTransforms = true;

            // Enable cleaning of numeric value lists (rounding to 3 decimals)
            options.CleanListOfValues = true;

            // Optimize the document with the configured options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
