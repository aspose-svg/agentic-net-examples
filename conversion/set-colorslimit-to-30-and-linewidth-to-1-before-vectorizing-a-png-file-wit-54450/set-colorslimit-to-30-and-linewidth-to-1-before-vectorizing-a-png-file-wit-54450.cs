// Task: Set ColorsLimit to 30 and LineWidth to 1 before vectorizing a PNG file with ImageVectorizer; save
//       the returned SVGDocument to a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Initialize the vectorizer
        var vectorizer = new ImageVectorizer();

        // Configure vectorization: limit colors to 30 and set line width to 1
        vectorizer.Configuration.ColorsLimit = 30;
        vectorizer.Configuration.LineWidth = 1f;

        // Vectorize the PNG image and obtain an SVG document
        using (SVGDocument document = vectorizer.Vectorize("image.png"))
        {
            // Save the SVG document to a file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
