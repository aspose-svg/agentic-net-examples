// Task: After vectorizing a PNG image, inspect the SVGDocument, add a comment node, and save the result.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Vectorize the raster PNG image into an SVG document.
        var vectorizer = new ImageVectorizer();
        using (SVGDocument document = vectorizer.Vectorize("image.png"))
        {
            // Create a comment node describing the operation.
            var comment = document.CreateComment("Vectorized from PNG");

            // Append the comment to the root <svg> element.
            document.RootElement.AppendChild(comment);

            // Save the modified SVG document.
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
