// Task: Vectorize a PNG image stream to produce an SVGDocument using ImageVectorizer.Vectorize overload for
//       streams; save the returned SVGDocument to a local SVG file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input PNG file (must exist in the working directory)
        const string inputPath = "image.png";
        // Output SVG file
        const string outputPath = "output.svg";

        // Open the PNG image as a read‑only stream
        using (FileStream imageStream = File.OpenRead(inputPath))
        {
            // Create an ImageVectorizer with default configuration
            ImageVectorizer vectorizer = new ImageVectorizer();

            // Vectorize the image stream to obtain an SVGDocument
            using (SVGDocument document = vectorizer.Vectorize(imageStream))
            {
                // Save the SVG document to a file
                document.Save(outputPath);
            }
        }

        // Inform the user about the generated file
        Console.WriteLine($"Saved {outputPath}");
    }
}
