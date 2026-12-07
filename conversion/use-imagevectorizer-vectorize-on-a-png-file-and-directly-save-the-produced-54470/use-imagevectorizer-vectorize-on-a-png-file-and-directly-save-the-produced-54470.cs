// Task: Use ImageVectorizer.Vectorize on a PNG file and directly save the produced SVGDocument as SVGZ.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Input PNG file (present in the working directory)
        const string inputFile = "image.png";

        // Output SVGZ file
        const string outputFile = "output.svgz";

        // Initialize the vectorizer with default configuration
        var vectorizer = new ImageVectorizer();

        // Vectorize the PNG and obtain an SVGDocument
        using (SVGDocument document = vectorizer.Vectorize(inputFile))
        {
            // Save the SVGDocument directly as compressed SVGZ
            document.Save(outputFile, SVGSaveFormat.SVGZ);
        }

        // Inform the user about the result
        Console.WriteLine($"Saved {outputFile}");
    }
}
