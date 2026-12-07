// Task: Convert a styled SVG document to PNG format after applying global CSS rules and inline styles; save
//       the resulting artifact to a local file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load the existing SVG file.
        using var document = new SVGDocument("input.svg");

        // ---------- Apply global CSS rules ----------
        // Create a <style> element and add a simple rule for all <rect> elements.
        var style = document.CreateElementNS("http://www.w3.org/2000/svg", "style");
        style.TextContent = "rect { fill: #00FF00; stroke: #0000FF; stroke-width: 3; }";
        document.RootElement.AppendChild(style);

        // ---------- Apply an inline style ----------
        // Create a new rectangle and set its inline style attribute.
        var rect = document.CreateElementNS("http://www.w3.org/2000/svg", "rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "50");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("style", "fill: red; stroke: black; stroke-width: 2;");
        document.RootElement.AppendChild(rect);

        // ---------- Convert the modified SVG to PNG ----------
        var options = new ImageSaveOptions(ImageFormat.Png);
        Converter.ConvertSVG(document, options, "output.png");

        Console.WriteLine("Saved output.png");
    }
}
