// Task: Load a static single-frame GIF image, configure ImageVectorizer before tracing, and save the
//       resulting SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input GIF (single‑frame) and output SVG file names
        const string inputFile = "image.gif";
        const string outputFile = "output.svg";

        // Create a vectorizer and configure it before tracing
        ImageVectorizer vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                // Limit the number of colors to keep the SVG small
                ColorsLimit = 8,
                // Set the line width for traced paths
                LineWidth = 1
                // Additional configuration (e.g., path builder) can be added here if needed
            }
        };

        // Vectorize the GIF image and obtain an SVG document
        using SVGDocument document = vectorizer.Vectorize(inputFile);

        // Save the resulting SVG
        document.Save(outputFile);

        Console.WriteLine($"Saved {outputFile}");
    }
}
