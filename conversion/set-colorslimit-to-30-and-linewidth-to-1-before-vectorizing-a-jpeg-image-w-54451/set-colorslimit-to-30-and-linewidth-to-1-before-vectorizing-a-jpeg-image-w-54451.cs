// Task: Set ColorsLimit to 30 and LineWidth to 1 before vectorizing a JPEG image with ImageVectorizer; save
//       the returned SVGDocument to a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Initialize the vectorizer
        ImageVectorizer vectorizer = new ImageVectorizer();

        // Set vectorization options as required
        vectorizer.Configuration.ColorsLimit = 30;
        vectorizer.Configuration.LineWidth = 1f;

        // Vectorize the JPEG image (image.jpg must exist in the working directory)
        using (SVGDocument document = vectorizer.Vectorize("image.jpg"))
        {
            // Save the resulting SVG document
            document.Save("output.svg");
        }

        // Inform the user about the generated file
        Console.WriteLine("Saved output.svg");
    }
}
