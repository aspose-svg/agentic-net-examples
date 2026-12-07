// Task: Load a local SVG, select path.curve elements and set their d to M 10 50 Q 50 10 90 50, and save the
//       updated SVG.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Create a source SVG that contains some <path> elements with class "curve"
        const string sourceFile = "source.svg";
        const string svgContent =
@"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
    <path id=""p1"" class=""curve"" d=""M0 0 L10 10"" stroke=""black""/>
    <path id=""p2"" d=""M0 0 L20 20"" stroke=""black""/>
    <circle cx=""50"" cy=""50"" r=""20"" class=""curve"" fill=""red""/>
</svg>";
        File.WriteAllText(sourceFile, svgContent);

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(sourceFile))
        {
            // Select all <path> elements that have the class "curve"
            var curvePaths = document.QuerySelectorAll("path.curve");

            // Update the 'd' attribute of each selected path
            foreach (Element element in curvePaths)
            {
                if (element is SVGPathElement path)
                {
                    path.SetAttribute("d", "M 10 50 Q 50 10 90 50");
                }
            }

            // Save the modified SVG
            const string outputFile = "updated.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
