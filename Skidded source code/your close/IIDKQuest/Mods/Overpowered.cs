// ============================================================
//  JupiterX | Mods/Overpowered.cs
//  Copyright (c) 2026 Jupiterx (@NAuth). All rights reserved.
//
//  This software and its source code are the property of the
//  author. Unauthorized copying, redistribution, modification,
//  or reuse of any part of this project, in whole or in part,
//  without express written permission is strictly prohibited.
//
//  Version: 2.0.0 | By Silent/Ashley/Nova (@s1lnt)
// ============================================================

using ExitGames.Client.Photon;
using GorillaNetworking;
using IIDKQuest.Menu;
using Photon.Pun;
using Photon.Realtime;
using System.Linq;
using UnityEngine;

namespace IIDKQuest.Mods
{
    public class Overpowered
    {
        public static void RigSpam()
        {
            if (PhotonNetwork.InRoom)
            {
                Utility.MakeMeMaster();
                if (Utility.RightTrigger)
                {
                    GameObject.Destroy(Utility.myVRRig().gameObject);
                }
            }
        }

        public static void AlawysMaster()
        {
            if (PhotonNetwork.InRoom)
            {
                Utility.MakeMeMaster();
            }
        }

        public static void LongNamePub() =>
            CreatePublic(" BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP  BREAD ON TOP ");
        
        public static void CreatePublic(string roomName)
        {
            Hashtable customProps = new Hashtable();
            customProps.Add("gameMode", GorillaComputer.instance.currentQueue + GorillaComputer.instance.currentGameMode);
            RoomOptions roomOptions = new RoomOptions()
            {
                SuppressPlayerInfo = false,
                MaxPlayers = 10,
                PublishUserId = false,
                CustomRoomProperties = customProps
            };
            PhotonNetwork.CreateRoom(roomName, roomOptions);
        }

        public static void CreatePublic(byte playercount)
        {
            Hashtable customProps = new Hashtable();
            customProps.Add("gameMode", GorillaComputer.instance.currentQueue + GorillaComputer.instance.currentGameMode);
            RoomOptions roomOptions = new RoomOptions()
            {
                SuppressPlayerInfo = false,
                MaxPlayers = playercount,
                PublishUserId = false,
                CustomRoomProperties = customProps
            };
            PhotonNetwork.CreateRoom(new string(Enumerable.Range(0, 4).Select(_ => "ABCDEFGHIJKLMNOPQRSTUVWXYZ"[UnityEngine.Random.Range(0, 26)])
                .ToArray()), roomOptions);
        }

        public static void MatSpamAll()
        {
            Utility.MakeMeMaster();
            foreach (Photon.Realtime.Player plr in PhotonNetwork.PlayerListOthers)
            {
                foreach (GorillaTagManager tagman in GameObject.FindObjectsOfType<GorillaTagManager>())
                {
                    if (tagman.currentInfected.Contains(plr))
                    {
                        tagman.currentInfected.Remove(plr);
                        tagman.EndInfectionGame();
                    }
                    else
                    {
                        tagman.AddInfectedPlayer(plr);
                        tagman.UpdateInfectionState();
                    }
                    tagman.UpdateInfectionState();
                }
            }
        }

        public static void MatSpamGun()
        {
            Utility.MakeMeMaster();
            if (Main.GetGunInput(false))
            {
                var GunData = Main.RenderGun();
                GameObject NewPointer = GunData.Pointer;
                RaycastHit Ray = GunData.Ray;

                if (Main.gunLocked && Main.lockTarget != null)
                {
                    foreach (GorillaTagManager tagman in GameObject.FindObjectsOfType<GorillaTagManager>())
                    {
                        if (tagman.currentInfected.Contains(Main.lockTarget.photonView.Owner))
                        {
                            tagman.currentInfected.Remove(Main.lockTarget.photonView.Owner);
                            tagman.EndInfectionGame();
                        }
                        else
                        {
                            tagman.AddInfectedPlayer(Main.lockTarget.photonView.Owner);
                            tagman.UpdateInfectionState();
                        }
                        tagman.UpdateInfectionState();
                    }
                }

                if (Main.GetGunInput(true))
                {
                    VRRig who = Ray.collider.GetComponentInParent<VRRig>();
                    if (who != null && who != Utility.myVRRig())
                    {
                        Main.gunLocked = true;
                        Main.lockTarget = who;
                    }
                }
            }
            else
            {
                Main.lockTarget = null;
                if (Main.gunLocked)
                    Main.gunLocked = false;
            }
        }

