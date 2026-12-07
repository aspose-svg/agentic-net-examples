// Task: Load design_step2.svg, add third stop to linear gradient #lgMulti offset 1 color #FFFFFF via
//       SetAttribute, save design_multi.svg.

// Program.cs
using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";
        const string InputFile = "design_step2.svg";
        const string OutputFile = "design_multi.svg";

        // Ensure the source SVG exists; create a minimal one if it does not.
        if (!File.Exists(InputFile))
        {
            string minimalSvg = $@"<svg xmlns=""{SvgNamespace}"" width=""200"" height=""200"">
    <defs>
        <linearGradient id=""lgMulti"">
            <stop offset=""0%"" stop-color=""#000000"" />
            <stop offset=""50%"" stop-color=""#777777"" />
        </linearGradient>
    </defs>
    <rect width=""200"" height=""200"" fill=""url(#lgMulti)"" />
</svg>";
            File.WriteAllText(InputFile, minimalSvg);
        }

        // Load the existing SVG file
        using (SVGDocument document = new SVGDocument(InputFile))
        {
            // Locate the linear gradient with id="lgMulti"
            Element gradient = document.QuerySelector("linearGradient#lgMulti");
            if (gradient == null)
                throw new InvalidOperationException("Linear gradient with id 'lgMulti' not found.");

            // Create a new <stop> element
            SVGStopElement newStop = (SVGStopElement)document.CreateElementNS(SvgNamespace, "stop");
            // Set required attributes via SetAttribute as the task specifies
            newStop.SetAttribute("offset", "1");
            newStop.SetAttribute("stop-color", "#FFFFFF");

            // Append the new stop to the gradient
            gradient.AppendChild(newStop);

            // Save the modified SVG
            document.Save(OutputFile);
        }

        Console.WriteLine($"Saved {OutputFile}");
    }
}
