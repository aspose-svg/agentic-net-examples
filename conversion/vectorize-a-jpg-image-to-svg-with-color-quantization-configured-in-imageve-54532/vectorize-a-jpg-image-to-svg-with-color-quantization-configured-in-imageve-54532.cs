// Task: Vectorize a JPG image to SVG with color quantization configured in ImageVectorizer and store the
//       SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Initialize ImageVectorizer and configure color quantization (ColorsLimit)
        var vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                // Limit the number of colors used during quantization
                ColorsLimit = 16
            }
        };

        // Vectorize the JPEG image and save the resulting SVG
        using (SVGDocument document = vectorizer.Vectorize("image.jpg"))
        {
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
