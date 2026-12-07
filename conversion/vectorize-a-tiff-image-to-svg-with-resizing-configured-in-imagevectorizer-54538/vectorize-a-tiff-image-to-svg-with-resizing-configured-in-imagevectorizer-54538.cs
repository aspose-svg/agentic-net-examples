// Task: Vectorize a TIFF image to SVG with resizing configured in ImageVectorizer and save the result.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Configure vectorization: limit the maximum dimension of the raster image
        // to avoid generating an excessively large SVG.
        var config = new ImageVectorizerConfiguration
        {
            ImageSizeLimit = 500, // resize larger images to fit within 500px dimension
            ColorsLimit = 16,     // optional: limit colors to keep SVG size reasonable
            LineWidth = 1         // optional: set stroke width for generated paths
        };

        // Initialize the vectorizer with the configuration.
        var vectorizer = new ImageVectorizer(config);

        // Vectorize the TIFF image (image.tiff) located in the working directory.
        using (SVGDocument document = vectorizer.Vectorize("image.tiff"))
        {
            // Save the resulting SVG.
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
