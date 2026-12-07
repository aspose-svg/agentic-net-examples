// Task: Create an image stencil from a PNG file using contour tracing to extract shapes and export as SVG.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Input PNG file (must exist in the working directory)
        const string inputPng = "image.png";
        // Output SVG stencil file
        const string outputSvg = "stencil.svg";

        // Configure the vectorizer for a mono‑color stencil effect
        var vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                // Optional path builder with smoothing settings
                PathBuilder = new BezierPathBuilder
                {
                    TraceSmoother = new ImageTraceSmoother(1),
                    ErrorThreshold = 30,
                    MaxIterations = 30
                },
                ColorsLimit = 10,          // limit colors for quantization
                LineWidth = 1,             // width of traced lines
                // Stencil effect configuration (mono‑color blue)
                Stencil = new StencilConfiguration
                {
                    Type = StencilType.MonoColor,
                    Color = Color.FromRgb(0, 0, 255)
                }
            }
        };

        // Vectorize the PNG and obtain an SVG document
        using SVGDocument document = vectorizer.Vectorize(inputPng);

        // Save the resulting stencil as an SVG file
        document.Save(outputSvg);

        Console.WriteLine($"Saved {outputSvg}");
    }
}