        public static void SetMasterGun()
        {
            if (Main.GetGunInput(false))
            {
                var GunData = Main.RenderGun();
                GameObject NewPointer = GunData.Pointer;
                RaycastHit Ray = GunData.Ray;


                if (Main.gunLocked && Main.lockTarget != null)
                {
                    if (PhotonNetwork.MasterClient != Main.lockTarget.photonView.Owner)
                        Utility.SetMaster(Main.lockTarget.photonView.Owner);
                }

                if (Main.GetGunInput(true))
                {
                    VRRig who = Ray.collider.GetComponentInParent<VRRig>();
                    if (who != null && who != Utility.myVRRig())
                    {
                        Main.gunLocked = true;
                        Main.lockTarget = who;
                    }
                }
            }
            else
            {
                Main.lockTarget = null;
                if (Main.gunLocked)
                    Main.gunLocked = false;
            }
        }

        public static void DisableNetworkTriggersSS()
        {
            Utility.SetMaster(PhotonNetwork.LocalPlayer);
            Hashtable hash = new Hashtable();
            hash.Add("gameMode", "forestcavescanyoncitymountainsMODDEDMODDEDINFECTIONINFECTION");
            PhotonNetwork.CurrentRoom.SetCustomProperties(hash);
        }

        public static void EnableNetworkTriggersSS()
        {
            Utility.SetMaster(PhotonNetwork.LocalPlayer);
            Hashtable hash = new Hashtable();
            hash.Add("gameMode", "forestDEFUALTDEFAULTINFECTIONINFECTION");
            PhotonNetwork.CurrentRoom.SetCustomProperties(hash);
        }

        public static void KickAll()
        {
            if (PhotonNetwork.InRoom)
            {
                foreach (Photon.Realtime.Player plr in PhotonNetwork.PlayerListOthers)
                {
                    GorillaComputer.instance.friendJoinCollider.playerIDsCurrentlyTouching.Add(plr.UserId);
                    if (GorillaComputer.instance.friendJoinCollider.playerIDsCurrentlyTouching.Contains(plr.UserId))
                    {
                        for (int i = 0; i < 25; i++)
                        {
                            GorillaGameManager.instance.photonView.RPC("JoinPubWithFreinds", plr, null);
                        }
                    }
                }
            }
        }

        public static void LagOnYouTouch()
        {
            if (PhotonNetwork.InRoom)
            {
                foreach (VRRig rig in GorillaParent.instance.vrrigs)
                {
                    if (rig != null && rig != Utility.myVRRig())
                    {
                        if (Vector3.Distance(rig.headMesh.transform.position, Utility.myVRRig().rightHandTransform.position) <= 0.50f || Vector3.Distance(rig.headMesh.transform.position, Utility.myVRRig().leftHandTransform.position) <= 0.50f)
                        {
                            for (int i = 0; i < 50; i++)
                            {
                                PhotonNetwork.RaiseEvent(2, null, new RaiseEventOptions { TargetActors = new int[] { rig.photonView.Owner.ActorNumber } }, SendOptions.SendUnreliable);
                                PhotonNetwork.RaiseEvent(3, null, new RaiseEventOptions { TargetActors = new int[] { rig.photonView.Owner.ActorNumber } }, SendOptions.SendUnreliable);
                            }
                            PhotonNetwork.SendAllOutgoingCommands();
                        }
                    }
                }
            }
        }

