// Task: Load a local SVG file, select all elements with class "icon", combine them into a new SVG, and save
//       as icons.svg.

using System;
using System.IO;
using System.Text;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // -----------------------------------------------------------------
        // 1. Create a source SVG that contains elements with and without the
        //    class "icon". This file is named "source.svg".
        // -----------------------------------------------------------------
        const string sourceFile = "source.svg";
        string sourceSvgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <rect id=""r1"" class=""icon"" x=""10"" y=""10"" width=""50"" height=""50"" fill=""red""/>
  <circle id=""c1"" class=""icon"" cx=""100"" cy=""100"" r=""30"" fill=""green""/>
  <path id=""p1"" d=""M150 0 L150 50"" stroke=""blue""/>
  <text id=""t1"" class=""icon"" x=""10"" y=""180"" font-size=""16"">Icon</text>
</svg>";
        File.WriteAllText(sourceFile, sourceSvgContent, Encoding.UTF8);

        // -----------------------------------------------------------------
        // 2. Load the SVG file we just created.
        // -----------------------------------------------------------------
        using (SVGDocument sourceDoc = new SVGDocument(sourceFile))
        {
            // -----------------------------------------------------------------
            // 3. Select all elements that have the class "icon".
            //    The CSS selector ".icon" returns every matching element.
            // -----------------------------------------------------------------
            var iconElements = sourceDoc.QuerySelectorAll(".icon");

            // -----------------------------------------------------------------
            // 4. Build a new SVG markup that contains only the selected icons.
            // -----------------------------------------------------------------
            var sb = new StringBuilder();
            sb.AppendLine(@"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">");

            foreach (Element icon in iconElements)
            {
                // Append the full markup of each icon element.
                sb.AppendLine(icon.OuterHTML);
            }

            sb.AppendLine("</svg>");

            // -----------------------------------------------------------------
            // 5. Create a new SVGDocument from the generated markup and save it.
            // -----------------------------------------------------------------
            const string outputFile = "icons.svg";
            using (SVGDocument iconsDoc = new SVGDocument(sb.ToString(), "."))
            {
                iconsDoc.Save(outputFile);
            }

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
