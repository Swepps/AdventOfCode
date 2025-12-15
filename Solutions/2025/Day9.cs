using System.Data;
using System.Text.RegularExpressions;

namespace Solutions.Year2025
{
    public partial class MovieTheater
    {
        [GeneratedRegex(@"(\d+),(\d+)")]
        public static partial Regex SplitRectangleCornerPositions();

        public static IEnumerable<(T, T)> GetAllPairs<T>(IList<T> source)
        {
            return source.SelectMany((_, i) => source.Where((_, j) => i < j), (x, y) => (x, y));
        }

        internal struct Corner
        {
            public long X;
            public long Y;

            public long AreaWith(Corner other)
            {
                long deltaX = X - other.X;
                long deltaY = Y - other.Y;
                return (Math.Abs(deltaX) + 1) * (Math.Abs(deltaY) + 1);
            }
        }

        public static long Part1(string input)
        {
            List<Corner> corners = [];

            foreach (Match match in SplitRectangleCornerPositions().Matches(input))
            {
                corners.Add(
                    new()
                    {
                        X = long.Parse(match.Groups[1].Value),
                        Y = long.Parse(match.Groups[2].Value),
                    }
                );
            }

            long bestPairArea = 0;

            for (int i = 0; i < corners.Count; i++)
            {
                for (int j = i + 1; j < corners.Count; j++)
                {
                    long cornerPairArea = corners[i].AreaWith(corners[j]);

                    if (cornerPairArea > bestPairArea)
                    {
                        bestPairArea = cornerPairArea;
                    }
                }
            }

            return bestPairArea;
        }

        private static bool CornerTouchesSegment(Corner corner, (Corner Start, Corner End) segment)
        {
            return CornerTouchesSegment(corner.X, corner.Y, segment);
        }

        private static bool CornerTouchesSegment(long x, long y, (Corner Start, Corner End) segment)
        {
            if (x < Math.Min(segment.Start.X, segment.End.X))
                return false;
            if (x > Math.Max(segment.Start.X, segment.End.X))
                return false;
            if (y < Math.Min(segment.Start.Y, segment.End.Y))
                return false;
            if (y > Math.Max(segment.Start.Y, segment.End.Y))
                return false;

            return true;
        }

        private static bool ShapeContainsCorner(
            long x,
            long y,
            List<(Corner Start, Corner End)> shape
        )
        {
            int countSegmentIntersections = 0;

            // cull the list into only segments that could possibly be crossed
            List<(Corner Start, Corner End)> interestedSegments = [];
            foreach ((Corner segStart, Corner segEnd) in shape)
            {
                if (
                    x < Math.Min(segStart.X, segEnd.X)
                    || x > Math.Max(segStart.X, segEnd.X)
                    || y < Math.Min(segStart.Y, segEnd.Y)
                )
                {
                    continue;
                }

                interestedSegments.Add((segStart, segEnd));
            }

            foreach ((Corner Start, Corner End) segment in interestedSegments)
            {
                // if the segment contains the point then it's definitely in the shape
                // so return early
                if (CornerTouchesSegment(x, y, segment))
                {
                    return true;
                }

                // we're casting a ray south so need to do some jank with that in mind

                bool horizSeg = segment.Start.Y - segment.End.Y == 0;

                if (horizSeg)
                {
                    if (
                        x >= Math.Min(segment.Start.X, segment.End.X)
                        && x < Math.Max(segment.Start.X, segment.End.X)
                        && y >= segment.Start.Y
                    )
                    {
                        countSegmentIntersections++;
                    }
                }
            }

            return countSegmentIntersections % 2 == 1;
        }

        private static bool ShapeContainsCorner(
            Corner corner,
            List<(Corner Start, Corner End)> shape
        )
        {
            return ShapeContainsCorner(corner.X, corner.Y, shape);
        }

