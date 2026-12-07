// Task: Vectorize a JPEG image file to obtain an SVGDocument using ImageVectorizer.Vectorize; save the
//       returned SVGDocument to a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Create an ImageVectorizer instance
        var vectorizer = new ImageVectorizer();

        // Vectorize the JPEG image and obtain an SVGDocument
        using SVGDocument document = vectorizer.Vectorize("image.jpg");

        // Save the resulting SVG to a file
        document.Save("output.svg");

        // Output a short confirmation message
        Console.WriteLine("Saved output.svg");
    }
}
