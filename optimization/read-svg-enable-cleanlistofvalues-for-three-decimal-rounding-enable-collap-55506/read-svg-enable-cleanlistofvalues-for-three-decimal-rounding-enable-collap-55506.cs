// Task: Read SVG, enable CleanListOfValues for three‑decimal rounding, enable CollapseGroups, Optimize(),
//       then write optimized SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call
//       SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the working directory)
        const string inputPath = "input.svg";
        // Path for the optimized SVG output
        const string outputPath = "optimized.svg";

        // Load the SVG document
        using (var document = new SVGDocument(inputPath))
        {
            // Create and configure optimization options
            var options = new SVGOptimizationOptions
            {
                // Round numeric list values to three decimal places
                CleanListOfValues = true,
                // Collapse unnecessary groups
                CollapseGroups = true
            };

            // Configure path‑specific options (example: set float precision)
            if (options.PathOptimizationOptions == null)
                options.PathOptimizationOptions = new SVGPathOptimizationOptions();

            options.PathOptimizationOptions.FloatPrecision = 2;

            // Optimize the document with the specified options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
