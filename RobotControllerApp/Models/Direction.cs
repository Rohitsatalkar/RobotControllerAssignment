using RobotControllerApp.Models;
namespace RobotControllerApp.Models{
public enum Direction{North=0,East=1,South=2,West=3};
public static class DirectionExtensions{
 public static Direction TurnLeft(this Direction d)=>(Direction)(((int)d+3)%4);
 public static Direction TurnRight(this Direction d)=>(Direction)(((int)d+1)%4);
 public static Direction Rotate(this Direction d,int degrees){
   int steps=((degrees/90)%4+4)%4;
   return (Direction)(((int)d+steps)%4);
 } } }
