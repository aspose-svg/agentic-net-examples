// Task: Configure ColorsLimit and LineWidth before vectorizing a local GIF image with ImageVectorizer, then
//       save the resulting document as SVGZ.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Initialize the vectorizer and configure color limit and line width
        ImageVectorizer vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                ColorsLimit = 20,   // maximum number of colors used during quantization
                LineWidth = 1.5f    // thickness of generated vector strokes
            }
        };

        // Vectorize the local GIF image and save the result as a compressed SVGZ file
        using (SVGDocument document = vectorizer.Vectorize("image.gif"))
        {
            document.Save("output.svgz", SVGSaveFormat.SVGZ);
        }

        Console.WriteLine("Saved output.svgz");
    }
}
