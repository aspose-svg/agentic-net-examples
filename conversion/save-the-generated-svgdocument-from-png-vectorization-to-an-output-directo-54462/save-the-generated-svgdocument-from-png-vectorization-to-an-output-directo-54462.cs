// Task: Save the generated SVGDocument from PNG vectorization to an output directory using SVGDocument.Save.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Create an empty SVG document as required (not loaded from any file)
        using (var emptyDoc = new SVGDocument())
        {
            // Vectorize the raster PNG image (image.png) located in the working directory
            var vectorizer = new ImageVectorizer();
            using (SVGDocument vectorizedDoc = vectorizer.Vectorize("image.png"))
            {
                // Save the generated SVG document to the output file
                string outputPath = "output.svg";
                vectorizedDoc.Save(outputPath);
                Console.WriteLine($"Saved {outputPath}");
            }
        }
    }
}
