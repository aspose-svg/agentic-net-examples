// Task: Convert a BMP image file to SVG using Converter.ConvertImageToSVG specifying source and destination;
//       supply ImageVectorizerConfiguration and a local output file path.

using System;
using Aspose.Svg.Converters;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input BMP image (must exist in the working directory)
        string inputPath = "image.bmp";

        // Output SVG file path
        string outputPath = "image_converted.svg";

        // Create a vectorizer configuration (default settings can be used)
        ImageVectorizerConfiguration configuration = new ImageVectorizerConfiguration
        {
            // Example optional settings – adjust as needed
            ColorsLimit = 16,
            LineWidth = 1
        };

        // Perform the conversion from BMP to SVG
        Converter.ConvertImageToSVG(configuration, inputPath, outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
