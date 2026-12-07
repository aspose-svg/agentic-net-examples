// Task: Set ColorsLimit to 30 and LineWidth to 1 before vectorizing a GIF image with ImageVectorizer; save
//       the returned SVGDocument to a local SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Initialize the ImageVectorizer
        ImageVectorizer vectorizer = new ImageVectorizer();

        // Configure vectorization options
        vectorizer.Configuration.ColorsLimit = 30;   // maximum number of colors
        vectorizer.Configuration.LineWidth = 1f;    // line width for traced paths

        // Vectorize the GIF image and save the resulting SVG
        using (SVGDocument document = vectorizer.Vectorize("image.gif"))
        {
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
