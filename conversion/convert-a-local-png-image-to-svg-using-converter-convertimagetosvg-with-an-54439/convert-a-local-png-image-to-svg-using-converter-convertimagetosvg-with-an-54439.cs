// Task: Convert a local PNG image to SVG using Converter.ConvertImageToSVG with an
//       ImageVectorizerConfiguration and an output file path.

using System;
using Aspose.Svg.Converters;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Path to the source PNG image (present in the working directory)
        string imageFile = "image.png";

        // Desired output SVG file path
        string outputFile = "output.svg";

        // Create a default vectorizer configuration
        ImageVectorizerConfiguration configuration = new ImageVectorizerConfiguration();

        // Convert the raster image to SVG using the static Converter method
        Converter.ConvertImageToSVG(configuration, imageFile, outputFile);

        // Inform the user about the generated file
        Console.WriteLine($"Saved {outputFile}");
    }
}
