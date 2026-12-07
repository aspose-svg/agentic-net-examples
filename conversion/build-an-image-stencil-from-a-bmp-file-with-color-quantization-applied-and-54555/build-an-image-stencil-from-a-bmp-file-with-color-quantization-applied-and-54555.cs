// Task: Build an image stencil from a BMP file with color quantization applied and export the SVG stencil.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        const string inputPath = "image.bmp";
        const string outputPath = "stencil.svg";

        var vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                // Path builder is required for stencil generation
                PathBuilder = new BezierPathBuilder
                {
                    TraceSmoother = new ImageTraceSmoother(1),
                    ErrorThreshold = 30,
                    MaxIterations = 30
                },
                // Limit the number of colors used during quantization
                ColorsLimit = 8,
                // Configure mono‑color stencil rendering
                Stencil = new StencilConfiguration
                {
                    Type = StencilType.MonoColor,
                    Color = Color.FromRgb(0, 0, 0)
                }
            }
        };

        // Vectorize the BMP image to an SVG document
        using (SVGDocument document = vectorizer.Vectorize(inputPath))
        {
            // Save the generated SVG stencil
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
