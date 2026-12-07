// Task: Vectorize an ICO raster image to SVG employing ImageVectorizer and write the SVG file.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Initialize the ImageVectorizer with default settings
        var vectorizer = new ImageVectorizer();

        // Vectorize the ICO raster image and obtain an SVG document
        using (SVGDocument document = vectorizer.Vectorize("image.ico"))
        {
            // Save the resulting SVG to a file in the working directory
            document.Save("image-vectorized.svg");
        }

        // Inform the user about the output
        Console.WriteLine("Saved image-vectorized.svg");
    }
}
