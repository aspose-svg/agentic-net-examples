// Task: Vectorize a local PNG image using ImageVectorizer and save the resulting document as SVGZ using
//       SVGDocument.Save with SVGSaveFormat.SVGZ.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Input PNG file (must exist in the working directory)
        const string inputFile = "image.png";

        // Output SVGZ file
        const string outputFile = "output.svgz";

        // Create an ImageVectorizer instance
        ImageVectorizer vectorizer = new ImageVectorizer();

        // Vectorize the PNG image into an SVGDocument
        using (SVGDocument document = vectorizer.Vectorize(inputFile))
        {
            // Save the SVGDocument as a compressed SVGZ file
            document.Save(outputFile, SVGSaveFormat.SVGZ);
        }

        // Inform the user about the generated file
        Console.WriteLine($"Saved {outputFile}");
    }
}
