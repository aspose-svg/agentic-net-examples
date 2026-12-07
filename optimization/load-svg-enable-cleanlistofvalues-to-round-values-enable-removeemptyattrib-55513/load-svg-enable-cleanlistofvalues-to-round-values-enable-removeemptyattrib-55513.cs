// Task: Load SVG, enable CleanListOfValues to round values, enable RemoveEmptyAttributes, Optimize(), and
//       save cleaned SVG; configure SVGOptimizationOptions and its PathOptimizationOptions, call
//       SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        using (var document = new SVGDocument("input.svg"))
        {
            // Create optimization options and configure them
            var options = new SVGOptimizationOptions
            {
                // Round numeric list values to 3 decimal places
                CleanListOfValues = true,
                // Remove attributes that have empty values
                RemoveEmptyAttributes = true,
                // Configure path-specific options (e.g., set float precision)
                PathOptimizationOptions = new SVGPathOptimizationOptions
                {
                    FloatPrecision = 2
                }
            };

            // Optimize the document using the configured options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG to a new file
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine("Saved output.svg");
        }
    }
}
