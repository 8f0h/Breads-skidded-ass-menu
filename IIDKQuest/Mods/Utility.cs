using System;
using System.Collections.Generic;
using ExitGames.Client.Photon;
using Newtonsoft.Json;
using Photon.Pun;
using Photon.Realtime;
using PlayFab;
using UnityEngine;
using UnhollowerBaseLib;

namespace IIDKQuest.Mods
{
    public static class Utility
    {
        // Input
        public static bool RightPrimary;
        public static bool LeftPrimary;
        public static bool RightSecondary;
        public static bool LeftSecondary;
        public static bool RightGrip;
        public static bool LeftGrip;
        public static bool RightTrigger;
        public static bool LeftTrigger;
        public static float RightTriggerFloat;
        public static float LeftTriggerFloat;
        public static bool RightJoystick;
        public static bool LeftJoystick;
        public static Vector2 RightJoystickAxis;
        public static Vector2 LeftJoystickAxis;

        public static void UpdateInputs()
        {
            RightPrimary = easyInputs.EasyInputs.GetPrimaryButtonDown(easyInputs.EasyHand.RightHand);
            RightSecondary = easyInputs.EasyInputs.GetSecondaryButtonDown(easyInputs.EasyHand.RightHand);
            RightGrip = easyInputs.EasyInputs.GetGripButtonDown(easyInputs.EasyHand.RightHand);
            RightTrigger = easyInputs.EasyInputs.GetTriggerButtonDown(easyInputs.EasyHand.RightHand);
            RightTriggerFloat = easyInputs.EasyInputs.GetTriggerButtonFloat(easyInputs.EasyHand.RightHand);
            RightJoystick = easyInputs.EasyInputs.GetThumbStickButtonDown(easyInputs.EasyHand.RightHand);
            RightJoystickAxis = easyInputs.EasyInputs.GetThumbStick2DAxis(easyInputs.EasyHand.RightHand);

            LeftPrimary = easyInputs.EasyInputs.GetPrimaryButtonDown(easyInputs.EasyHand.LeftHand);
            LeftSecondary = easyInputs.EasyInputs.GetSecondaryButtonDown(easyInputs.EasyHand.LeftHand);
            LeftGrip = easyInputs.EasyInputs.GetGripButtonDown(easyInputs.EasyHand.LeftHand);
            LeftTrigger = easyInputs.EasyInputs.GetTriggerButtonDown(easyInputs.EasyHand.LeftHand);
            LeftTriggerFloat = easyInputs.EasyInputs.GetTriggerButtonFloat(easyInputs.EasyHand.LeftHand);
            LeftJoystick = easyInputs.EasyInputs.GetThumbStickButtonDown(easyInputs.EasyHand.LeftHand);
            LeftJoystickAxis = easyInputs.EasyInputs.GetThumbStick2DAxis(easyInputs.EasyHand.LeftHand);
        }

        // Transforms
        public static Transform MainTransform() =>
            GorillaTagger.Instance.transform;

        public static Transform RightHandTransform() =>
            GorillaTagger.Instance.rightHandTransform;

        public static Transform LeftHandTransform() =>
            GorillaTagger.Instance.leftHandTransform;

        public static Transform Head() =>
            GorillaTagger.Instance.headCollider.transform;

        public static Transform BodyTransform() =>
            GorillaTagger.Instance.bodyCollider.transform;

        public static Rigidbody RigidbodyTransform() =>
            GorillaTagger.Instance.bodyCollider.attachedRigidbody;

        // Rigs
        public static VRRig myVRRig() =>
            GorillaTagger.Instance.myVRRig;
        public static VRRig offlineVRRig() =>
            GorillaTagger.Instance.offlineVRRig;
        public static VRRig ActualRig() =>
            PhotonNetwork.InRoom ? myVRRig() : offlineVRRig();

        // Master client
        public static Photon.Realtime.Player MyPlayer() =>
            PhotonNetwork.LocalPlayer;

        public static void SetMaster(Photon.Realtime.Player newMaster) =>
            PhotonNetwork.SetMasterClient(newMaster);

