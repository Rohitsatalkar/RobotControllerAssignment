using RobotControllerApp.Models;
namespace RobotControllerApp.Interfaces{
public interface IRobot{
 string Type{get;}
 Point Position{get;set;}
 Direction Direction{get;set;}
 void TurnLeft();
 void TurnRight();
}}