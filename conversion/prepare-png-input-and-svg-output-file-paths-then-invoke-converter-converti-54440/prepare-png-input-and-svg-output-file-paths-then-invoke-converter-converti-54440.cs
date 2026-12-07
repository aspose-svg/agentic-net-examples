// Task: Prepare PNG input and SVG output file paths, then invoke Converter.ConvertImageToSVG; supply
//       ImageVectorizerConfiguration and a local output file path.

using System;
using Aspose.Svg.Converters;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Prepare input PNG file path (must exist in the working directory)
        string imageFile = "image.png";

        // Prepare output SVG file path
        string outputFile = "output.svg";

        // Create a vectorization configuration (customize as needed)
        ImageVectorizerConfiguration configuration = new ImageVectorizerConfiguration
        {
            ColorsLimit = 8,   // limit number of colors in the vectorized SVG
            LineWidth = 1      // stroke width for traced paths
        };

        // Convert the raster image to SVG using the static Converter method
        Converter.ConvertImageToSVG(configuration, imageFile, outputFile);

        Console.WriteLine("Saved " + outputFile);
    }
}
