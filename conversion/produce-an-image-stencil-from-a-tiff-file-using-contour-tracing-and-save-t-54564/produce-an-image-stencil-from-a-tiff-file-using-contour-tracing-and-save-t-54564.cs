// Task: Produce an image stencil from a TIFF file using contour tracing and save the SVG file.

using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Initialize the vectorizer with stencil configuration and a Bezier path builder.
        var vectorizer = new ImageVectorizer
        {
            Configuration =
            {
                PathBuilder = new BezierPathBuilder
                {
                    TraceSmoother = new ImageTraceSmoother(1),
                    ErrorThreshold = 30,
                    MaxIterations = 30
                },
                ColorsLimit = 10,
                LineWidth = 1,
                Stencil = new StencilConfiguration
                {
                    Type = StencilType.MonoColor,
                    Color = Color.FromRgb(0, 0, 0)
                }
            }
        };

        // Vectorize the TIFF image into an SVG document.
        using SVGDocument document = vectorizer.Vectorize("image.tiff");

        // Save the resulting stencil SVG.
        document.Save("stencil.svg");

        Console.WriteLine("Saved stencil.svg");
    }
}
