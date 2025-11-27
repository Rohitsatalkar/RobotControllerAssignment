using RobotControllerApp.Interfaces;
using RobotControllerApp.Models;
namespace RobotControllerApp.Core{
public class Robot:IRobot{
 public string Type{get;}
 public Point Position{get;set;}
 public Direction Direction{get;set;}
 public Robot(string type,Point start,Direction dir){
   Type=type;Position=start;Direction=dir;}
 public void TurnLeft()=>Direction=Direction.TurnLeft();
 public void TurnRight()=>Direction=Direction.TurnRight();
 public override string ToString()=>$"{Type} Robot at {Position} facing {Direction}"; }
}