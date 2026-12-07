// Task: Load a local SVG file, extract the content of the style element and save as extracted_style.css.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the SVG file that contains a <style> element.
        const string svgPath = "input.svg";

        // Path for the extracted CSS file.
        const string cssPath = "extracted_style.css";

        // Load the SVG document.
        using (SVGDocument document = new SVGDocument(svgPath))
        {
            // Find the first <style> element in the document.
            Element styleElement = document.QuerySelector("style");
            if (styleElement == null)
                throw new InvalidOperationException("No <style> element found in the SVG file.");

            // Get the full markup of the <style> element.
            string outer = styleElement.OuterHTML;

            // Extract the CSS text between the opening and closing <style> tags.
            int start = outer.IndexOf('>') + 1;                     // after '>'
            int end = outer.LastIndexOf("</style>", StringComparison.Ordinal);
            string cssContent = (start < end && end > start)
                ? outer.Substring(start, end - start).Trim()
                : string.Empty;

            // Save the extracted CSS to a file.
            File.WriteAllText(cssPath, cssContent);
        }

        Console.WriteLine($"Saved {cssPath}");
    }
}
