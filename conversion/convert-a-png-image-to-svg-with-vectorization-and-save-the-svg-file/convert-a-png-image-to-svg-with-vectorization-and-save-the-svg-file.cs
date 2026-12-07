// Task: Convert a PNG image to SVG with vectorization and save the SVG file.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Initialize the vectorizer with default settings
        var vectorizer = new ImageVectorizer();

        // Vectorize the PNG image (image.png) to an SVGDocument
        using (SVGDocument document = vectorizer.Vectorize("image.png"))
        {
            // Save the resulting SVG to a file
            document.Save("output.svg");
        }

        // Inform the user about the generated file
        Console.WriteLine("Saved output.svg");
    }
}
