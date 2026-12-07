// Task: Set ColorsLimit to 30 and LineWidth to 1 before vectorizing a BMP image with ImageVectorizer; save
//       the returned SVGDocument to a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input BMP image and output SVG file names (relative to the working directory)
        const string inputFile = "image.bmp";
        const string outputFile = "output.svg";

        // Create an ImageVectorizer and set the required configuration
        ImageVectorizer vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                ColorsLimit = 30, // limit the number of colors used during quantization
                LineWidth = 1     // set the line width for generated paths
            }
        };

        // Vectorize the BMP image and obtain an SVGDocument
        using (SVGDocument document = vectorizer.Vectorize(inputFile))
        {
            // Save the resulting SVG document to a file
            document.Save(outputFile);
        }

        // Inform the user about the generated file
        Console.WriteLine($"Saved {outputFile}");
    }
}
