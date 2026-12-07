// Task: Read SVG, enable RemoveDescriptions, enable CleanListOfValues, Optimize(), and store the
//       metadata‑reduced final SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call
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
        // Output SVG file with reduced metadata
        const string outputFile = "optimized.svg";

        // Load the SVG document
        using (var document = new SVGDocument(inputFile))
        {
            // Create optimization options
            var options = new SVGOptimizationOptions
            {
                // Enable removal of <desc> elements
                RemoveDescriptions = true,
                // Enable rounding of list values
                CleanListOfValues = true,
                // Configure path optimization (example: set float precision)
                PathOptimizationOptions = new SVGPathOptimizationOptions()
            };
            options.PathOptimizationOptions.FloatPrecision = 2;

            // Optimize the document with the specified options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
