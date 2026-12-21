# Computational Geometry Algorithms

A C# implementation of fundamental **Computational Geometry** algorithms accompanied by an interactive **WPF visualization canvas** and a **unit testing suite**.

---

## Implemented Algorithms

### 1. Convex Hull (`CGAlgorithms/Algorithms/ConvexHull/`)

Computes the smallest convex polygon enclosing a given set of 2D points:

* **Extreme Points** (`ExtremePoints.cs`) — Filters out points lying inside triangles formed by any three other points.
* **Extreme Segments** (`ExtremeSegments.cs`) — Identifies hull edges where all remaining points lie on one side.
* **Jarvis March / Gift Wrapping** (`JarvisMarch.cs`) — Iteratively wraps around the point set in $O(nh)$ time.
* **Graham Scan** (`GrahamScan.cs`) — Sorts points by polar angle and maintains a stack of left turns in $O(n \log n)$ time.
* **Incremental** (`Incremental.cs`) — Inserts points sequentially and updates upper/lower tangent hulls.
* **QuickHull** (`QuickHull.cs`) — Divide-and-conquer hull construction inspired by QuickSort.
* **Divide and Conquer** (`DivideAndConquer.cs`) — Recursively splits sorted points and merges sub-hulls via upper and lower tangents in $O(n \log n)$ time.

### 2. Segment Intersection (`CGAlgorithms/Algorithms/SegmentIntersection/`)

* **Bentley–Ottmann Sweep Line** (`SweepLine.cs`) — Detects all intersection points among a set of line segments using an event queue and active status structure (balanced BST / `OrderedSet`).

### 3. Polygon Triangulation (`CGAlgorithms/Algorithms/PolygonTriangulation/`)

Decomposes simple polygons into non-overlapping triangles by inserting internal diagonals:

* **Subtracting Ears / Ear Clipping** (`SubtractingEars.cs`) — Optimized **$O(n^2)$** implementation utilizing a circular `LinkedList` for $O(1)$ vertex removal and `HashSet` tracking for reflex and ear vertices, with collinear edge merging and automatic CW/CCW orientation detection.
* **Inserting Diagonals** (`InsertingDiagonals.cs`) — Recursive divide-and-conquer triangulation using extreme vertices. (*not implemented*)
* **Monotone Partitioning** (`MonotonePartitioning.cs`) — Decomposes an arbitrary simple polygon into $y$-monotone pieces via sweep-line vertex classification. 
* **Monotone Triangulation** (`MonotoneTriangulation.cs`) — Triangulates a $y$-monotone polygon in $O(n)$ time using a greedy stack-based approach. (*not implemented*)

---

## Project Structure

```text
ComputationalGeometryTasks/
├── CGAlgorithms/                  # Core algorithm implementations
│   ├── Algorithms/
│   │   ├── ConvexHull/
│   │   ├── PolygonTriangulation/
│   │   └── SegmentIntersection/
│   └── Algorithm.cs               # Base abstract class for all algorithms
├── CGUtilities/                   # Geometric primitives, helpers & data structures
│   ├── Point.cs, Line.cs, Polygon.cs
│   ├── HelperMethods.cs           # Orientation (CheckTurn), PointInTriangle, etc.
│   └── DataStructures/            # Wintellect PowerCollections (OrderedSet, RedBlack, etc.)
├── CGUI/                          # Interactive WPF Canvas for drawing & testing
├── CGAlgorithmsUnitTest/          # Automated unit tests for Convex Hull algorithms
├── CGUtilitiesUnitTest/           # Unit tests for geometric primitives & helpers
├── Polygon/                       # Sample polygon datasets (.cgds)
├── Y-Monotone/                    # Sample y-monotone polygon datasets (.cgds)
└── line intersecting/             # Sample segment datasets (.cgds)
```

---

## Interactive Visualizer (`CGUI`)

The WPF desktop application lets you draw points, segments, and polygons directly on a canvas—or load existing `.cgds` test files—and visualize algorithm outputs in real time.

| Sample Visualizations |  |
| :---: | :---: |
| ![Preview 1](1.png) | ![Preview 2](2.png) |
| ![Preview 3](3.png) | ![Preview 4](4.png) |

---

## Getting Started

### Prerequisites

* **Visual Studio 2019 / 2022** (with `.NET desktop development` workload)
* **.NET Framework** (matching the solution target in `CGPackage.sln`)

### Build & Run

1. Clone the repository:

   ```bash
   git clone https://github.com/thexpingu1n/computationalgeometrytasks.git
   ```
2. Open `CGPackage.sln` in Visual Studio.
3. Set **`CGUI`** as the Startup Project and press **F5** to launch the interactive visualizer.
4. Select an algorithm from the **View** dropdown, draw shapes on the canvas (or click **Load** to open `.cgds` files from `Polygon/`, `Y-Monotone/`, or `line intersecting/`).

### Running Unit Tests

1. Open **Test Explorer** in Visual Studio (`Test > Test Explorer`).
2. Click **Run All Tests** to execute `CGAlgorithmsUnitTest` and `CGUtilitiesUnitTest`.
