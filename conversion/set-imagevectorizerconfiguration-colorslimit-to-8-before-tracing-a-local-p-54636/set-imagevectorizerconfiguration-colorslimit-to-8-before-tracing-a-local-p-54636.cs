// Task: Set ImageVectorizerConfiguration.ColorsLimit to 8 before tracing a local PNG image and save the
//       resulting document as SVGZ.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Configure vectorizer to limit the number of colors to 8
        ImageVectorizerConfiguration configuration = new ImageVectorizerConfiguration
        {
            ColorsLimit = 8
        };

        // Create the vectorizer with the custom configuration
        ImageVectorizer vectorizer = new ImageVectorizer(configuration);

        // Vectorize the local PNG image (image.png) and obtain an SVG document
        using (SVGDocument document = vectorizer.Vectorize("image.png"))
        {
            // Save the resulting SVG document as a compressed SVGZ file
            document.Save("output.svgz", SVGSaveFormat.SVGZ);
        }

        Console.WriteLine("Saved output.svgz");
    }
}
