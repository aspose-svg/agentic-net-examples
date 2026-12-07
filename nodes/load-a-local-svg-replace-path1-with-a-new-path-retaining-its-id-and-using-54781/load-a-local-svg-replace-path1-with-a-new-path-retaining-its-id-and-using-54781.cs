// Task: Load a local SVG, replace path1 with a new path retaining its ID and using d M 10 10 L 90 90, and
//       save the updated SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Locate the existing <path id="path1">
            SVGPathElement oldPath = document.RootElement.QuerySelector("#path1") as SVGPathElement;
            if (oldPath == null)
                throw new InvalidOperationException("Element with id 'path1' not found.");

            // Create a new <path> element
            SVGPathElement newPath = (SVGPathElement)document.CreateElementNS(SvgNamespace, "path");

            // Preserve the original id
            newPath.Id = oldPath.Id;

            // Copy presentation attributes from the old element (except id and d)
            string[] presentationAttrs = { "fill", "stroke", "stroke-width", "class", "style", "filter" };
            foreach (string attr in presentationAttrs)
            {
                if (oldPath.HasAttribute(attr))
                    newPath.SetAttribute(attr, oldPath.GetAttribute(attr));
            }

            // Set the required path data
            newPath.SetAttribute("d", "M 10 10 L 90 90");

            // Replace the old element with the new one
            var parent = oldPath.ParentNode;
            parent.InsertBefore(newPath, oldPath);
            oldPath.Remove();

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
