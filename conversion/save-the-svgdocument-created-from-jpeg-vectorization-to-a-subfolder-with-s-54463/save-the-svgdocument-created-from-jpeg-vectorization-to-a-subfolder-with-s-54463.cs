// Task: Save the SVGDocument created from JPEG vectorization to a subfolder with .svg extension using
//       SVGDocument.Save.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Path to the source JPEG image (present in the working directory)
        string jpegPath = "image.jpg";

        // Vectorize the JPEG image to an SVG document
        ImageVectorizer vectorizer = new ImageVectorizer();
        using (SVGDocument document = vectorizer.Vectorize(jpegPath))
        {
            // Ensure the subfolder exists
            string subFolder = Path.Combine("output", "svg");
            Directory.CreateDirectory(subFolder);

            // Save the generated SVG document into the subfolder
            string outputPath = Path.Combine(subFolder, "vectorized.svg");
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
