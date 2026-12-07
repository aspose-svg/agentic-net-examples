// Task: Build an image stencil from a BMP file applying contour tracing and export the SVG result.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Input BMP file (must exist in the working directory)
        const string inputFile = "image.bmp";
        // Output SVG stencil file
        const string outputFile = "stencil.svg";

        // Configure the vectorizer for stencil creation with contour tracing
        var vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                // Use a Bezier path builder with smoothing to improve contour quality
                PathBuilder = new BezierPathBuilder
                {
                    TraceSmoother = new ImageTraceSmoother(1),
                    ErrorThreshold = 30,
                    MaxIterations = 30
                },
                // Reduce the number of colors to simplify the stencil
                ColorsLimit = 10,
                // Width of the generated lines
                LineWidth = 1,
                // Stencil effect: single color (mono‑color) stencil
                Stencil = new StencilConfiguration
                {
                    Type = StencilType.MonoColor,
                    Color = Color.FromRgb(0, 0, 255) // blue stencil
                }
            }
        };

        // Vectorize the BMP image and obtain an SVG document
        using (SVGDocument document = vectorizer.Vectorize(inputFile))
        {
            // Save the resulting SVG stencil
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
