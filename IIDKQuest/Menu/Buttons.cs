using IIDKQuest.Classes;
using IIDKQuest.Mods;
using Photon.Pun;
using System;
using System.Collections.Generic;
using static IIDKQuest.Settings;

namespace IIDKQuest.Menu
{
    internal class Buttons
    {
        public static readonly string[] categoryNames = new string[]
        {
            "Main", // 0
            "Settings", // 1
            "Menu Settings", // 2
            "Movement Settings", // 3
            "Projectile Settings", // 4
            "Soundboard", // 5
            "Sound Library", // 6
            "Sound Spammers", // 7
            "Overpowered", // 8
            "Themes", // 9
            "Gorilla Tag Horror", // 10
            "Achievements", // 11
            "Plugin Settings", // 12
            "Name", // 13
            "PhotonBots" // 14
        };

        public static string CurrentCategoryName
        {
            get { return categoryNames[Main.buttonsType]; }
            set
            {
                int index = GetCategory(value);
                if (index >= 0)
                {
                    Main.buttonsType = index;
                    Main.pageNumber = 0;
                }
            }
        }

        public static int GetCategory(string name)
        {
            return Array.IndexOf(categoryNames, name);
        }

        // PluginManager appends plugin buttons at runtime; arrays are rebuilt, never mutated in place.
        public static void AddButton(int category, ButtonInfo button)
        {
            if (category < 0 || category >= buttons.Length || button == null) return;
            List<ButtonInfo> list = new List<ButtonInfo>(buttons[category]);
            list.Add(button);
            buttons[category] = list.ToArray();
        }

