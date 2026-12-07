// Task: Load an SVG document, edit markup to remove unused definitions, then save the streamlined SVG as
//       SVGZ; use documented SVGOptimizer options for cleanup and SVGDocument.Save with SVGSaveFormat.SVGZ
//       for compression.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Input SVG file (present in the working directory)
        const string inputFile = "input.svg";
        // Output compressed SVGZ file
        const string outputFile = "output.svgz";

        // Load the SVG document
        using (var document = new SVGDocument(inputFile))
        {
            // Configure optimizer to remove unused definitions (and other defaults)
            var options = new SVGOptimizationOptions
            {
                RemoveUnusedDefs = true
            };

            // Optimize the document with the specified options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized document as compressed SVGZ
            document.Save(outputFile, SVGSaveFormat.SVGZ);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
