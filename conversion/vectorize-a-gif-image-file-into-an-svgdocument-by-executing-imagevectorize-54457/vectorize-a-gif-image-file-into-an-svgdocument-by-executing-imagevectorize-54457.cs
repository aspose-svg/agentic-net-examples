// Task: Vectorize a GIF image file into an SVGDocument by executing ImageVectorizer.Vectorize with the GIF
//       path; save the returned SVGDocument to a local SVG file.

using System;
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

        // Create an ImageVectorizer instance
        var vectorizer = new ImageVectorizer();

        // Vectorize the GIF and obtain an SVGDocument
        using (SVGDocument document = vectorizer.Vectorize(inputFile))
        {
            // Save the resulting SVG document to a file
            document.Save(outputFile);
        }

        // Inform the user about the generated file
        Console.WriteLine($"Saved {outputFile}");
    }
}
