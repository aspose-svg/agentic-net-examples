// Task: Load a .svgz file with SVGDocument and save it as .svg using SVGSaveFormat.SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Input SVGZ file (compressed SVG) located in the working directory
        string inputPath = "input.svgz";
        // Output uncompressed SVG file
        string outputPath = "output.svg";

        // Load the compressed SVGZ document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Save the document as a regular SVG file
            document.Save(outputPath, SVGSaveFormat.SVG);
        }

        // Inform the user about the generated file
        Console.WriteLine("Saved output.svg");
    }
}
