using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

class Programm
{
    public static void Fullcsreen()
    {
        string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string settingsPath = Path.Combine(
            localAppData,
            @"Packages\Microsoft.WindowsTerminal_8wekyb3d8bbwe\LocalState\settings.json"
        );

        if (File.Exists(settingsPath))
        {
            string jsonString = File.ReadAllText(settingsPath);

            // Allow trailing commas and comments just in case Windows Terminal added any
            var docOptions = new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };
            JsonNode root = JsonNode.Parse(jsonString, documentOptions: docOptions)!;
            root["firstWindowPreference"] = "persistedLayoutAndContent";
            // Set to "fullscreen" or "maximized"
            root["launchMode"] = "maximized";
           

            var writeOptions = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(settingsPath, root.ToJsonString(writeOptions));
        }
    }

    public static void Default()
    {
        string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string settingsPath = Path.Combine(
            localAppData,
            @"Packages\Microsoft.WindowsTerminal_8wekyb3d8bbwe\LocalState\settings.json"
        );

        if (File.Exists(settingsPath))
        {
            string jsonString = File.ReadAllText(settingsPath);

            // Allow trailing commas and comments just in case Windows Terminal added any
            var docOptions = new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };
            JsonNode root = JsonNode.Parse(jsonString, documentOptions: docOptions)!;

            // Set to "fullscreen" or "maximized"
            root["launchMode"] = "default";

            root["firstWindowPreference"] = "defaultProfile";

            var writeOptions = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(settingsPath, root.ToJsonString(writeOptions));

        }
    }
}

