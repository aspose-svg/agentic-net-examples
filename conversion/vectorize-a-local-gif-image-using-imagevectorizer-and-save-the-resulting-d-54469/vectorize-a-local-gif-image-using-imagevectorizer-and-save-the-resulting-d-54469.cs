// Task: Vectorize a local GIF image using ImageVectorizer and save the resulting document as SVGZ using
//       SVGDocument.Save with SVGSaveFormat.SVGZ.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Input GIF image (relative path)
        string inputPath = "image.gif";

        // Output SVGZ file (relative path)
        string outputPath = "output.svgz";

        // Create an ImageVectorizer with default configuration
        ImageVectorizer vectorizer = new ImageVectorizer();

        // Vectorize the GIF image to an SVG document
        using SVGDocument document = vectorizer.Vectorize(inputPath);

        // Save the document as compressed SVGZ
        document.Save(outputPath, SVGSaveFormat.SVGZ);

        Console.WriteLine($"Saved {outputPath}");
    }
}
