using System;
using System.Collections.Generic;
using System.IO;
using Assets.Scripts._4.CORE.GameSystems;
using MergeTwo;
using UnityEngine;

namespace Assets._Project.Features._Systems.MobileNotifications
{
    public sealed class MobileNotificationScriptInfo
    {
        public string Id;
        public string Description;
        public string Action;
        public string TriggerCondition;
        public string TitleKey;
        public string ContentKey;
    }

    public static class MobileNotificationScriptInfoRepository
    {
        public const string NewDayId = "PN002";
        public const string LunchId = "PN003";
        public const string DinnerId = "PN004";
        public const string Recall3DaysId = "PN005";
        public const string Recall7DaysId = "PN006";

        private static readonly Dictionary<string, MobileNotificationScriptInfo> Cache = new Dictionary<string, MobileNotificationScriptInfo>();

        public static MobileNotificationScriptInfo Get(string notificationId)
        {
            EnsureLoaded();
            return Cache.TryGetValue(notificationId, out var info) ? info : null;
        }

        private static void EnsureLoaded()
        {
            if (Cache.Count > 0) return;

            var raw = LoadRawCsv();
            foreach (var row in ParseCsv(raw))
            {
                if (row.Count < 5 || string.Equals(row[0], "ID", StringComparison.OrdinalIgnoreCase))
                    continue;

                var info = new MobileNotificationScriptInfo
                {
                    Id = row[0],
                    Description = row[1],
                    Action = row[2],
                    TriggerCondition = row[3],
                };

                ParseLocalizeField(row[4], info);
                Cache[info.Id] = info;
            }
        }

        private static string LoadRawCsv()
        {
            var projectPath = Path.GetFullPath(Path.Combine(Application.dataPath, "_Project/Features/Systems/MobileNotifications/ScriptInfo.csv"));
            if (File.Exists(projectPath))
                return File.ReadAllText(projectPath);

            return @"ID,Description,Action,Trigger Condition,Localize Key
PN002,New day,Application Pause,""Ngày mai lúc 9:30"",""Title: noti_new_day
Content: noti_new_day_content""
PN003,Lunch time,Application Pause,""Ngày mai lúc 12:30"",""Title: noti_lunch_title
Content: noti_lunch_content""
PN004,Dinner time,Application Pause,""Ngày mai lúc 18:30"",""Title: noti_dinner_title
Content: noti_dinner_content""
PN005,Recall 3 days,Application Pause,""3 ngày không đăng nhập"",""Title: noti_recall3_title
Content: noti_recall3_content""
PN006,Recall 7 days,Application Pause,""7 ngày không đăng nhập"",""Title: noti_recall7_title
Content: noti_recall7_content""";
        }

        private static void ParseLocalizeField(string rawField, MobileNotificationScriptInfo info)
        {
            var lines = rawField.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            for (int index = 0; index < lines.Length; index++)
            {
                var line = lines[index].Trim();
                if (line.StartsWith("Title:", StringComparison.OrdinalIgnoreCase))
                    info.TitleKey = line.Substring("Title:".Length).Trim();
                else if (line.StartsWith("Content:", StringComparison.OrdinalIgnoreCase))
                    info.ContentKey = line.Substring("Content:".Length).Trim();
            }
        }

        private static List<List<string>> ParseCsv(string raw)
        {
            var rows = new List<List<string>>();
            var row = new List<string>();
            var cell = string.Empty;
            var inQuotes = false;

            for (int i = 0; i < raw.Length; i++)
            {
                var ch = raw[i];
                if (ch == '"')
                {
                    if (inQuotes && i + 1 < raw.Length && raw[i + 1] == '"') { cell += '"'; i++; }
                    else inQuotes = !inQuotes;
                    continue;
                }
                if (ch == ',' && !inQuotes) { row.Add(cell); cell = string.Empty; continue; }
                if ((ch == '\n' || ch == '\r') && !inQuotes)
                {
                    if (ch == '\r' && i + 1 < raw.Length && raw[i + 1] == '\n') i++;
                    row.Add(cell); rows.Add(row);
                    row = new List<string>(); cell = string.Empty;
                    continue;
                }
                cell += ch;
            }

            if (cell.Length > 0 || row.Count > 0) { row.Add(cell); rows.Add(row); }
            return rows;
        }
    }

    public static class MobileNotificationRules
    {
        public static void RegisterPauseNotifications()
        {
            RegisterFixedLocalTomorrow(MobileNotificationScriptInfoRepository.NewDayId, 9, 30);
            RegisterFixedLocalTomorrow(MobileNotificationScriptInfoRepository.LunchId, 12, 30);
            RegisterFixedLocalTomorrow(MobileNotificationScriptInfoRepository.DinnerId, 18, 30);
            RegisterRecallDay(MobileNotificationScriptInfoRepository.Recall3DaysId, 3, 9, 30);
            RegisterRecallDay(MobileNotificationScriptInfoRepository.Recall7DaysId, 7, 9, 30);
        }

        public static NotificationContentTemplate CreateContentTemplate(string notificationId)
        {
            var info = MobileNotificationScriptInfoRepository.Get(notificationId);
            if (info == null) return new NotificationContentTemplate();

            return new NotificationContentTemplate()
                .WithTitleKey(info.TitleKey)
                .WithBodyKey(info.ContentKey);
        }

        private static void RegisterFixedLocalTomorrow(string notificationId, int hour, int minute)
        {
            var now = DateTime.Now;
            var tomorrow = now.Date.AddDays(1).AddHours(hour).AddMinutes(minute);
            MobileNotificationService.RegisterOrReplace(
                notificationId,
                new NotificationDefinition(notificationId)
                    .WithContent(CreateContentTemplate(notificationId))
                    .WithSchedule(() => NotificationScheduleRequest.CreateFireAtLocal(tomorrow)));
        }

        private static void RegisterRecallDay(string notificationId, int days, int hour, int minute)
        {
            var target = DateTime.Now.Date.AddDays(days).AddHours(hour).AddMinutes(minute);
            MobileNotificationService.RegisterOrReplace(
                notificationId,
                new NotificationDefinition(notificationId)
                    .WithContent(CreateContentTemplate(notificationId))
                    .WithSchedule(() => NotificationScheduleRequest.CreateFireAtLocal(target)));
        }

        private static void RegisterReminderBeforeEnd(string notificationId, long endUnixTime, long remindBeforeSeconds, Func<bool> enabledPredicate)
        {
            if (enabledPredicate != null && !enabledPredicate.Invoke())
            {
                MobileNotificationService.Stop(notificationId);
                return;
            }

            var fireAt = endUnixTime - remindBeforeSeconds;
            var delay = fireAt - TimeManager.GetNow();
            if (delay <= 0) { MobileNotificationService.Stop(notificationId); return; }

            MobileNotificationService.RegisterOrReplace(
                notificationId,
                new NotificationDefinition(notificationId)
                    .WithContent(CreateContentTemplate(notificationId))
                    .WithEnabledPredicate(enabledPredicate)
                    .WithSchedule(() => NotificationScheduleRequest.CreateDelay(delay)));
        }
    }
}