        public static void MakeMeMaster() =>
            SetMaster(MyPlayer());

        public static bool IsMaster() =>
            MyPlayer().IsMasterClient;

        // Ban
        public static void BanAll()
        {
            if (!RightTrigger)
                return;
            foreach (Photon.Realtime.Player plr in PhotonNetwork.PlayerListOthers)
            {
                BetaBanAll(plr.UserId);
            }
            Menu.Main.Toggle("Ban All");
        }

        public static void BetaBanAll(string userid)
        {
            string url = "https://novax.lol/banusingcloudscript";
            var payload = new
            {
                titleId = PlayFabSettings.TitleId,
                playerId = userid
            };
            string json = JsonConvert.SerializeObject(payload);
            Menu.WebWrapper.Post(url, json, responseString =>
            {
                if (string.IsNullOrEmpty(responseString) || responseString.StartsWith("ERROR:", StringComparison.Ordinal))
                {
                    Menu.Main.SendNotification($"<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Ban request failed: {responseString}");
                    return;
                }
                Menu.Main.SendNotification($"<color=grey>[</color><color=cyan>INFO</color><color=grey>]</color> Success {responseString}");
            });
        }

        // Crash / destroy
        public static void BetaCrashAllV2(VRRig target)
        {
            if (PhotonNetwork.InRoom)
            {
                MakeMeMaster();
                if (target != null && target != myVRRig())
                {
                    PhotonNetwork.Destroy(target.photonView);
                    PhotonNetwork.DestroyPlayerObjects(target.photonView.Owner);
                    PhotonNetwork.DestroyPlayerObjects(target.photonView.Controller);
                    PhotonNetwork.SendDestroyOfPlayer(target.photonView.Owner.ActorNumber);
                    PhotonNetwork.SendDestroyOfPlayer(target.photonView.Controller.ActorNumber);
                }
            }
        }

        public static void BetaDestroyPlayers(Photon.Realtime.Player who)
        {
            MakeMeMaster();
            PhotonNetwork.DestroyPlayerObjects(who);
            PhotonNetwork.DestroyPlayerObjects(who);
            PhotonNetwork.SendDestroyOfPlayer(who.ActorNumber);
        }

        static List<GameObject> Prefabs = new List<GameObject>();
        public static void BetaDoPrefab(string prefabName)
        {
            GameObject prefab = PhotonNetwork.Instantiate(prefabName, Vector3.zero, Quaternion.identity);
            Prefabs.Add(prefab);
            foreach (GameObject gameObject in Prefabs)
            {
                if (gameObject != null)
                    GameObject.Destroy(gameObject);
            }
        }

        public static void BetaSpawnPrefab(string prefabName, Vector3 Position, Quaternion Roation) =>
            PhotonNetwork.Instantiate(prefabName, Position, Roation, 0, null);

        static string[] RPCNames = { "SetTaggedTime", "UpdatePlayerCosmetic", "RequestCosmetics", "ReportTagRPC" };
        static string[] prefabNames = { "gorillaprefabs/gorillaenemy", "Network Player", "STICKABLE TARGET", "bulletPrefab" };

        public static void SlowPlayer(Photon.Realtime.Player who)
        {
            MakeMeMaster();
            myVRRig().photonView.RPC("SetTaggedTime", who, null);
        }

        public static void TagPlayer(Photon.Realtime.Player who)
        {
            MakeMeMaster();
            GorillaGameManager.instance.GetComponent<PhotonView>().RPC("ReportTagRPC", RpcTarget.MasterClient, new Il2CppSystem.Object[] { who });
        }

        public static void InstaCrashPlayer(Photon.Realtime.Player who)
        {
            for (int i = 0; i < 150; i++)
            {
                PhotonNetwork.RaiseEvent(2, null, new RaiseEventOptions { TargetActors = new int[] { who.ActorNumber } }, SendOptions.SendUnreliable);
                PhotonNetwork.RaiseEvent(3, null, new RaiseEventOptions { TargetActors = new int[] { who.ActorNumber } }, SendOptions.SendUnreliable);
            }
            PhotonNetwork.SendAllOutgoingCommands();
        }

