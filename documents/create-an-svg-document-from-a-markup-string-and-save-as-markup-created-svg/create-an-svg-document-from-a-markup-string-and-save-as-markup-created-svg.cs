// Task: Create an SVG document from a markup string and save as markup_created.svg.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // SVG markup to be turned into a document.
        string svgMarkup = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""100"">" +
                           @"<rect width=""200"" height=""100"" fill=""lightblue"" /></svg>";

        // Base URI for resolving any relative references inside the markup (none here).
        string baseUri = "."; // current working directory

        // Create a new SVGDocument from the markup string.
        using (SVGDocument document = new SVGDocument(svgMarkup, baseUri))
        {
            // Save the document to a file named markup_created.svg.
            document.Save("markup_created.svg");
        }

        Console.WriteLine("Saved markup_created.svg");
    }
}
