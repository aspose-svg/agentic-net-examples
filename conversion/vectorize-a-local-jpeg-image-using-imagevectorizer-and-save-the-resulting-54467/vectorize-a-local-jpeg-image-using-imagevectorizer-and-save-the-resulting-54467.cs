// Task: Vectorize a local JPEG image using ImageVectorizer and save the resulting document as SVGZ using
//       SVGDocument.Save with SVGSaveFormat.SVGZ.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Input JPEG image (must exist in the working directory)
        const string inputFile = "image.jpg";

        // Output compressed SVGZ file
        const string outputFile = "output.svgz";

        // Create an ImageVectorizer with default configuration
        var vectorizer = new ImageVectorizer();

        // Vectorize the JPEG image to an SVGDocument
        using (SVGDocument document = vectorizer.Vectorize(inputFile))
        {
            // Save the document as SVGZ using the SVGSaveFormat enum
            document.Save(outputFile, SVGSaveFormat.SVGZ);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