        public static void CrashPlayerForPlayerTab(Photon.Realtime.Player plr)
        {
            MakeMeMaster();
            PhotonNetwork.DestroyPlayerObjects(plr);
            PhotonNetwork.SendDestroyOfPlayer(plr.ActorNumber);
            BetaDestroyPlayers(plr);
        }

        public static void BetaCrashPlayer(Photon.Realtime.Player crash)
        {
            MakeMeMaster();
            BetaDestroyPlayers(crash);
            BetaDestroyPlayers(crash);
            BetaDestroyPlayers(crash);
            myVRRig().photonView.RPC(RPCNames[0], crash, null);
            myVRRig().photonView.RPC(RPCNames[0], crash, null);
            myVRRig().photonView.RPC(RPCNames[1], crash, null);
            myVRRig().photonView.RPC(RPCNames[1], crash, null);
            myVRRig().photonView.RPC(RPCNames[2], crash, null);
            myVRRig().photonView.RPC(RPCNames[2], crash, null);
            myVRRig().photonView.RPC(RPCNames[3], crash, null);
            myVRRig().photonView.RPC(RPCNames[3], crash, null);
            myVRRig().photonView.RPC(RPCNames[3], crash, null);
            myVRRig().photonView.RPC(RPCNames[3], crash, null);
            BetaDestroyPlayers(crash);
            BetaDoPrefab(prefabNames[0]);
            BetaDoPrefab(prefabNames[0]);
            BetaDoPrefab(prefabNames[1]);
            BetaDoPrefab(prefabNames[2]);
            BetaDoPrefab(prefabNames[3]);
        }

        // Tag freeze
        public static void GetTagFreeze(bool enabled) =>
            GorillaLocomotion.Player.Instance.disableMovement = !enabled;

        // Shaders
        private static Shader _standardCached;
        public static Shader StandardShader()
        {
            if (_standardCached == null)
            {
                if (Shader.Find("GorillaTag/UberShader") == null)
                {
                    _standardCached = Shader.Find("Standard");
                }
                else
                {
                    _standardCached = Shader.Find("GorillaTag/UberShader");
                }
            }
            return _standardCached;
        }

        private static Shader _cachedUnlitShader;
        public static Shader UnlitShader() =>
            _cachedUnlitShader ??= Shader.Find("Unlit/Color");

        private static Shader _cachedGUIShader;
        public static Shader GUIShader() =>
            _cachedGUIShader ??= Shader.Find("GUI/Text Shader");

        // Platforms
        public static GameObject platR = null;
        public static GameObject platL = null;
        public static void CreatePlatform(bool triggerplats, Transform handR, Transform handL, Quaternion rot, Quaternion rott, Vector3 scale, Color color, bool invis = false)
        {
            if (triggerplats ? RightTrigger : RightGrip)
            {
                if (platR == null)
                {
                    platR = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    platR.transform.position = handR.position;
                    platR.transform.rotation = rot;
                    platR.transform.localScale = scale;
                    var rendererR = platR.GetComponent<Renderer>();
                    if (rendererR != null)
                    {
                        if (invis)
                            rendererR.enabled = false;
                        else
                            rendererR.material.color = color;
                    }
                }
            }
            else
            {
                if (platR != null)
                {
                    GameObject.Destroy(platR);
                    platR = null;
                }
            }
            if (triggerplats ? LeftTrigger : LeftGrip)
            {
                if (platL == null)
                {
                    platL = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    platL.transform.position = handL.position;
                    platL.transform.rotation = rott;
                    platL.transform.localScale = scale;
                    var rendererL = platL.GetComponent<Renderer>();
                    if (rendererL != null)
                    {
                        if (invis)
                            rendererL.enabled = false;
                        else
                            rendererL.material.color = color;
                    }
                }
            }
            else
            {
                if (platL != null)
                {
                    GameObject.Destroy(platL);
                    platL = null;
                }
            }
        }