        public static void CrashOnYouTouch()
        {
            if (PhotonNetwork.InRoom)
            {
                foreach (VRRig rig in GorillaParent.instance.vrrigs)
                {
                    if (rig != null && rig != Utility.myVRRig())
                    {
                        if (Vector3.Distance(rig.headMesh.transform.position, Utility.myVRRig().rightHandTransform.position) <= 0.50f || Vector3.Distance(rig.headMesh.transform.position, Utility.myVRRig().leftHandTransform.position) <= 0.50f)
                        {
                            for (int i = 0; i < 150; i++)
                            {
                                PhotonNetwork.RaiseEvent(2, null, new RaiseEventOptions { TargetActors = new int[] { rig.photonView.Owner.ActorNumber } }, SendOptions.SendUnreliable);
                                PhotonNetwork.RaiseEvent(3, null, new RaiseEventOptions { TargetActors = new int[] { rig.photonView.Owner.ActorNumber } }, SendOptions.SendUnreliable);
                            }
                            PhotonNetwork.SendAllOutgoingCommands();
                        }
                    }
                }
            }
        }

        public static void CrashGunV2()
        {
            if (Main.GetGunInput(false))
            {
                var GunData = Main.RenderGun();
                GameObject NewPointer = GunData.Pointer;
                RaycastHit Ray = GunData.Ray;

                if (Main.gunLocked && Main.lockTarget != null)
                {
                    for (int i = 0; i < 25; i++)
                    {
                        Utility.myVRRig().photonView.RPC("RequestCosmetics", RpcTarget.Others, null);
                        Utility.myVRRig().photonView.RPC("UpdatePlayerCosmetic", RpcTarget.Others, null);
                        Utility.BetaCrashPlayer(Main.lockTarget.photonView.Owner);
                    }
                }

                if (Main.GetGunInput(true))
                {
                    VRRig who = Ray.collider.GetComponentInParent<VRRig>();
                    if (who != null && who != Utility.myVRRig())
                    {
                        Main.gunLocked = true;
                        Main.lockTarget = who;
                    }
                }
            }
            else
            {
                Main.lockTarget = null;
                if (Main.gunLocked)
                    Main.gunLocked = false;
            }
        }

        public static void KickGun()
        {
            if (Main.GetGunInput(false))
            {
                var GunData = Main.RenderGun();
                GameObject NewPointer = GunData.Pointer;
                RaycastHit Ray = GunData.Ray;

                if (Main.gunLocked && Main.lockTarget != null)
                {
                    GorillaComputer.instance.friendJoinCollider.playerIDsCurrentlyTouching.Add(Main.lockTarget.photonView.Owner.UserId);
                    PhotonView photonView = GorillaGameManager.instance.photonView;
                    if (Main.lockTarget != null && GorillaComputer.instance.friendJoinCollider.playerIDsCurrentlyTouching.Contains(Main.lockTarget.photonView.Owner.UserId))
                    {
                        for (int i = 0; i < 25; i++)
                        {
                            photonView.RPC("JoinPubWithFreinds", Main.lockTarget.photonView.Owner, null);
                        }
                    }
                }

                if (Main.GetGunInput(true))
                {
                    VRRig who = Ray.collider.GetComponentInParent<VRRig>();
                    if (who != null && who != Utility.myVRRig())
                    {
                        Main.gunLocked = true;
                        Main.lockTarget = who;
                    }
                }
            }
            else
            {
                Main.lockTarget = null;
                if (Main.gunLocked)
                    Main.gunLocked = false;
            }
        }


        public static void BanGun()
        {
            if (Main.GetGunInput(false))
            {
                var GunData = Main.RenderGun();
                GameObject NewPointer = GunData.Pointer;
                RaycastHit Ray = GunData.Ray;

                if (Main.GetGunInput(true))
                {
                    VRRig who = Ray.collider.GetComponentInParent<VRRig>();
                    if (who != null && who != Utility.myVRRig())
                    {
                        Utility.BetaBanAll(who.photonView.Owner.UserId);
                    }
                }
            }
            else
            {
                Main.lockTarget = null;
                if (Main.gunLocked)
                    Main.gunLocked = false;
            }
        }
        public static void SlowAll()
        {
            Utility.SetMaster(Utility.MyPlayer());
            Utility.myVRRig().photonView.RPC("SetTaggedTime", RpcTarget.Others, null);
        }

