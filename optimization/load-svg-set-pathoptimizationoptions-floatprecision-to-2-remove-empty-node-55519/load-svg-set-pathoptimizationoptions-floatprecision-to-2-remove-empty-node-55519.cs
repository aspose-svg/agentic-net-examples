// Task: Load SVG, set PathOptimizationOptions.FloatPrecision to 2, remove empty nodes, Optimize(), then
//       write the compact SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call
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
        const string outputFile = "optimized.svg";

        // Load the SVG document
        using (var document = new SVGDocument(inputFile))
        {
            // Create optimization options
            var options = new SVGOptimizationOptions();

            // Ensure path optimization options are created
            options.PathOptimizationOptions = new SVGPathOptimizationOptions
            {
                // Set float precision to 2 decimal places
                FloatPrecision = 2
            };

            // Remove empty nodes (these flags are true by default, set explicitly for clarity)
            options.RemoveEmptyContainers = true;
            options.RemoveEmptyAttributes = true;
            options.RemoveEmptyText = true;

            // Optimize the document with the configured options
            SVGOptimizer.Optimize(document, options);

            // Save the compact, optimized SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
