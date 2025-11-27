using System.Collections.Generic;
using RobotControllerApp.Models;
using RobotControllerApp.Behaviors;
using RobotControllerApp.Interfaces;
using RobotControllerApp.Core;
namespace RobotControllerApp.Core{
public class RobotController{
 private readonly Grid grid;
 private readonly IRobot robot;
 private readonly BehaviorRegistry reg;
 public List<Point> Path{get;}=new();
 public RobotController(Grid g,IRobot r,BehaviorRegistry b){grid=g;robot=r;reg=b;Path.Add(robot.Position);}
 public void Execute(string cmds){
   foreach(var c in cmds){
     switch(c){
       case 'L':robot.TurnLeft();break;
       case 'R':robot.TurnRight();break;
       case 'F':MoveForward();break;}
     Path.Add(robot.Position);
 }} 
 private void MoveForward(){
   var next=robot.Position.Forward(robot.Direction);
   if(!grid.InBounds(next))return;
   var obs=grid.GetObstacle(next);
   if(obs==null){robot.Position=next;return;}
   var act=reg.Get(robot.Type,obs.Type);
   if(act==null)return;
   act(robot,obs,grid,next);
 }}}
