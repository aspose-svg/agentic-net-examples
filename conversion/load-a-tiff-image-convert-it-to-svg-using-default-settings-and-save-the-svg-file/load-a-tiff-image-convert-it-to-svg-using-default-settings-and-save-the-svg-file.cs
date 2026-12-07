// Task: Load a TIFF image, convert it to SVG using default settings, and save the SVG file.

using System;
using Aspose.Svg.Converters;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Path to the source TIFF image (relative to the working directory)
        const string inputPath = "image.tiff";

        // Desired output SVG file name
        const string outputPath = "output.svg";

        // Create a default vectorizer configuration
        var config = new ImageVectorizerConfiguration();

        // Convert the TIFF image to SVG using default settings
        Converter.ConvertImageToSVG(config, inputPath, outputPath);

        // Inform the user about the generated file
        Console.WriteLine($"Saved {outputPath}");
    }
}