        public static void SlowGun()
        {
            if (Main.GetGunInput(false))
            {
                var GunData = Main.RenderGun();
                GameObject NewPointer = GunData.Pointer;
                RaycastHit Ray = GunData.Ray;


                if (Main.gunLocked && Main.lockTarget != null)
                {
                    Utility.SetMaster(Utility.MyPlayer());
                    Utility.myVRRig().photonView.RPC("SetTaggedTime", Main.lockTarget.photonView.Owner, null);
                }

                if (Main.GetGunInput(true))
                {
                    VRRig who = Ray.collider.GetComponentInParent<VRRig>();
                    if (who != null && who != Utility.myVRRig())
                    {
                        Main.gunLocked = true;
                        Main.lockTarget = who;
                    }
                    PhotonNetwork.SendAllOutgoingCommands();
                }
            }
            else
            {
                Main.lockTarget = null;
                if (Main.gunLocked)
                    Main.gunLocked = false;
            }
        }

        public static void CrashAllV2()
        {
            if (PhotonNetwork.InRoom)
            {
                foreach (VRRig rig in GorillaParent.instance.vrrigs)
                {
                    if (rig != null && rig != Utility.myVRRig())
                    {
                        if (Utility.RightTrigger)
                        {
                            Utility.BetaCrashAllV2(rig);
                            Utility.BetaCrashAllV2(rig);
                            Utility.BetaCrashAllV2(rig);
                            Utility.BetaCrashAllV2(rig);
                            Utility.BetaCrashAllV2(rig);
                            PhotonNetwork.SendAllOutgoingCommands();
                        }
                    }
                }
            }
        }

        public static void CrashAllV3()
        {
            if (PhotonNetwork.InRoom)
            {
                if (Utility.RightTrigger)
                {
                    Hashtable hash = new Hashtable(1);
                    hash.Add(0, BoxManager.BoxAny(float.NaN));
                    PhotonNetwork.NetworkingClient.OpRaiseEvent(207, hash, null, ExitGames.Client.Photon.SendOptions.SendUnreliable);
                    PhotonNetwork.NetworkingClient.OpRaiseEvent((byte)UnityEngine.Random.Range(200, 212), hash, null, ExitGames.Client.Photon.SendOptions.SendUnreliable);
                    PhotonNetwork.SendAllOutgoingCommands();
                }
            }
        }

        public static void CrashAllV4()
        {
            if (PhotonNetwork.InRoom)
            {
                if (Utility.RightTrigger)
                {
                    for (int i = 0; i < 150; i++)
                    {
                        PhotonNetwork.RaiseEvent(2, null, new RaiseEventOptions { Receivers = ReceiverGroup.Others }, SendOptions.SendUnreliable);
                        PhotonNetwork.RaiseEvent(3, null, new RaiseEventOptions { Receivers = ReceiverGroup.Others }, SendOptions.SendUnreliable);
                    }
                    PhotonNetwork.SendAllOutgoingCommands();
                }
            }
        }

        public static void CrashAllV6()
        {
            if (PhotonNetwork.InRoom)
            {
                if (Utility.RightTrigger)
                {
                    for (int i = 0; i < 700; i++)
                    {
                        PhotonNetwork.RaiseEvent(2, null, new RaiseEventOptions { Receivers = ReceiverGroup.Others }, SendOptions.SendUnreliable);
                        PhotonNetwork.RaiseEvent(2, null, new RaiseEventOptions { Receivers = ReceiverGroup.Others }, SendOptions.SendUnreliable);
                    }
                    for (int j = 0; j < 700; j++)
                    {
                        PhotonNetwork.RaiseEvent(3, null, new RaiseEventOptions { Receivers = ReceiverGroup.Others }, SendOptions.SendUnreliable);
                        PhotonNetwork.RaiseEvent(3, null, new RaiseEventOptions { Receivers = ReceiverGroup.Others }, SendOptions.SendUnreliable);
                    }
                }
            }
        }

