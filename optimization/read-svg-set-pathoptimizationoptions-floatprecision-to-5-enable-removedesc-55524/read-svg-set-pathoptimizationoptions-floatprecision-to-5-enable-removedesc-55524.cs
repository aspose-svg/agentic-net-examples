// Task: Read SVG, set PathOptimizationOptions.FloatPrecision to 5, enable RemoveDescriptions,
//       RemoveEmptyAttributes, RemoveEmptyContainers, RemoveEmptyText, Optimize(), and write highly
//       optimized SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call
//       SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Input and output file names (relative to the working directory)
        const string inputPath = "input.svg";
        const string outputPath = "optimized.svg";

        // Load the SVG document from the input file
        using (var document = new SVGDocument(inputPath))
        {
            // Create optimization options and configure them
            var options = new SVGOptimizationOptions
            {
                // Enable removal of various unused or empty elements/attributes
                RemoveDescriptions = true,
                RemoveEmptyAttributes = true,
                RemoveEmptyContainers = true,
                RemoveEmptyText = true
            };

            // Configure path optimization with a float precision of 5
            options.PathOptimizationOptions = new SVGPathOptimizationOptions
            {
                FloatPrecision = 5
            };

            // Optimize the document using the configured options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG to the output file
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
