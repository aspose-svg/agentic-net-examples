// Task: Vectorize a TIFF image to SVG applying color quantization in ImageVectorizer and save the output.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input TIFF file (present in the working directory)
        const string inputFile = "image.tiff";
        // Output SVG file
        const string outputFile = "output.svg";

        // Create an ImageVectorizer and configure color quantization (ColorsLimit)
        ImageVectorizer vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                // Limit the number of colors to simplify the SVG
                ColorsLimit = 8
            }
        };

        // Vectorize the TIFF image and obtain an SVG document
        using (SVGDocument document = vectorizer.Vectorize(inputFile))
        {
            // Save the resulting SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
