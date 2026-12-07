// Task: Load an SVG, create a text element with a pattern stroke, set SVGSaveOptions.VectorizeText to true
//       for SVGDocument.Save, and save the patterned-stroke SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Saving;
using Aspose.Svg.Drawing; // Provides the Color type used by builders
using Color = System.Drawing.Color;

class Program
{
    static void Main()
    {
        // Load the existing SVG file (input.svg must exist in the working directory)
        using SVGDocument document = new SVGDocument("input.svg");
        var svgRoot = document.RootElement;

        // ------------------------------------------------------------
        // 1. Define a pattern that will be used as the stroke paint.
        // ------------------------------------------------------------
        var pattern = new SVGPatternElementBuilder()
            .Id("dots")
            .PatternUnits(CoordinateUnits.UserSpaceOnUse)
            .Width(20)
            .Height(20)
            .AddCircle(c => c
                .Cx(10)
                .Cy(10)
                .R(4)
                .Fill(Color.FromArgb(0, 0, 128))) // navy‑blue circle
            .Build(document);

        // Append the pattern to the SVG root (it will be placed inside <defs> automatically)
        svgRoot.AppendChild(pattern);

        // ------------------------------------------------------------
        // 2. Create a text element that uses the pattern as its stroke.
        // ------------------------------------------------------------
        var text = new SVGTextElementBuilder()
            .X(50)
            .Y(150)
            .FontSize(80)
            .Stroke(p => p.PaintServerId("dots"))
            .Build(document);

        // Set a thicker stroke so the pattern is visible
        text.SetAttribute("stroke-width", "10");
        // Set the displayed text content
        text.TextContent = "Pattern";

        // Add the text element to the SVG root
        svgRoot.AppendChild(text);

        // ------------------------------------------------------------
        // 3. Save the document with text vectorization enabled.
        // ------------------------------------------------------------
        var saveOptions = new SVGSaveOptions
        {
            VectorizeText = true
        };

        const string outputFile = "output.svg";
        document.Save(outputFile, saveOptions);

        Console.WriteLine($"Saved {outputFile}");
    }
}
