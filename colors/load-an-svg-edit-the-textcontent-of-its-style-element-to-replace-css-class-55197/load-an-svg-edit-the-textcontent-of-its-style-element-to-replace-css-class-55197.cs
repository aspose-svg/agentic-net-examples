// Task: Load an SVG, edit the TextContent of its style element to replace CSS class fill declarations, and
//       save SVG.

using System;
using System.Text.RegularExpressions;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Find the first <style> element in the document
            Element styleElement = document.QuerySelector("style");
            if (styleElement == null)
            {
                Console.WriteLine("No <style> element found.");
                return;
            }

            // Get the CSS text inside the <style> element
            string cssText = styleElement.TextContent ?? string.Empty;

            // Replace every 'fill: ...;' declaration with a new fill color (#FF0000)
            string updatedCss = Regex.Replace(
                cssText,
                @"fill\s*:\s*[^;]+;",
                "fill: #FF0000;",
                RegexOptions.IgnoreCase);

            // Write the modified CSS back to the <style> element
            styleElement.TextContent = updatedCss;

            // Save the edited SVG to a new file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