        public static ButtonInfo[][] buttons = new ButtonInfo[][]
        {
            new ButtonInfo[] { // Main Mods
                new ButtonInfo { buttonText = "Settings", method =() => SettingsMods.EnterSettings(), isTogglable = false, toolTip = "Opens the main settings page for the menu."},
                new ButtonInfo { buttonText = "Soundboard", method =() => Soundboard.LoadSoundboard(), isTogglable = false, toolTip = "Opens the soundboard page for the menu."},
                new ButtonInfo { buttonText = "Sound Spammers", method =() => CurrentCategoryName = "Sound Spammers", isTogglable = false, toolTip = "Opens the sound spammers mods page for the menu."},
                new ButtonInfo { buttonText = "Movement", method =() => SettingsMods.MovementSettings(), isTogglable = false, toolTip = "Opens the movement mods page for the menu."},
                new ButtonInfo { buttonText = "Overpowered", method =() => SettingsMods.OverpoweredSettings(), isTogglable = false, toolTip = "Opens the overpowered mods page for the menu."},
                new ButtonInfo { buttonText = "Name", method =() => CurrentCategoryName = "Name", isTogglable = false, toolTip = "Opens the name mods page for the menu."},
                new ButtonInfo { buttonText = "Photon bots", method =() => CurrentCategoryName = "PhotonBots", isTogglable = false, toolTip = "Opens the photon bots page for the menu."},
                new ButtonInfo { buttonText = "Achievements", method =() => Managers.AchievementManager.EnterAchievementTab(), isTogglable = false, toolTip = "Opens the achievements page for the menu."},
                new ButtonInfo { buttonText = "Search", method =() => Managers.KeyboardManager.Search(), isTogglable = false, toolTip = "Opens the search keyboard. Press the keyboard keybind to close."},
            },

            new ButtonInfo[] { // Settings
                new ButtonInfo { buttonText = "<color=red>Exit</color>", method =() => Global.ReturnHome(), isTogglable = false, toolTip = "Returns to the main page of the menu."},
                new ButtonInfo { buttonText = "Menu", method =() => SettingsMods.MenuSettings(), isTogglable = false, toolTip = "Opens the settings for the menu."},
                new ButtonInfo { buttonText = "Themes", method =() => CurrentCategoryName = "Themes", isTogglable = false, toolTip = "Opens the theme picker for the menu."},
                new ButtonInfo { buttonText = "Notifications", method = () => Loadnotis.loadem(), disableMethod = () => Loadnotis.fuckem(), enabled = true, isTogglable = true, toolTip = "Notifications for the menu." },
                new ButtonInfo { buttonText = "Clear Notifications", method = () => Loadnotis.fuckem(), isTogglable = false, toolTip = "CLears notifications for the menu." },
                new ButtonInfo { buttonText = "Projectile", method =() => SettingsMods.ProjectileSettings(), isTogglable = false, toolTip = "Opens the projectile settings for the menu."},
                new ButtonInfo { buttonText = "MOTD", method = () => CoustmMOTD.Motd(), disableMethod = () => Loadnotis.fuckem(), enabled = true, toolTip = "MOTD for the menu." },
                new ButtonInfo { buttonText = "Plugin Settings", method =() => Managers.PluginManager.EnterPluginSettings(), isTogglable = false, toolTip = "Opens the plugin loader settings page for the menu."},
            },

            new ButtonInfo[] { // Menu Settings
                new ButtonInfo { buttonText = "<color=red>Exit</color>", method =() => SettingsMods.EnterSettings(), isTogglable = false, toolTip = "Returns to the main settings page for the menu."},
                new ButtonInfo { buttonText = "Right Hand", enableMethod =() => SettingsMods.RightHand(), disableMethod =() => SettingsMods.LeftHand(), toolTip = "Puts the menu on your right hand."},
                new ButtonInfo { buttonText = "Disconnect", method =() => PhotonNetwork.Disconnect(), isTogglable = false, toolTip = "Opens the settings for the menu."},
                new ButtonInfo { buttonText = "home", method =() => Global.ReturnHome(), isTogglable = false, toolTip = "Returns to the main page of the menu."},
            },

            new ButtonInfo[] { // Movement Settings
                new ButtonInfo { buttonText = "<color=red>Exit</color>", method =() => Global.ReturnHome(), isTogglable = false, toolTip = "Returns to the main page of the menu."},

                new ButtonInfo { buttonText = "Platforms <color=grey>[</color><color=cyan>G</color><color=grey>]</color>", method =() => Movement.Platforms(), isTogglable = true, toolTip = "Lets you walk on air while holding grip." },
                new ButtonInfo { buttonText = "Trigger Platforms <color=grey>[</color><color=cyan>T</color><color=grey>]</color>", method =() => Movement.TriggerPlatforms(), isTogglable = true, toolTip = "Lets you walk on air while holding trigger." },
                new ButtonInfo { buttonText = "Invisable Platforms <color=grey>[</color><color=cyan>G</color><color=grey>]</color>", method =() => Movement.InvisablePlatforms(), isTogglable = true, toolTip = "Lets you walk on air while holding grip." },
                new ButtonInfo { buttonText = "Frozone <color=grey>[</color><color=cyan>G</color><color=grey>]</color>", method =() => Movement.Frozone(), isTogglable = true, toolTip = "Spawns slippery blocks under your hands using <color=cyan>grip</color>." },
                new ButtonInfo { buttonText = "Platform Spam <color=grey>[</color><color=cyan>G</color><color=grey>]</color>", method = Movement.PlatformSpam, toolTip = "Spawns legacy platforms rapidly at your hand for those who have networked platforms."},
                new ButtonInfo { buttonText = "Platform Gun", method = Movement.PlatformGun, toolTip = "Spawns legacy platforms rapidly wherever your hand desires for those who have networked platforms."},

                new ButtonInfo { buttonText = "Fly <color=grey>[</color><color=cyan>A</color><color=grey>]</color>", method =() => Movement.Fly(), isTogglable = true, toolTip = "Lets you fly while holding your right primary." },
                new ButtonInfo { buttonText = "Trigger Fly <color=grey>[</color><color=cyan>RT</color><color=grey>]</color>", method =() => Movement.TriggerFly(), isTogglable = true, toolTip = "Lets you fly while holding your right trigger." },
                new ButtonInfo { buttonText = "Noclip Fly <color=grey>[</color><color=cyan>A</color><color=grey>]</color>", method =() => Movement.NoClipFly(), isTogglable = true, toolTip = "Lets you fly while holding your right trigger." },
                new ButtonInfo { buttonText = "Bark Fly <color=grey>[</color><color=cyan>J</color><color=grey>]</color>", method = Movement.BarkFly, toolTip = "Acts like the fly that Bark has. Credits to KyleTheScientist."},
                new ButtonInfo { buttonText = "Excel Fly", method =() => Movement.ExcelFly(), isTogglable = true, toolTip = "Lets you fly like iron man."  },
                new ButtonInfo { buttonText = "Slingshot Fly <color=grey>[</color><color=cyan>A</color><color=grey>]</color>", method =() => Movement.SlingShotFly(), isTogglable = true, toolTip = "Lets you fly like a slingshot while hold your right primary." },
                new ButtonInfo { buttonText = "Fly Towards Gun", method = Movement.FlyTowardsGun, toolTip = "Sends your character towards whoever your hand desires."},

                new ButtonInfo { buttonText = "Dash <color=grey>[</color><color=cyan>A</color><color=grey>]</color>", method = Movement.Dash, toolTip = "Flings your character forwards when pressing <color=cyan>A</color>."},
                new ButtonInfo { buttonText = "Reverse Velocity <color=grey>[</color><color=cyan>A</color><color=grey>]</color>", method = Movement.ReverseVelocity, toolTip = "Reverses your current velocity when you press <color=cyan>A</color>."},
                new ButtonInfo { buttonText = "Bird Fly", method = Movement.BirdFly, toolTip = "Makes you fly like a bird when you flap your wings."},

                new ButtonInfo { buttonText = "Drive <color=grey>[</color><color=cyan>J</color><color=grey>]</color>", method = Movement.Drive, toolTip = "Lets you drive around in your invisible car. Use the <color=cyan>joystick</color> to move."},
                new ButtonInfo { buttonText = "Hard Drive <color=grey>[</color><color=cyan>J</color><color=grey>]</color>", overlapText = "Sticky Drive <color=grey>[</color><color=cyan>J</color><color=grey>]</color>", method = Movement.HardDrive, toolTip = "Similar to drive, but locks you to the ground."},

                new ButtonInfo { buttonText = "Long Arms", method =() => Movement.LongArms(false), disableMethod =() => Movement.LongArms(true), isTogglable = true, toolTip = "Gives you long arms." },

                new ButtonInfo { buttonText = "No Tag Freeze", method =() => Movement.NoTagFreeze(0), isTogglable = true, toolTip = "Removes the tag freeze you get when you get tagged." },
                new ButtonInfo { buttonText = "Force Tag Freeze", method =() => Movement.NoTagFreeze(1), disableMethod =() => Movement.NoTagFreeze(0),  isTogglable = true, toolTip = "Lets you act like you have tag freeze." },

                new ButtonInfo { buttonText = "NoClip <color=grey>[</color><color=cyan>RT</color><color=grey>]</color>", method =() => Movement.NoClip(Utility.RightTrigger), disableMethod =() => Movement.NoClip(false), isTogglable = true, toolTip = "Removes object colliders when you hold right trigger." },
                new ButtonInfo { buttonText = "Up And Down", method = Movement.UpAndDown, toolTip = "Makes you go up when holding your <color=cyan>trigger</color>, and down when holding your <color=cyan>grip</color>."},
                new ButtonInfo { buttonText = "Left And Right", method = Movement.LeftAndRight, toolTip = "Makes you go left when holding your <color=cyan>trigger</color>, and right when holding your <color=cyan>grip</color>."},
                new ButtonInfo { buttonText = "Forwards And Backwards", method = Movement.ForwardsAndBackwards, toolTip = "Makes you go forwards when holding your <color=cyan>trigger</color>, and backwards when holding your <color=cyan>grip</color>."},

                new ButtonInfo { buttonText = "Long Jump <color=grey>[</color><color=cyan>A</color><color=grey>]</color>", overlapText = "Playspace Abuse <color=grey>[</color><color=cyan>A</color><color=grey>]</color>", method = Movement.PlayspaceAbuse, toolTip = "Makes you look like you're legitimately long jumping when holding <color=cyan>A</color>."},

                new ButtonInfo { buttonText = "SpeedBoost", method =() => Movement.Speedboost(), isTogglable = true, toolTip = "Gives you a speed boost." },
                new ButtonInfo { buttonText = "Mosa Boost", method =() => Movement.Mosaboost(), isTogglable = true, toolTip = "Gives you a slight speed boost." },

                new ButtonInfo { buttonText = "TP Gun", method =() => Movement.TPGun(), isTogglable = true, toolTip = "Lets you teleport with a gun."  },
                new ButtonInfo { buttonText = "Car Monke <color=grey>[</color><color=cyan>T</color><color=grey>]</color>", method =() => Movement.CarMonke(), isTogglable = true, toolTip = "Drive around while holding your triggers." },
                new ButtonInfo { buttonText = "Follow Player Gun", method =() => Movement.FollowPlayerGun(), disableMethod = Utility.FixGhostRig, isTogglable = true, toolTip = "Lets you follow someone with a gun." },

                new ButtonInfo { buttonText = "Low Gravity", method = Movement.LowGravity, toolTip = "Makes gravity lower on your character."},
                new ButtonInfo { buttonText = "Zero Gravity", method = Movement.ZeroGravity, toolTip = "Disables gravity on your character."},
                new ButtonInfo { buttonText = "High Gravity", method = Movement.HighGravity, toolTip = "Makes gravity higher on your character."},
                new ButtonInfo { buttonText = "Reverse Gravity", method = Movement.ReverseGravity, disableMethod = Movement.UnflipCharacter, toolTip = "Reverses gravity on your character."},

                new ButtonInfo { buttonText = "Wall Walk <color=grey>[</color><color=cyan>G</color><color=grey>]</color>", method = Movement.WallWalk, toolTip = "Makes you get brought towards any wall you touch when holding <color=cyan>grip</color>."},

                new ButtonInfo { buttonText = "Checkpoint <color=grey>[</color><color=cyan>G</color><color=grey>]</color>", method =() => Movement.Checkpoint(), isTogglable = true, toolTip = "Lets you a place a checkpoint to go back to later." },
                new ButtonInfo { buttonText = "C4 <color=grey>[</color><color=cyan>G</color><color=grey>]</color>", method =() => Movement.C4(), isTogglable = true, toolTip = "Lets you a place a checkpoint to go back to later." },

                new ButtonInfo { buttonText = "Disable Body Collider", method =() => GorillaTagger.Instance.bodyCollider.enabled = false, disableMethod =() => GorillaTagger.Instance.bodyCollider.enabled = true, toolTip = "Disables your body's collider."},
                new ButtonInfo { buttonText = "Disable Head Collider", method =() => GorillaTagger.Instance.headCollider.enabled = false, disableMethod =() => GorillaTagger.Instance.headCollider.enabled = true, toolTip = "Disables your head's collider."},

                new ButtonInfo { buttonText = "Change Fly Speed", method =() => Movement.ChangeFlySpeed(), disableMethod =() => Movement.ChangeFlySpeed(false), overlapText = "Change Fly Speed <color=grey>[<color=cyan>Very Slow</color>]</color>", isTogglable = false, toolTip = "Changes the current fly speed." },
                new ButtonInfo { buttonText = "Change Fly Speed Down", method =() => Movement.ChangeFlySpeed(false), isTogglable = false, toolTip = "Lowers the current fly speed." },
                new ButtonInfo { buttonText = "Change Arm Length", method =() => Movement.ChangeArmLength(), disableMethod =() => Movement.ChangeArmLength(false), overlapText = "Change Arm Length <color=grey>[<color=cyan>Steam</color>]</color>", isTogglable = false, toolTip = "Changes your arm length." },
                new ButtonInfo { buttonText = "Change Arm Length Down", method =() => Movement.ChangeArmLength(false), isTogglable = false, toolTip = "Shortens your arm length." },
            },

            new ButtonInfo[] { // Projectile Settings
                new ButtonInfo { buttonText = "<color=red>Exit</color>", method =() => SettingsMods.MenuSettings(), isTogglable = false, toolTip = "Opens the settings for the menu."},
            },

            new ButtonInfo[] { // Soundboard
                new ButtonInfo { buttonText = "Exit Soundboard", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns you to main menu."},
            },

            new ButtonInfo[] { // Sound Library
                new ButtonInfo { buttonText = "Exit Sound Library", method =() => Soundboard.LoadSoundboard(), isTogglable = false, toolTip = "Returns you back to the soundboard."},
            },

            new ButtonInfo[] { // Sound Spammers
                new ButtonInfo { buttonText = "Exit Spammers", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page of the menu."},

                new ButtonInfo { buttonText = "Hand Tap Spam <color=grey>[</color><color=cyan>G</color><color=grey>]</color>", method =() => Spammers.HandTapSpam(), isTogglable = true, toolTip = "Lets you spam a sound while holding <color=grey>[</color><color=cyan>G</color><color=grey>]</color>."},
                new ButtonInfo { buttonText = "Bark Spam <color=grey>[</color><color=cyan>G</color><color=grey>]</color>", method =() => Spammers.BarkSpam(), isTogglable = true, toolTip = "Lets you spam a sound while holding <color=grey>[</color><color=cyan>G</color><color=grey>]</color>."},
                new ButtonInfo { buttonText = "Crystal Spam <color=grey>[</color><color=cyan>G</color><color=grey>]</color>", method =() => Spammers.CrystalSpam(), isTogglable = true, toolTip = "Lets you spam a sound while holding <color=grey>[</color><color=cyan>G</color><color=grey>]</color>."},
                new ButtonInfo { buttonText = "Metal Spam <color=grey>[</color><color=cyan>G</color><color=grey>]</color>", method =() => Spammers.MetalSpam(), isTogglable = true, toolTip = "Lets you spam a sound while holding <color=grey>[</color><color=cyan>G</color><color=grey>]</color>."},
                new ButtonInfo { buttonText = "Glass Spam <color=grey>[</color><color=cyan>G</color><color=grey>]</color>", method =() => Spammers.GlassSpam(), isTogglable = true, toolTip = "Lets you spam a sound while holding <color=grey>[</color><color=cyan>G</color><color=grey>]</color>."},
                new ButtonInfo { buttonText = "Snow Step Spam <color=grey>[</color><color=cyan>G</color><color=grey>]</color>", method =() => Spammers.SnowStepSpam(), isTogglable = true, toolTip = "Lets you spam a sound while holding <color=grey>[</color><color=cyan>G</color><color=grey>]</color>."},
                new ButtonInfo { buttonText = "Leaf Crunch Spam <color=grey>[</color><color=cyan>G</color><color=grey>]</color>", method =() => Spammers.LeafCrunchSpam(), isTogglable = true, toolTip = "Lets you spam a sound while holding <color=grey>[</color><color=cyan>G</color><color=grey>]</color>."},
                new ButtonInfo { buttonText = "Random Spam <color=grey>[</color><color=cyan>G</color><color=grey>]</color>", method =() => Spammers.RandomSpam(), isTogglable = true, toolTip = "Lets you spam a sound while holding <color=grey>[</color><color=cyan>G</color><color=grey>]</color>."},

                new ButtonInfo { buttonText = "Sound ID +", method = Spammers.IncreaseSoundID, isTogglable = false, toolTip = "Increases the Sound ID of the Custom Sound Spam."},
                new ButtonInfo { buttonText = "Sound ID -", method = Spammers.DecreaseSoundID, isTogglable = false, toolTip = "Decreases the Sound ID of the Custom Sound Spam."},
                new ButtonInfo { buttonText = "Custom Sound Spam", overlapText = "Custom Sound Spam <color=grey>[</color><color=cyan>0</color><color=grey>]</color>", method = Spammers.CustomSoundSpam, isTogglable = true, toolTip = "Plays the selected sound while holding <color=grey>[</color><color=cyan>G</color><color=grey>]</color>."},
            },

            new ButtonInfo[] { // Overpowered
                new ButtonInfo { buttonText = "<color=red>Exit</color>", method =() => Global.ReturnHome(), isTogglable = false, toolTip = "Returns to the main page of the menu." },

                new ButtonInfo { buttonText = "Set Master", method =() => Utility.MakeMeMaster(), isTogglable = false, toolTip = "Sets you as master client." },
                new ButtonInfo { buttonText = "Always Set Master", method =() => Overpowered.AlawysMaster(), isTogglable = true, toolTip = "Always sets you as master no matter who tries to take it." },

                new ButtonInfo { buttonText = "Rig Spam <color=grey>[</color><color=cyan>RT</color><color=grey>]</color>", method =() => Overpowered.RigSpam(), isTogglable = true, toolTip = "Lets you spam rigs." },

                new ButtonInfo { buttonText = "Material Spam All", method =() => Overpowered.MatSpamAll(), isTogglable = true, toolTip = "Lets you spaz out the infection material on others." },
                new ButtonInfo { buttonText = "Material Spam Gun", method =() => Overpowered.MatSpamGun(), isTogglable = true, toolTip = "Lets you spaz out the infection material on who you shoot." },

                new ButtonInfo { buttonText = "Kick Gun <color=grey>[</color><color=cyan>Stump</color><color=grey>]</color>", method =() => Overpowered.KickGun(), isTogglable = true, toolTip = "Lets you kick someone with a gun in stump." },
                new ButtonInfo { buttonText = "Kick All <color=grey>[</color><color=cyan>Stump</color><color=grey>]</color>", method =() => Overpowered.KickAll(), isTogglable = true, toolTip = "Lets you kick everyone in stump." },

                new ButtonInfo { buttonText = "Disable Network Triggers <color=grey>[</color><color=cyan>SS</color><color=grey>]</color>", method =() => Overpowered.DisableNetworkTriggersSS(), isTogglable = false, toolTip = "Disables the network triggers, allowing people to join every map without getting disconnected." },
                new ButtonInfo { buttonText = "Enable Network Triggers <color=grey>[</color><color=cyan>SS</color><color=grey>]</color>", method =() => Overpowered.EnableNetworkTriggersSS(), isTogglable = false, toolTip = "Enables the network triggers, making people get disconnected when joining new maps." },

                new ButtonInfo { buttonText = "Create Symbol Name Public", method =() => Overpowered.CreatePublic("<>{][]()@.,/?!"), isTogglable = false, toolTip = "Creates a public room with a symbols as the name." },
                new ButtonInfo { buttonText = "Create Dot Name Public", method =() => Overpowered.CreatePublic("."), isTogglable = false, toolTip = "Creates a public room with a dot name." },
                new ButtonInfo { buttonText = "Create Short Name Public", method =() => Overpowered.CreatePublic("1"), isTogglable = false, toolTip = "Creates a public room with a short name." },
                new ButtonInfo { buttonText = "Create Long Name Public", method =() => Overpowered.LongNamePub(), isTogglable = false, toolTip = "Creates a public room with a long name." },
                new ButtonInfo { buttonText = "Create Modded Public", method =() => Overpowered.CreatePublic("\n\n\n\nMODDED\n\n\n\n"), isTogglable = false, toolTip = "Creates a public room that is modded." },
                new ButtonInfo { buttonText = "Create Bread Public", method =() => Overpowered.CreatePublic("\n\nBREAD ON TOP\n\n\n"), isTogglable = false, toolTip = "Creates a public room that says bread on top." },

                new ButtonInfo { buttonText = "Create 255 Player Room", method =() => Overpowered.CreatePublic(255), isTogglable = false, toolTip = "Creates a public room that has max players allowed." },
                new ButtonInfo { buttonText = "Create 1 Player Room", method =() => Overpowered.CreatePublic(1), isTogglable = false, toolTip = "Creates a public room that has 1 players allowed." },
                new ButtonInfo { buttonText = "Create 5 Player Room", method =() => Overpowered.CreatePublic(5), isTogglable = false, toolTip = "Creates a public room that has 5 players allowed." },
                new ButtonInfo { buttonText = "Create 50 Player Room", method =() => Overpowered.CreatePublic(50), isTogglable = false, toolTip = "Creates a public room that has 50 players allowed." },
                new ButtonInfo { buttonText = "Create 100 Player Room", method =() => Overpowered.CreatePublic(100), isTogglable = false, toolTip = "Creates a public room that has 100 players allowed." },

                new ButtonInfo { buttonText = "Lag Gun", method =() => Overpowered.LagGun(), isTogglable = true, toolTip = "Lets you lag someone you shoot at." },
                new ButtonInfo { buttonText = "Lag All <color=grey>[</color><color=cyan>RT</color><color=grey>]</color>", method =() => Overpowered.LagAll(), isTogglable = true, toolTip = "Lets you lag all while holding trigger." },

                new ButtonInfo { buttonText = "Crash Gun", method =() => Overpowered.CrashGun(), isTogglable = true, toolTip = "Lets you crash someone you shoot at." },
                new ButtonInfo { buttonText = "Crash Gun V2", method =() => Overpowered.CrashGunV2(), isTogglable = true, toolTip = "Lets you crash someone you shoot at." },
                new ButtonInfo { buttonText = "Crash Gun V3", overlapText = "Insta Crash Gun", method =() => Overpowered.CrashGunV3(), isTogglable = true, toolTip = "Lets you crash someone you shoot at." },
                new ButtonInfo { buttonText = "Crash Gun V4", method =() => Overpowered.CrashGunV4(), isTogglable = true, toolTip = "Lets you crash someone you shoot at." },
                new ButtonInfo { buttonText = "Crash Gun V5", method =() => Overpowered.CrashGunV5(), isTogglable = true, toolTip = "Lets you crash someone you shoot at." },
                new ButtonInfo { buttonText = "Crash Gun V6", method =() => Overpowered.ActualInstaCrashGun(), isTogglable = true, toolTip = "Lets you crash someone you shoot at." },

                new ButtonInfo { buttonText = "Crash All <color=grey>[</color><color=cyan>RT</color><color=grey>]</color>", method =() => Overpowered.CrashAll(), isTogglable = true, toolTip = "Lets you crash all while holding right trigger." },
                new ButtonInfo { buttonText = "Crash All V2 <color=grey>[</color><color=cyan>RT</color><color=grey>]</color>", method =() => Overpowered.CrashAllV2(), isTogglable = true, toolTip = "Lets you crash all while holding right trigger." },
                new ButtonInfo { buttonText = "Crash All V3 <color=grey>[</color><color=cyan>RT</color><color=grey>]</color>", method =() => Overpowered.CrashAllV3(), isTogglable = true, toolTip = "Lets you crash all while holding right trigger." },
                new ButtonInfo { buttonText = "Crash All V4 <color=grey>[</color><color=cyan>RT</color><color=grey>]</color>", method =() => Overpowered.CrashAllV4(), isTogglable = true, toolTip = "Lets you crash all while holding right trigger." },
                new ButtonInfo { buttonText = "Crash All V5 <color=grey>[</color><color=cyan>RT</color><color=grey>]</color>", method =() => Overpowered.CrashAllV5(), isTogglable = true, toolTip = "Lets you crash all while holding right trigger." },
                new ButtonInfo { buttonText = "Crash All V6 <color=grey>[</color><color=cyan>RT</color><color=grey>]</color>", method =() => Overpowered.CrashAllV6(), isTogglable = true, toolTip = "Lets you crash all while holding right trigger." },

                new ButtonInfo { buttonText = "Lag On You Touch", method =() => Overpowered.LagOnYouTouch(), isTogglable = true, toolTip = "Lags who ever you touch." },
                new ButtonInfo { buttonText = "Crash On You Touch", method =() => Overpowered.CrashOnYouTouch(), isTogglable = true, toolTip = "Crashes who ever you touch." },

                new ButtonInfo { buttonText = "Ban All", method =() => Utility.BanAll(), isTogglable = true, toolTip = "Lets you ban everyone in the current room." },
                new ButtonInfo { buttonText = "Ban Gun", method =() => Overpowered.BanGun(), isTogglable = true, toolTip = "Lets you ban someone you shoot at." },
                new ButtonInfo { buttonText = "Give All Cosmetics", method =() => Overpowered.GiveAllCosmetics(), isTogglable = false, toolTip = "Gives you every cosmetic in the game." },
            },

            new ButtonInfo[] { // Themes
                new ButtonInfo { buttonText = "<color=red>Exit</color>", method =() => SettingsMods.EnterSettings(), isTogglable = false, toolTip = "Returns to the main settings page for the menu."},
                new ButtonInfo { buttonText = "Default", method =() => Themes.Apply("Default"), enabled = true, isTogglable = false, toolTip = "Applies the Default theme to the menu."},
                new ButtonInfo { buttonText = "Mint", method =() => Themes.Apply("Mint"), isTogglable = false, toolTip = "Applies the Mint theme to the menu."},
                new ButtonInfo { buttonText = "Blood", method =() => Themes.Apply("Blood"), isTogglable = false, toolTip = "Applies the Blood theme to the menu."},
                new ButtonInfo { buttonText = "Ocean", method =() => Themes.Apply("Ocean"), isTogglable = false, toolTip = "Applies the Ocean theme to the menu."},
                new ButtonInfo { buttonText = "Sunset", method =() => Themes.Apply("Sunset"), isTogglable = false, toolTip = "Applies the Sunset theme to the menu."},
                new ButtonInfo { buttonText = "Midnight", method =() => Themes.Apply("Midnight"), isTogglable = false, toolTip = "Applies the Midnight theme to the menu."},
                new ButtonInfo { buttonText = "Bubblegum", method =() => Themes.Apply("Bubblegum"), isTogglable = false, toolTip = "Applies the Bubblegum theme to the menu."},
            },
                        new ButtonInfo[] { // GTH
                new ButtonInfo { buttonText = "<color=red>Exit</color>", method =() => SettingsMods.EnterSettings(), isTogglable = false, toolTip = "Returns to the main settings page for the menu."},
                new ButtonInfo { buttonText = "Bring all monsters", method =() => GorillaTagHorror.BringAllMonsters(), isTogglable = true, toolTip = "Brings all the monsters."},
                new ButtonInfo { buttonText = "Bring all monsters gun", method =() => GorillaTagHorror.BringMonstersGun(), isTogglable = true, toolTip = "brings all the monster to were the gun points."},
                new ButtonInfo { buttonText = "Spawn stalker gun", method =() => GorillaTagHorror.StalkerGun(), isTogglable = true, toolTip = "spawns stalkers."},
                new ButtonInfo { buttonText = "Spawn timmy", method =() => GorillaTagHorror.SpawnTimmy(), isTogglable = true, toolTip = "spawns timmy."},
                new ButtonInfo { buttonText = "Spawn timmy gun", method =() => GorillaTagHorror.TimmyGun(), isTogglable = true, toolTip = "spawns timmy were you point the gun."},
                new ButtonInfo { buttonText = "Stalker rape gun", method =() => GorillaTagHorror.StalkerRapeGun(), isTogglable = true, toolTip = "should be easy to know."},
                new ButtonInfo { buttonText = "Kill monster gun", method =() => GorillaTagHorror.KillMonsterGun(), isTogglable = true, toolTip = "kills the monsters."},
                new ButtonInfo { buttonText = "Explode timmy gun", method =() => GorillaTagHorror.ExplodeTimmyGun(), isTogglable = true, toolTip = "Explode timmys."},
                new ButtonInfo { buttonText = "Explode stalkers gun", method =() => GorillaTagHorror.ExplodeStalkerGun(), isTogglable = true, toolTip = "Explode stalkers."},
            },

            new ButtonInfo[] { // Achievements
                new ButtonInfo { buttonText = "<color=red>Exit</color>", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page of the menu."},
            },

            new ButtonInfo[] { // Plugin Settings
                new ButtonInfo { buttonText = "<color=red>Exit</color>", method =() => CurrentCategoryName = "Settings", isTogglable = false, toolTip = "Returns to the settings page of the menu."},
            },
            new ButtonInfo[] { // Name Mods
                new ButtonInfo { buttonText = "<color=red>Exit</color>", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page of the menu."},
                 new ButtonInfo { buttonText = "Change name", method =() =>Name.MenuNameTag(), isTogglable = true, toolTip = "Changes your name." },
                 new ButtonInfo { buttonText = "spaz name", method =() => Name.ChangeNameSpaz("Bread", new[] { "red", "orange", "yellow", "lime", "cyan", "blue", "magenta" }), isTogglable = true, toolTip = "Spazes your name." },
                 new ButtonInfo { buttonText = "Custom name", method =() => Name.CustomName(), isTogglable = true, toolTip = "Changes your name to the one in your bread folder or some shit i forgot." },
              },
                   new ButtonInfo[] { // Photon bots
                new ButtonInfo { buttonText = "<color=red>Exit</color>", method =() => CurrentCategoryName = "Main", isTogglable = false, toolTip = "Returns to the main page of the menu."},

                new ButtonInfo { buttonText = "Spawn Bots", method =() => PhotonBots.SpawnBots(), isTogglable = false, toolTip = "Spawns photon bots in the current room." },
                new ButtonInfo { buttonText = "Stop Bots", method =() => PhotonBots.StopBots(), isTogglable = false, toolTip = "Stops and clears all photon bots." },

                new ButtonInfo { buttonText = "Bot Count", overlapText = "Bot Count <color=grey>[</color><color=cyan>10</color><color=grey>]</color>", method =() => PhotonBots.IncreaseBotCount(), enableMethod =() => PhotonBots.IncreaseBotCount(), disableMethod =() => PhotonBots.DecreaseBotCount(), incremental = true, isTogglable = false, toolTip = "Changes how many bots to spawn (1-50)." },
                new ButtonInfo { buttonText = "Bot Name", overlapText = "Bot Name <color=grey>[</color><color=cyan>Bread</color><color=grey>]</color>", method =() => PhotonBots.NextBotName(), enableMethod =() => PhotonBots.NextBotName(), disableMethod =() => PhotonBots.PrevBotName(), incremental = true, isTogglable = false, toolTip = "Changes the name prefix for spawned bots." },

                new ButtonInfo { buttonText = "Bring Bots", method =() => PhotonBots.BringBots(), isTogglable = false, toolTip = "Brings all bots to your position." },
                new ButtonInfo { buttonText = "Bots To Gun", method =() => PhotonBots.BotsToGun(), isTogglable = true, toolTip = "Moves bots to wherever your gun points." },

                new ButtonInfo { buttonText = "Freeze Bots", enableMethod =() => PhotonBots.freezeBots = true, disableMethod =() => PhotonBots.freezeBots = false, isTogglable = true, toolTip = "Freezes all bots in place." },

                new ButtonInfo { buttonText = "Orbit Me", method =() => PhotonBots.OrbitMe(), isTogglable = true, toolTip = "Makes bots orbit around you." },
                new ButtonInfo { buttonText = "Orbit Gun", method =() => PhotonBots.OrbitGun(), isTogglable = true, toolTip = "Makes bots orbit around whoever you shoot." },
                new ButtonInfo { buttonText = "Stack Bots", method =() => PhotonBots.StackBots(), isTogglable = true, toolTip = "Stacks bots on top of each other." },
                new ButtonInfo { buttonText = "Line Bots", method =() => PhotonBots.LineBots(), isTogglable = true, toolTip = "Arranges bots in a line." },
                new ButtonInfo { buttonText = "Spaz Bots", method =() => PhotonBots.SpazBots(), isTogglable = true, toolTip = "Makes bots spaz out randomly." },
                new ButtonInfo { buttonText = "Stop Movement", method =() => PhotonBots.StopMovement(), isTogglable = false, toolTip = "Stops all bot movement." },

                new ButtonInfo { buttonText = "Circle Bots", method =() => PhotonBots.CircleBots(), isTogglable = true, toolTip = "Arranges bots in a flat circle." },
                new ButtonInfo { buttonText = "Spiral Bots", method =() => PhotonBots.SpiralBots(), isTogglable = true, toolTip = "Makes bots spiral in and out." },
                new ButtonInfo { buttonText = "Wave Bots", method =() => PhotonBots.WaveBots(), isTogglable = true, toolTip = "Makes bots form a moving sine wave." },
                new ButtonInfo { buttonText = "Grid Bots", method =() => PhotonBots.GridBots(), isTogglable = true, toolTip = "Arranges bots in a square grid." },
                new ButtonInfo { buttonText = "Wander Bots", method =() => PhotonBots.WanderBots(), isTogglable = true, toolTip = "Bots randomly wander around their spawn position." },
                new ButtonInfo { buttonText = "Follow Me", method =() => PhotonBots.FollowMe(), isTogglable = true, toolTip = "Bots trail behind you in a line." },
                new ButtonInfo { buttonText = "Split Circle", method =() => PhotonBots.SplitCircle(), isTogglable = true, toolTip = "Half the bots orbit one way, half the other." },
                new ButtonInfo { buttonText = "Figure 8", method =() => PhotonBots.Figure8Bots(), isTogglable = true, toolTip = "Bots fly in a figure-8 path." },
                new ButtonInfo { buttonText = "Heart Bots", method =() => PhotonBots.HeartBots(), isTogglable = true, toolTip = "Arranges bots in a heart shape." },

                new ButtonInfo { buttonText = "Spaz Hands", enableMethod =() => PhotonBots.spazHands = true, disableMethod =() => PhotonBots.spazHands = false, isTogglable = true, toolTip = "Makes bot hands jitter to random positions (no rotation)." },
                new ButtonInfo { buttonText = "Spaz Arms", enableMethod =() => PhotonBots.spazArms = true, disableMethod =() => PhotonBots.spazArms = false, isTogglable = true, toolTip = "Makes bot arms thrash to random vectors (position + rotation)." },
                new ButtonInfo { buttonText = "Spaz Head", enableMethod =() => PhotonBots.spazHead = true, disableMethod =() => PhotonBots.spazHead = false, isTogglable = true, toolTip = "Makes bot heads spaz out." },
                new ButtonInfo { buttonText = "Spaz Body", enableMethod =() => PhotonBots.spazBody = true, disableMethod =() => PhotonBots.spazBody = false, isTogglable = true, toolTip = "Makes bot bodies jitter around." },
                new ButtonInfo { buttonText = "Spaz Amount", overlapText = "Spaz Amount <color=grey>[</color><color=cyan>0.35</color><color=grey>]</color>", method =() => PhotonBots.SpazAmountUp(), enableMethod =() => PhotonBots.SpazAmountUp(), disableMethod =() => PhotonBots.SpazAmountDown(), incremental = true, isTogglable = false, toolTip = "Changes how extreme the spaz is (0.05-1.5)." },
                new ButtonInfo { buttonText = "Spaz Speed", overlapText = "Spaz Speed <color=grey>[</color><color=cyan>6</color><color=grey>]</color>", method =() => PhotonBots.SpazSpeedUp(), enableMethod =() => PhotonBots.SpazSpeedUp(), disableMethod =() => PhotonBots.SpazSpeedDown(), incremental = true, isTogglable = false, toolTip = "Changes spaz animation speed (1-30)." },

                new ButtonInfo { buttonText = "Bee Bots", method =() => PhotonBots.BeesBots(), isTogglable = true, toolTip = "Bots swarm around every player in the room." },

                new ButtonInfo { buttonText = "Bot Spin", enableMethod =() => PhotonBots.botSpin = true, disableMethod =() => PhotonBots.botSpin = false, isTogglable = true, toolTip = "Bots constantly spin in place." },
                new ButtonInfo { buttonText = "Spin Speed", overlapText = "Spin Speed <color=grey>[</color><color=cyan>90</color><color=grey>]</color>", method =() => PhotonBots.SpinSpeedUp(), enableMethod =() => PhotonBots.SpinSpeedUp(), disableMethod =() => PhotonBots.SpinSpeedDown(), incremental = true, isTogglable = false, toolTip = "Changes bot spin speed (0-720 deg/s)." },

                new ButtonInfo { buttonText = "Orbit Radius", overlapText = "Orbit Radius <color=grey>[</color><color=cyan>3.5</color><color=grey>]</color>", method =() => PhotonBots.RadiusUp(), enableMethod =() => PhotonBots.RadiusUp(), disableMethod =() => PhotonBots.RadiusDown(), incremental = true, isTogglable = false, toolTip = "Changes the orbit radius (1-15)." },
                new ButtonInfo { buttonText = "Orbit Speed", overlapText = "Orbit Speed <color=grey>[</color><color=cyan>60</color><color=grey>]</color>", method =() => PhotonBots.SpeedUp(), enableMethod =() => PhotonBots.SpeedUp(), disableMethod =() => PhotonBots.SpeedDown(), incremental = true, isTogglable = false, toolTip = "Changes the orbit speed (0-180)." },

                new ButtonInfo { buttonText = "Mirror Me", method =() => PhotonBots.MirrorMe(), isTogglable = true, toolTip = "Bots copy your movements." },
                new ButtonInfo { buttonText = "Mirror Gun", method =() => PhotonBots.MirrorGun(), isTogglable = true, toolTip = "Bots copy the movements of whoever you shoot." },

                new ButtonInfo { buttonText = "Bot Taps", enableMethod =() => PhotonBots.botTaps = true, disableMethod =() => PhotonBots.botTaps = false, isTogglable = true, toolTip = "Makes bots spam hand taps." },
                new ButtonInfo { buttonText = "Tap Sound", overlapText = "Tap Sound <color=grey>[</color><color=cyan>0</color><color=grey>]</color>", method =() => PhotonBots.NextTapSound(), enableMethod =() => PhotonBots.NextTapSound(), disableMethod =() => PhotonBots.PrevTapSound(), incremental = true, isTogglable = false, toolTip = "Changes the tap sound ID (0-61)." },
                new ButtonInfo { buttonText = "Bot Colors", enableMethod =() => PhotonBots.botColors = true, disableMethod =() => PhotonBots.botColors = false, isTogglable = true, toolTip = "Makes bots cycle through rainbow colors." },

                new ButtonInfo { buttonText = "Bot Event Spam", enableMethod =() => PhotonBots.botEventSpam = true, disableMethod =() => PhotonBots.botEventSpam = false, isTogglable = true, toolTip = "Makes bots spam junk events." },
                new ButtonInfo { buttonText = "Bot Prefab Spam", enableMethod =() => PhotonBots.botPrefabSpam = true, disableMethod =() => PhotonBots.botPrefabSpam = false, isTogglable = true, toolTip = "Makes bots spam prefabs." },
                new ButtonInfo { buttonText = "Bot Crash", enableMethod =() => PhotonBots.botCrash = true, disableMethod =() => PhotonBots.botCrash = false, isTogglable = true, toolTip = "Makes bots send crash events." },
           },
        };
    }
}

