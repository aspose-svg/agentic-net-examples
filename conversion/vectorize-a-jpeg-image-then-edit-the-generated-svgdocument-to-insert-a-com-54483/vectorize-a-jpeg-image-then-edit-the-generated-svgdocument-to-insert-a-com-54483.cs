// Task: Vectorize a JPEG image, then edit the generated SVGDocument to insert a comment before saving.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Vectorize the JPEG image (image.jpg must exist in the working directory)
        ImageVectorizer vectorizer = new ImageVectorizer();
        using SVGDocument document = vectorizer.Vectorize("image.jpg");

        // Insert an XML comment into the SVG document
        // The comment is added as a child of the root <svg> element
        var commentNode = document.CreateComment("Vectorized by Aspose.SVG");
        document.RootElement.AppendChild(commentNode);

        // Save the edited SVG document
        document.Save("output.svg");

        Console.WriteLine("Saved output.svg");
    }
}
