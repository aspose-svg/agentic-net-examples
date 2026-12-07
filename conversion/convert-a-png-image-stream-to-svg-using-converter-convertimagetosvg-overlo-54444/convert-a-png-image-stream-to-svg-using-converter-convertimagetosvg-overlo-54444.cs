// Task: Convert a PNG image stream to SVG using Converter.ConvertImageToSVG overload that accepts streams;
//       supply ImageVectorizerConfiguration and a local output file path.

using System;
using System.IO;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Converters;

class Program
{
    static void Main()
    {
        // Input PNG image (present in the working directory)
        const string inputFile = "image.png";

        // Desired SVG output file
        const string outputFile = "output.svg";

        // Create a default vectorizer configuration
        ImageVectorizerConfiguration configuration = new ImageVectorizerConfiguration();

        // Open the PNG as a read‑only stream and convert it to SVG
        using (FileStream imageStream = new FileStream(inputFile, FileMode.Open, FileAccess.Read))
        {
            Converter.ConvertImageToSVG(configuration, imageStream, outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
