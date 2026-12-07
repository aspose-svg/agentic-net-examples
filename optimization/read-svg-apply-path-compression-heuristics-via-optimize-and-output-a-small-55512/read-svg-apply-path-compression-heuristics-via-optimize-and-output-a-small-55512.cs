// Task: Read SVG, apply path compression heuristics via Optimize(), and output a smaller SVG file; configure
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
            // Create optimization options (all defaults are true)
            var options = new SVGOptimizationOptions();

            // Configure path‑specific optimization options as required
            var pathOptions = new SVGPathOptimizationOptions
            {
                FloatPrecision = 3,          // round numeric values to 3 decimals
                ApplyTransforms = false,     // do not apply transforms to path data
                ArcBuildingThreshold = 0.1f, // example threshold value
                ArcBuildingTolerance = 0.1f, // example tolerance value
                RemoveSpaceAfterFlags = true // remove unnecessary spaces after flags
            };
            options.PathOptimizationOptions = pathOptions;

            // Optimize the document using the configured options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
