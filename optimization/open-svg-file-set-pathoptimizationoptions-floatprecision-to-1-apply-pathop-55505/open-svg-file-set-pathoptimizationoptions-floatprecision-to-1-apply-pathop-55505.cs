// Task: Open SVG file, set PathOptimizationOptions.FloatPrecision to 1, apply
//       PathOptimizationOptions.ApplyTransforms, run Optimize(), and save the result; configure
//       SVGOptimizationOptions and its PathOptimizationOptions, call SVGOptimizer.Optimize(document,
//       options), and save SVGDocument to a local SVG file.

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
            // Create optimization options and configure path options
            var options = new SVGOptimizationOptions
            {
                PathOptimizationOptions = new SVGPathOptimizationOptions()
            };
            options.PathOptimizationOptions.FloatPrecision = 1;
            options.PathOptimizationOptions.ApplyTransforms = true;

            // Optimize the document with the specified options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
