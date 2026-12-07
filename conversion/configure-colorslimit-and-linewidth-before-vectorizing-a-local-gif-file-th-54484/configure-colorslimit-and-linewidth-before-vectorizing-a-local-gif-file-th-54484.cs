// Task: Configure ColorsLimit and LineWidth before vectorizing a local GIF file, then save the resulting
//       document as SVGZ with SVGSaveFormat.SVGZ.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Input GIF file (present in the working directory)
        const string inputFile = "image.gif";

        // Output SVGZ file
        const string outputFile = "output.svgz";

        // Configure vectorization options
        var configuration = new ImageVectorizerConfiguration
        {
            // Limit the number of colors used during quantization
            ColorsLimit = 8,
            // Set the line width for generated paths
            LineWidth = 1.0f
        };

        // Initialize the vectorizer with the configuration
        var vectorizer = new ImageVectorizer(configuration);

        // Vectorize the GIF image and obtain an SVG document
        using (SVGDocument document = vectorizer.Vectorize(inputFile))
        {
            // Save the SVG document as compressed SVGZ
            document.Save(outputFile, SVGSaveFormat.SVGZ);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
