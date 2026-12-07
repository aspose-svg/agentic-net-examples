// Task: Load a local SVG document and save a GZIP-compressed SVGZ file using SVGDocument.Save and
//       SVGSaveFormat.SVGZ.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (present in the working directory)
        string inputPath = "input.svg";

        // Path for the compressed SVGZ output
        string outputPath = "output.svgz";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Save the document as a GZIP‑compressed SVGZ file
            document.Save(outputPath, SVGSaveFormat.SVGZ);
        }

        // Inform the user about the generated file
        Console.WriteLine($"Saved {outputPath}");
    }
}
