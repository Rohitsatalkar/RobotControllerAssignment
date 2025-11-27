using System;
using RobotControllerApp.Core;
using RobotControllerApp.Models;
using RobotControllerApp.Obstacles;
using RobotControllerApp.Behaviors;

class Program{
 static void Main(){
   var grid=new Grid(10,10);
   grid.AddObstacle(new Point(2,2),new Rock());
   grid.AddObstacle(new Point(4,4),new Hole(new Point(0,9)));
   grid.AddObstacle(new Point(3,1),new Spinner(90));

   var registry=new BehaviorRegistry();
   registry.LoadFromJson("behaviors.json",BehaviorActionFactory.GetByName);

   var robot=new Robot("Basic",new Point(0,0),Direction.North);
   var controller=new RobotController(grid,robot,registry);
   controller.Execute("LFFFRFFLFFFFRLFFFR");
   Console.WriteLine($"Final: {robot.Position} facing {robot.Direction}");
   Console.WriteLine("Path:");
   foreach(var p in controller.Path)Console.WriteLine(p);
 }}
