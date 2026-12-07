// Task: Load an SVG, iterate all group elements by tag name, add class layer, and save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Root <svg> element
            Element root = document.DocumentElement;

            // All <g> elements in the document
            NodeList groups = root.QuerySelectorAll("g");

            foreach (Node node in groups)
            {
                if (node is SVGGElement group)
                {
                    // Preserve existing classes and add the new token
                    string existing = group.GetAttribute("class");
                    if (string.IsNullOrWhiteSpace(existing))
                    {
                        group.SetAttribute("class", "layer");
                    }
                    else
                    {
                        // Avoid duplicate token
                        if (!existing.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                                     .Contains("layer"))
                        {
                            group.SetAttribute("class", existing + " layer");
                        }
                    }
                }
            }

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
