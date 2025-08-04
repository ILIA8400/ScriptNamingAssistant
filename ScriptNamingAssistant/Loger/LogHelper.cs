using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace ScriptNamingAssistant.Loger
{
    public static class LogHelper
    {
        private static readonly string logFilePath = "Logs\\unrecognized_files.json";

        public static void Log(LogContent logContent)
        {
            try
            {
                var fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, logFilePath);
                var dir = Path.GetDirectoryName(fullPath);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                List<LogContent> logs;

                if (File.Exists(fullPath))
                {
                    var existingContent = File.ReadAllText(fullPath);
                    logs = JsonConvert.DeserializeObject<List<LogContent>>(existingContent) ?? new List<LogContent>();
                }
                else
                {
                    logs = new List<LogContent>();
                }

                logs.Add(logContent);

                var updatedJson = JsonConvert.SerializeObject(logs, Formatting.Indented);
                File.WriteAllText(fullPath, updatedJson);
            }
            catch (Exception ex)
            {
                // Silently ignore logging failures (do not interrupt main process)
            }
        }
    }

}
