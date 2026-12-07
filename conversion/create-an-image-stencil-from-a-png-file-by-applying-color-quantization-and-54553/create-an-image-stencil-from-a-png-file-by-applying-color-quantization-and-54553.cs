// Task: Create an image stencil from a PNG file by applying color quantization and export the result as SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Drawing;

// Resolve the ambiguity between System.Drawing.Color and Aspose.Svg.Drawing.Color
using Color = Aspose.Svg.Drawing.Color;

class Program
{
    static void Main()
    {
        // Input raster image and output SVG file names (relative to the working directory)
        const string inputPath = "image.png";
        const string outputPath = "stencil.svg";

        // Create an ImageVectorizer and configure color quantization, path building, and stencil effect
        var vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                // Build vector paths with smoothing and simplification settings
                PathBuilder = new BezierPathBuilder
                {
                    TraceSmoother = new ImageTraceSmoother(1),
                    ErrorThreshold = 30,
                    MaxIterations = 30
                },
                // Limit the number of colors used during quantization
                ColorsLimit = 8,
                // Configure a mono‑color stencil (black in this example)
                Stencil = new StencilConfiguration
                {
                    Type = StencilType.MonoColor,
                    Color = Color.FromRgb(0, 0, 0)
                }
            }
        };

        // Vectorize the PNG image to an SVG document
        using SVGDocument document = vectorizer.Vectorize(inputPath);

        // Save the vectorized stencil as an SVG file
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
