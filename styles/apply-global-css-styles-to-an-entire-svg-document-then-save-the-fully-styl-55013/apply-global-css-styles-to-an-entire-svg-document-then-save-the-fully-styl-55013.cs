// Task: Apply global CSS styles to an entire SVG document, then save the fully styled SVG file.

// Program.cs
using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string outputFile = "styled.svg";

        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement root = document.RootElement;

            // ------------------------------------------------------------
            // 1. Add a global CSS rule that styles all <text> elements.
            //    The rule sets the fill colour to navy and the font size to 24px.
            // ------------------------------------------------------------
            SVGStyleElement styleElement = (SVGStyleElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "style");
            styleElement.TextContent = "text { fill: navy; font-size: 24px; }";
            root.AppendChild(styleElement);

            // ------------------------------------------------------------
            // 2. Add a rectangle (no specific CSS rule – it will use default
            //    presentation attributes). This demonstrates that the document
            //    can contain other elements besides the styled ones.
            // ------------------------------------------------------------
            var rect = document.CreateElementNS("http://www.w3.org/2000/svg", "rect");
            rect.SetAttribute("id", "rect1");
            rect.SetAttribute("x", "20");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "200");
            rect.SetAttribute("height", "100");
            rect.SetAttribute("fill", "#CCCCCC"); // light gray fill
            root.AppendChild(rect);

            // ------------------------------------------------------------
            // 3. Add a <text> element that will be styled by the global rule.
            // ------------------------------------------------------------
            var text = document.CreateElementNS("http://www.w3.org/2000/svg", "text");
            text.SetAttribute("id", "msg");
            text.SetAttribute("x", "30");
            text.SetAttribute("y", "80");
            text.TextContent = "Hello Aspose SVG";
            root.AppendChild(text);

            // ------------------------------------------------------------
            // 4. Save the fully styled SVG document.
            // ------------------------------------------------------------
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
