// Task: Generate an image stencil from a JPG file, resize prior to vectorization, and save the SVG stencil.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Input raster image (JPG) and output SVG stencil file names
        const string inputJpg = "image.jpg";
        const string outputSvg = "stencil.svg";

        // Configure vectorizer:
        // - Resize the image before tracing (ImageSizeLimit)
        // - Limit colors to simplify the stencil
        // - Apply a mono‑color stencil effect
        var config = new ImageVectorizerConfiguration
        {
            ImageSizeLimit = 200,          // resize larger images to max 200 px
            ColorsLimit = 2,               // very few colors for stencil
            LineWidth = 1,
            PathBuilder = new BezierPathBuilder
            {
                TraceSmoother = new ImageTraceSmoother(1),
                ErrorThreshold = 30,
                MaxIterations = 30
            },
            Stencil = new StencilConfiguration
            {
                Type = StencilType.MonoColor,
                Color = Color.FromRgb(0, 0, 0) // black stencil
            }
        };

        // Initialize the vectorizer with the configuration
        var vectorizer = new ImageVectorizer(config);

        // Vectorize the JPG file into an SVG document
        using (SVGDocument document = vectorizer.Vectorize(inputJpg))
        {
            // Save the SVG stencil
            document.Save(outputSvg);
        }

        Console.WriteLine($"Saved {outputSvg}");
    }
}
