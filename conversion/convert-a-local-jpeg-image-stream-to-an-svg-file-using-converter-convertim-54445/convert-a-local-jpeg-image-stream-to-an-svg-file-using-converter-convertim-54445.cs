// Task: Convert a local JPEG image stream to an SVG file using Converter.ConvertImageToSVG(configuration,
//       inputStream, outputFile); save the resulting artifact to a local file.

using System;
using System.IO;
using Aspose.Svg.Converters;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Path to the source JPEG image (present in the working directory)
        const string imagePath = "image.jpg";

        // Path for the generated SVG file
        const string outputPath = "output.svg";

        // Configure vectorization options
        var configuration = new ImageVectorizerConfiguration
        {
            PathBuilder = new BezierPathBuilder
            {
                TraceSmoother = new ImageTraceSmoother(1),
                ErrorThreshold = 10,
                MaxIterations = 1
            },
            ColorsLimit = 30,
            LineWidth = 1
        };

        // Open the JPEG image as a stream and convert it to SVG
        using (FileStream inputStream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
        {
            Converter.ConvertImageToSVG(configuration, inputStream, outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
