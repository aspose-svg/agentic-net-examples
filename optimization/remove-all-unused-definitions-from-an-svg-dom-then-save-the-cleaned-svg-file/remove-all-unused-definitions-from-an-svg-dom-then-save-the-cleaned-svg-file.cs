// Task: Remove all unused definitions from an SVG DOM, then save the cleaned SVG file.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // -----------------------------------------------------------------
        // 1. Create a sample SVG that contains an unused definition.
        // -----------------------------------------------------------------
        const string sourceFile = "source.svg";
        if (!File.Exists(sourceFile))
        {
            string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <defs>
    <linearGradient id=""usedGrad"">
      <stop offset=""0%"" stop-color=""red""/>
      <stop offset=""100%"" stop-color=""blue""/>
    </linearGradient>
    <linearGradient id=""unusedGrad"">
      <stop offset=""0%"" stop-color=""green""/>
      <stop offset=""100%"" stop-color=""yellow""/>
    </linearGradient>
  </defs>
  <rect x=""10"" y=""10"" width=""100"" height=""100"" fill=""url(#usedGrad)""/>
</svg>";
            File.WriteAllText(sourceFile, svgContent);
        }

        // -----------------------------------------------------------------
        // 2. Load the SVG document.
        // -----------------------------------------------------------------
        using (var document = new SVGDocument(sourceFile))
        {
            // -----------------------------------------------------------------
            // 3. Walk all elements and collect every referenced id.
            // -----------------------------------------------------------------
            var referencedIds = new HashSet<string>(StringComparer.Ordinal);
            // All elements in the document
            var allElements = document.QuerySelectorAll("*");
            foreach (Element element in allElements)
            {
                // Attributes that may contain references
                string[] attrs = {
                    "fill", "stroke", "filter", "clip-path", "mask",
                    "marker-start", "marker-mid", "marker-end",
                    "style", "href", "xlink:href"
                };

                foreach (string attrName in attrs)
                {
                    string attrValue = element.GetAttribute(attrName);
                    if (string.IsNullOrEmpty(attrValue))
                        continue;

                    // Direct reference like "#id"
                    if (attrValue.StartsWith("#"))
                    {
                        referencedIds.Add(attrValue.Substring(1));
                        continue;
                    }

                    // url(#id) pattern
                    foreach (Match m in Regex.Matches(attrValue, @"url\(#([^)]*)\)"))
                    {
                        if (m.Groups.Count > 1)
                            referencedIds.Add(m.Groups[1].Value);
                    }

                    // For style attribute, also look for url(#id) inside the value
                    if (attrName == "style")
                    {
                        // Already handled by the url(...) regex above
                    }
                }
            }

            // -----------------------------------------------------------------
            // 4. Find the <defs> element and remove unused children.
            // -----------------------------------------------------------------
            Element defs = document.QuerySelector("defs");
            if (defs != null)
            {
                // Collect children to remove (cannot modify collection while iterating)
                var toRemove = new List<Element>();
                foreach (Node childNode in defs.ChildNodes)
                {
                    if (childNode is Element childElement)
                    {
                        string id = childElement.GetAttribute("id");
                        if (!string.IsNullOrEmpty(id) && !referencedIds.Contains(id))
                        {
                            toRemove.Add(childElement);
                        }
                    }
                }

                // Remove the unused definitions
                foreach (Element el in toRemove)
                {
                    defs.RemoveChild(el);
                }
            }

            // -----------------------------------------------------------------
            // 5. Save the cleaned SVG.
            // -----------------------------------------------------------------
            const string cleanedFile = "cleaned.svg";
            document.Save(cleanedFile);
            Console.WriteLine($"Saved {cleanedFile}");
        }
    }
}
