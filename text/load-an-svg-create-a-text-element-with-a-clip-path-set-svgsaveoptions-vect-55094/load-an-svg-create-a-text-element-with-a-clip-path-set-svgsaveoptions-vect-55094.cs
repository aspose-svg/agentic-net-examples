// Task: Load an SVG, create a text element with a clip-path, set SVGSaveOptions.VectorizeText to true for
//       SVGDocument.Save, and save the clipped SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load the source SVG file (must exist in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // ------------------------------------------------------------
            // 1. Create a <clipPath> element with an ID and a rectangle shape
            // ------------------------------------------------------------
            var clipPathBuilder = new SVGClipPathElementBuilder();
            var clipPath = clipPathBuilder.Build(document);
            clipPath.SetAttribute("id", "clip1");

            // Rectangle that defines the clipping region (covers only the top part of the text)
            var rect = document.CreateElementNS("http://www.w3.org/2000/svg", "rect");
            rect.SetAttribute("x", "10");
            rect.SetAttribute("y", "10");
            rect.SetAttribute("width", "200");
            rect.SetAttribute("height", "20"); // smaller height to actually clip the text
            clipPath.AppendChild(rect);

            // Append the clipPath to a <defs> element (create one if necessary)
            var defs = document.CreateElementNS("http://www.w3.org/2000/svg", "defs");
            document.RootElement.AppendChild(defs);
            defs.AppendChild(clipPath);

            // ------------------------------------------------------------
            // 2. Create a <g> element that references the clipPath
            // ------------------------------------------------------------
            var group = document.CreateElementNS("http://www.w3.org/2000/svg", "g");
            group.SetAttribute("clip-path", "url(#clip1)");

            // ------------------------------------------------------------
            // 3. Create a <text> element with some content
            // ------------------------------------------------------------
            var text = document.CreateElementNS("http://www.w3.org/2000/svg", "text");
            text.SetAttribute("x", "20");
            text.SetAttribute("y", "40");
            text.SetAttribute("font-family", "Arial");
            text.SetAttribute("font-size", "24");

            // Add the actual text node
            var textNode = document.CreateTextNode("Clipped Text");
            text.AppendChild(textNode);

            // Assemble: <g> → <text>
            group.AppendChild(text);
            document.RootElement.AppendChild(group);

            // ------------------------------------------------------------
            // 4. Save the SVG with text vectorization enabled
            // ------------------------------------------------------------
            var saveOptions = new SVGSaveOptions
            {
                VectorizeText = true
            };
            document.Save("output.svg", saveOptions);
        }

        Console.WriteLine("Saved output.svg");
    }
}
