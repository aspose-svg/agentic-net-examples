// Task: Load an SVG document, extract all font-family attributes, and write them to a JSON file.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input SVG file – use the provided text.svg if it exists,
        // otherwise create a small sample SVG (source.svg) that contains font-family attributes.
        const string providedFile = "text.svg";
        const string fallbackFile = "source.svg";
        string inputPath;

        if (File.Exists(providedFile))
        {
            inputPath = providedFile;
        }
        else
        {
            // Create a minimal SVG with some elements, some having font-family attributes.
            string sampleSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""100"">
  <text id=""t1"" x=""10"" y=""20"" font-family=""Arial"">Hello</text>
  <text id=""t2"" x=""10"" y=""40"">World</text>
  <rect id=""r1"" x=""60"" y=""10"" width=""50"" height=""50"" fill=""red"" />
</svg>";
            File.WriteAllText(fallbackFile, sampleSvg);
            inputPath = fallbackFile;
        }

        // Load the SVG document.
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Collect all font-family attribute values from every element.
            var fonts = new List<string>();
            foreach (Element element in document.QuerySelectorAll("*"))
            {
                string fontFamily = element.GetAttribute("font-family");
                if (!string.IsNullOrWhiteSpace(fontFamily))
                {
                    fonts.Add(fontFamily.Trim());
                }
            }

            // Write the collected font families to a JSON file.
            const string outputFile = "font-families.json";
            string json = JsonSerializer.Serialize(fonts, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputFile, json);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
