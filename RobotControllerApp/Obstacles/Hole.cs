using RobotControllerApp.Interfaces;
using RobotControllerApp.Models;
namespace RobotControllerApp.Obstacles{
public class Hole:IObstacle{
 public string Type=>"Hole";
 public Point Target{get;}
 public Hole(Point t){Target=t;}
}}