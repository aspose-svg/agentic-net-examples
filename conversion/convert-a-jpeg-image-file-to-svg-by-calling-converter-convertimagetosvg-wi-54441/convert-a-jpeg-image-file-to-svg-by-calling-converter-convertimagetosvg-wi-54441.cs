// Task: Convert a JPEG image file to SVG by calling Converter.ConvertImageToSVG with appropriate paths;
//       supply ImageVectorizerConfiguration and a local output file path.

using System;
using Aspose.Svg.Converters;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input JPEG image (present in the working directory)
        string imageFile = "image.jpg";

        // Desired SVG output file
        string outputFile = "output.svg";

        // Create a vectorization configuration (default settings are sufficient)
        ImageVectorizerConfiguration configuration = new ImageVectorizerConfiguration
        {
            // Example optional settings – adjust as needed
            ColorsLimit = 20,
            LineWidth = 1
        };

        // Convert the raster image to SVG using the static Converter method
        Converter.ConvertImageToSVG(configuration, imageFile, outputFile);

        // Inform the user about the result
        Console.WriteLine($"Saved {outputFile}");
    }
}