        public static void CrashAllV5()
        {
            if (PhotonNetwork.InRoom)
            {
                if (Utility.RightTrigger)
                {
                    foreach (Photon.Realtime.Player plr in PhotonNetwork.PlayerListOthers)
                    {
                        PhotonNetwork.DestroyPlayerObjects(plr);
                        PhotonNetwork.SendDestroyOfPlayer(plr.ActorNumber);
                        PhotonNetwork.OpRemoveCompleteCacheOfPlayer(plr.ActorNumber);
                    }
                    for (int i = 0; i < 150; i++)
                    {
                        PhotonNetwork.RaiseEvent(2, null, new RaiseEventOptions { Receivers = ReceiverGroup.Others }, SendOptions.SendUnreliable);
                        PhotonNetwork.RaiseEvent(3, null, new RaiseEventOptions { Receivers = ReceiverGroup.Others }, SendOptions.SendUnreliable);
                        PhotonNetwork.RaiseEvent((byte)UnityEngine.Random.Range(200, 212), null, new RaiseEventOptions { Receivers = ReceiverGroup.Others }, SendOptions.SendUnreliable);
                    }
                    PhotonNetwork.SendAllOutgoingCommands();
                }
            }
        }

        public static void CrashGunV5()
        {
            if (Main.GetGunInput(false))
            {
                var GunData = Main.RenderGun();
                GameObject NewPointer = GunData.Pointer;
                RaycastHit Ray = GunData.Ray;
                Photon.Realtime.Player plr = Ray.collider.GetComponentInParent<PhotonView>().Owner;

                if (Main.GetGunInput(true))
                {
                    for (int i = 0; i < 150; i++)
                    {
                        PhotonNetwork.DestroyPlayerObjects(plr);
                        PhotonNetwork.SendDestroyOfPlayer(plr.ActorNumber);
                        PhotonNetwork.OpRemoveCompleteCacheOfPlayer(plr.ActorNumber);
                        PhotonNetwork.RaiseEvent(2, null, new RaiseEventOptions { TargetActors = new int[] { plr.ActorNumber } }, SendOptions.SendUnreliable);
                        PhotonNetwork.RaiseEvent(3, null, new RaiseEventOptions { TargetActors = new int[] { plr.ActorNumber } }, SendOptions.SendUnreliable);
                        PhotonNetwork.RaiseEvent((byte)UnityEngine.Random.Range(200, 212), null, new RaiseEventOptions { TargetActors = new int[] { plr.ActorNumber } }, SendOptions.SendUnreliable);
                    }
                    PhotonNetwork.SendAllOutgoingCommands();
                }
            }
        }

        public static void CrashGunV3()
        {
            if (Main.GetGunInput(false))
            {
                var GunData = Main.RenderGun();
                GameObject NewPointer = GunData.Pointer;
                RaycastHit Ray = GunData.Ray;
                Photon.Realtime.Player plr = Ray.collider.GetComponentInParent<PhotonView>().Owner;

                if (Main.GetGunInput(true))
                {
                    for (int i = 0; i < 150; i++)
                    {
                        PhotonNetwork.RaiseEvent(2, null, new RaiseEventOptions { TargetActors = new int[] { plr.ActorNumber } }, SendOptions.SendUnreliable);
                        PhotonNetwork.RaiseEvent(3, null, new RaiseEventOptions { TargetActors = new int[] { plr.ActorNumber } }, SendOptions.SendUnreliable);
                    }
                    PhotonNetwork.SendAllOutgoingCommands();
                }
            }
        }

