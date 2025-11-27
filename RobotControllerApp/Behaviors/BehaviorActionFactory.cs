using RobotControllerApp.Interfaces;
using RobotControllerApp.Models;
using RobotControllerApp.Obstacles;
using RobotControllerApp.Core;
namespace RobotControllerApp.Behaviors{
public static class BehaviorActionFactory{
 public static BehaviorAction GetByName(string name)=>name switch{
   "Block"=>(r,o,g,t)=>{},
   "Teleport"=>(r,o,g,t)=>{if(o is Hole h) r.Position=h.Target;},
   "Rotate"=>(r,o,g,t)=>{r.Position=t;if(o is Spinner s) r.Direction=r.Direction.Rotate(s.RotationDegrees);},
   "Crush"=>(r,o,g,t)=>{g.RemoveObstacle(t);r.Position=t;},
   "Ignore"=>(r,o,g,t)=>{r.Position=t;},
   _=>(r,o,g,t)=>{}};
}}