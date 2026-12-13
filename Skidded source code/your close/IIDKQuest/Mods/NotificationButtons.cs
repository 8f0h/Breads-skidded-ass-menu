using IIDKQuest.Notifications;
using static IIDKQuest.Settings;

namespace IIDKQuest.Mods
{
    internal static class Loadnotis
    {
        private static bool loaded;

        public static void loadem()
        {
            disableNotifications = false;
            NotifiLib.IsEnabled = true;
            if (loaded)
            {
                return;
            }
            loaded = true;
            NotifiLib.SendNotification("<color=grey>[</color><color=green>NOTIFY</color><color=grey>]</color> <color=white>Notifications enabled.</color>");
        }

        public static void fuckem()
        {
            NotifiLib.ClearAllNotifications();
        }
    }

    internal static class CoustmMOTD
    {
        private static bool shown;

        public static void Motd()
        {
            if (shown)
            {
                return;
            }
            shown = true;
            NotifiLib.SendNotification("<color=grey>[</color><color=cyan>MOTD</color><color=grey>]</color> <color=white>Breads Skidded ass menu loaded.</color>");
        }
    }
}
