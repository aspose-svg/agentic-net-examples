// Task: Vectorize a PNG file into an SVGDocument by calling ImageVectorizer.Vectorize on the image path;
//       save the returned SVGDocument to a local SVG file.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input PNG file (must exist in the working directory)
        const string inputFile = "image.png";

        // Output SVG file
        const string outputFile = "output.svg";

        // Initialize the vectorizer with default configuration
        var vectorizer = new ImageVectorizer();

        // Vectorize the raster image and obtain an SVGDocument
        using (SVGDocument document = vectorizer.Vectorize(inputFile))
        {
            // Save the SVG document to the specified file
            document.Save(outputFile);
        }

        // Inform the user about the generated file
        Console.WriteLine($"Saved {outputFile}");
    }
}
