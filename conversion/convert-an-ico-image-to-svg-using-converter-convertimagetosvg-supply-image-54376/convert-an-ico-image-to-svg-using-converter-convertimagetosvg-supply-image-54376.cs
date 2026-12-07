// Task: Convert an ICO image to SVG using Converter.ConvertImageToSVG; supply ImageVectorizerConfiguration
//       and a local SVG output path.

using System;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Input ICO image (present in the working directory)
        string imageFile = "image.ico";

        // Desired SVG output file
        string outputFile = "image.svg";

        // Create a default vectorizer configuration.
        // Additional options (e.g., ColorsLimit, LineWidth) can be set here if needed.
        ImageVectorizerConfiguration configuration = new ImageVectorizerConfiguration();

        // Convert the raster ICO image directly to SVG.
        Converter.ConvertImageToSVG(configuration, imageFile, outputFile);

        // Inform the user about the result.
        Console.WriteLine($"Saved {outputFile}");
    }
}
