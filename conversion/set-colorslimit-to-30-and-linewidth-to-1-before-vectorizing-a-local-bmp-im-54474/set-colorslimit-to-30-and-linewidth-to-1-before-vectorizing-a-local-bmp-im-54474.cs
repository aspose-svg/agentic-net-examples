// Task: Set ColorsLimit to 30 and LineWidth to 1 before vectorizing a local BMP image with ImageVectorizer,
//       then save the resulting document as SVGZ.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Input BMP image (present in the working directory)
        const string inputFile = "image.bmp";

        // Configure vectorization: limit colors to 30 and set line width to 1
        ImageVectorizerConfiguration config = new ImageVectorizerConfiguration
        {
            ColorsLimit = 30,
            LineWidth = 1
        };

        // Create the vectorizer with the configuration
        ImageVectorizer vectorizer = new ImageVectorizer(config);

        // Vectorize the raster image and save the result as compressed SVGZ
        using (SVGDocument document = vectorizer.Vectorize(inputFile))
        {
            const string outputFile = "output.svgz";
            document.Save(outputFile, SVGSaveFormat.SVGZ);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
