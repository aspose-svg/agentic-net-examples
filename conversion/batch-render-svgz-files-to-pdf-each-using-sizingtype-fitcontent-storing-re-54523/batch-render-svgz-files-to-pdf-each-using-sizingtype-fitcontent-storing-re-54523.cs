// Task: Batch render .svgz files to PDF, each using SizingType.FitContent, storing results in fitcontent
//       folder; configure the format-specific rendering options before conversion.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Directory to store the converted PDFs
        const string outputDir = "fitcontent";
        Directory.CreateDirectory(outputDir);

        // Find all .svgz files in the current working directory
        string[] svgzFiles = Directory.GetFiles(Directory.GetCurrentDirectory(), "*.svgz");

        foreach (string svgzPath in svgzFiles)
        {
            // Load the SVGZ document
            using (SVGDocument document = new SVGDocument(svgzPath))
            {
                // Configure PDF save options with FitContent sizing
                var pdfOptions = new PdfSaveOptions();
                pdfOptions.PageSetup.Sizing = SizingType.FitContent;

                // Build output PDF path (same name, .pdf extension, inside fitcontent folder)
                string outputFileName = Path.GetFileNameWithoutExtension(svgzPath) + ".pdf";
                string outputPath = Path.Combine(outputDir, outputFileName);

                // Convert SVGZ to PDF using the configured options
                Converter.ConvertSVG(document, pdfOptions, outputPath);

                Console.WriteLine($"Saved {outputPath}");
            }
        }
    }
}
