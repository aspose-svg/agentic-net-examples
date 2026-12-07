// Task: Iterate over a folder of .svgz files, render each directly to PDF, saving to a PDF subfolder.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // Input folder – current working directory
        string inputDir = Directory.GetCurrentDirectory();

        // Output subfolder for PDFs
        string outputDir = Path.Combine(inputDir, "pdf");
        Directory.CreateDirectory(outputDir);

        // Process each .svgz file
        foreach (string svgzPath in Directory.GetFiles(inputDir, "*.svgz"))
        {
            // Build output PDF file name
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(svgzPath);
            string pdfPath = Path.Combine(outputDir, fileNameWithoutExt + ".pdf");

            // Load the compressed SVGZ, render to PDF and save
            using (SVGDocument document = new SVGDocument(svgzPath))
            using (SvgRenderer renderer = new SvgRenderer())
            using (PdfDevice device = new PdfDevice(pdfPath))
            {
                renderer.Render(device, document);
            }

            Console.WriteLine($"Saved {pdfPath}");
        }
    }
}
