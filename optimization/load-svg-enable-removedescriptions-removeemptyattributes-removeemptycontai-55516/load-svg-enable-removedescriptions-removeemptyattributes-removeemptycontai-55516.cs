// Task: Load SVG, enable RemoveDescriptions, RemoveEmptyAttributes, RemoveEmptyContainers, RemoveEmptyText,
//       and CollapseGroups, then Optimize() and save fully optimized SVG; configure SVGOptimizationOptions
//       and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument
//       to a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Input SVG file (present in the working directory)
        const string inputFile = "input.svg";
        // Output file for the fully optimized SVG
        const string outputFile = "optimized.svg";

        // Load the SVG document
        using (var document = new SVGDocument(inputFile))
        {
            // Create and configure optimization options
            var options = new SVGOptimizationOptions();

            // Configure path optimization (example: set float precision)
            options.PathOptimizationOptions.FloatPrecision = 2;

            // Enable the required optimizations
            options.RemoveDescriptions = true;
            options.RemoveEmptyAttributes = true;
            options.RemoveEmptyContainers = true;
            options.RemoveEmptyText = true;
            options.CollapseGroups = true;

            // Optimize the document using the configured options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG back to a file
            document.Save(outputFile);
        }

        // Inform the user about the result
        Console.WriteLine($"Saved {outputFile}");
    }
}
