using Microsoft.Extensions.Logging;

using System;
using Newtonsoft.Json;
using ViewModels;

namespace Logger
{
    public class CustomLogger : ICustomLogger
    {
        // NOTE: registered as a SINGLETON, so this type MUST be stateless. It used to
        // stash each call's CorrelationId/Message/Properties/etc. in instance fields and
        // serialize from them, which let concurrent requests overwrite each other's data
        // (corrupted log lines, mid-serialization throws) and pinned the last logged
        // object graph. Every log line is now built purely from method-local state.
        private const string ApplicationName = "RAB Officer Information Management System";

        private static readonly JsonSerializerSettings JsonSettings =
            new() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore };

        private readonly ILogger<CustomLogger> _logger;
        public CustomLogger(ILogger<CustomLogger> logger)
        {
            _logger = logger;
        }

        private static string BuildCommonLog(CustomLog log, string logLevel)
        {
            var loggerInfo = new LoggerInfo
            {
                CorrelationId = log.CorrelationId,
                FunctionName = log.FunctionName,
                Message = log.Message,
                StatusCode = log.Status,
                LogLevel = logLevel,
                Timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                ApplicationName = ApplicationName,
                StackTrace = log.StackTrace
            };

            string jsonString = JsonConvert.SerializeObject(loggerInfo, JsonSettings);
            jsonString = jsonString.Replace(Convert.ToString((char)34), "").Replace("{", "").Replace("}", "");
            string propertiesJson = JsonConvert.SerializeObject(log.Properties, JsonSettings);
            return jsonString + " Properties:" + propertiesJson;
        }

        public void Information(CustomLog log) => _logger.LogInformation(BuildCommonLog(log, LogLevels.Infomration));

        public void Debug(CustomLog log) => _logger.LogDebug(BuildCommonLog(log, LogLevels.Debug));

        public void Warning(CustomLog log) => _logger.LogWarning(BuildCommonLog(log, LogLevels.Warning));

        public void Error(CustomLog log) => _logger.LogError(BuildCommonLog(log, LogLevels.Error));
    }
    public static class LogLevels
    {
        public static string Infomration { get; } = "Information";
        public static string Debug { get; } = "Debug";
        public static string Warning { get; } = "Warning";
        public static string Error { get; } = "Error";

    }
    internal class LoggerInfo
    {
        public string Timestamp { get; set; }
        public string LogLevel { get; set; }
        public string ApplicationName { get; set; }
        public string CorrelationId { get; set; }
        public string StatusCode { get; set; }
        public string FunctionName { get; set; }
        public string Message { get; set; }
        public string StackTrace { get; set; } = "";
    }
    public class CustomLog
    {
        public string CorrelationId { get; set; }
        public string Message { get; set; }
        public string FunctionName { get; set; }
        public object Properties { get; set; }
        public string StackTrace { get; set; }
        public string Status { get; set; }
    }
  

}
