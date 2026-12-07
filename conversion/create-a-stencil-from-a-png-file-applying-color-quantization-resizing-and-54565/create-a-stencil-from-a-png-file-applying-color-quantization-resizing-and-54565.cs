// Task: Create a stencil from a PNG file applying color quantization, resizing, and contour tracing before
//       exporting as SVG.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Color = Aspose.Svg.Drawing.Color;

class Program
{
    static void Main()
    {
        // Input raster image (PNG) located in the working directory
        const string inputFile = "image.png";

        // Output SVG file that will contain the stencil
        const string outputFile = "stencil.svg";

        // Initialize the vectorizer and configure quantization, resizing, tracing and stencil effect
        var vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                // Contour tracing configuration with a Bezier path builder
                PathBuilder = new BezierPathBuilder
                {
                    TraceSmoother = new ImageTraceSmoother(1),
                    ErrorThreshold = 30,
                    MaxIterations = 30
                },

                // Limit the number of colors used after quantization
                ColorsLimit = 8,

                // Resize the source image so the longest side does not exceed this value (pixels)
                ImageSizeLimit = 500,

                // Stencil configuration – mono‑color stencil with black lines
                Stencil = new StencilConfiguration
                {
                    Type = StencilType.MonoColor,
                    Color = Color.FromRgb(0, 0, 0)
                }
            }
        };

        // Vectorize the PNG image and obtain an SVG document
        using (SVGDocument document = vectorizer.Vectorize(inputFile))
        {
            // Save the resulting SVG stencil
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
