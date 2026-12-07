// Task: After converting a JPEG image to SVG, modify a path color within the SVGDocument and save the file.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.ImageVectorization;

class Program
{
    static void Main()
    {
        // Paths to the input JPEG and intermediate SVG files
        const string jpegPath = "image.jpg";
        const string intermediateSvgPath = "converted.svg";
        const string finalSvgPath = "modified.svg";

        // 1. Convert the JPEG image to SVG
        var vectorConfig = new ImageVectorizerConfiguration();
        Converter.ConvertImageToSVG(vectorConfig, jpegPath, intermediateSvgPath);

        // 2. Load the generated SVG document
        using (var document = new SVGDocument(intermediateSvgPath))
        {
            // 3. Locate the first <path> element
            var pathElement = document.RootElement.QuerySelector("path") as SVGPathElement;
            if (pathElement == null)
                throw new InvalidOperationException("No <path> element found in the SVG.");

            // 4. Change the stroke color of the path
            pathElement.SetAttribute("stroke", "blue");

            // 5. Save the modified SVG
            document.Save(finalSvgPath);
        }

        Console.WriteLine($"Saved {finalSvgPath}");
    }
}
