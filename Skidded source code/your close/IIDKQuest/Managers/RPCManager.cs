// Ported from JupiterX 3.1.0 | Managers/RPCManager.cs
// GTDoorRPC variants dropped: the current game Assembly-CSharp has no GTDoor type.

using Photon.Pun;
using UnhollowerBaseLib;

namespace IIDKQuest.Managers
{
    public class RPCManager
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
