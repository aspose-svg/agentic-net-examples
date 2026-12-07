// Task: Read SVG, enable RemoveEmptyContainers and RemoveEmptyText, apply
//       PathOptimizationOptions.ApplyTransforms, Optimize(), then write optimized SVG; configure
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
            // Configure optimization options
            var options = new SVGOptimizationOptions
            {
                // Remove empty containers and empty text elements
                RemoveEmptyContainers = true,
                RemoveEmptyText = true,
                // Configure path‑specific options
                PathOptimizationOptions = new SVGPathOptimizationOptions
                {
                    // Apply transforms to path data
                    ApplyTransforms = true
                }
            };

            // Optimize the document with the specified options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
