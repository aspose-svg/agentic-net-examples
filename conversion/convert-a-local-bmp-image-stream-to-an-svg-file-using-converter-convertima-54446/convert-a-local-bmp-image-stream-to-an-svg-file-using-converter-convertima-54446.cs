// Task: Convert a local BMP image stream to an SVG file using Converter.ConvertImageToSVG(configuration,
//       inputStream, outputFile); save the resulting artifact to a local file.

// Program.cs
using System;
using System.IO;
using Aspose.Svg.Converters;          // Converter
using Aspose.Svg.ImageVectorization;  // ImageVectorizerConfiguration, BezierPathBuilder, ImageTraceSmoother

class Program
{
    static void Main()
    {
        // Input BMP image (present in the working directory)
        const string inputFile = "image.bmp";

        // Output SVG file
        const string outputFile = "image_converted.svg";

        // Configure vectorization options
        var configuration = new ImageVectorizerConfiguration
        {
            // Optional: fine‑tune the tracing algorithm
            PathBuilder = new BezierPathBuilder
            {
                TraceSmoother = new ImageTraceSmoother(1),
                ErrorThreshold = 10,
                MaxIterations = 1
            },
            ColorsLimit = 30,   // limit number of colors in the result
            LineWidth = 1       // stroke width for traced paths
        };

        // Open the BMP image as a stream and convert it to SVG
        using (FileStream inputStream = new FileStream(inputFile, FileMode.Open, FileAccess.Read))
        {
            Converter.ConvertImageToSVG(configuration, inputStream, outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
