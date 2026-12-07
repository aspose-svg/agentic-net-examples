// Task: Vectorize a GIF image stream and obtain an SVGDocument via ImageVectorizer.Vectorize stream
//       overload; save the returned SVGDocument to a local SVG file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input GIF file (must exist in the working directory)
        const string inputFile = "image.gif";
        // Output SVG file
        const string outputFile = "output.svg";

        // Open the GIF image as a read‑only stream
        using (FileStream imageStream = new FileStream(inputFile, FileMode.Open, FileAccess.Read))
        {
            // Create an ImageVectorizer instance
            ImageVectorizer vectorizer = new ImageVectorizer();

            // Vectorize the image from the stream, obtaining an SVGDocument
            using (SVGDocument document = vectorizer.Vectorize(imageStream))
            {
                // Save the resulting SVG document to a file
                document.Save(outputFile);
            }
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