        private static bool ShapeContainsRect_FastButWeird(
            List<(Corner Start, Corner End)> shape,
            (Corner A, Corner B) rect,
            List<(Corner A, Corner B)> safeRectsCache
        )
        {
            Queue<(Corner, Corner)> rectsToCheck = [];

            // add the 4 edges of the rect, we don't need to check any interior cells
            rectsToCheck.Enqueue(
                (
                    new Corner()
                    {
                        X = Math.Min(rect.A.X, rect.B.X),
                        Y = Math.Max(rect.A.Y, rect.B.Y),
                    },
                    new Corner()
                    {
                        X = Math.Min(rect.A.X, rect.B.X),
                        Y = Math.Min(rect.A.Y, rect.B.Y),
                    }
                )
            );
            rectsToCheck.Enqueue(
                (
                    new Corner()
                    {
                        X = Math.Min(rect.A.X, rect.B.X),
                        Y = Math.Min(rect.A.Y, rect.B.Y),
                    },
                    new Corner()
                    {
                        X = Math.Max(rect.A.X, rect.B.X),
                        Y = Math.Min(rect.A.Y, rect.B.Y),
                    }
                )
            );
            rectsToCheck.Enqueue(
                (
                    new Corner()
                    {
                        X = Math.Max(rect.A.X, rect.B.X),
                        Y = Math.Min(rect.A.Y, rect.B.Y),
                    },
                    new Corner()
                    {
                        X = Math.Max(rect.A.X, rect.B.X),
                        Y = Math.Max(rect.A.Y, rect.B.Y),
                    }
                )
            );
            rectsToCheck.Enqueue(
                (
                    new Corner()
                    {
                        X = Math.Max(rect.A.X, rect.B.X),
                        Y = Math.Max(rect.A.Y, rect.B.Y),
                    },
                    new Corner()
                    {
                        X = Math.Min(rect.A.X, rect.B.X),
                        Y = Math.Max(rect.A.Y, rect.B.Y),
                    }
                )
            );

            bool validRect = true;

            while (validRect && rectsToCheck.Count > 0)
            {
                (Corner miniA, Corner miniB) = rectsToCheck.Dequeue();

                bool miniRectInsideSafeRect = false;
                foreach ((Corner safeA, Corner safeB) in safeRectsCache)
                {
                    if (
                        Math.Min(safeA.X, safeB.X) <= Math.Min(miniA.X, miniB.X)
                        && Math.Max(safeA.X, safeB.X) >= Math.Max(miniA.X, miniB.X)
                        && Math.Max(safeA.Y, safeB.Y) <= Math.Min(miniA.Y, miniB.Y)
                        && Math.Max(safeA.Y, safeB.Y) >= Math.Max(miniA.Y, miniB.Y)
                    )
                    {
                        miniRectInsideSafeRect = true;
                        break;
                    }
                }
                if (miniRectInsideSafeRect)
                {
                    continue;
                }

                long rectWidth = Math.Abs(miniA.X - miniB.X);
                long rectHeight = Math.Abs(miniA.Y - miniB.Y);

                Corner centre = new() { X = (miniA.X + miniB.X) / 2, Y = (miniA.Y + miniB.Y) / 2 };

                validRect = ShapeContainsCorner(centre, shape);

                if (validRect)
                {
                    // if the centre is either of the two corners then we're done checking this mini rect
                    if (
                        (centre.X == miniA.X && centre.Y == miniA.Y)
                        || (centre.X == miniB.X && centre.Y == miniB.Y)
                    )
                    {
                        // do nothing
                    }
                    // split rect in half and add their centres
                    else if (rectWidth > rectHeight)
                    {
                        rectsToCheck.Enqueue(
                            (
                                new Corner()
                                {
                                    X = Math.Min(miniA.X, miniB.X),
                                    Y = Math.Max(miniA.Y, miniB.Y),
                                },
                                new Corner() { X = centre.X - 1, Y = Math.Min(miniA.Y, miniB.Y) }
                            )
                        );

                        rectsToCheck.Enqueue(
                            (
                                new Corner() { X = centre.X + 1, Y = Math.Max(miniA.Y, miniB.Y) },
                                new Corner()
                                {
                                    X = Math.Max(miniA.X, miniB.X),
                                    Y = Math.Min(miniA.Y, miniB.Y),
                                }
                            )
                        );
                    }
                    else
                    {
                        rectsToCheck.Enqueue(
                            (
                                new Corner()
                                {
                                    X = Math.Min(miniA.X, miniB.X),
                                    Y = Math.Max(miniA.Y, miniB.Y),
                                },
                                new Corner() { X = Math.Max(miniA.X, miniB.X), Y = centre.Y + 1 }
                            )
                        );

                        rectsToCheck.Enqueue(
                            (
                                new Corner() { X = Math.Min(miniA.X, miniB.X), Y = centre.Y - 1 },
                                new Corner()
                                {
                                    X = Math.Max(miniA.X, miniB.X),
                                    Y = Math.Min(miniA.Y, miniB.Y),
                                }
                            )
                        );
                    }
                }
            }

            // store this rect for later for quick checking
            if (
                validRect
                && !safeRectsCache.Exists(safeRect =>
                {
                    return Math.Min(safeRect.A.X, safeRect.B.X) <= Math.Min(rect.A.X, rect.B.X)
                        && Math.Max(safeRect.A.X, safeRect.B.X) >= Math.Max(rect.A.X, rect.B.X)
                        && Math.Max(safeRect.A.Y, safeRect.B.Y) <= Math.Min(rect.A.Y, rect.B.Y)
                        && Math.Max(safeRect.A.Y, safeRect.B.Y) >= Math.Max(rect.A.Y, rect.B.Y);
                })
            )
            {
                safeRectsCache.Add(rect);
            }

            return validRect;
        }

