// Task: Vectorize a PNG to SVG, create a stencil from the PNG using contour tracing and save SVG files.

using System;
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Path to the source PNG image (present in the working directory)
        const string pngPath = "image.png";

        // ------------------------------------------------------------
        // 1. Vectorize the PNG to a regular SVG
        // ------------------------------------------------------------
        ImageVectorizer vectorizer = new ImageVectorizer(); // default configuration
        using (SVGDocument vectorizedDoc = vectorizer.Vectorize(pngPath))
        {
            vectorizedDoc.Save("vectorized.svg");
        }

        // ------------------------------------------------------------
        // 2. Create a stencil (mono‑color) version using contour tracing
        // ------------------------------------------------------------
        ImageVectorizer stencilVectorizer = new ImageVectorizer
        {
            Configuration =
            {
                ColorsLimit = 10,
                LineWidth = 1,
                // Provide a path builder to ensure shapes are generated
                PathBuilder = new BezierPathBuilder
                {
                    TraceSmoother = new ImageTraceSmoother(1),
                    ErrorThreshold = 30,
                    MaxIterations = 30
                },
                // Configure the stencil effect (mono‑color black)
                Stencil = new StencilConfiguration
                {
                    Type = StencilType.MonoColor,
                    Color = Color.FromRgb(0, 0, 0)
                }
            }
        };

        using (SVGDocument stencilDoc = stencilVectorizer.Vectorize(pngPath))
        {
            stencilDoc.Save("stencil.svg");
        }

        // ------------------------------------------------------------
        // 3. Create a new empty SVG document as required (not loaded from a file)
        // ------------------------------------------------------------
        using (SVGDocument emptyDoc = new SVGDocument())
        {
            // The document is intentionally left empty.
        }
    }
}
