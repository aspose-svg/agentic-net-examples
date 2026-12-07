// Task: Load an SVG, add the comment "Generated locally", and save the updated SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Input and output file names (relative to the working directory)
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Create a comment node with the desired text
            var comment = document.CreateComment("Generated locally");

            // Append the comment to the root <svg> element
            document.RootElement.AppendChild(comment);

            // Save the updated SVG document
            document.Save(outputPath);
        }

        // Inform the user about the generated file
        Console.WriteLine("Saved output.svg");
    }
}
