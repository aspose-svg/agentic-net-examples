// Task: Load a local SVG, select .old elements and replace only the old class token with new, and save the
//       updated SVG.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // -----------------------------------------------------------------
        // 1. Create a small SVG that contains elements with the class "old"
        // -----------------------------------------------------------------
        const string sourceFile = "source.svg";
        string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <rect id=""r1"" class=""old shape"" x=""10"" y=""10"" width=""50"" height=""50"" fill=""red""/>
  <circle id=""c1"" class=""shape"" cx=""100"" cy=""100"" r=""30"" fill=""green""/>
  <ellipse id=""e1"" class=""old"" cx=""150"" cy=""50"" rx=""20"" ry=""10"" fill=""blue""/>
</svg>";
        File.WriteAllText(sourceFile, svgContent);

        // ---------------------------------------------------------------
        // 2. Load the SVG, find elements with class "old" and replace it
        // ---------------------------------------------------------------
        const string outputFile = "updated.svg";

        using (SVGDocument document = new SVGDocument(sourceFile))
        {
            // Select all elements that have the class token "old"
            foreach (Element element in document.QuerySelectorAll(".old"))
            {
                // Get current class attribute value
                string classAttr = element.GetAttribute("class");
                if (string.IsNullOrWhiteSpace(classAttr))
                    continue;

                // Replace only the token "old" with "new", preserving other tokens
                string[] tokens = classAttr.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < tokens.Length; i++)
                {
                    if (tokens[i] == "old")
                        tokens[i] = "new";
                }
                string newClass = string.Join(" ", tokens);
                element.SetAttribute("class", newClass);
            }

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
