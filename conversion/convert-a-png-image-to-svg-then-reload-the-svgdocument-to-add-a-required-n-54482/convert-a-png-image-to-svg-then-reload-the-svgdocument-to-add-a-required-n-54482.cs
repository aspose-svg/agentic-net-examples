// Task: Convert a PNG image to SVG, then reload the SVGDocument to add a required namespace before saving.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Input raster image (PNG) located in the working directory.
        const string pngPath = "image.png";

        // First step: vectorize the PNG image to an SVG document.
        // Use the default ImageVectorizer configuration.
        ImageVectorizer vectorizer = new ImageVectorizer();

        // Vectorize the raster image and obtain an SVGDocument.
        using (SVGDocument vectorDoc = vectorizer.Vectorize(pngPath))
        {
            // Save the intermediate SVG so we can reload it later.
            const string intermediateSvg = "vectorized.svg";
            vectorDoc.Save(intermediateSvg);
            Console.WriteLine($"Saved intermediate {intermediateSvg}");
        }

        // Second step: reload the saved SVG document.
        const string intermediateSvgPath = "vectorized.svg";
        using (SVGDocument doc = new SVGDocument(intermediateSvgPath))
        {
            // Add a required namespace declaration to the root <svg> element.
            // Example namespace: xmlns:custom="http://example.com/custom"
            doc.RootElement.SetAttribute("xmlns:custom", "http://example.com/custom");

            // Save the final SVG with the added namespace.
            const string outputSvg = "output.svg";
            doc.Save(outputSvg);
            Console.WriteLine($"Saved {outputSvg}");
        }
    }
}
