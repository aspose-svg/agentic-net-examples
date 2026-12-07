// Task: Create an image stencil from a PNG file, resize the image before vectorization, and export as SVG.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Input raster image (PNG) and output SVG file names
        const string inputFile = "image.png";
        const string outputFile = "stencil.svg";

        // Configure the vectorizer:
        // - Resize the source image before tracing (ImageSizeLimit)
        // - Apply a mono‑color stencil effect
        // - Provide a path builder for contour tracing
        var vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                ImageSizeLimit = 200, // maximum dimension (pixels) after resizing
                PathBuilder = new BezierPathBuilder
                {
                    TraceSmoother = new ImageTraceSmoother(1),
                    ErrorThreshold = 30,
                    MaxIterations = 30
                },
                Stencil = new StencilConfiguration
                {
                    Type = StencilType.MonoColor,
                    Color = Color.FromRgb(0, 0, 0) // black stencil color
                }
            }
        };

        // Vectorize the PNG image and obtain an SVG document
        using SVGDocument document = vectorizer.Vectorize(inputFile);

        // Save the resulting SVG stencil
        document.Save(outputFile);

        Console.WriteLine($"Saved {outputFile}");
    }
}
