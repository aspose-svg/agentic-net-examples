// Task: Load an SVG file, edit markup to collapse whitespace, optimize the document, and save the result as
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
        // Load the SVG file from the current working directory
        using (var document = new SVGDocument("input.svg"))
        {
            // Configure optimization options: collapse whitespace (remove indents and line breaks)
            var options = new SVGOptimizationOptions
            {
                RemoveIndentsAndLineBreaks = true
            };

            // Optimize the document with the specified options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized document as compressed SVGZ
            string outputPath = "output.svgz";
            document.Save(outputPath, SVGSaveFormat.SVGZ);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