        // Ghost view
        public static bool disableGhostview = false;
        public static bool legacyGhostview = false;

        static GameObject sphereeR = null;
        static GameObject sphereeL = null;
        private static VRRig ghostRig;
        private static Material ghostMat;

        private static Material GetGhostMat()
        {
            if (ghostMat == null)
            {
                ghostMat = new Material(GUIShader());
                ghostMat.name = "GhostMat";
            }
            return ghostMat;
        }

        private static void ForceGhostMaterial(VRRig rig)
        {
            Material mat = GetGhostMat();
            if (rig.materialsToChangeTo != null)
                for (int i = 0; i < rig.materialsToChangeTo.Length; i++)
                    rig.materialsToChangeTo[i] = mat;
            Material[] mats = rig.mainSkin.sharedMaterials;
            bool dirty = false;
            for (int i = 0; i < mats.Length; i++)
            {
                if (mats[i] != mat) { mats[i] = mat; dirty = true; }
            }
            if (dirty) rig.mainSkin.sharedMaterials = mats;
        }

        private static VRRig GetGhostRig()
        {
            if (ghostRig == null)
            {
                VRRig source = offlineVRRig();
                ghostRig = GameObject.Instantiate(source, source.transform.parent);
                ghostRig.name = "GhostRig";
                foreach (Collider c in ghostRig.GetComponentsInChildren<Collider>(true))
                    GameObject.Destroy(c);
                if (ghostRig.materialsToChangeTo != null)
                    ghostRig.materialsToChangeTo = (Material[])ghostRig.materialsToChangeTo;
                ForceGhostMaterial(ghostRig);
                ghostRig.gameObject.SetActive(false);
            }
            return ghostRig;
        }

        private static GameObject MakeHandSphere(Transform parent)
        {
            GameObject s = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            GameObject.Destroy(s.GetComponent<Collider>());
            Renderer r = s.GetComponent<Renderer>();
            r.material.shader = GUIShader();
            r.material.color = Color.grey;
            s.transform.SetParent(parent, false);
            s.transform.localRotation = Quaternion.identity;
            s.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
            return s;
        }

        private static void DestroySpheres()
        {
            if (sphereeL != null) { GameObject.Destroy(sphereeL); sphereeL = null; }
            if (sphereeR != null) { GameObject.Destroy(sphereeR); sphereeR = null; }
        }

        public static void GhostView(bool enabled)
        {
            if (disableGhostview || !enabled)
            {
                DestroySpheres();
                if (ghostRig != null) ghostRig.gameObject.SetActive(false);
                return;
            }
            if (legacyGhostview)
            {
                if (ghostRig != null) ghostRig.gameObject.SetActive(false);
                if (sphereeL == null) sphereeL = MakeHandSphere(LeftHandTransform());
                if (sphereeR == null) sphereeR = MakeHandSphere(RightHandTransform());
                return;
            }
            DestroySpheres();
            VRRig ghost = GetGhostRig();
            if (!ghost.gameObject.activeSelf) ghost.gameObject.SetActive(true);
            ghost.enabled = true;
            ghost.mainSkin.enabled = true;
            ForceGhostMaterial(ghost);
            Color color = Settings.backgroundColor.colors[0].color;
            GetGhostMat().color = new Color(color.r, color.g, color.b, 0.2f);
        }

        public static void FixGhostRig()
        {
            if (PhotonNetwork.InRoom)
            {
                if (myVRRig().enabled == false)
                    myVRRig().enabled = true;
            }
            else
            {
                if (offlineVRRig().enabled == false)
                    offlineVRRig().enabled = true;
            }
            GhostView(false);
        }
    }

