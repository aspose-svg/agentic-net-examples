// Task: Parse HEX #ABCDEF with Color.FromString, convert its components to the HSL color model, include the
//       color's alpha value, and write an HSLA string to a local text report.

using System;
using System.IO;
using Aspose.Svg.Drawing; // Color class

class Program
{
    static void Main()
    {
        // Parse the HEX color string using Aspose.Svg.Drawing.Color.FromString
        Color color = Color.FromString("#ABCDEF");

        // Extract HSL components and alpha
        float hue = color.GetHue();                 // 0‑360 degrees
        float saturation = color.GetSaturation();   // 0‑1
        float lightness = color.GetLuminosity();    // 0‑1
        float alpha = color.Alpha;                  // 0‑1

        // Build an HSLA CSS string (hsla(h, s%, l%, a))
        string hsla = $"hsla({hue:F0}, {saturation * 100:F0}%, {lightness * 100:F0}%, {alpha:F2})";

        // Write the HSLA string to a local text report
        const string reportFile = "color_report.txt";
        File.WriteAllText(reportFile, hsla);

        // Inform the user
        Console.WriteLine($"Saved {reportFile}");
    }
}
