// Spammers ported from JupiterX 3.1.0.

using IIDKQuest.Classes;
using IIDKQuest.Menu;
using Photon.Pun;
using System;
using System.Reflection;
using UnhollowerBaseLib;
using UnityEngine;
using static IIDKQuest.Menu.Buttons;

namespace IIDKQuest.Mods
{
    internal class Spammers
    {
        private static bool RightGrip() =>
            easyInputs.EasyInputs.GetGripButtonDown(easyInputs.EasyHand.RightHand);

        private static bool LeftGrip() =>
            easyInputs.EasyInputs.GetGripButtonDown(easyInputs.EasyHand.LeftHand);

        private static void PlaySound(int index)
        {
            if (PhotonNetwork.InRoom)
            {
                PlaySound(index, false, 9999f);
            }
            else
            {
                PlayHandTapLocal(index, false, 999999f);
            }
        }

        private static void PlaySound(int index, bool isLeftHand, float volume)
        {
            Il2CppReferenceArray<Il2CppSystem.Object> args = new Il2CppReferenceArray<Il2CppSystem.Object>(3);
            args[0] = ToIl2Cpp(index);
            args[1] = ToIl2Cpp(isLeftHand);
            args[2] = ToIl2Cpp(volume);
            GorillaTagger.Instance.myVRRig.photonView.RPC("PlayHandTap", RpcTarget.All, args);
        }

        private static unsafe Il2CppSystem.Object ToIl2Cpp(int value)
        {
            IntPtr ptr = IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<int>.NativeClassPtr);
            *(int*)IL2CPP.il2cpp_object_unbox(ptr) = value;
            return new Il2CppSystem.Object(ptr);
        }

        private static unsafe Il2CppSystem.Object ToIl2Cpp(bool value)
        {
            IntPtr ptr = IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<bool>.NativeClassPtr);
            *(bool*)IL2CPP.il2cpp_object_unbox(ptr) = value;
            return new Il2CppSystem.Object(ptr);
        }

        private static unsafe Il2CppSystem.Object ToIl2Cpp(float value)
        {
            IntPtr ptr = IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<float>.NativeClassPtr);
            *(float*)IL2CPP.il2cpp_object_unbox(ptr) = value;
            return new Il2CppSystem.Object(ptr);
        }

        public static void PlayHandTapLocal(int soundIndex, bool isLeftHand, float volume)
        {
            Type taggerType = Type.GetType("GorillaTagger, Assembly-CSharp");
            Type rigType = Type.GetType("VRRig, Assembly-CSharp");
            if (taggerType == null || rigType == null)
                return;
            PropertyInfo instanceProp = taggerType.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
            object taggerInstance = instanceProp != null ? instanceProp.GetValue(null) : null;
            if (taggerInstance == null)
                return;
            FieldInfo rigField = taggerType.GetField("offlineVRRig", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            object rigInstance = rigField != null ? rigField.GetValue(taggerInstance) : null;
            if (rigInstance == null)
            {
                PropertyInfo rigProp = taggerType.GetProperty("offlineVRRig", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                rigInstance = rigProp != null ? rigProp.GetValue(null) : null;
            }
            if (rigInstance == null)
                return;
            MethodInfo tapMethod = rigType.GetMethod("PlayHandTap", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                ?? rigType.GetMethod("PlayHandTapLocal", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (tapMethod == null)
                return;
            ParameterInfo[] ps = tapMethod.GetParameters();
            object[] args = new object[ps.Length];
            bool intSet = false, boolSet = false, floatSet = false;
            for (int i = 0; i < ps.Length; i++)
            {
                Type pt = ps[i].ParameterType;
                if (pt == typeof(int) && !intSet) { args[i] = soundIndex; intSet = true; }
                else if (pt == typeof(bool) && !boolSet) { args[i] = isLeftHand; boolSet = true; }
                else if (pt == typeof(float) && !floatSet) { args[i] = Mathf.Clamp01(volume); floatSet = true; }
                else args[i] = ps[i].HasDefaultValue ? ps[i].DefaultValue : (pt.IsValueType ? Activator.CreateInstance(pt) : null);
            }
            tapMethod.Invoke(rigInstance, args);
        }

        public static void HandTapSpam()
        {
            if (RightGrip())
                PlaySound(0);
            if (LeftGrip())
                PlaySound(0);
        }

        public static void BarkSpam()
        {
            if (RightGrip())
                PlaySound(8);
            if (LeftGrip())
                PlaySound(8);
        }

        public static void CrystalSpam()
        {
            if (RightGrip())
                PlaySound(21);
            if (LeftGrip())
                PlaySound(21);
        }

        public static void MetalSpam()
        {
            if (RightGrip())
                PlaySound(19);
            if (LeftGrip())
                PlaySound(19);
        }

        public static void GlassSpam()
        {
            if (RightGrip())
                PlaySound(30);
            if (LeftGrip())
                PlaySound(30);
        }

        public static void SnowStepSpam()
        {
            if (RightGrip())
                PlaySound(32);
            if (LeftGrip())
                PlaySound(32);
        }

        public static void LeafCrunchSpam()
        {
            if (RightGrip())
                PlaySound(31);
            if (LeftGrip())
                PlaySound(31);
        }

        public static void RandomSpam()
        {
            if (RightGrip())
                PlaySound(UnityEngine.Random.Range(0, 61));
            if (LeftGrip())
                PlaySound(UnityEngine.Random.Range(0, 61));
        }

        public static int soundId;

        private static int MaterialCount()
        {
            try
            {
                var data = GorillaLocomotion.Player.Instance.materialData;
                if (data != null && data.Count > 0)
                    return data.Count;
            }
            catch { }
            return 61;
        }

        private static void RefreshSoundIdText()
        {
            ButtonInfo target = Main.GetIndex("Custom Sound Spam");
            if (target != null)
                target.overlapText = "Custom Sound Spam <color=grey>[</color><color=cyan>" + soundId + "</color><color=grey>]</color>";
        }

        public static void DecreaseSoundID()
        {
            soundId--;
            if (soundId < 0)
                soundId = MaterialCount() - 1;
            RefreshSoundIdText();
        }

        public static void IncreaseSoundID()
        {
            soundId++;
            soundId %= MaterialCount();
            RefreshSoundIdText();
        }

        public static void CustomSoundSpam()
        {
            if (RightGrip())
                PlaySound(soundId);
            if (LeftGrip())
                PlaySound(soundId);
        }
    }
}
