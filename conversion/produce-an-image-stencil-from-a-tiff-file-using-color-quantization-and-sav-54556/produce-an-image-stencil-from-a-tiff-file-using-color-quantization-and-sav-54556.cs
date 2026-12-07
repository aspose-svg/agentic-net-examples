// Task: Produce an image stencil from a TIFF file using color quantization and save the result as SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Input raster image (TIFF) and output SVG file names
        const string inputPath = "image.tiff";
        const string outputPath = "stencil.svg";

        // Configure the vectorizer: limit colors and apply a mono‑color stencil with a path builder
        var vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                // Path builder is required for stencil contours
                PathBuilder = new BezierPathBuilder
                {
                    TraceSmoother = new ImageTraceSmoother(1),
                    ErrorThreshold = 30,
                    MaxIterations = 30
                },
                ColorsLimit = 8, // color quantization limit
                Stencil = new StencilConfiguration
                {
                    Type = StencilType.MonoColor,
                    Color = Color.FromRgb(0, 0, 0) // black stencil lines
                }
            }
        };

        // Vectorize the TIFF image to an SVG document
        using SVGDocument document = vectorizer.Vectorize(inputPath);

        // Save the resulting SVG stencil
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
