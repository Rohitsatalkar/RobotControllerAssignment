using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using RobotControllerApp.Models;
using RobotControllerApp.Interfaces;
using RobotControllerApp.Core;
using RobotControllerApp.Behaviors;
namespace RobotControllerApp.Behaviors{
public delegate void BehaviorAction(IRobot robot,IObstacle obstacle,Grid grid,Point target);
public class BehaviorRegistry{
 private readonly Dictionary<string,Dictionary<string,BehaviorAction>> map=new(StringComparer.OrdinalIgnoreCase);
 public void Register(string robot,string obs,BehaviorAction a){
   if(!map.TryGetValue(robot,out var inner)){inner=new(StringComparer.OrdinalIgnoreCase);map[robot]=inner;}
   inner[obs]=a;}
 public BehaviorAction Get(string robot,string obs){
   if(map.TryGetValue(robot,out var inner)&&inner.TryGetValue(obs,out var act))return act;
   return null;}
 public void LoadFromJson(string path,Func<string,BehaviorAction> factory){
   using var s=File.OpenRead(path);
   var doc=JsonDocument.Parse(s);
   foreach(var robot in doc.RootElement.EnumerateObject()){
     foreach(var obs in robot.Value.EnumerateObject()){
       var name=obs.Value.GetString();
       var action=factory(name);
       Register(robot.Name,obs.Name,action);
 }}}}}