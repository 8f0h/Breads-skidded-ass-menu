using Photon.Pun;
using UnityEngine;

namespace IIDKQuest.Mods
{
    public static class VectorExtensions
    {
        public static Vector3 X_Z(this Vector3 vector3)
        {
            return new Vector3(vector3.x, 0f, vector3.z);
        }
    }

    public static class GameObjectExtensions
    {
        public static T GetOrAddComponent<T>(this GameObject obj) where T : Component
        {
            T component = obj.GetComponent<T>();
            if (component == null)
                component = obj.AddComponent<T>();
            return component;
        }

        public static T GetOrAddComponent<T>(this Component obj) where T : Component
        {
            T component = obj.GetComponent<T>();
            if (component == null)
                component = obj.gameObject.AddComponent<T>();
            return component;
        }
    }

    public static class VRRigExtensions
    {
        public static bool IsLocal(this VRRig rig)
        {
            if (rig == null || GorillaTagger.Instance == null)
                return false;
            return PhotonNetwork.InRoom ? rig == GorillaTagger.Instance.myVRRig : rig == GorillaTagger.Instance.offlineVRRig;
        }
    }
}
