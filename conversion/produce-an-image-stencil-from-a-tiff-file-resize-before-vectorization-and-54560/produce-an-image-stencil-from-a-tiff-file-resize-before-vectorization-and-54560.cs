// Task: Produce an image stencil from a TIFF file, resize before vectorization, and save the SVG result.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Path to the source TIFF image (must exist in the working directory)
        const string inputFile = "image.tiff";

        // Path for the resulting SVG stencil
        const string outputFile = "stencil.svg";

        // Configure the vectorizer:
        // - Resize the image by limiting its maximum dimension (ImageSizeLimit)
        // - Apply a mono‑color stencil effect
        // - Use a simple Bezier path builder with moderate smoothing
        var vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                // Resize large images (e.g., limit longest side to 500 pixels)
                ImageSizeLimit = 500,

                // Path builder settings (optional, similar to documentation)
                PathBuilder = new BezierPathBuilder
                {
                    TraceSmoother = new ImageTraceSmoother(1),
                    ErrorThreshold = 30,
                    MaxIterations = 30
                },

                // Reduce color palette (not critical for stencil but keeps file small)
                ColorsLimit = 10,
                LineWidth = 1,

                // Stencil configuration – mono‑color stencil with blue color
                Stencil = new StencilConfiguration
                {
                    Type = StencilType.MonoColor,
                    Color = Color.FromRgb(0, 0, 255)
                }
            }
        };

        // Vectorize the TIFF image and obtain an SVG document
        using (SVGDocument document = vectorizer.Vectorize(inputFile))
        {
            // Save the SVG stencil to the output file
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
