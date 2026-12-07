// Task: Load a local SVG file, extract all style definitions and save them to styles.css.

// Program.cs
using System;
using System.IO;
using System.Text;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to the SVG file that contains <style> elements.
        const string inputSvg = "input.svg";

        // Path for the extracted CSS file.
        const string outputCss = "styles.css";

        // Load the SVG document.
        using (SVGDocument document = new SVGDocument(inputSvg))
        {
            // Collect CSS text from every <style> element.
            StringBuilder cssBuilder = new StringBuilder();

            // Query all <style> elements in the document.
            foreach (Element styleElement in document.QuerySelectorAll("style"))
            {
                // The OuterHTML includes the <style> tags; extract the inner CSS text.
                string outer = styleElement.OuterHTML;
                int start = outer.IndexOf('>') + 1;               // after opening tag
                int end = outer.LastIndexOf('<');                 // before closing tag
                if (start < end && start >= 0 && end >= 0)
                {
                    string css = outer.Substring(start, end - start);
                    cssBuilder.AppendLine(css.Trim());
                }
            }

            // Write the collected CSS to the output file.
            File.WriteAllText(outputCss, cssBuilder.ToString());
        }

        Console.WriteLine($"Saved {outputCss}");
    }
}
