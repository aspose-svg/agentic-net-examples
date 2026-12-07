// Task: Build an image stencil from a BMP file, apply resizing before tracing, and export the SVG.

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
        const string inputBmp = "image.bmp";
        // Output SVG file that will contain the stencil
        const string outputSvg = "stencil.svg";

        // Create an ImageVectorizer instance
        ImageVectorizer vectorizer = new ImageVectorizer
        {
            // Configure vectorization options
            Configuration =
            {
                // Use a Bezier path builder with smoothing
                PathBuilder = new BezierPathBuilder
                {
                    TraceSmoother = new ImageTraceSmoother(1),
                    ErrorThreshold = 30,
                    MaxIterations = 30
                },
                // Limit the number of colors to simplify the stencil
                ColorsLimit = 10,
                // Width of the generated vector lines
                LineWidth = 1,
                // Resize the image before tracing (max dimension in pixels)
                // The ImageSizeLimit property limits the larger side of the image.
                ImageSizeLimit = 200,
                // Configure the stencil effect (mono‑color stencil)
                Stencil = new StencilConfiguration
                {
                    Type = StencilType.MonoColor,
                    Color = Color.FromRgb(0, 0, 255) // blue stencil
                }
            }
        };

        // Vectorize the BMP image and obtain an SVG document
        using SVGDocument document = vectorizer.Vectorize(inputBmp);

        // Save the resulting SVG stencil
        document.Save(outputSvg);

        Console.WriteLine($"Saved {outputSvg}");
    }
}
