// Task: Load an SVG file, optimize its markup by removing unnecessary data, and save the optimized version
//       as SVGZ; use documented SVGOptimizer options for cleanup and SVGDocument.Save with
//       SVGSaveFormat.SVGZ for compression.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputFile = "input.svg";
        // Output optimized SVGZ file
        const string outputFile = "optimized.svgz";

        // Load the SVG document
        using (var document = new SVGDocument(inputFile))
        {
            // Create optimization options and configure a sample setting
            var options = new SVGOptimizationOptions();
            // Example: set float precision for path data (optional but demonstrates option usage)
            options.PathOptimizationOptions.FloatPrecision = 2;

            // Optimize the document with the specified options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized document as compressed SVGZ
            document.Save(outputFile, SVGSaveFormat.SVGZ);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
