// Task: Iterate over local SVGZ files, load each compressed document directly with SVGDocument, render to
//       PDF, and save each result in its own output subfolder.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Get all SVGZ files in the current working directory
        string[] svgzFiles = Directory.GetFiles(Directory.GetCurrentDirectory(), "*.svgz");

        foreach (string svgzPath in svgzFiles)
        {
            // Derive a folder name from the SVGZ file name (without extension)
            string baseName = Path.GetFileNameWithoutExtension(svgzPath);
            string outputFolder = baseName;
            Directory.CreateDirectory(outputFolder);

            // PDF file will be placed inside the dedicated folder
            string outputPdfPath = Path.Combine(outputFolder, baseName + ".pdf");

            // Load the compressed SVGZ document directly
            using (SVGDocument document = new SVGDocument(svgzPath))
            {
                // Prepare PDF save options (default settings)
                var pdfOptions = new PdfSaveOptions();

                // Convert and save to PDF
                Converter.ConvertSVG(document, pdfOptions, outputPdfPath);
            }

            Console.WriteLine($"Saved {outputPdfPath}");
        }
    }
}
