using System;
using RunicInteraction;
using RunicInteraction.Integration;
using UnityEngine;
internal static class Program {
 static int passed;
 static void Check(bool ok){if(!ok)throw new Exception("Assertion failed");}
 static Door Reset(int id=1) {
  DoorAutoCloseRuntime.Shutdown(); Time.realtimeSinceStartup=0; Player.m_localPlayer=new Player();
  PrivateArea.Allowed=true; Physics.Blocked=false; InteractionConfig.AutoCloseDoors.Value=true; ValheimAccess.Closes=0;
  var door=new Door(); door.View.Data.m_uid=new ZDOID{Value=id}; door.View.Data.State=1; return door;
 }
 static void Tick(float time){Time.realtimeSinceStartup=time;DoorAutoCloseRuntime.Tick();}
 static void Run(string name,Action test){test();passed++;System.Console.WriteLine("PASS "+name);}
 static void Main(){
  Run("World-generated and non-piece doors never auto-close through either path",()=>{
   foreach(bool missingPiece in new[]{false,true}) {
    var door=Reset();if(missingPiece)door.Piece=null;else door.Piece.Creator=0;
    door.View.Owner=false;DoorAutoCloseRuntime.ObserveState(door);Tick(5);
    Check(door.View.Data.State==1&&ValheimAccess.Closes==0&&door.View.Claims==0);
    door.View.Data.State=0;
    var capture=DoorAutoCloseRuntime.BeforeInteract(door,Player.m_localPlayer,false);
    Check(!capture.Eligible);door.View.Data.State=1;DoorAutoCloseRuntime.AfterInteract(capture,true);Tick(10);
    Check(door.View.Data.State==1&&ValheimAccess.Closes==0&&door.View.Claims==0);
   }
  });
  Run("Player-built door opened locally still auto-closes",()=>{
   var door=Reset();door.Piece.Creator=9876;door.View.Data.State=0;
   var capture=DoorAutoCloseRuntime.BeforeInteract(door,Player.m_localPlayer,false);Check(capture.Eligible);
   door.View.Data.State=1;DoorAutoCloseRuntime.AfterInteract(capture,true);Tick(4);
   Check(door.View.Data.State==0&&ValheimAccess.Closes==1);
  });
  Run("Construction eligibility is rechecked before closing or claiming ownership",()=>{
   var door=Reset();door.View.Owner=false;DoorAutoCloseRuntime.ObserveState(door);
   door.Piece.Creator=0;Tick(4);Check(door.View.Data.State==1&&ValheimAccess.Closes==0&&door.View.Claims==0);
   door.Piece.Creator=42;Tick(8);Check(ValheimAccess.Closes==0);
  });
  Run("Construction eligibility is rechecked after local interaction",()=>{
   var door=Reset();door.View.Data.State=0;
   var capture=DoorAutoCloseRuntime.BeforeInteract(door,Player.m_localPlayer,false);
   door.Piece.Creator=0;door.View.Data.State=1;DoorAutoCloseRuntime.AfterInteract(capture,true);
   door.Piece.Creator=42;Tick(4);Check(door.View.Data.State==1&&ValheimAccess.Closes==0);
  });
  Run("Remote opening closes without calling local Interact",()=>{
   var door=Reset(); DoorAutoCloseRuntime.ObserveState(door); Tick(3.9f); Check(door.View.Data.State==1);
   Tick(4);Check(door.View.Data.State==0&&ValheimAccess.Closes==1);
  });
  Run("Repeated synchronization does not reset the deadline",()=>{
   var door=Reset();DoorAutoCloseRuntime.ObserveState(door);
   for(int i=1;i<20;i++){Time.realtimeSinceStartup=i*.2f;DoorAutoCloseRuntime.ObserveState(door);}
   Tick(4);Check(door.View.Data.State==0);
  });
  Run("Close and reopen starts a fresh delay",()=>{
   var door=Reset();DoorAutoCloseRuntime.ObserveState(door);Time.realtimeSinceStartup=2;door.View.Data.State=0;
   DoorAutoCloseRuntime.ObserveState(door);Time.realtimeSinceStartup=3;door.View.Data.State=-1;DoorAutoCloseRuntime.ObserveState(door);
   Tick(4);Check(door.View.Data.State==-1);Tick(7);Check(door.View.Data.State==0);
  });
  Run("Obstruction defers closure until doorway clears",()=>{
   var door=Reset();DoorAutoCloseRuntime.ObserveState(door);Physics.Blocked=true;Tick(4);Check(ValheimAccess.Closes==0);
   Physics.Blocked=false;Tick(4.5f);Check(door.View.Data.State==0);
  });
  Run("Ownership is claimed before native close",()=>{
   var door=Reset();door.View.Owner=false;DoorAutoCloseRuntime.ObserveState(door);Tick(4);Check(door.View.Claims==1&&ValheimAccess.Closes==0);
   Tick(4.25f);Check(door.View.Data.State==0);
  });
  Run("Ward denial and restricted doors remain unchanged",()=>{
   var door=Reset();PrivateArea.Allowed=false;DoorAutoCloseRuntime.ObserveState(door);Tick(5);Check(ValheimAccess.Closes==0);
   PrivateArea.Allowed=true;door.m_canNotBeClosed=true;DoorAutoCloseRuntime.ObserveState(door);Tick(10);Check(ValheimAccess.Closes==0);
   door.m_canNotBeClosed=false;door.m_keyItem=new UnityEngine.Object();DoorAutoCloseRuntime.ObserveState(door);Tick(15);Check(ValheimAccess.Closes==0);
  });
  Run("Native synchronous close observation cannot remove the next timer",()=>{
   var a=Reset();var b=new Door();b.View.Data.m_uid=new ZDOID{Value=2};b.View.Data.State=-1;
   DoorAutoCloseRuntime.ObserveState(a);DoorAutoCloseRuntime.ObserveState(b);Tick(4);
   Check(a.View.Data.State==0&&b.View.Data.State==0&&ValheimAccess.Closes==2);
  });
  Run("Disabled feature and absent local player do not close",()=>{
   var door=Reset();InteractionConfig.AutoCloseDoors.Value=false;DoorAutoCloseRuntime.ObserveState(door);Tick(5);Check(ValheimAccess.Closes==0);
   InteractionConfig.AutoCloseDoors.Value=true;Player.m_localPlayer=null;DoorAutoCloseRuntime.ObserveState(door);Tick(10);Check(ValheimAccess.Closes==0);
  });
  Run("Changed door identity and revoked access invalidate the timer",()=>{
   var door=Reset();DoorAutoCloseRuntime.ObserveState(door);door.View.Data.m_uid=new ZDOID{Value=2};Tick(4);Check(ValheimAccess.Closes==0);
   door=Reset();DoorAutoCloseRuntime.ObserveState(door);PrivateArea.Allowed=false;Tick(4);Check(ValheimAccess.Closes==0);
  });
  Run("Door animation can finish before closing is retried",()=>{
   var door=Reset();DoorAutoCloseRuntime.ObserveState(door);door.Animated=false;Tick(4);Check(ValheimAccess.Closes==0);
   door.Animated=true;Tick(4.2f);Check(ValheimAccess.Closes==1);
  });
  System.Console.WriteLine($"PASS: {passed} door runtime regressions");
 }
}
