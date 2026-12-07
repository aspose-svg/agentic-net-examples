// Task: Vectorize a GIF raster image to SVG using ImageVectorizer and export the SVG output.

// Program.cs
// Vectorizes a GIF raster image to SVG using Aspose.SVG ImageVectorizer.

using System;
using Aspose.Svg.ImageVectorization; // ImageVectorizer class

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

        // Vectorize the raster image and obtain an SVGDocument
        using (var document = vectorizer.Vectorize(inputFile))
        {
            // Save the resulting SVG to the output file
            document.Save(outputFile);
        }

        // Inform the user about the generated file
        Console.WriteLine($"Saved {outputFile}");
    }
}
