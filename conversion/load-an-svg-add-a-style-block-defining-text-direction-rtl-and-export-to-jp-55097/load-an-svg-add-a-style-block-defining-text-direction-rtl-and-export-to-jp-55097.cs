// Task: Load an SVG, add a <style> block defining text direction rtl and export to JPG; first save the
//       outlined document with SVGSaveOptions.VectorizeText, then render the outlined document to a local
//       JPEG file.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load the source SVG.
        using var document = new SVGDocument("input.svg");

        // Add a <style> element that sets text direction to rtl.
        var style = (SVGStyleElement)document.CreateElementNS("http://www.w3.org/2000/svg", "style");
        style.TextContent = "text { direction: rtl; }";
        document.RootElement?.AppendChild(style);

        // Adjust the text element so it stays within the canvas when rtl is applied.
        if (document.GetElementById("text1") is SVGTextElement textElement)
        {
            // Center the text horizontally (canvas width is 400).
            textElement.SetAttribute("x", "200");
            // Align the text by its middle point.
            textElement.SetAttribute("text-anchor", "middle");
        }

        // Save the document with text vectorized (glyphs become <path> + <use>).
        const string outlinedPath = "outlined.svg";
        var saveOptions = new SVGSaveOptions { VectorizeText = true };
        document.Save(outlinedPath, saveOptions);
        Console.WriteLine($"Saved outlined SVG as {outlinedPath}");

        // Load the outlined SVG and render it to JPEG.
        using var outlinedDoc = new SVGDocument(outlinedPath);
        var imgOptions = new ImageSaveOptions(ImageFormat.Jpeg);
        const string jpegPath = "output.jpg";
        Converter.ConvertSVG(outlinedDoc, imgOptions, jpegPath);
        Console.WriteLine($"Rendered JPEG saved as {jpegPath}");
    }
}
