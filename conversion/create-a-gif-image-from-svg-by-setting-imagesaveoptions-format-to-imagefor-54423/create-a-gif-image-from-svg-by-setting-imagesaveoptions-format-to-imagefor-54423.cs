// Task: Create a GIF image from SVG by setting ImageSaveOptions.Format to ImageFormat.Gif and invoking
//       Converter.ConvertSVG; save the resulting artifact to a local file.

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
        const string sourcePath = "input.svg";

        // Destination GIF file
        const string outputPath = "output.gif";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(sourcePath))
        {
            // Create save options and set the image format to GIF
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);
            // Alternatively: options.Format = ImageFormat.Gif;

            // Convert the SVG to a GIF image
            Converter.ConvertSVG(document, options, outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
