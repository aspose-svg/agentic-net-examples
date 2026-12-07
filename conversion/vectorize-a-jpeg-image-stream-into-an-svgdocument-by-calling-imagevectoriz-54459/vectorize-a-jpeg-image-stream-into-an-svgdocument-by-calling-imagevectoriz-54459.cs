// Task: Vectorize a JPEG image stream into an SVGDocument by calling ImageVectorizer.Vectorize with stream
//       argument; save the returned SVGDocument to a local SVG file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input JPEG image and output SVG file names (relative to the working directory)
        const string inputFile = "image.jpg";
        const string outputFile = "output.svg";

        // Open the JPEG image as a read‑only stream
        using (FileStream imageStream = new FileStream(inputFile, FileMode.Open, FileAccess.Read))
        {
            // Create an ImageVectorizer instance (default configuration)
            ImageVectorizer vectorizer = new ImageVectorizer();

            // Vectorize the image stream into an SVGDocument
            using (SVGDocument document = vectorizer.Vectorize(imageStream))
            {
                // Save the resulting SVG document to a file
                document.Save(outputFile);
            }
        }

        // Inform the user about the generated file
        Console.WriteLine($"Saved {outputFile}");
    }
}
