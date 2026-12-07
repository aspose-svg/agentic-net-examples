// Task: Convert a local GIF image stream to an SVG file using Converter.ConvertImageToSVG(configuration,
//       inputStream, outputFile); save the resulting artifact to a local file.

using System;
using System.IO;
using Aspose.Svg.Converters;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input GIF image (must exist in the working directory)
        const string inputFile = "image.gif";

        // Output SVG file
        const string outputFile = "output.svg";

        // Create a default vectorization configuration
        var configuration = new ImageVectorizerConfiguration();

        // Open the GIF image as a stream and convert it to SVG
        using (FileStream inputStream = new FileStream(inputFile, FileMode.Open, FileAccess.Read))
        {
            Converter.ConvertImageToSVG(configuration, inputStream, outputFile);
        }

        // Inform the user about the generated file
        Console.WriteLine($"Saved {outputFile}");
    }
}
