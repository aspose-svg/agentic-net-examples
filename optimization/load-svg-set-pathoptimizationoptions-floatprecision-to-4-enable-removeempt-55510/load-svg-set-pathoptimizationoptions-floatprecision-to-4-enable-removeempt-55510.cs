// Task: Load SVG, set PathOptimizationOptions.FloatPrecision to 4, enable RemoveEmptyContainers, Optimize(),
//       and write the high‑precision SVG; configure SVGOptimizationOptions and its PathOptimizationOptions,
//       call SVGOptimizer.Optimize(document, options), and save SVGDocument to a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Input SVG file (present in the working directory)
        const string inputFile = "input.svg";
        // Output SVG file
        const string outputFile = "output.svg";

        // Load the SVG document
        using (var document = new SVGDocument(inputFile))
        {
            // Create optimization options
            var options = new SVGOptimizationOptions
            {
                // Enable removal of empty container elements
                RemoveEmptyContainers = true,
                // Configure path‑specific options
                PathOptimizationOptions = new SVGPathOptimizationOptions
                {
                    // Set float precision to 4 fractional digits
                    FloatPrecision = 4
                }
            };

            // Optimize the document with the specified options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG (high‑precision) to a file
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
