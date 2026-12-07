// Task: Use ImageVectorizer.Vectorize on a JPEG stream and immediately save the resulting SVGDocument as
//       SVGZ.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Open the JPEG image as a stream
        using (FileStream imageStream = File.OpenRead("image.jpg"))
        {
            // Initialize the ImageVectorizer
            ImageVectorizer vectorizer = new ImageVectorizer();

            // Vectorize the image stream to obtain an SVG document
            using (SVGDocument document = vectorizer.Vectorize(imageStream))
            {
                // Save the SVG document as a compressed SVGZ file
                document.Save("output.svgz", SVGSaveFormat.SVGZ);
                Console.WriteLine("Saved output.svgz");
            }
        }
    }
}
