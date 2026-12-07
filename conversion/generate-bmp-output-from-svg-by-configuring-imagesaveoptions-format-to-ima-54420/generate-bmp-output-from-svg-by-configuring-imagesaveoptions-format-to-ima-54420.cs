// Task: Generate BMP output from SVG by configuring ImageSaveOptions.Format to ImageFormat.Bmp and using
//       Converter.ConvertSVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string sourcePath = "input.svg";

        // Desired BMP output file
        const string outputPath = "output.bmp";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(sourcePath))
        {
            // Create save options and set the image format to BMP
            ImageSaveOptions options = new ImageSaveOptions();
            options.Format = ImageFormat.Bmp;

            // Convert the SVG to BMP using the Converter API
            Converter.ConvertSVG(document, options, outputPath);
        }

        // Inform the user about the generated file
        Console.WriteLine($"Saved {outputPath}");
    }
}
