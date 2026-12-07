// Task: Set ColorsLimit and LineWidth before vectorizing a local GIF image and save the resulting document
//       as SVGZ.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Configure vectorization: limit colors and set line width
        var configuration = new ImageVectorizerConfiguration
        {
            ColorsLimit = 8,   // maximum number of colors used during quantization
            LineWidth = 1.0f   // stroke width for generated paths
        };

        // Create an ImageVectorizer with the above configuration
        var vectorizer = new ImageVectorizer
        {
            Configuration = configuration
        };

        // Vectorize the local GIF image and save the result as compressed SVGZ
        using (SVGDocument document = vectorizer.Vectorize("image.gif"))
        {
            document.Save("output.svgz", SVGSaveFormat.SVGZ);
        }

        Console.WriteLine("Saved output.svgz");
    }
}
