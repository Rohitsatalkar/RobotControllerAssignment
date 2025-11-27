using RobotControllerApp.Interfaces;
namespace RobotControllerApp.Obstacles{
public class Spinner:IObstacle{
 public string Type=>"Spinner";
 public int RotationDegrees{get;}
 public Spinner(int d){RotationDegrees=d;}
}}