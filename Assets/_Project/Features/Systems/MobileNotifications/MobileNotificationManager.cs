namespace Assets._Project.Features._Systems.MobileNotifications
{
    public static class MobileNotificationManager
    {
        public static void Init()
        {
            MobileNotificationService.Initialize();
        }

        public static void RegisterOrReplace(string notificationId, RuntimeNotificationRequest request)
        {
            MobileNotificationService.RegisterOrReplace(notificationId, request);
        }

        public static void RegisterOrReplace(
            string notificationId,
            string title,
            string content,
            long delaySeconds,
            bool loop = false,
            long loopDurationSeconds = 0,
            string[] triggerEvents = null,
            NotificationPayload payload = null,
            NotificationPlatformOptions platformOptions = null)
        {
            MobileNotificationService.RegisterOrReplace(
                notificationId,
                title,
                content,
                delaySeconds,
                loop,
                loopDurationSeconds,
                triggerEvents,
                payload,
                platformOptions);
        }

        public static void Stop(string notificationId)
        {
            MobileNotificationService.Stop(notificationId);
        }

        public static NotificationPermissionStatus RefreshPermissionStatus()
        {
            return MobileNotificationService.RefreshPermissionStatus();
        }

        public static NotificationPermissionStatus GetPermissionStatus()
        {
            return MobileNotificationService.GetPermissionStatus();
        }

        public static bool AreNotificationsEnabledBySystem()
        {
            return GetPermissionStatus() == NotificationPermissionStatus.Granted;
        }

        public static bool OpenAppNotificationSettings()
        {
            return MobileNotificationService.OpenAppNotificationSettings();
        }
    }
}
