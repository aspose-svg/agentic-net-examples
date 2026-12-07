// Task: Vectorize a BMP image stream to generate an SVGDocument using ImageVectorizer.Vectorize stream
//       version; save the returned SVGDocument to a local SVG file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Path to the BMP image that will be vectorized
        const string inputFile = "image.bmp";

        // Path for the resulting SVG file
        const string outputFile = "output.svg";

        // Open the BMP image as a read‑only stream
        using (FileStream imageStream = new FileStream(inputFile, FileMode.Open, FileAccess.Read))
        {
            // Create an ImageVectorizer instance (default configuration)
            ImageVectorizer vectorizer = new ImageVectorizer();

            // Vectorize the image stream – this returns a new SVGDocument
            using (SVGDocument document = vectorizer.Vectorize(imageStream))
            {
                // Save the generated SVG document to the output file
                document.Save(outputFile);
            }
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
