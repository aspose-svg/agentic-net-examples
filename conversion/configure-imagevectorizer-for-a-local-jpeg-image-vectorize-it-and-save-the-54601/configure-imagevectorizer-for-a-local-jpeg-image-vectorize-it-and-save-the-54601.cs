// Task: Configure ImageVectorizer for a local JPEG image, vectorize it, and save the resulting document as
//       SVGZ.

using System;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Initialize the ImageVectorizer and set a simple configuration.
        // Here we limit the number of colors to keep the SVG small.
        ImageVectorizer vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                ColorsLimit = 4,
                LineWidth = 1
            }
        };

        // Vectorize the local JPEG image (image.jpg) into an SVG document.
        using (var document = vectorizer.Vectorize("image.jpg"))
        {
            // Save the resulting SVG document as a compressed SVGZ file.
            document.Save("output.svgz", SVGSaveFormat.SVGZ);
        }

        Console.WriteLine("Saved output.svgz");
    }
}
