// Task: Convert SVG to JPG using Converter.ConvertSVG with ImageSaveOptions initialized with
//       ImageFormat.Jpeg and save the JPEG output.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Source SVG file (must exist in the working directory)
        const string inputPath = "input.svg";

        // Destination JPEG file
        const string outputPath = "output.jpg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Set up image save options for JPEG format
            ImageSaveOptions saveOptions = new ImageSaveOptions(ImageFormat.Jpeg);

            // Perform the conversion and save the JPEG file
            Converter.ConvertSVG(document, saveOptions, outputPath);
        }

        // Inform the user about the generated file
        Console.WriteLine($"Saved {outputPath}");
    }
}
