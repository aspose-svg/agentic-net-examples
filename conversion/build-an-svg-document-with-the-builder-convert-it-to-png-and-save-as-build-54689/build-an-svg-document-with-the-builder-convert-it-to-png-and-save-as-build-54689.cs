// Task: Build an SVG document with the builder, convert it to PNG, and save as builder_output.png.

// Program.cs
using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Converters;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build the root <svg> element and add a simple circle using the builder API
            // The Build method attaches the created <svg> element to the document.
            new SVGSVGElementBuilder()
                .Width(200).Height(200)                     // canvas size
                .AddCircle(circle => circle
                    .Cx(100).Cy(100).R(80)                 // position and radius
                    .Fill(Color.CornflowerBlue)            // fill color
                    .Stroke(Color.Black).StrokeWidth(2))   // stroke
                .Build(document.FirstChild as SVGSVGElement);

            // Prepare image save options (PNG is the default format)
            ImageSaveOptions saveOptions = new ImageSaveOptions();

            // Convert the SVG document to a PNG file
            Converter.ConvertSVG(document, saveOptions, "builder_output.png");
        }

        Console.WriteLine("Saved builder_output.png");
    }
}