        public static void ActualInstaCrashGun()
        {
            if (Main.GetGunInput(false))
            {
                var GunData = Main.RenderGun();
                GameObject NewPointer = GunData.Pointer;
                RaycastHit Ray = GunData.Ray;
                Photon.Realtime.Player plr = Ray.collider.GetComponentInParent<PhotonView>().Owner;

                if (Main.GetGunInput(true))
                {
                    for (int i = 0; i < 700; i++)
                    {
                        PhotonNetwork.RaiseEvent(2, null, new RaiseEventOptions { TargetActors = new int[] { plr.ActorNumber } }, SendOptions.SendUnreliable);
                        PhotonNetwork.RaiseEvent(2, null, new RaiseEventOptions { TargetActors = new int[] { plr.ActorNumber } }, SendOptions.SendUnreliable);
                    }
                    for (int j = 0; j < 700; j++)
                    {
                        PhotonNetwork.RaiseEvent(3, null, new RaiseEventOptions { TargetActors = new int[] { plr.ActorNumber } }, SendOptions.SendUnreliable);
                        PhotonNetwork.RaiseEvent(3, null, new RaiseEventOptions { TargetActors = new int[] { plr.ActorNumber } }, SendOptions.SendUnreliable);
                    }
                    PhotonNetwork.SendAllOutgoingCommands();
                }
            }
        }

        public static void CrashGunV4()
        {
            if (Main.GetGunInput(false))
            {
                var GunData = Main.RenderGun();
                GameObject NewPointer = GunData.Pointer;
                RaycastHit Ray = GunData.Ray;
                Photon.Realtime.Player plr = Ray.collider.GetComponentInParent<PhotonView>().Owner;

                if (Main.GetGunInput(true))
                {
                    for (int i = 0; i < 150; i++)
                    {
                        PhotonNetwork.RaiseEvent((byte)UnityEngine.Random.Range(200, 214), null, new RaiseEventOptions { TargetActors = new int[] { plr.ActorNumber } }, SendOptions.SendUnreliable);
                        PhotonNetwork.RaiseEvent((byte)UnityEngine.Random.Range(200, 214), null, new RaiseEventOptions { TargetActors = new int[] { plr.ActorNumber } }, SendOptions.SendUnreliable);
                    }
                    PhotonNetwork.SendAllOutgoingCommands();
                }
            }
        }

        public static void CrashAll()
        {
            if (PhotonNetwork.InRoom)
            {
                Utility.MakeMeMaster();
                foreach (Photon.Realtime.Player player in PhotonNetwork.PlayerListOthers)
                {
                    if (Utility.RightTrigger)
                    {
                        Utility.BetaCrashPlayer(player);
                        PhotonNetwork.SendAllOutgoingCommands();
                    }
                }
            }
        }

        public static void FloatGun()
        {
            if (Main.GetGunInput(false))
            {   
                var GunData = Main.RenderGun();
                GameObject NewPointer = GunData.Pointer;
                RaycastHit Ray = GunData.Ray;

                if (Main.gunLocked && Main.lockTarget != null)
                {
                    Vector3 basePos = Main.lockTarget.headMesh.transform.position;
                    Vector3 offset = new Vector3(Random.Range(-0.05f, 0.05f), Random.Range(-0.05f, 0.05f), Random.Range(-0.05f, 0.05f));
                    Utility.BetaSpawnPrefab("bulletPrefab", basePos + offset, Quaternion.identity);
                }

                if (Main.GetGunInput(true))
                {
                    VRRig who = Ray.collider.GetComponentInParent<VRRig>();
                    if (who != null && who != Utility.myVRRig())
                    {
                        Main.gunLocked = true;
                        Main.lockTarget = who;
                    }
                }
            }
            else
            {
                Main.lockTarget = null;
                if (Main.gunLocked)
                    Main.gunLocked = false;
            }
        }

