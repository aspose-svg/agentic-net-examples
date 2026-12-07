// Task: Open an SVG file, activate RemoveEmptyContainers and RemoveEmptyText, execute Optimize(), and store
//       the resulting SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call
//       SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the working directory)
        const string inputFile = "input.svg";
        // Path for the optimized output SVG
        const string outputFile = "optimized.svg";

        // Load the SVG document from the file
        using (var document = new SVGDocument(inputFile))
        {
            // Create optimization options and enable the required features
            var options = new SVGOptimizationOptions
            {
                RemoveEmptyContainers = true,
                RemoveEmptyText = true
            };

            // Configure path optimization (example: set float precision)
            options.PathOptimizationOptions = new SVGPathOptimizationOptions
            {
                FloatPrecision = 2
            };

            // Optimize the document using the configured options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG to the output file
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
