// Task: Convert an SVG file with multiple text elements to vector paths using SVGSaveOptions.VectorizeText
//       and store the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load the SVG file that contains multiple text elements.
        using (var document = new SVGDocument("text.svg"))
        {
            // Enable text vectorization so each glyph is saved as a <path>.
            var saveOptions = new SVGSaveOptions
            {
                VectorizeText = true
            };

            // Save the vectorized SVG to a new file.
            document.Save("text_vectorized.svg", saveOptions);
        }

        Console.WriteLine("Saved text_vectorized.svg");
    }
}
