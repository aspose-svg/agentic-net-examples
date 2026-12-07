// Task: Convert a complex photograph JPEG to SVG, generating detailed vector representation reflecting the
//       image’s color richness.

// Program.cs
using System;
using System.IO;
using Aspose.Svg.Converters;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input JPEG photograph (present in the working directory)
        const string inputFile = "image.jpg";

        // Output SVG file that will contain the vectorized representation
        const string outputFile = "output.svg";

        // Ensure the input file exists
        if (!File.Exists(inputFile))
        {
            Console.Error.WriteLine($"Input file not found: {inputFile}");
            Environment.Exit(1);
        }

        // Create a default vectorizer configuration.
        // For a detailed, color‑rich result the default settings are suitable;
        // they preserve as many colors as possible for photographic images.
        var config = new ImageVectorizerConfiguration();

        // Perform the raster‑to‑vector conversion.
        Converter.ConvertImageToSVG(config, inputFile, outputFile);

        Console.WriteLine($"Saved {outputFile}");
    }
}
