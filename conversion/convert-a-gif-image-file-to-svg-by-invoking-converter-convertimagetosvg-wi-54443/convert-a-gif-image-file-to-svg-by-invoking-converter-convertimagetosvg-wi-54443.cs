// Task: Convert a GIF image file to SVG by invoking Converter.ConvertImageToSVG with file arguments; supply
//       ImageVectorizerConfiguration and a local output file path.

using System;
using Aspose.Svg.Converters;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Path to the source GIF image (relative to the working directory)
        string imageFile = "image.gif";

        // Path where the resulting SVG will be saved
        string outputFile = "output.svg";

        // Create a vectorization configuration.
        // Default values are fine; optional settings are shown as an example.
        ImageVectorizerConfiguration configuration = new ImageVectorizerConfiguration
        {
            ColorsLimit = 16,   // limit the number of colors in the SVG
            LineWidth = 1       // width of traced lines
        };

        // Convert the raster GIF image to SVG using the static Converter method.
        Converter.ConvertImageToSVG(configuration, imageFile, outputFile);

        // Inform the user about the produced file.
        Console.WriteLine($"Saved {outputFile}");
    }
}
