// Task: Vectorize a JPG raster image to SVG with ImageVectorizer and store the generated SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Path to the source JPEG image (present in the working directory)
        const string inputImage = "image.jpg";

        // Path for the generated SVG output
        const string outputSvg = "output.svg";

        // Initialize the ImageVectorizer (default configuration)
        ImageVectorizer vectorizer = new ImageVectorizer();

        // Vectorize the JPEG image – this creates a new SVGDocument instance
        using (SVGDocument document = vectorizer.Vectorize(inputImage))
        {
            // Save the resulting SVG to the specified file
            document.Save(outputSvg);
        }

        // Inform the user about the created file
        Console.WriteLine($"Saved {outputSvg}");
    }
}
