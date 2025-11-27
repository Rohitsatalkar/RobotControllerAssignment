using Xunit;
using RobotControllerApp.Core;
using RobotControllerApp.Models;
using RobotControllerApp.Obstacles;
using RobotControllerApp.Behaviors;

public class RobotTests{
 [Fact]
 public void Basic_BlockedByRock(){
   var g=new Grid(5,5);
   g.AddObstacle(new Point(1,0),new Rock());
   var reg=new BehaviorRegistry();
   reg.Register("Basic","Rock",BehaviorActionFactory.GetByName("Block"));
   var r=new Robot("Basic",new Point(0,0),Direction.East);
   var c=new RobotController(g,r,reg);
   c.Execute("F");
   Assert.Equal(new Point(0,0),r.Position);
 }}

