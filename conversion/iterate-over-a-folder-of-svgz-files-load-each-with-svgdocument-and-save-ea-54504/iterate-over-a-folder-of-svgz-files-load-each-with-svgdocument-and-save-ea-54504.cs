// Task: Iterate over a folder of .svgz files, load each with SVGDocument, and save each as .svg.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Get all .svgz files in the current working directory
        string[] svgzFiles = Directory.GetFiles(Directory.GetCurrentDirectory(), "*.svgz");

        foreach (string svgzFile in svgzFiles)
        {
            // Determine output .svg file name (same folder, same base name)
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(svgzFile);
            string outputPath = fileNameWithoutExt + ".svg";

            // Load the compressed SVGZ document and save it as uncompressed SVG
            using (SVGDocument document = new SVGDocument(svgzFile))
            {
                document.Save(outputPath, SVGSaveFormat.SVG);
            }

            // Inform the user about the created file
            Console.WriteLine($"Saved {Path.GetFileName(outputPath)}");
        }
    }
}
