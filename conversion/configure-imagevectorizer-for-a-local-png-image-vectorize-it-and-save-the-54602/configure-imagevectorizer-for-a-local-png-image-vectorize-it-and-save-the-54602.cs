// Task: Configure ImageVectorizer for a local PNG image, vectorize it, and save the resulting document as
//       SVGZ.

using System;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Initialize ImageVectorizer with a simple configuration
        var vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                ColorsLimit = 8,   // limit the number of colors used during quantization
                LineWidth = 1      // set the stroke width for generated paths
            }
        };

        // Vectorize the local PNG image (image.png is in the working directory)
        using var document = vectorizer.Vectorize("image.png");

        // Save the resulting SVG document as a compressed SVGZ file
        document.Save("output.svgz", SVGSaveFormat.SVGZ);

        Console.WriteLine("Saved output.svgz");
    }
}
