// Task: Load an SVG, remove conflicting inline fill declarations from selected shapes, assign a centralized
//       fill rule, and save the cleaned SVG.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // -----------------------------------------------------------------
        // 1. Create a small SVG that contains a marker (class="selected")
        //    on some shapes. Save it as source.svg.
        // -----------------------------------------------------------------
        string sourceSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <rect id=""r1"" class=""selected"" x=""10"" y=""10"" width=""50"" height=""50"" fill=""red""/>
  <circle id=""c1"" class=""selected"" cx=""100"" cy=""50"" r=""30"" style=""fill: blue; stroke: black""/>
  <ellipse id=""e1"" cx=""150"" cy=""150"" rx=""20"" ry=""10""/>
  <rect id=""r2"" x=""120"" y=""120"" width=""40"" height=""40"" fill=""green""/>
</svg>";
        const string sourcePath = "source.svg";
        File.WriteAllText(sourcePath, sourceSvg);

        // -----------------------------------------------------------------
        // 2. Load the SVG document.
        // -----------------------------------------------------------------
        using (SVGDocument document = new SVGDocument(sourcePath))
        {
            // -----------------------------------------------------------------
            // 3. Find all elements that have the class "selected".
            // -----------------------------------------------------------------
            var selectedElements = document.QuerySelectorAll(".selected");

            foreach (Element element in selectedElements)
            {
                // -----------------------------------------------------------------
                // 4. Remove any inline fill declarations that could conflict.
                //    - Remove a presentation attribute named "fill".
                //    - Remove a "style" attribute if it contains a fill declaration.
                // -----------------------------------------------------------------
                if (element.HasAttribute("fill"))
                {
                    element.RemoveAttribute("fill");
                }

                if (element.HasAttribute("style"))
                {
                    string style = element.GetAttribute("style");
                    if (!string.IsNullOrEmpty(style) &&
                        style.IndexOf("fill", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        element.RemoveAttribute("style");
                    }
                }
            }

            // -----------------------------------------------------------------
            // 5. Add a centralized fill rule for the selected class.
            //    Create a <style> element with a CSS rule and append it to <svg>.
            // -----------------------------------------------------------------
            const string SvgNamespace = "http://www.w3.org/2000/svg";
            Element styleElement = document.CreateElementNS(SvgNamespace, "style");
            styleElement.InnerHTML = ".selected { fill: #ff00ff; }";
            document.RootElement.AppendChild(styleElement);

            // -----------------------------------------------------------------
            // 6. Save the cleaned SVG.
            // -----------------------------------------------------------------
            const string outputPath = "cleaned.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
