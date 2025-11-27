namespace RobotControllerApp.Models{
public record Point(int X,int Y){
 public Point Forward(Direction dir)=>dir switch{
   Direction.North=>new Point(X,Y+1),
   Direction.South=>new Point(X,Y-1),
   Direction.East=>new Point(X+1,Y),
   Direction.West=>new Point(X-1,Y),
   _=>this};
 public override string ToString()=>$"({X},{Y})";
}}