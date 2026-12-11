using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Solutions._2026
{
    public partial class Day2
    {
        //public static int Part1(string input)
        //{

        //    return output;
        //}

        //public static int Part2(string input)
        //{

        //    return output;
        //}

        private static readonly Dictionary<char, int> WAYPOINTS = new()
        { 
            {'r', 1}
            , {'o', 2} 
            , {'y', 3} 
            , {'g', 4} 
            , {'b', 5} 
            , {'v', 6} 
        };


        private const int WAYPOINTS_SIZE = 6;

        private static int CalculateDistanceTravelledFromWaypoints(string input)
        {
            int distanceTravelled = 0;
            char lastWaypoint = 'r';

            foreach (char nextWaypoint in input)
            {
                int distanceToNext = ((WAYPOINTS[nextWaypoint] - WAYPOINTS[lastWaypoint]) + WAYPOINTS_SIZE) % WAYPOINTS_SIZE;
                if (distanceToNext == 0)
                {
                    distanceToNext = WAYPOINTS_SIZE;
                }
                distanceTravelled += distanceToNext;
                lastWaypoint = nextWaypoint;
            }

            return distanceTravelled;
        }

        public static int Part1(string input)
        {
            return CalculateDistanceTravelledFromWaypoints(input);
        }

        private static readonly Dictionary<char, int> WAYPOINTS_MAX_DIST = new()
        {
            {'r', 1}
            , {'v', 2}
            , {'b', 3}
            , {'g', 4}
            , {'y', 5}
            , {'o', 6}
        };
        public static int Part2(string input)
        {
            return CalculateDistanceTravelledFromWaypoints(new string (input.OrderBy(c => WAYPOINTS_MAX_DIST[c]).ToArray()));
        }
    }
}