        private static bool ShapeContainsRect_SlowButSafe(
            List<(Corner Start, Corner End)> shape,
            (Corner A, Corner B) rect
        )
        {
            long minX = Math.Min(rect.A.X, rect.B.X);
            long maxX = Math.Max(rect.A.X, rect.B.X);
            long minY = Math.Min(rect.A.Y, rect.B.Y);
            long maxY = Math.Max(rect.A.Y, rect.B.Y);

            // check all cells along each edge of the rect,
            // if any are not in the shape then it is not valid
            for (long x = minX; x <= maxX; x++)
            {
                if (!ShapeContainsCorner(x, minY, shape))
                    return false;

                if (!ShapeContainsCorner(x, maxY, shape))
                    return false;
            }
            for (long y = minY; y <= maxY; y++)
            {
                if (!ShapeContainsCorner(minX, y, shape))
                    return false;

                if (!ShapeContainsCorner(maxX, y, shape))
                    return false;
            }

            return true;
        }

        public static long Part2(string input)
        {
            List<Corner> corners = [];

            foreach (Match match in SplitRectangleCornerPositions().Matches(input))
            {
                corners.Add(
                    new()
                    {
                        X = long.Parse(match.Groups[1].Value),
                        Y = long.Parse(match.Groups[2].Value),
                    }
                );
            }

            List<long> sortedUniqueX =
            [
                .. (new HashSet<long>(corners.Select(corner => corner.X))).OrderBy(x => x),
            ];
            List<long> sortedUniqueY =
            [
                .. (new HashSet<long>(corners.Select(corner => corner.Y))).OrderBy(y => y),
            ];

            Dictionary<long, int> mapX = [];
            Dictionary<long, int> mapY = [];

            // map the values to indexes into sortedUnique lists
            for (int i = 0; i < sortedUniqueX.Count; i++)
            {
                mapX.Add(sortedUniqueX[i], i);
            }
            for (int i = 0; i < sortedUniqueY.Count; i++)
            {
                mapY.Add(sortedUniqueY[i], i);
            }

            List<Corner> compressedCorners = [];
            foreach (Corner corner in corners)
            {
                compressedCorners.Add(new Corner { X = mapX[corner.X], Y = mapY[corner.Y] });
            }

            List<(Corner Start, Corner End)> shape = [];

            for (int i = 0; i < compressedCorners.Count; i++)
            {
                Corner segStart = compressedCorners[i];
                Corner segEnd = compressedCorners[(i + 1) % compressedCorners.Count];
                shape.Add((segStart, segEnd));
            }

            long bestPairArea = 0;
            List<(Corner A, Corner B)> safeRectsCache = [];
            for (int i = 0; i < compressedCorners.Count; i++)
            {
                for (int j = i + 1; j < compressedCorners.Count; j++)
                {
                    Corner a = compressedCorners[i];
                    Corner b = compressedCorners[j];

                    // use the uncompressed corners to calculate area
                    long cornerPairArea = corners[i].AreaWith(corners[j]);

                    if (
                        cornerPairArea > bestPairArea
                        && ShapeContainsRect_FastButWeird(shape, (a, b), safeRectsCache)
                    )
                    {
                        bestPairArea = cornerPairArea;
                    }
                }
            }

            return bestPairArea;
        }
    }
}
