// Task: Vectorize a JPEG image to SVG using Converter.ConvertImageToSVG; supply ImageVectorizerConfiguration
//       and a local SVG output path.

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

        // Create a vectorization configuration (customize as needed)
        ImageVectorizerConfiguration configuration = new ImageVectorizerConfiguration
        {
            // Example settings – adjust limits and line width
            ColorsLimit = 15,
            LineWidth = 2
        };

        // Perform the conversion from JPEG to SVG
        Converter.ConvertImageToSVG(configuration, imageFile, outputFile);

        // Inform the user
        Console.WriteLine($"Saved {outputFile}");
    }
}