        public static void CrashGun()
        {
            if (Main.GetGunInput(false))
            {
                var GunData = Main.RenderGun();
                GameObject NewPointer = GunData.Pointer;
                RaycastHit Ray = GunData.Ray;

                Utility.SetMaster(Utility.MyPlayer());

                if (Main.gunLocked && Main.lockTarget != null)
                {
                    Utility.BetaCrashPlayer(Main.lockTarget.photonView.Owner);
                    Utility.BetaDestroyPlayers(Main.lockTarget.photonView.Owner);
                    Utility.BetaDestroyPlayers(Main.lockTarget.photonView.Owner);
                    Utility.BetaDestroyPlayers(Main.lockTarget.photonView.Owner);
                    Utility.BetaDestroyPlayers(Main.lockTarget.photonView.Owner);
                    Utility.BetaCrashPlayer(Main.lockTarget.photonView.Owner);
                }

                if (Main.GetGunInput(true))
                {
                    VRRig who = Ray.collider.GetComponentInParent<VRRig>();
                    if (who != null && who != Utility.myVRRig())
                    {
                        Main.gunLocked = true;
                        Main.lockTarget = who;
                    }
                    PhotonNetwork.SendAllOutgoingCommands();
                }
            }
            else
            {
                Main.lockTarget = null;
                if (Main.gunLocked)
                    Main.gunLocked = false;
            }
        }

        public static void LagGun()
        {
            if (Main.GetGunInput(false))
            {
                var GunData = Main.RenderGun();
                GameObject NewPointer = GunData.Pointer;
                RaycastHit Ray = GunData.Ray;

                Utility.SetMaster(Utility.MyPlayer());

                if (Main.gunLocked && Main.lockTarget != null)
                {
                    for (int i = 0; i < 225; i++)
                    {
                        RPCManager.RigRPC("SetJumpMultiplier", Main.lockTarget.photonView.Owner, new object[] { float.NaN });
                        RPCManager.RigRPC("SetJumpLimit", Main.lockTarget.photonView.Owner, new object[] { float.NaN });
                        RPCManager.RigRPC("RequestCosmetics", Main.lockTarget.photonView.Owner, new object[] { });
                        GorillaTagger.Instance.myVRRig.photonView.RPC("RequestCosmetics", Main.lockTarget.photonView.Owner, null);
                        GorillaGameManager.instance.photonView.RPC("UpdatePlayerCosmetic", Main.lockTarget.photonView.Owner, null);
                    }
                }

                if (Main.GetGunInput(true))
                {
                    VRRig who = Ray.collider.GetComponentInParent<VRRig>();
                    if (who != null && who != Utility.myVRRig())
                    {
                        Main.gunLocked = true;
                        Main.lockTarget = who;
                    }
                    PhotonNetwork.SendAllOutgoingCommands();
                }
            }
            else
            {
                Main.lockTarget = null;
                if (Main.gunLocked)
                    Main.gunLocked = false;
            }
        }

        public static void LagAll()
        {
            if (Utility.RightTrigger)
            {
                for (int i = 0; i < 225; i++)
                {
                    RPCManager.RigRPC("SetJumpMultiplier", RpcTarget.Others, new object[] { float.NaN });
                    RPCManager.RigRPC("SetJumpLimit", RpcTarget.Others, new object[] { float.NaN });
                    RPCManager.RigRPC("RequestCosmetics", RpcTarget.Others, new object[] { });
                    GorillaTagger.Instance.myVRRig.photonView.RPC("RequestCosmetics", RpcTarget.Others, null);
                    GorillaGameManager.instance.photonView.RPC("UpdatePlayerCosmetic", RpcTarget.Others, null);
                }
                PhotonNetwork.SendAllOutgoingCommands();
            }
        }


        public static void GiveAllCosmetics()
        {
            CosmeticsController controller = CosmeticsController.instance;
            if (controller == null)
                return;
            foreach (CosmeticsController.CosmeticItem item in controller.allCosmetics)
            {
                controller.UnlockItem(item.displayName);
            }
            controller.UpdateWardrobeModelsAndButtons();
        }

    }
}
