using System;
namespace UnityEngine {
 public class Object { public static implicit operator bool(Object o)=>o!=null; }
 public class Component:Object { public Transform transform=new(); public ZNetView View=new(); public T GetComponent<T>() where T:class=>typeof(T)==typeof(Piece)?(this as Door)?.Piece as T:View as T; }
 public class Transform { public Vector3 position; public bool IsChildOf(Transform t)=>ReferenceEquals(this,t); }
 public struct Vector3 { public static Vector3 up=>new(); public static Vector3 operator +(Vector3 a,Vector3 b)=>new(); }
 public class Collider:Component { public Rigidbody attachedRigidbody; public Character Character; public T GetComponentInParent<T>() where T:class=>Character as T; }
 public class Rigidbody:Object { public bool isKinematic; }
 public enum QueryTriggerInteraction { Ignore }
 public static class Physics { public const int AllLayers=-1; public static bool Blocked; public static int OverlapSphereNonAlloc(Vector3 p,float r,Collider[] target,int mask,QueryTriggerInteraction q) {
  if(!Blocked)return 0; target[0]=new Collider{Character=new Character()}; return 1;
 } }
 public static class Mathf { public static float Max(float a,float b)=>Math.Max(a,b); public static float Clamp(float f,float a,float b)=>Math.Clamp(f,a,b); }
 public static class Time { public static float realtimeSinceStartup; }
}
public class Character:UnityEngine.Component { public bool Owner=true; public bool IsOwner()=>Owner; }
public class Humanoid:Character {}
public class Player:Humanoid { public static Player m_localPlayer; public bool Dead; public bool IsDead()=>Dead; }
public class Piece:UnityEngine.Object { public long Creator=42; public bool IsPlacedByPlayer()=>Creator!=0; }
public class Door:UnityEngine.Component { public Piece Piece=new(); public bool m_canNotBeClosed; public UnityEngine.Object m_keyItem; public bool Animated=true; }
public struct ZDOID { public int Value; public bool IsNone()=>Value==0; public static bool operator ==(ZDOID a,ZDOID b)=>a.Value==b.Value; public static bool operator !=(ZDOID a,ZDOID b)=>a.Value!=b.Value; public override bool Equals(object o)=>o is ZDOID d&&d==this; public override int GetHashCode()=>Value; }
public class ZDO { public ZDOID m_uid; public uint DataRevision; public int State, Prefab=123; public bool IsValid()=>true; public int GetInt(int key)=>State; public int GetPrefab()=>Prefab; }
public class ZNetView:UnityEngine.Object { public ZDO Data=new(); public bool Owner=true; public int Claims; public bool IsValid()=>true; public ZDO GetZDO()=>Data; public bool IsOwner()=>Owner; public void ClaimOwnership(){Owner=true;Claims++;} }
public static class ZDOVars { public const int s_state=1; }
public static class ZNet { public static long GetUID()=>1; }
public static class PrivateArea { public static bool Allowed=true; public static bool CheckAccess(UnityEngine.Vector3 p,float r,bool flash,bool ward)=>Allowed; }
namespace RunicInteraction {
 public class Entry<T> { public T Value; public Entry(T value){Value=value;} }
 internal static class InteractionConfig {
  public static Entry<bool> Enabled=new(true),AutoCloseDoors=new(true);
  public static Entry<float> DoorDelaySeconds=new(4),DoorRecentUseSeconds=new(1.5f),DoorObstructionRadius=new(.9f);
 }
 internal static class Diagnostics { public static void Warn(string message){} }
}
namespace RunicInteraction.Integration {
 internal static class ValheimAccess {
  public static int Closes;
  public static bool DoorCanInteract(Door door)=>door.Animated;
  public static void CloseDoor(Door door,long sender) {
   if(!door.View.Owner)throw new Exception("not owner");
   door.View.Data.State=door.View.Data.State==0?1:0; Closes++;
   DoorAutoCloseRuntime.ObserveState(door); // native RPC calls UpdateState synchronously
  }
 }
}
