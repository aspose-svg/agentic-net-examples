// Task: Vectorize a BMP raster image to SVG using Converter.ConvertImageToSVG and save the result.

using System;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Input BMP raster image (must exist in the working directory)
        const string inputFile = "image.bmp";

        // Output SVG file path
        const string outputFile = "output.svg";

        // Create a default vectorizer configuration (custom settings can be applied here)
        var config = new ImageVectorizerConfiguration();

        // Convert the BMP image directly to SVG using the Converter facade
        Converter.ConvertImageToSVG(config, inputFile, outputFile);

        // Inform the user about the generated file
        Console.WriteLine($"Saved {outputFile}");
    }
}
