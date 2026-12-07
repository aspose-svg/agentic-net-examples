// Task: Convert a TIFF raster image to SVG using Converter.ConvertImageToSVG; supply
//       ImageVectorizerConfiguration and a local SVG output path.

using System;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Input TIFF image (must exist in the working directory)
        string imageFile = "image.tiff";

        // Output SVG file path (will be created in the working directory)
        string outputFile = "output.svg";

        // Create a default vectorizer configuration.
        // Additional options (e.g., ColorsLimit, LineWidth) can be set here if desired.
        ImageVectorizerConfiguration configuration = new ImageVectorizerConfiguration();

        // Convert the raster image to SVG using the static Converter method.
        Converter.ConvertImageToSVG(configuration, imageFile, outputFile);

        Console.WriteLine("Saved " + outputFile);
    }
}
