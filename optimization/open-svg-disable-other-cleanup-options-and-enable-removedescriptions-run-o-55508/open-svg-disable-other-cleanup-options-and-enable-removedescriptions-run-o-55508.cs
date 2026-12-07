// Task: Open SVG, disable other cleanup options and enable RemoveDescriptions, run Optimize(), and save the
//       SVG with removed editor descriptions or empty description nodes; configure SVGOptimizationOptions
//       and its PathOptimizationOptions, call SVGOptimizer.Optimize(document, options), and save SVGDocument
//       to a local SVG file.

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

        // Load the SVG document from the input file
        using (var document = new SVGDocument(inputFile))
        {
            // Create optimization options
            var options = new SVGOptimizationOptions();

            // Enable removal of description elements (editors' content)
            options.RemoveDescriptions = true;

            // Disable all other cleanup options
            options.CleanListOfValues = false;
            options.CollapseGroups = false;
            options.RemoveEmptyAttributes = false;
            options.RemoveEmptyContainers = false;
            options.RemoveEmptyText = false;
            options.RemoveHiddenElements = false;
            options.RemoveIndentsAndLineBreaks = false;
            options.RemoveMetadata = false;
            options.RemoveUnusedDefs = false;
            options.RemoveUnusedNamespaces = false;
            options.RemoveUselessStrokeAndFill = false;

            // Configure path optimization (example: set float precision)
            options.PathOptimizationOptions = new SVGPathOptimizationOptions
            {
                FloatPrecision = 2
            };

            // Optimize the document with the specified options
            SVGOptimizer.Optimize(document, options);

            // Save the optimized SVG to the output file
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
