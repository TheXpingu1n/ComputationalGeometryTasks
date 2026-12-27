# Computational Geometry Tasks

[![.NET Framework 4.8](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download/dotnet-framework/net48)
[![Platform](https://img.shields.io/badge/platform-Windows%20WPF-0078D4?logo=windows&logoColor=white)](https://learn.microsoft.com/windows/apps/wpf/)
[![License: MIT](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

A C# collection of computational geometry algorithms with a desktop WPF visualizer. Draw points, line segments, and polygons, load sample datasets, and inspect algorithm output on an interactive canvas.

<div align="center">
  <img src="1.png" alt="Convex hull visualizer preview" width="49%">
  <img src="2.png" alt="Computational geometry visualizer preview" width="49%">
  <img src="3.png" alt="Polygon or segment algorithm preview" width="49%">
  <img src="4.png" alt="Algorithm result preview" width="49%">
</div>

## Features

- **Convex hull algorithms**
  - Extreme Points
  - Extreme Segments
  - Jarvis March
  - Graham Scan
  - Incremental Hull
  - QuickHull
  - Divide and Conquer
- **Segment intersection**
  - Sweep-line intersection detection
- **Polygon processing**
  - Subtracting Ears triangulation
  - Monotone Partitioning
- **Interactive WPF canvas**
  - Draw and clear shapes
  - Save and load `.cgds` datasets
  - Run an algorithm and compare the result with the source geometry
- **Unit tests**
  - MSTest coverage for hull implementations and geometry utilities

> [!NOTE]
> `Inserting Diagonals` and `Monotone Triangulation` are included in the solution UI as placeholders and are not implemented yet.

## Repository layout

```text
ComputationalGeometryTasks/
├── CGAlgorithms/             Core algorithm implementations
│   └── Algorithms/
│       ├── ConvexHull/
│       ├── PolygonTriangulation/
│       └── SegmentIntersection/
├── CGAlgorithmsUnitTest/     Convex hull unit tests
├── CGUtilities/              Points, lines, polygons, helpers, and structures
├── CGUtilitiesUnitTest/      Geometry utility unit tests
├── CGUI/                     WPF desktop visualizer
├── CGPackage.sln             Visual Studio solution
├── Polygon/                  Polygon sample datasets
├── Y-Monotone/               Monotone polygon sample datasets
└── line intersecting/        Line-segment sample datasets
```

## Prerequisites

- Windows
- [Visual Studio 2019 or 2022](https://visualstudio.microsoft.com/) with:
  - **.NET desktop development** workload
  - **.NET Framework 4.8 SDK / targeting pack**
- MSBuild, either through Visual Studio or the Visual Studio Developer Command Prompt

This is a legacy WPF solution targeting **.NET Framework 4.8** and cannot be launched as a cross-platform .NET application.

## Run the visualizer

```bash
git clone https://github.com/TheXpingu1n/ComputationalGeometryTasks.git
cd ComputationalGeometryTasks
```

1. Open `CGPackage.sln` in Visual Studio.
2. Set `CGUI` as the startup project.
3. Press **F5** to build and run.
4. Use **Drawing Mode** to create shapes, or use **Load** to open a `.cgds` file.
5. Choose an algorithm from the **View** list to display its result.

You can also build the solution from the Visual Studio Developer Command Prompt:

```cmd
msbuild CGPackage.sln /t:Build /p:Configuration=Debug
```

The visualizer executable is produced at:

```text
CGUI\bin\Debug\CGUI.exe
```

## Sample datasets

The repository includes ready-to-load `.cgds` files:

| Folder | Geometry |
| --- | --- |
| [`Polygon/`](Polygon) | Polygon test shapes |
| [`Y-Monotone/`](Y-Monotone) | Y-monotone polygon shapes |
| [`line intersecting/`](line%20intersecting) | Segment intersection datasets |

In **Drawing Mode**, use **Save** to export the current canvas or **Load** to import one of these files.

## Run unit tests

Open `CGPackage.sln` in Visual Studio, open **Test Explorer** with **Test > Test Explorer**, then select **Run All Tests**.

The solution contains:

- `CGAlgorithmsUnitTest` — convex hull implementations
- `CGUtilitiesUnitTest` — point and line helpers

## Algorithm status

| Category | Implementation | Status |
| --- | --- | --- |
| Convex hull | Extreme Points, Extreme Segments, Jarvis March, Graham Scan, Incremental, QuickHull, Divide and Conquer | Available |
| Segment intersection | Sweep Line | Available |
| Polygon triangulation | Subtracting Ears | Available |
| Polygon processing | Monotone Partitioning | Available |
| Polygon triangulation | Inserting Diagonals | Placeholder |
| Polygon triangulation | Monotone Triangulation | Placeholder |

## License

This project is licensed under the [MIT License](LICENSE).
