// Task: Vectorize a GIF image to SVG using default configuration and store the generated SVG locally.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Create an empty SVG document as required (not used for vectorization)
        using (var placeholder = new SVGDocument())
        {
            // No operations needed on the placeholder document
        }

        // Initialize the vectorizer with default configuration
        var vectorizer = new ImageVectorizer();

        // Vectorize the GIF image (image.gif) located in the working directory
        using (var svgDoc = vectorizer.Vectorize("image.gif"))
        {
            // Save the generated SVG to a local file
            svgDoc.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
