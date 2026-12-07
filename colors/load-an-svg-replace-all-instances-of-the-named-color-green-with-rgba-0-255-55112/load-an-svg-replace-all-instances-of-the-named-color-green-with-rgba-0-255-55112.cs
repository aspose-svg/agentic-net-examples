// Task: Load an SVG, replace all instances of the named color green with RGBA 0,255,0,0.6, and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Iterate over every element in the document
            foreach (Element element in document.QuerySelectorAll("*"))
            {
                // Attributes that can contain colors
                string[] colorAttributes = { "fill", "stroke", "stop-color" };

                foreach (string attr in colorAttributes)
                {
                    // Get the current attribute value
                    string value = element.GetAttribute(attr);

                    // Replace the named color "green" with the desired RGBA value
                    if (!string.IsNullOrEmpty(value) && value.Equals("green", StringComparison.OrdinalIgnoreCase))
                    {
                        element.SetAttribute(attr, "rgba(0,255,0,0.6)");
                    }
                }
            }

            // Save the modified SVG
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
