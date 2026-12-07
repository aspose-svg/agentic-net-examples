// Task: Load an SVG, read the InnerHTML of a <foreignObject> element, and export it to an HTML file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Create a simple SVG that contains a <foreignObject> element.
        string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <foreignObject width=""100"" height=""50"" x=""10"" y=""10"">
    <div xmlns=""http://www.w3.org/1999/xhtml"">
      <p>Hello, world!</p>
    </div>
  </foreignObject>
</svg>";

        // Save the SVG as source.svg.
        using (var doc = new SVGDocument(svgContent, "."))
        {
            doc.Save("source.svg");
        }

        // Load the SVG file we just created.
        using (var doc = new SVGDocument("source.svg"))
        {
            // Find the first <foreignObject> element.
            Element foreignObject = doc.QuerySelector("foreignObject");
            if (foreignObject == null)
            {
                Console.WriteLine("No <foreignObject> element was found.");
                return;
            }

            // Read its InnerHTML (the embedded HTML markup).
            string innerHtml = foreignObject.InnerHTML;

            // Export the InnerHTML to an HTML file.
            File.WriteAllText("output.html", innerHtml);
        }

        Console.WriteLine("Saved output.html");
    }
}