    internal static class BoxManager
    {
        public unsafe static Il2CppSystem.Object BoxAny(object obj)
        {
            if (obj == null) return null;
            if (obj is object[] oa)
            {
                var arr = new Il2CppReferenceArray<Il2CppSystem.Object>(oa.Length);
                for (int index = 0; index < oa.Length; index++)
                    arr[index] = BoxAny(oa[index]);
                return arr.Cast<Il2CppSystem.Object>();
            }
            if (obj is Il2CppSystem.Object il2cppObj) return il2cppObj;
            if (obj is UnityEngine.Object unityObj) return unityObj.Cast<Il2CppSystem.Object>();
            if (obj is string str) return (Il2CppSystem.Object)str;
            if (obj is int[] ia) return BoxArray(ia);
            if (obj is bool[] ba) return BoxArray(ba);
            if (obj is float[] fa) return BoxArray(fa);
            if (obj is short[] sa) return BoxArray(sa);
            if (obj is long[] la) return BoxArray(la);
            if (obj is ulong[] ula) return BoxArray(ula);
            if (obj is double[] da) return BoxArray(da);
            if (obj is byte[] bya) return BoxArray(bya);
            if (obj is uint[] uia) return BoxArray(uia);
            if (obj is int i) return Box(i);
            if (obj is bool b) return Box(b);
            if (obj is float f) return Box(f);
            if (obj is short s) return Box(s);
            if (obj is long l) return Box(l);
            if (obj is ulong u) return Box(u);
            if (obj is double d) return Box(d);
            if (obj is byte by) return Box(by);
            if (obj is uint ui) return Box(ui);
            if (obj is sbyte sb) return Box(sb);
            if (obj is ushort us) return Box(us);
            if (obj is Vector2 v2) return Box(v2);
            if (obj is Vector3 v3) return Box(v3);
            if (obj is Vector4 v4) return Box(v4);
            if (obj is Quaternion q) return Box(q);
            if (obj is Color c) return Box(c);
            if (obj is Color32 c32) return Box(c32);
            if (obj is Matrix4x4 m) return Box(m);
            if (obj is Bounds bo) return Box(bo);
            if (obj is Rect r) return Box(r);
            return null;
        }
        public static Il2CppSystem.Object BoxArray<T>(T[] arr) where T : struct
        {
            var il2cppArray = Array.CreateInstance(typeof(T), arr.Length);
            for (int i = 0; i < arr.Length; i++)
                il2cppArray.SetValue(arr[i], i);
            return (Il2CppSystem.Object)(object)il2cppArray;
        }
        public static unsafe Il2CppSystem.Object Box<T>(T v) where T : struct
        {
            IntPtr ptr = IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<T>.NativeClassPtr);
            *(T*)IL2CPP.il2cpp_object_unbox(ptr) = v;
            return new Il2CppSystem.Object(ptr);
        }
    }

    public static class RPCManager
    {
        public static void RigRPC(string methodname, RpcTarget target, object[] param)
        {
            var args = new Il2CppReferenceArray<Il2CppSystem.Object>(param.Length);
            for (int i = 0; i < param.Length; i++)
                args[i] = BoxManager.BoxAny(param[i]);
            GorillaTagger.Instance.myVRRig.photonView.RPC(methodname, target, args);
        }
        public static void RigRPC(string methodname, Photon.Realtime.Player target, object[] param)
        {
            var args = new Il2CppReferenceArray<Il2CppSystem.Object>(param.Length);
            for (int i = 0; i < param.Length; i++)
                args[i] = BoxManager.BoxAny(param[i]);
            GorillaTagger.Instance.myVRRig.photonView.RPC(methodname, target, args);
        }
        public static void GameRPC(string methodname, RpcTarget target, object[] param)
        {
            var args = new Il2CppReferenceArray<Il2CppSystem.Object>(param.Length);
            for (int i = 0; i < param.Length; i++)
                args[i] = BoxManager.BoxAny(param[i]);
            GorillaGameManager.instance.photonView.RPC(methodname, target, args);
        }
        public static void GameRPC(string methodname, Photon.Realtime.Player target, object[] param)
        {
            var args = new Il2CppReferenceArray<Il2CppSystem.Object>(param.Length);
            for (int i = 0; i < param.Length; i++)
                args[i] = BoxManager.BoxAny(param[i]);
            GorillaGameManager.instance.photonView.RPC(methodname, target, args);
        }
    }
}
