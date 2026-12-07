// Task: Vectorize a local BMP image using ImageVectorizer and save the resulting document as SVGZ using
//       SVGDocument.Save with SVGSaveFormat.SVGZ.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Input BMP image (must exist in the working directory)
        const string inputFile = "image.bmp";

        // Output SVGZ file
        const string outputFile = "output.svgz";

        // Initialize the vectorizer with default configuration
        ImageVectorizer vectorizer = new ImageVectorizer();

        // Vectorize the BMP image and obtain an SVG document
        using (SVGDocument document = vectorizer.Vectorize(inputFile))
        {
            // Save the SVG document as a compressed SVGZ file
            document.Save(outputFile, SVGSaveFormat.SVGZ);
        }

        Console.WriteLine("Saved " + outputFile);
    }
}
