// Task: Load an SVG document, edit markup to remove comments, then save the cleaned SVG as SVGZ; use
//       documented SVGOptimizer options for cleanup and SVGDocument.Save with SVGSaveFormat.SVGZ for
//       compression.

using System;
using System.IO;
using System.Text.RegularExpressions;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.svg";

        // Create a simple SVG with a comment if it does not already exist.
        if (!File.Exists(sourcePath))
        {
            string svgContent = @"<?xml version=""1.0""?>
<svg xmlns=""http://www.w3.org/2000/svg"" width=""100"" height=""100"">
    <!-- Sample comment that should be removed -->
    <rect id=""rect1"" x=""10"" y=""10"" width=""80"" height=""80"" fill=""red""/>
</svg>";
            File.WriteAllText(sourcePath, svgContent);
        }

        // Load the SVG markup, strip comment nodes, and create a new document.
        string originalMarkup = File.ReadAllText(sourcePath);
        string cleanedMarkup = Regex.Replace(originalMarkup, @"<!--.*?-->", string.Empty,
                                            RegexOptions.Singleline);

        using (var document = new SVGDocument(cleanedMarkup, "."))
        {
            // Optimize the document (default options are sufficient for this task).
            var options = new SVGOptimizationOptions();
            SVGOptimizer.Optimize(document, options);

            // Save the optimized document as a compressed SVGZ file.
            const string outputPath = "cleaned.svgz";
            document.Save(outputPath, SVGSaveFormat.SVGZ);
        }

        Console.WriteLine("Saved cleaned.svgz");
    }
}
