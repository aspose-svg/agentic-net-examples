// Task: Load SVG, enable CleanListOfValues, enable RemoveEmptyAttributes, Optimize(), and store the SVG with
//       rounded attribute values; configure SVGOptimizationOptions and its PathOptimizationOptions, call
//       SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        string inputPath = "input.svg";
        using (var document = new SVGDocument(inputPath))
        {
            // Configure optimization options
            var options = new SVGOptimizationOptions
            {
                // Enable rounding of numeric list values
                CleanListOfValues = true,
                // Remove attributes that have empty values
                RemoveEmptyAttributes = true,
                // Configure path‑specific options (e.g., set float precision)
                PathOptimizationOptions = new SVGPathOptimizationOptions()
            };
            options.PathOptimizationOptions.FloatPrecision = 2;

            // Optimize the document with the specified options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG back to a file
            string outputPath = "optimized.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
