using System.Collections.Generic;
using RobotControllerApp.Interfaces;
using RobotControllerApp.Models;
namespace RobotControllerApp.Core{
public class Grid{
 private readonly Dictionary<Point,IObstacle> _obs=new();
 public int Width{get;} public int Height{get;}
 public Grid(int w,int h){Width=w;Height=h;}
 public void AddObstacle(Point p,IObstacle o)=>_obs[p]=o;
 public bool RemoveObstacle(Point p){if(_obs.ContainsKey(p)){_obs.Remove(p);return true;}return false;}
 public IObstacle GetObstacle(Point p)=>_obs.TryGetValue(p,out var o)?o:null;
 public bool InBounds(Point p)=>p.X>=0&&p.Y>=0&&p.X<Width&&p.Y<Height;
}}