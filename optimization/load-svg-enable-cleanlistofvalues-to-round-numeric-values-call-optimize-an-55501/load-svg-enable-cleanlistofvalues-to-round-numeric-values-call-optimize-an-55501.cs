// Task: Load SVG, enable CleanListOfValues to round numeric values, call Optimize(), and output the cleaned
//       SVG file; configure SVGOptimizationOptions and its PathOptimizationOptions, call
//       SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputFile = "input.svg";
        // Output SVG file
        const string outputFile = "output.svg";

        // Load the SVG document
        using (var document = new SVGDocument(inputFile))
        {
            // Create optimization options
            var options = new SVGOptimizationOptions();

            // Enable rounding of list values (true by default, set explicitly)
            options.CleanListOfValues = true;

            // Configure path optimization options
            options.PathOptimizationOptions = new SVGPathOptimizationOptions
            {
                // Round numeric values to 3 decimal places
                FloatPrecision = 3,
                // Do not apply transforms to path segments
                ApplyTransforms = false
                // Other path options remain at their defaults
            };

            // Optimize the document with the configured options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
