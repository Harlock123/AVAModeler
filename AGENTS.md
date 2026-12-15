# AGENTS.md

Notes for anyone, human or AI agent, changing this code. `README.md` covers the features, the keys, the project
table and the known limits; this file covers how the code fits together and the rules that keep it working.

## What this is

AVA Modeler recreates the classic mid-1990s standalone 3D modeler, inspired by LightWave Modeler 4 and 5. It has a
Layout workspace that animates and ray-traces scenes. It is C# on .NET 10 and Avalonia 12, with Lua macros
(MoonSharp) and .NET plugins. The original plan is `Classic 3D Modeler Recreation Plan.md`.

## Commands

```bash
dotnet build AVAModeler.slnx                      # the SDK version is in global.json (10.0.400 or later)
dotnet test AVAModeler.slnx                       # every test runs headless: no window opens
dotnet run --project src/AVAModeler               # run it; an object file as the argument opens in the Modeler
dotnet run --project src/AVAModeler -- install-desktop   # Linux: the app launcher entry and icon (uninstall-desktop removes them)
dotnet src/AVAModeler/bin/Debug/net10.0/AVAModeler.dll --mcp   # the MCP server on stdio, no window (not via dotnet run)
dotnet test tests/AVAModeler.Mcp.Tests            # the MCP server: handlers, whole agent sessions, live mode, processes
dotnet test tests/AVAModeler.Chat.Tests           # the AI chat's agent loop, against a fake Anthropic API and a fake OpenAI-compatible server
AVAMODELER_SHOTS=$PWD/Images dotnet test tests/AVAModeler.UI.Tests --filter Screenshot   # refresh the README's pictures
python3 samples/images/make_textures.py           # redraws the sample texture images
python3 samples/images/make_environment.py        # redraws the sample environment, studio.hdr
python3 samples/images/make_blueprints.py         # redraws the rocket blueprints (rocket-side/front/top.png)
AVAMODELER_REGOLD=1 dotnet test tests/AVAModeler.Slicing.Tests   # rewrite the reference G-code after a meant change
```

`Directory.Build.props` sets `TreatWarningsAsErrors`, nullable reference types, implicit usings and
`InvariantGlobalization` for every project: a warning fails the build, so keep it at zero.

## Layout

- `src/AVAModeler.Core/`: maths (`Vec`, `Mat4`), the n-gon `Mesh` with its UV maps, surfaces and textures.
  - `Document.cs` holds the layers, the selection and the `UndoStack`. `Png.cs` writes PNGs (renders, glTF images).
    `Hdr.cs` is `HdrImage` (float RGB pictures) and the Radiance RGBE reader (flat, old and new run-length scanlines,
    `+Y`/`-Y`, `EXPOSURE`) and writer (flat), for environment maps.
  - `SurfaceNodes.cs` is a surface's node graph (`Surface.Nodes`, cloned with it and in its `Signature`, so an
    edited graph is written afresh): `SurfaceNodeGraph` (nodes, `Add`, `Remove`, `Link` refusing loops, `Checked`,
    `Order`, one line of JSON), `SurfaceNode` (kind, place in the editor, option, `Numbers`, `Colors`, `Links`,
    `Stops`), the catalog `SurfaceNodes.All` (each kind's inputs, outputs, settings and options; names match ignoring
    case, spaces and underscores) and `NodeProgram` (`SurfaceNodes.Compile`: the nodes the output needs in order, each
    output a slot of a thread-static scratch array; `Evaluate` gives a `NodeLook` whose unlinked settings are null,
    `Height` the bump). The ray tracer applies it in `LookAt` after the texture layers (`NodeBump` for Bump); LWOB
    keeps it as the `AVND` SURF sub-chunk, last; the node editor is `NodeEditor.cs` in Modeler.UI (its canvas's
    `Press`, `Move` and `Release` are the mouse, for tests; `PreviewBall` shades a ball with it without the ray
    tracer); agents use `set_surface_nodes` (`NodeTools.cs`, `NodeGraphJson` both ways). A new node kind needs its
    entry in `SurfaceNodes.All`, its case in `NodeProgram.Run`, and its name in `set_surface_nodes`'s description.
  - `PointMaps.cs` is `PointMap` (weight or RGB/RGBA colour values by point, `Mesh.PointMaps`), carried like UV maps
    by `Clone`, `TakeFrom`, `Append`, `RemovePoints` (so merging too), `CopyPointUVs`, `InheritUVs` (a copied point
    takes its original's) and `AddPointBetween` (blended); a scene's `new Mesh { … }` copies pass `PointMaps` along with
    `UVMaps`, so add both when you add another. `MapNames.Opposite` swaps Left/Right, `.L`/`.R` and the like;
    `SkelegonNames` names skelegons as Layout's bones (`Skelegons.CreateBones` gives each bone the weight map of its
    name). `Document.CurrentWeightMap`, `CurrentColorMap` and `ShownPointMap` (which `ViewScene.FromDocument` turns
    into `ViewLayer.PointColors`, drawn through `Shading.FaceColor`'s `baseColor` by both renderers) are view state,
    not undo steps. LWOB and LWO2 keep them as VMAPs of type WGHT, `RGB ` and RGBA (`VertexMaps`); .avascene meshes as
    `PointMapDto`. Bones: `Bone.WeightMap` and `WeightMapOnly`, used by `BoneDeformer.Weight` (a bone without a map, or
    whose map is missing, weighs by distance exactly as before).
  - `Texture.cs` is `TextureLayer` (an image map, or a procedural: `Procedural` names the kind, `Parameters` holds
    TFP0 to TFP3 and TIP0, with `TextureColor`, `Value` and `Falloff`) and the projections' maths. `Procedurals.cs`
    is LightWave 5's procedural textures: the catalog (`Procedurals.All`, each kind's settings with their LWOB slot,
    default and limits; `Find`, `Get`, `Set`, `SetType`, the Texture Type list) and `ProceduralTexture`, a layer ready
    to evaluate (`Amount` at a point, 0 to 1). `Noise.cs` is Perlin's improved noise with his fixed permutation table,
    and fractal and turbulence sums over it.
  - `Backdrop.cs` is the reference images behind the flat views: `Backdrop` (one view's image, centre on its two axes,
    width, optional height, brightness, contrast, opacity, invert, visible; immutable, with `Checked()`), `BackdropSet`
    (Top, Front, Side; `Document.Backdrops`, changed only through `Document.SetBackdrops`), `BackdropMapping` (each
    view's axes, the image's size and world corners, `ImagePoint`, `FitTo`, `WidthFromPixels`, `Problems`, and
    `Adjusted`, the picture with its brightness, contrast and invert baked in, cached per picture and settings),
    `BackdropFiles` (setup JSON, images relative to the file) and `BackdropMemory` (each object's setup by its path, in
    `backdrops.json` in the settings folder).
- `src/AVAModeler.Formats/`: LWOB/LWLO read and write, LWO2 read, VideoScape GEO and OBJ, on a shared `Iff` reader;
  glTF 2.0 and STL. It references `AVAModeler.Geometry` for triangulation.
  - `ObjectFiles.cs` is the one registry of object formats: `LoadExtensions`, `SaveExtensions`, `Describe`, `Load`,
    `Save` (with `SaveOptions` for ASCII STL and a .gltf's .bin) and `Targets` (the files a save writes). The open
    dialogs, Lua's load and save, the MCP `Workspace` and Layout's object loading all go through it, so a new format
    is added there once.
  - `ProceduralBake.cs` bakes a surface's colour procedurals into a picture (through its UV map, or as a six-cell box
    map) for glTF's base colour texture.
  - `GltfBuilder.cs` builds glTF by hand (System.Text.Json and one binary buffer): meshes from LightWave meshes and
    surfaces, nodes, cameras, lights, animations, and .glb/.gltf packing. `Gltf.cs` writes and reads objects with it;
    `Stl.cs` is STL, binary and ASCII; `ThreeMf.cs` is 3MF (System.IO.Compression and XLinq: the model part, base
    materials from surfaces, an object per layer, STL's axis swap and winding).
- `src/AVAModeler.Geometry/`: triangulation (LibTessDotNet), BSP booleans and drills, subdivision, and the
  extrude, lathe and bevel family.
  - `Curves.cs`: curves as chains of 2-point lines (`Chains`), smoothing them (`Smooth`, centripetal Catmull–Rom),
    making them (`AddCurve`, the controls kept as points), even pieces (`Even`), `SplinePatch` (a Coons patch across a
    closed loop in 3 or 4 sides; `SharpestCorners` finds the corners) and `Loft` (a skin across curves, ordered by
    where they stack, each turned and started to line up with the one before). The tools are `CurveTools.cs` in
    AVAModeler.Tools (Pen, Make Curve, Smooth Curve, Loft).
  - `QuadRemesh.cs` (`QuadRemesh.Apply`, `QuadRemeshOptions`, `QuadRemeshResult`): a working triangle mesh (`Tri`:
    points, triangles with surfaces, point-to-triangle sets, creases, the border with faces left out, fixed points),
    Botsch–Kobbelt isotropic remeshing at twice the target (split, collapse with the link condition and no flips, flip
    toward valence six, relax and pull back through a `TriangleBvh` of the original), a 4-RoSy cross field (creases
    held, curvature tensors as a soft pull, neighbours' directions matched by quarter turns), `Snap` (points drawn onto
    a grid along the field) with `DelaunayFlips`, greedy pairing of triangles into quads whose sides follow the field
    (well-aligned first), one split into quads round each face's centre, and the quads drawn along the field again.
    Between the field and the pairing, `PositionField` lays a square lattice along the field (Instant Meshes'
    position field, flooded from a seed so each point takes its parent's lattice; smoothing it without a hierarchy
    scrambled it on curved surfaces, so don't add that back), the edges whose ends share a lattice point collapse
    (`Collapse` with a filter, so the link condition and creases hold), `MoveTo` puts points on their lattice points and
    `DelaunayFlips` makes each cell two triangles: twice, with the triangles remeshed at 0.8 of the lattice first.
    Border edges keep their points; their new middles go into the faces left out, so the mesh stays stitched.
    `QuadRemeshTool` (ProcessTools.cs).
  - SubPatches (`Subdivision.cs`): `Mesh.SubPatch` (a mesh setting, so undo and `Clone` keep it; LWOB's `AVSP` chunk,
    written only when set, which turns replay off; .avascene's `MeshDto.SubPatch`) and `SubPatches` (`CreaseMap`, the
    weight map creases live in, an edge as sharp as the lesser end; `Sharpness`, `Surface`, `Freeze`, `ExportLevel`).
    `Subdivision.CatmullClark(mesh, levels, faces, sharpness)` is semi-sharp Catmull–Clark (DeRose): open and
    non-manifold edges stay creases by the old rules, so without a crease map every result is as before. The views
    show a SubPatch layer smoothed always (`ModelerSession.Smoothed`; `ViewScene.FromDocument` does it by itself when
    given no smoothing, as render_view is); `ObjectFiles.FrozenSubPatches` freezes for every format but LWOB and for
    printing. In Layout, `ObjectItem.SubPatchLevel` and `SubPatchRenderLevel` (SceneJson when not the defaults, .lws's
    `SubPatchLevel display render`, snapshots, `Copy`) and `ObjectItem.SubPatched` (only the SubPatch layers' faces,
    cached by frame mesh and level); `Scene.Evaluate(frame, render)` subdivides after deformation and soft bodies,
    and the ray tracer and render passes ask for `render: true`. AVAModeler.Scene references Geometry for this.
  - `MeshCheck.cs` is the mesh check (Mesh Info, `check_mesh`, Lua's `checkmesh()`): `MeshCheck.Document` gives a
    `MeshReport` of `LayerCheck`s (counts, bounds, area, shells, holes, boundary, non-manifold and inconsistent edges,
    the faces Align would turn, cavities, degenerate and non-planar polygons, duplicate and unused points, volume and
    centre of mass), its verdict, issues, notes and text lines. It changes nothing; the volume is
    `MeshMeasure.Volume`'s, so a closed shell wound LightWave's way (clockwise from outside) is positive.
  - The edge and face tools' algorithms: `EdgeLoops.cs` (edge loops and rings, the strip of quads a ring crosses, and
    Loop Cut; `FaceUVs` there captures a face's corner UVs by point for tools that rebuild faces), `Holes.cs` (holes as
    loops from the mesh check's boundary edges via `Topology.ChainBoundary`, Fill Hole, and Bridge between edge runs,
    faces or holes), `Inset.cs` (`Insets.Apply`, individual or group, the group bevel) and `Chamfer.cs` (edge bevel,
    closing corners with `Holes.Fill`). New UVs come from `UVTransfer.Interpolant` (a face's UVs as a function of
    position) or from interpolating along edges, face by face so seams stay seams.
  - `Unwrap.cs` is UV unwrapping (`Unwrap.Run`, `UnwrapOptions`, `UnwrapResult`): charts from the faces joined
    across uncut edges (seams given, open and non-manifold edges, surfaces, sharp angles), corners grouped into flat
    points across uncut edges (so a slit gives a point two), a chart that isn't a disc (Euler characteristic 1, one
    boundary loop) split across its longest side, least-squares conformal maps by conjugate gradients on the normal
    equations with two pins, mirrored so faces wind clockwise in UV (as the views and Make UVs have it), scaled to true
    area, turned to the smallest box and shelf-packed. `UnwrapUVsTool` (UVTools.cs) and `unwrap_uvs` use it.
- `src/AVAModeler.Slicing/`: 3D printing, from the object to G-code (Clipper2 for the 2D polygon work). No UI.
  - `Profiles.cs`: `PrinterProfile` (bed, height, nozzle, filament, flavour, start and end G-code with `Placeholders`)
    and `MaterialProfile` (temperatures, retraction, fan, density), immutable with `Checked()`, and the `Presets`.
    A printer may have its own `RetractLength` (over the material's), `OriginAtCentre` (the writer shifts every move
    by half the bed), `RoundBed` (Placement checks the circle; the previews draw it) and `Notes`. `PrinterPresets.cs`
    is the printers on the market, built by firmware (`Marlin`, `Prusa`, `Klipper`, `Bambu`, `Delta`, Sailfish for
    the Creator Pro) from start and end templates; `PresetTests` slices a cube on every one of them, so a new preset is
    checked by adding it there.
    `PrintProfiles.cs` is `PrintProfile` (a named `SliceSettings`; `ApplyTo` keeps supports, brim, skirt and
    extruders) and its presets; `PrintSetup.WithProfile` and `SaveProfile` choose and keep them.
    `PrintSetup.cs` is what the preferences keep (the chosen profiles, the person's own, the placement) as JSON.
  - `Placement.cs`: `Placement.Place` turns the foreground layers into a `PrintModel`, triangles in the printer's space
    (through `Stl.Triangles` and `Stl.ToStl`, so millimetres and Z up as STL export has them) welded into shared
    points, laid flat (`LayFlat`: as modelled, `LargestFlatFace`, or the selected polygon) and turned with `Mat3`,
    dropped on the bed and centred (or the origin at the bed's centre), copied into rows, with what doesn't fit and
    the mesh check's verdict.
  - `Slicer.cs`: `Slicer.Slice` cuts a `PrintModel` into `SliceLayer`s halfway up each layer (`SliceSettings`: layer
    and first-layer height). A point at or above the plane counts as above, so no point lies on it; each edge's cut
    point is worked out once and shared, so segments join edge to edge with no tolerance (outsides anticlockwise, holes
    clockwise). Chains that don't close (holes in the mesh) are counted in `OpenChains` and left out. `AdaptiveHeights`
    (`SliceSettings.AdaptiveLayers`) picks each layer's height as the least `AdaptiveCusp ÷ |n.z|` of the sloped
    faces it crosses, within `AdaptiveMin` and `AdaptiveMax`, growing at most half a layer at a time. `Geometry2D` has
    the plain 2D sums (area, containment, `Clean`).
  - `Polygons2D.cs`: the region work on Clipper2 (non-zero fill, 4 decimal places): `Union`, `Difference`,
    `Intersect`, `Offset` (sharp or round corners), `ClipLines` (open lines inside a region) and `Islands` (a region
    as outsides with their holes, through a PolyTree, specks dropped). The slicer's loops become islands through it,
    so overlapping shells merge. Don't hand-roll offsets or clipping elsewhere.
  - `SliceSettings.cs` (layer heights, line width, walls, top and bottom layers, infill and its pattern and angle,
    seam, skirt or brim, supports, speeds, retraction travel, Z hop; `Checked(printer)`) and `Toolpaths.cs`:
    `Planner.Plan` makes a `PrintPlan` of `ToolpathLayer`s, each a list of `Extrusion`s (`PathKind`, points, closed)
    in print order. Walls are offsets of each island; skin is the inside not covered by every layer within
    `TopLayers` above or `BottomLayers` below; lines are on one grid fixed to the bed so layers stack; support is
    carried down from each overhang (one layer of air under it, `SupportGap` from the object) until it meets the
    object or the bed (`SupportPlacement.BedOnly` keeps only what stands on support down to the bed); its top
    `SupportInterfaceLayers` (not covered by the support above, as skin is found) are `SupportInterface` lines at 90°. Islands go nearest first; inner walls, outer wall, gap fill, bridges, skin, infill; `Order`
    and `Seam` place the lines. Lines side by side are `Planner.Spacing` apart (w − h(1 − π/4)), never a full width.
    A wall loop is kept only where it has half a line of room. `GapFill` covers what walls and the inside leave
    (cut into 3 mm pieces, lines along each piece's long axis, `Extrusion.Width` narrower); `Bridges` takes the solid
    over air (beyond the layer below by a line) and picks the angle that anchors most length at both ends. Each
    `ToolpathLayer.Comb` is the islands a line in from their walls, for `Combing.Route` (travel round holes inside one
    island, stepping in from a wall; null means straight with a retraction). Ironing (`SliceSettings.Ironing`) fills each island's top (its solid
    not under the next layer) with `PathKind.Ironing` lines at `IroningSpacing`, `Extrusion.Flow` the
    `IroningFlowPercent`. The writer slows a layer quicker than
    `MaterialProfile.MinLayerSeconds` and runs the fan full for bridges.
  - `GCode.cs`: `GCode.Write` turns a plan into Marlin-style G-code (G21, G90, M83 relative extrusion; heating and
    homing first, the start and end G-code with placeholders filled, `;LAYER:n` and `;TYPE:` comments, retraction
    before long travel and layer changes, Z hop, the fan from its layer) and `PrintStats` (time from lengths and
    speeds, filament, grams; `MotionTime` plans each polyline's speeds through its corners with the printer's
    `Acceleration` and `CornerSpeed`, as Klipper's square corner velocity does). `FilamentPerMm` is the one extrusion rule. `Save` writes through a temporary file.
    `PrintJob.Run(doc, setup)` runs every stage and gives the `Warnings` (doesn't fit, not printable, open outlines):
    the UI and the MCP tool go through it.
  - `PrintHost.cs`: `PrintHost` (OctoPrint or Moonraker, address, start printing; kept in `PrintSetup.Host`),
    `PrintHostClient.SendAsync` (one multipart upload to `/api/files/local` or `/server/files/upload`, the key only in
    `X-Api-Key`, every failure a `PrintHostException` worded for the person with any echoed key masked) and
    `PrintHostKey` (the key's owner-only file beside preferences.json). The Print window's `HttpFactory` lets tests
    give a fake server; no test reaches a real printer.
  - `X3g.cs`: `X3g.Convert` turns this slicer's G-code (a Sailfish start and end) into .x3g for a `SailfishMachine`
    (`PrinterProfile.X3gMachine`, "fcp" for the Creator Pro: GPX's Replicator 1 Dual numbers), command by command as
    GPX encodes them (155 moves with the extruder negative and its rounding carried, 139 after homing, 131/132,
    140, 144, 136, 135/141 with no timeout, 137, 153/154). It refuses what Sailfish lacks (G28) with the line.
    `X3gTests` reads the bytes back. T0/T1 are command 134; the second extruder's filament is the B axis.
  - Two extruders: `PrinterProfile.Extruders`, `SliceSettings.ModelExtruder` and `SupportExtruder` (-1: the
    part's), `PrintSetup.SupportMaterial`. The writer switches with `T0`/`T1` before each line on the other extruder
    (retracting first), heats and waits for both, and tags temperatures with T only when more than the first is used,
    so a one-extruder print is as it was. The prime tower (`SliceSettings.PrimeTower`, placed by `Planner.TowerPlace`,
    on `PrintPlan.PrimeTower`) is `PathKind.PrimeTower` lines whose `Extrusion.Tool` says which extruder primes on
    them: half before the supports (theirs), half and the outline after (the part's); just the outline on layers
    with no change, up to the last one that has. `Commands.FileSaver` (bytes) is how a macro's G-code or .x3g is written.
  - `tests/AVAModeler.Slicing.Tests`: `Playback` plays G-code back as a printer would; `SafetyTests` runs it over
    shapes and settings (on the bed, under the height, hot before printing, layers rising, retractions put back);
    `ReferenceTests` compares a small print with `Reference/tube-10mm.gcode`, numbers within a unit in their last
    place. A change to what the slicer writes that's meant: `AVAMODELER_REGOLD=1 dotnet test tests/AVAModeler.Slicing.Tests`,
    then read the difference before committing it.
- `src/AVAModeler.Tools/`: the tools and the scripting around them.
  - `Tool.cs` is the base class and `[Param]`. `Commands.cs` has the `ToolRegistry` and the command API.
  - `Macros.cs` runs Lua; the other files hold the tools, grouped by kind (`ModifyTools.cs`, `UVTools.cs` and so on).
    `CheckTools.cs` has Select Problems (selects one kind of problem the mesh check finds, as an undo step that changes
    only the selection: `Tool.SelectsOnly` keeps the object unmodified) and Remove Degenerate; `SelectProblemsTool.FixFor`
    names the existing tool that fixes each kind (Fill Hole, Align, Merge Points, Remove Degenerate). Don't add a second
    tool for a fix one of those already makes.
  - `Commands.Slice` (Lua's `slice()`) runs `PrintJob` from `Commands.PrintSetup` (the app sets it from the 3D
    Print window's) and writes through `Commands.FileSaver`, which the MCP `Workspace.Confine` keeps inside the
    working folder as it does `Saver` (`Commands.FileSaver`, bytes, so .x3g too): a new kind of file a macro writes goes through a hook like it.
  - `LuaSandbox.cs`: the macro sandbox for any Lua (`Create`, `Run` with a caller's globals, print sink and time
    limit; `ToArgs`, `List`, `Indices`, `Numbers`, `Strings`). `Macros.Run` is built on it; another app's Lua
    (AVALightWave's scene macros) goes through it, never a bare MoonSharp `Script`.
  - `MapTools.cs`: `BrushTool` (the brushes' base: a stroke of dabs where `DragInfo.Ray` meets the foreground's
    original surface, `Brushes.Space`d a quarter radius apart, replayed from the originals on every update, mirrored
    with symmetry; one dab at Center from a script, `SetStroke` for agents' strokes) and the Maps tab's weight tools,
    on `Geometry/WeightMaps.cs` (`Dab`, `Smooth`, `Normalize`, `Mirror`, `FromSkelegons`, `HeatColor`) and
    `Geometry/Brushes.cs` (`BrushFalloff`, `Under`, `Space`, `Raycast` with a cached BVH per mesh). Agents:
    `set_weights`, `get_weights`, `auto_weights` (`Mcp/MapTools.cs`); macros `setweight` and `getweight`.
  - Sculpting: `SculptTool` (MapTools.cs, `HitsCurrentSurface`: dabs land on the surface as it is now) and its brushes
    (Draw, Inflate, Smooth, Pinch, Flatten, Crease Brush; `GrabBrushTool` moves the points under Center by Offset) on
    `Geometry/Sculpting.cs` (`Dab`, heights a tenth of the radius at strength 1, `PointNormal`, `AreaNormal`).
    `BrushTool` keeps the stroke's result so far (`_cache`, keyed by every parameter, symmetry and whether anything is
    selected), so each update lays only the new dabs. Colours: Paint Colors and Set Color (0 to 255 in, 0 to 1 in the
    map); `Surface.VertexColorMap` and `VertexColorIntensity` (LWOB/LWO2 `VCOL` sub-chunk, .avascene's `SurfaceDto`,
    in `Signature`) multiply the colour in the ray tracer (`TriangleTexture.Colors`, only when set) and become glTF's
    `COLOR_0` and OBJ's `v x y z r g b` (both read into the map "Color"). Agents: `sculpt` (`Mcp/MapTools.cs`,
    `BrushTools` names the brushes).
  - `ProcessTools.cs`: Reduce Polygons (`Geometry/Decimate.cs`: quadric error, collapses to an end or the middle so UVs
    and maps carry, locked borders, surface edges, seams and other faces, the link condition and a flip check), Remesh
    (`Geometry/Remesh.cs`: surface nets; inside by ray sweeps along X, edge crossings from sweeps along each axis,
    quads turned to face out, smoothing passes projected back with `TriangleBvh.Nearest`) and Measure (no change to the
    object, `SelectsOnly`; `Document.Measuring` and `Dimensions`, drawn by the viewport's overlay). Mesh Info and
    `measure` read `Geometry/Measuring.cs` (`SelectionMeasure`, `Length` for the units). Booleans' welding
    (`BooleanOptions.Weld`, `WeldShare`): `SnapTo` moves the operand's points onto the foreground's points and onto the
    planes of faces they're near, then `WeldPlanes` gives nearly equal planes one and projects the pieces onto it (a
    piece must lie on its own plane, or the BSP splits it by that plane for ever).
  - Baking: `BakeMapsTool` (MapTools.cs) on `Geometry/Baking.cs` (`Bake`: each face's triangles laid on the picture by
    UV, every covered pixel worked out at its place: `ToTangent` from the triangle's UV directions, which the ray
    tracer's `NormalMapped` undoes, so the two must change together; cosine-weighted occlusion rays hashed by pixel;
    curvature per point; `ColorLook`), then a bleed. It writes through `ToolContext.FileSaver` (Commands' saver, so
    agents' `run_tool` and `bake_maps`, both under `Workspace.Confine`, stay in the working folder) or straight to disk.
    `TextureChannel.Normal` is LWOB's `NTEX` header (AVA's own) and glTF's `normalTexture`; `GltfBuilder.MapLayer`
    picks the normal and occlusion layers sharing TEXCOORD_0. glTF skins become skelegons and weight maps
    (`Gltf.AddSkelegons`, run after every node's world is known, also into the morph layers so they keep the point
    count) and morph targets layers.
  - Workflow: `UndoStack.UndoLabels`/`RedoLabels` and `Document.Step` (the History panel, `HistoryPanel.cs`, and
    `undo`/`redo` with `steps`, `get_history`). Instances: `Layer.Instances` (`LayerInstances`, in `Layer.Clone` so undo
    keeps them) and `Core/Instancing.cs` (`Valid`, `Copies` cached per document and source version, `WithInstances`,
    `Frozen`). Whatever reads meshes for output goes through them: `ViewScene.FromDocument` draws the copies,
    `ObjectItem`'s base mesh has them, `ObjectFiles.Write` freezes for every format but LWOB (`AVIN`, written only on
    the fresh path, so a document with instances never replays its file's layout), and `Placement.Place` freezes. The
    tools are `InstanceTool` and `FreezeInstancesTool` (ProcessTools.cs). Photo match: `Geometry/PhotoMatch.cs`
    (`Solve` by normalised DLT, `FromProjection`, `Triangulate`, `Jacobi` for the eigenvectors), `Document.Photos`
    (`PhotoSetup`, view state), `PhotoMatchWindow.cs`, and `match_photo` and `point_from_photos` (`Mcp/PhotoTools.cs`).
  - Comparing with references: `Geometry/Silhouettes.cs` (`Model` rasterises faces through a projection, `Reference`
    finds a picture's subject, `Compare` scores and draws the difference) and `compare_to_reference`
    (`Mcp/CompareTools.cs`: a flat view projects through `BackdropMapping.ImagePoint` when the picture is that view's
    backdrop, a matched photo through its `CameraMatch`, else the outline is fitted by height).
  - `ShrinkwrapTool` (ModifyTools.cs: a `TriangleBvh` of `Document.BackgroundMesh`, nearest or a ray along the
    point's normal either way, through `MapPoints` so symmetry holds) and, in PolygonTools.cs, `SpinEdgeTool`,
    `DissolveEdgesTool` and `WeldTool` (`EdgeCleanup.Join`: two faces on an edge as one outline in the first's winding,
    `CarryUVs`). Weld with symmetry snaps points within the distance onto the plane, then merges each side and the plane
    on its own, finding the chosen points again by place after each merge.
  - `EdgeTools.cs` has Loop Cut, Bridge, Fill Hole, Inset and Chamfer; Select Loop and Select Ring are `SelectionOps`
    commands (in `PolygonTools.cs`, beside Select Connected), with `Commands.SelectEdges`, `SelectLoop` and
    `SelectRing` for macros (`seledges`, `selloop`, `selring`) and agents (`select_edges`, `select_loop`, `select_ring`).
    Edge tools read their edges through `Selection.ActiveEdges` (Core), which follows the app's selection rules.
    `KnifeTool` (EdgeTools.cs) is `Knife.Cut` in Geometry: the plane through a line along a depth, new points
    (`Mesh.AddPointBetween`, which carries UVs and point maps) on every polygon sharing a cut edge.
  - Symmetry: `Document.Symmetry` (an `Axis?`, not an undo step) is copied onto every `Selection` the document is
    given (`Selection.Symmetry`), so `ActivePoints`, `ActiveEdges` and `ActivePolygons` include the partners
    (`Core/Symmetry.cs`: `Pairs` by position within `Symmetry.Tolerance`, cached by mesh version; `PolygonPairs`;
    `MirrorPick`, which the views call after a pick). `ActivePointsAsSelected` is the selection without them.
    `Tool.MapPoints` moves each pair together (the chosen one, or the one moved more, leads; the other gets its mirror;
    the plane's points stay on it), so a tool that moves points should go through `MapPoints` (its layer-and-index
    overload, as Jitter does) rather than writing `mesh.Points` itself.
- `src/AVAModeler.Rendering/`: `IRenderer` with the software and OpenGL (Silk.NET) renderers, view cameras and
  picking. `Texturing.cs` is what both renderers' textured faces share (`Texturing.Fragment` is the C# twin of the GL
  fragment shader): image layers by their corners' UVs, procedural layers from each pixel's interpolated point
  (`TexturedCorner.Local` and `World`), evaluated with `ProceduralTexture`; the shader in `GlRenderer.cs` repeats
  `Noise` and `ProceduralTexture.Pattern` in GLSL, with the permutation table as a 256 × 1 texture. `BackdropDrawing`
  (in `Texturing.cs`) makes a flat view's backdrop a `BackdropQuad`: a textured surface whose colour is the view's grey
  with the adjusted picture laid over it at its opacity, and its four world corners; both renderers draw its two
  triangles first, before the grid (`ViewScene.Backdrops`, filled by `ViewScene.FromDocument`).
- `src/AVAModeler.Scene/`: Layout's model: items, envelopes, bones, LWS and JSON scenes, and the ray tracer.
  - `RenderEffects.cs`: the render effects' settings as immutable records, `AmbientOcclusion` and
    `EnvironmentSettings` on the `Scene` (`Occlusion`, `Environment`), `DepthOfField` and `MotionBlur` on each
    `CameraItem`, each with `Checked()` (throws an `ArgumentException` saying what's wrong, used by the UI and the MCP
    tools alike). Change one by setting a new record (`with`). Soft lights are `LightItem`'s `Area` type
    (`AreaWidth`, `AreaHeight`) and `Radius`, with `ShadowSamples`.
  - `LightEffects.cs`: `LensFlare`, `VolumetricLight` and `ShadowMapSettings`, records on `LightItem` (`Flare`,
    `Volumetric`, `ShadowMap`; the `FlareIntensity` envelope; `UsesShadowMap`). `Rendering/RayTracer.Lights.cs` is the
    partial of `RayTracer` and its `Tracer` for flares (`FlareCanvas`, `DrawFlares`), volumetric beams (`Volumetric`,
    `Beam`, `Cone`) and `Visibility`; `Rendering/ShadowMaps.cs` is `DepthView`, `LightShadowMap` and `RenderCounters`
    (work counts the tests read through `RenderSettings.Counters`). A new light effect gets its own branch in the
    `Tracer`, built in `PrepareLightEffects`; count expensive work through `RenderCounters` so tests assert work, not time.
    `Lws/LwsLightBits.cs` holds the flare bits for .lws.
  - `Rendering/RayTracer.Bounce.cs`: global illumination (`Scene.GlobalIllumination`, the `GlobalIllumination`
    record in RenderEffects.cs; in `Scene.Copy`, snapshots and SceneJson when not the default; in .lws as `Plugin MasterHandler 1 AVA_GlobalIllumination`) as the
    `Tracer`'s `_gi` branch in `Shade` (`Indirect`: cosine-weighted rays, the camera ray's share of the samples at
    the first bounce and one after; `Radiance`: the hit's ambient, lights through `DirectDiffuse`, glow and deeper
    bounces, or the backdrop), and light maps: `RayTracer.BakeLighting` (`LightBakeSettings`, `LightBakeResult`)
    rasterises the object's frame mesh by UV (its render-level SubPatch surface, which carries UVs), lights each texel
    through `Tracer.BakeIrradiance` (ambient with `OcclusionWith`, `EnvironmentLightWith`, `DirectDiffuse` with soft
    lights sampled through `SoftLight`, and `Indirect`), and bleeds. `bake_lighting` in LayoutTools.cs bakes a
    `ScenePictures.Copy` off the host's thread, as render_scene renders, and writes only inside the working folder.
    `LightMaps.cs` (Scene) lays the map on (`HookUp`: a UV colour layer, normal or multiplied, luminosity 1, diffuse 0,
    replacing the same file's layer) and takes it off (`Unhook`, on the bake's copy, so an old map never lights a new
    bake). `bake_lighting` hooks up in a second `DoScene`: a scene object gets a changed `Document.Copy` (undo_scene
    puts the old one back); the Modeler's own document is changed in place as a Modeler step (`changes: false`).
  - `Rendering/RenderPasses.cs`: `RayTracer.Passes` (one ray through each pixel's centre: depth along the view, the
    shading normal, the object's index, albedo, emission, the share of direct light in shadow, the reflected colour;
    `Tracer.Probe`) as `PassImages` (`ToImage`, `Names`), and `RayTracer.Denoise`, an edge-stopping à-trous filter on
    the picture divided by albedo, never across objects, normals or depth jumps, its colour tolerance each pixel's
    local noise (halved a pass). render_scene's and render_animation's `denoise`, render_animation's `passes`.
  - Light linking: `LightItem.LinkMode` (`LightLinkMode` All, Only, Except) and `LinkedObjects` (references: relinked in
    `Scene.Copy`, kept in snapshots, by index in .avascene, dropped by `Scene.Remove`); the ray tracer's `Material.Owner`
    is the object a surface is on, and the shading loop skips a light that doesn't light it (the off path, All, is as it
    was). Shadows, flares, beams and the views' lighting are as without it. `set_item` light_link and light_objects.
  - `Compositing.cs`: `SceneImage` (an image-list entry), `CompositingSettings` and `ForegroundKey`, `ImageSequence`
    (numbered files by frame from a cached folder scan, `Resolve`, `Problem`) and `SceneImages` (list lookup,
    `TextureFile` for sequence textures, `Picture`, and `Problems`, which feeds `Scene.Evaluate`'s warnings and
    `LayoutSession.ImageProblems`). `Scene.Images` (set a new list; the setter copies it) and `Scene.Compositing` are in
    `Copy` and `SceneSnapshot`. `ObjectItem.Dissolve` is the `dissolve` channel; the ray tracer mixes what's behind a
    dissolved hit and leaves wholly dissolved objects out of the BVH.
  - `Envelope.cs`: `SpanKind` (Tcb, Linear, Stepped, Bezier) on `EnvelopeKey.Span` with `InSlope` and `OutSlope` in
    value per frame. `Kind` is the span that counts (the `Linear` flag on a TCB key means Linear; `WithSpan` keeps the
    flag in step). A span belongs to the key it ends at: a Bezier span uses the previous key's `OutSlope` and its own
    `InSlope`; a TCB span leaves a Bezier key at its `OutSlope` and a stepped key flat. `Slopes(i)` gives the curve's
    slopes at a key; `ScaleTime` divides slopes.
  - `MotionModifiers.cs`: `MotionModifier` records (`LagModifier`, `JitterModifier`, `CycleModifier`,
    `OscillateModifier`, and `ExpressionModifier` in `Expressions.cs`), `MotionPose`, `Checked` and `Problem`, on
    `SceneItem.Modifiers` (immutable: set a new list). `Expressions` parses a formula once (cached by its text) into a
    tree that only reads: the frame, time, the channel's value, other items' motion channels by name (`[Car.position.z]`,
    `[Ball.world.y]`), and maths; names are looked up when it's evaluated, so copies and renames need no relinking (a
    missing name gives NaN, which leaves the channel as it was), and `Problem` says when a name isn't in the scene.
    `MotionSolver` applies them after the path and IK (`Unmodified`, `Scale`); `LocalMatrix` uses `MotionScaleAt`.
  - `Particles.cs` and `Hair.cs`: `ObjectItem.Particles` (`ParticleSettings`) and `ObjectItem.Hair`
    (`HairSettings`), immutable records with `Checked()`, in `Scene.Copy`, `SceneSnapshot` and SceneJson (written only
    when set). `Scene.Evaluate` adds their geometry to the object's frame (`Scene.Grown`, cached by frame, scene
    version and settings), each on a surface of its own after the object's (`ObjectFrame.Surfaces`), so the views,
    the ray tracer, exports and agents see them with nothing of their own. `ParticleSystem.At` works every particle
    out from its birth in closed form (a hash, no stepping), in world space at its birth time, unless it collides
    (`ParticleSettings.Collide`, or a floor it bounces or dies on): then `Stepped` moves it on a grid of
    `ParticleSystem.StepOf` seconds shared by every particle, against `IParticleColliders` (`Colliders.cs`: the other
    objects' meshes at the frame, in BVHs, placed by their world matrix at each grid time, cached, safe across threads).
    `Fluids.cs` is `ParticleSettings.Fluid`: position-based fluids, every particle stepped together (`StepsPerFrame`)
    from the start frame, births from `ParticleSystem.Birth` (the same hash), the pool kept per stride of whole
    frames in `ObjectItem.FluidCache` keyed by the settings and the scene's version; pressure only pushes, a push is
    capped at a quarter of a size a pass, and a short-range push keeps any two at least 0.6 of a size apart.
    `ParticleLooks.cs` makes the looks: `AddBlobs` (metaballs by marching tetrahedra, welded), `AddInstances` (copies of
    `InstanceOf`, its surfaces after the particles'), and `Soft`, the `SoftParticle`s for puffs and sprites, which
    `Scene.Grow` puts on `ObjectFrame.Soft` with diamonds on `ObjectFrame.ViewOnlySurface` for the views; the ray tracer
    leaves that surface out and composites the soft ones along camera, reflected and refracted rays
    (`Rendering/RayTracer.Soft.cs`: Gaussian puffs in closed form, `PuffDepth`, lit once at their centres and shaded by
    the puffs between them and each light, a `SphereTree`); `Transmission` multiplies in `PuffsThrough`, so puffs cast
    shadows (only when there are puffs: the off path's sums are unchanged). `HairGrowth.Grow` grows tapering
    three-sided strands on the deformed mesh, combed by `Comb` or, where combed by hand, by `HairSettings.Combing` (a
    `CombMap`, a direction a point, compared by value, written as a flat list; `HairComb.Comb` and `Blend` are the sums
    the brush and `comb_hair` share; the brush itself is `HairBrush` in AVAModeler.Layout, `LayoutSession.HairBrush`,
    which `SceneView` uses while it's on). `HairSwing.Lag` is hair dynamics, one damped spring run on the object's
    whole world transform (linear, so per strand it's that lag applied to the root); with bones it runs on each bone's
    world transform times its move (`BoneDeformer.Moving`, `Moves`, `Weights`) and mixes them by the root's rest-place
    weights. `SoftBody.cs`: `ObjectItem.SoftBody` (`SoftBodySettings`), position-based dynamics in world space from the
    start frame (`SoftBodies.At`, before hair and particles in `Scene.Evaluate`), its state per kept frame in
    `ObjectItem.SoftCache` keyed by the settings, the scene's version and the mesh, so any edit starts it again; with
    `SelfCollide` its points keep `SelfDistance` apart (`Grid.Pairs` finds the pairs), but for those that started that
    close. Agents' `set_particles`, `set_hair`, `comb_hair` and `set_soft_body` are in `ParticleTools.cs`. In .lws they
    are plugin sections (`LwsEffects`: `AVA_Particles`, `AVA_Hair`, `AVA_SoftBody`, `AVA_RigidBody`), one line of SceneJson's JSON each
    (`SceneJson.OneLineOf`, `FromOneLine`).
  - `Deformers.cs`: `Deformer` (`DeformerKind` Bend, Twist, Taper, Shear, Squash, Lattice; axis, toward, centre,
    range, enabled, a lattice's box, divisions and `Offsets`; the `Amount` envelope, neutral at 0, or 1 for taper and
    squash; `Problem`, `Clone`, `Apply`) on `ObjectItem.Deformers` (`AddDeformer`, `RemoveDeformer`), applied last in
    `ObjectItem.Deform` (an object with none takes the old path). SceneJson's `DeformerDto` (written only when there
    are some), `SceneSnapshot.DeformerState`, `Scene.Copy` (cloned), `SceneChannels`' `deformer.<n>.amount`, the
    census's `DeformerJson`, and `add_deformer`/`set_deformer`/`remove_deformer` in `DeformTools.cs`. In .lws as an
    `AVA_Deformers` plugin section (`SceneJson.DeformersLine`/`DeformersFromLine`, the DTOs on one line).
  - `Scatter.cs`: `ObjectItem.Scatter` (`ScatterSettings`: the object copied by name, count, seed, scale range, a random
    turn, along the surface or upright, one surface only, a density picture laid from above, sink) and `Scattering`
    (`Spots`: hashed spots by area; `Add`: the copies into the frame's mesh, the copy's surfaces after the object's,
    within `ParticleLooks.MaxInstanceFaces`). `Scene.Grow` adds them as it does particles (so views, renders and exports
    see them; they are copies in the mesh, not instances). In `Scene.Copy`, snapshots, .avascene and .lws (`AVA_Scatter`).
  - `RigidBodies.cs`: `ObjectItem.RigidBody` (`RigidBodySettings`: dynamic or static, box, sphere or a 26-sided hull
    fit to its points, mass, bounce, friction, damping, gravity, start velocity and spin, a floor, the start frame) and
    `RigidBodyWorld` (`Scene.RigidBodies`): every rigid body simulated together from the earliest start, a frame's
    poses kept until the scene's version changes; impulses with friction and bounce at contact points (each body's
    samples against the other's distance function, ties between faces broken toward the other body, so equal boxes
    stack), overlap corrected once a touching pair, and sleeping (a sleeper holds like a static body until something
    moving touches it or nothing holds it up). `MotionSolver.BasePosition`/`BaseRotation` ask it for a dynamic body
    past its start, so `LocalMatrix` and everything after see the simulation; static bodies move by their keys and push.
    While it runs (`RigidBodyWorld.Simulating`) the scene's reads place dynamic bodies by their keys. Its keys are never
    changed: baking is the host's (AVALightWave's `bake_simulation`).
  - `MotionCapture.cs`: `BvhFile` (`Parse`/`Read`: HIERARCHY with ROOT, JOINT, OFFSET, CHANNELS and End Site, then
    MOTION; `LocalRotation` in channel order, `Position`, `RestPositions`; right-handed and Y up) and `MotionCapture.Apply`
    (`RetargetOptions`, `RetargetResult`): bones matched by `Normalised` name or the map, parents before children; each
    matched bone's pose is F·(joint's world turn)·F times its object-space rest rotation, keyed as heading, pitch and
    bank relative to its posed parent (`Near` keeps angles continuous); the root bone moves by the root joint's moves
    from frame 0, flipped and scaled by the skeletons' heights. `LayoutSession.LoadMotionCapture` makes it one undo
    step; `load_bvh` in LayoutTools.cs.
  - `Lws/LwText.cs` is the line and envelope parser `LwsReader` and `Lws/MotionFile.cs` (.mot read, write and apply)
    share.
  - `Rendering/EnvironmentMap.cs`: an environment picture by direction (lat-long, turned by its heading), its 64 × 32
    blurred copy and irradiance table for lighting, loading and caching (`.hdr` through `Hdr`, else `TextureImages`),
    and the built-in `builtin:sky`, `builtin:studio` and `builtin:sun` (`SunSky(heading, elevation, turbidity)` names one: the sun's disc, glow and sunset colours, dusk and night; the last 16 kept). `Rendering/RayTracer.cs` does every effect: depth of field and
    motion blur in the pixel loop (one `Tracer` per moment across the shutter), ambient occlusion, environment
    lighting (only the hidden light is sampled, against the irradiance table) and soft lights where rays hit.
  - `InverseKinematics.cs`: IK for bones (`Bone.IKGoal`, `FullTimeIK`, `IKAnchor`, `IKLocked`, `IKLimits` with
    `IKLimit` records), the chain (`Chain`, `Reach`), what can be a goal (`GoalProblem`), the CCD solver (`Solve`,
    in each bone's own heading, pitch and bank, from the keyed pose every frame) and `Bake`. `Motion.cs` is
    `MotionSolver` (`Scene.Motion`): what moves items beyond their keys, remembered per frame until the scene's version
    changes, safe across threads. `SceneItem.LocalMatrix` uses `MotionRotationAt` (keys, or the solved IK rotation);
    `RotationAt` stays the keys' value, which keying, the panels and `look_at` use.
  - `FollowPath.cs`: path following. `FollowPath` (on `SceneItem.Path`: the points, closed, align, look-ahead,
    banking; immutable, `Checked`, `Problem`, `Bake`), the keyable `SceneItem.PathPosition` envelope
    ("path.position"), and `MotionPath`, the centripetal Catmull–Rom curve measured by length (`At`, `PointAt`,
    `TangentAt`, `TurnAt`, `Polyline`). `MotionSolver` puts a following item where its path says
    (`MotionPositionAt`, used by `LocalMatrix`; `PositionAt` stays the keys').
  - `Scene.Audio` (`SceneAudio`, in `RenderEffects.cs`): the scene's sound track (a WAV file, the frame its start plays
    at, its volume), relative in .avascene, in `Scene.Copy` and snapshots; `MovieEncoder.EncodeAsync`'s `MovieAudio`
    puts it in MP4s lined up with the frames (`SecondsAt`), as render_animation, make_movie and the Render Animation
    window do. Not in .lws. AVALightWave draws its waveform and plays it.
  - `Scene.Extras` (`Extra`, `SetExtra`): JSON text by name that a program keeps with the scene and the engine never
    reads (AVALightWave's camera bookmarks and action clips), in .avascene's settings, `Scene.Copy` and snapshots.
    Name keys after the program ("avalightwave.bookmarks"). Not in .lws.
  - `SceneSnapshot.cs` (`Scene.Snapshot()`) puts a scene back as it was, items by reference (with every setting an
    edit can change, morphs' and displacements' included: extend it when you add one); `Scene.Copy` makes one
    that shares nothing that changes, to render on another thread; `Scene.CopyItems` copies chosen items into a scene,
    from it (cloning) or another (merging), an object with its bones and the links among the copies kept (both go
    through `CopyOf` and `Relink` in `Scene.cs`: extend those when an item gets a new setting or a reference to another); `Scene.Batch` raises `Changed` once for many edits.
- `src/AVAModeler.Layout/`: Layout's state without its controls, so the workspace and the MCP server share it.
  - `LayoutSession.cs`: the scene being worked on, its frame, chosen item and auto-key, the Modeler's object in the
    scene, loading and saving scenes (with an object loader passed in), the modified flag, and the scene's undo
    (`Edit`, `BeginEdit`/`EndEdit`, `Undo`, `Redo`).
  - `SceneUndo.cs`: Layout's undo history (`LayoutSession.History`), `SceneSnapshot`s shared by the person and agents.
  - `SceneChannels.cs`: every animatable channel an item has, by name (`Of`, `Find`, `Keyed`): motion, a light's
    intensity and flare intensity, a camera's zoom, an object's dissolve, morph weights, displacement amplitudes. The dope sheet, the graph editor and the MCP census read it,
    so a new animatable setting is added there once.
  - `CurveEditor.cs`: the graph editor without its control (shown curves from `SceneChannels`, chosen `KeyId`s, `Set`,
    `SetSpan`, `SetBehavior`, drag and nudge, copy and paste, delete and scale through `KeyTiming`). `Keying.SetSpan` is
    the one rule for changing a key's span (Bezier fills in the curve's slopes); `KeyTiming.Retime`'s `timeFactor`
    divides slopes when scaling. `LightEffectsEditing.cs` holds the session's one-step setters for a lights panel
    (`SetLensFlare`, `SetFlareIntensity`, `SetVolumetric`, `SetShadows`); `LayoutSession` has `SetModifiers`,
    `LoadMotion`, `SaveMotion`, `SetImages`, `SetCompositing` and `SetDissolve`, each one undo step.
  - `DopeSheet.cs`: the dope sheet without its control (rows, `KeyId`s, choosing keys by click, Shift and box, copy and
    paste) and `KeyTiming` (resolving keys to envelopes, `Retime`, `Shift`, `Scale` and `Delete`, snapped to whole frames,
    each one undo step), which agents' `shift_keys` and `scale_keys` use too.
  - `SceneDrawing.cs` (what Layout's views draw, and looking through a scene camera: `LookThrough` copies its heading,
    pitch and bank into the `ViewCamera`, whose `Bank` rolls its basis, so the view tilts as the ray tracer's picture
    does) and `Keying.cs` (how values become keys: one rule for Layout's controls and agents alike).
  - `SceneGltf.cs`: Scene › Export glTF and the `export_scene` tool: the scene's items as nodes in their hierarchy,
    cameras, KHR_lights_punctual lights and motion sampled per frame, through `GltfBuilder`.
  - `AnimationRender.cs` (Render Animation's work: a run of frames from a `Scene.Copy` into numbered PNGs on a worker
    thread, with progress and cancelling) and `MovieEncoder.cs` (joins the frames into MP4 and GIF with the ffmpeg on
    the PATH, using `carbon_atom.py`'s arguments; render_animation's movie parameter and make_movie use it too).
- `src/AVAModeler.Mcp/`: the MCP server for AI agents (on the official C# SDK, `ModelContextProtocol.Core`, and
  `ModelContextProtocol.AspNetCore` for the network door). No UI.
  - `ModelerTools.cs` is every Modeler tool, `LayoutTools.cs` every Layout (scene) tool and `DeformTools.cs` the
    tools that deform scene objects (`copy_layer`, morphs, displacements, `skelegons_to_bones`), one partial class in
    the SDK's attribute model; `ModelerServer.cs` builds the server, its instructions to agents and its prompts.
    `Recipes.cs` holds the prompts (saved recipes), one static method each in the SDK's `[McpServerPrompt]` model. `ToolCatalog.cs`
    describes the Modeler's tools from the registry and `[Param]`s; `SceneCensus.cs` describes the scene and reads
    agents' item and channel names (`morph.<name>` and `displacement.<number>.amplitude` among them; the list itself is
    `SceneChannels.Of` in AVAModeler.Layout: extend it, and `Channel` here if the name needs parsing, when an item gets
    a new animatable setting, and get_keys, set_key, delete_key, set_end_behavior, shift_keys, scale_keys and the dope
    sheet pick it up).
  - `ModelerHost.cs`: `IModelerHost` runs the handlers' work on the document's thread, with the command API
    (`RunAsync`) or with Layout's `LayoutSession` beside it (`RunSceneAsync`). `HeadlessHost` owns a document and a
    `LayoutSession`; `LiveHost` runs on the app's UI thread through `IUiThread`, against `ILiveModeler.Commands` and
    `ILiveModeler.Layout`, and waits while `ILiveModeler.Busy` says the person is busy.
  - `ServerProfile.cs`: which server an app serves. `ServerProfile.Modeler` is AVA Modeler's own (every tool and
    recipe, `ModelerServer.Instructions`); another app (AVALightWave, the standalone Layout) gives its own name,
    instructions, a tool and prompt filter (`ToolGroups.Scene`, the tools that need only the scene), description
    changes, tools and recipes of its own, its live pipe and `HasModelerObject = false` (add_object then needs a file).
    `ModelerServer.Options`, `Definitions`, `Prompts`, `RunAsync`, `LiveListener`, `LiveBridge`, `McpCommandLine` and
    the chat's `McpToolBridge` all take a profile, AVA Modeler's unless given. A new tool goes in `ToolGroups.Scene` or
    `ToolGroups.Modeling` (a test checks each tool is in one); the `Recipes.Recipe` builder and `Recipes.Number`,
    `Whole`, `Colour` and `LightRig` are public so another app's recipes are written the same way.
  - `NetworkListener.cs` (the network door: Streamable HTTP with a token, `NetworkSettings`, `NetworkToken`; `--mcp
    --http` and the app's Preferences open it),
    `LiveListener.cs` (the app's local pipe, with a one-line handshake), `LiveBridge.cs` (`--mcp --attach`, an MCP
    proxy to that pipe), `McpCommandLine.cs` (`--mcp`), `Workspace.cs` (the working folder's file rules),
    `Pictures.cs` (render_view and render), `CheckReport.cs` (check_mesh's JSON, with `how_to_fix`), `ScenePictures.cs` (render_scene_view, render_scene, render_animation; make_movie is in LayoutTools.cs).
- `src/AVAModeler.Mcp/SessionTools.cs`: `batch`, `checkpoint`, `list_checkpoints`, `restore_checkpoint`, `diff` and
  `resolve_ids`, and `Pick` (select_points and select_polygons by `ids`).
  - `batch` gets the SDK's `McpServer` injected and runs each step through `ServerOptions.ToolCollection`'s
    `McpServerTool.InvokeAsync`, inside `DoScene` (one Layout step) and `Document.Group` (one object step). It works
    because a host runs a call made from inside another call's work at once, on the same thread (`Reentry` in
    `ModelerHost.cs`), so a step's task is complete when it returns; a step whose task isn't is refused, and the batch
    rolls back. `ModelerTools.NotInBatch` lists the tools a batch refuses (replace, write or render, step the
    history, or are about the session): add a new tool there if it does any of those.
  - Checkpoints are the session's (`ModelerTools._checkpoints`, the newest `MaxCheckpoints`): a whole-document
    `Document.Snapshot`, the ids' `GeometryIds.State`, the scene's `SceneSnapshot` (restored only into the same
    `Scene` object) and its `SceneJson.Write` text, which `diff` compares item by item and setting by setting.
- The newer session files in `src/AVAModeler.Mcp/`:
  - `QueryTools.cs`: `select_where`, `save_selection`/`select_saved`/`list_selections` (by id) and `expect`
    (`ExpectationFailedException` with `fail`).
  - `RecordingTools.cs`: the recording (`Record`, from `Finish`; a batch's steps one by one; `NotRecorded`),
    `get_recording`, `save_steps` (`.avasteps.json`, format `avamodeler-steps`) and `run_steps` (`Substitute` and
    `Evaluate` for `${…}`), which runs through `Batch`.
  - `LiveTools.cs`: `lock`/`unlock`/`list_locks` (the locks are `Document.AgentLocks`, Core's `AgentLock`, by place,
    and `LayoutSession.AgentLocks`, Layout's `SceneLock`, by item name), `Guarded` (a call's work as one group,
    checked against the locks and, in the live app, a big removal, which throws `NeedsConfirmationException`),
    `Confirming` (asks with elicitation on the call's own server, `CallScope.Server`, and runs the call again),
    `list_agents`, jobs (`start_job` and the rest, a job's progress through its own `CallScope`), and the resources
    (`ResourceList`, `ReadResourceAsync`, `Hook` on `Commands.DocumentReplaced`, `Document.Changed` and
    `LayoutSession.Changed`/`SceneReplaced`, and `Announce`, which skips changes made inside this session's own calls,
    `_depth`, and raises `ChangedElsewhere` for the in-app chat).
  - `SessionPlumbing.cs`: `ErrorKinds` (`Of(Exception)`), `CallScope` (an `AsyncLocal` the call filter sets: the error's
    kind, the progress sink, the person's yes, the call's server; `LiveHost` carries it to the UI thread),
    `ModelerTools.Attach`/`Finish`/`EndAsync`, and `AgentSessions` (the sessions on a host).
  - `CheckpointFiles.cs`: checkpoints on disk (`Persist`, `LoadKept`, `KeptOnDisk`): `.avacheckpoints` in the working
    folder for agents, never pruned; `CheckpointFolder` (set by the in-app chat to its saved chat's folder) pruned to
    the newest `MaxCheckpoints`.
  - `ModelerServer.Options` makes one `ModelerTools` per session (`SessionOf`, `EndSessionAsync`), whose call filter
    sets the scope, attaches the session, checks arguments and turns the answer into structured content (or an error
    with its kind); it also serves the resources. `LiveBridge` forwards resources, subscriptions, progress and
    elicitation, and names its client after the agent's.
- `src/AVAModeler.Mcp/GeometryIds.cs`: points' and polygons' ids for a session. `Do` and `DoScene` call `Sync`
  before a call's work (taking in the person's edits) and after it, and add the call's new ids to its JSON answer
  (`ids`). It matches by index when the polygons keep their points, else points by place (to 1 µm) and polygons by
  the point ids they join (either way round), and gives removed ones' ids back when the same geometry returns (undo,
  restore). Ids go into a file only through `save` with `keep_ids` (`GeometryIds.Keep` fills `Layer.Ids`, a
  `GeometryIdTable`; LWOB writes it as the `AVID` chunk on the fresh path, so a document with ids never replays its
  file's layout), and a document opened with them seeds the session's ids.
- `src/AVAModeler.Mcp/`'s newer tool files: `MotionModifierTools.cs` (add, set and remove_motion_modifier),
  `LightEffectsTools.cs` (set_lens_flare, set_volumetric_light, set_shadow_map, and `LightEffectsCensus`) and
  `CompositingTools.cs` (load_image, remove_image, set_compositing, set_dissolve), all in `ToolGroups.Scene`.
- `src/AVAModeler.Hub/`: the hub, the live link with AVALightWave (the standalone Layout, which builds on this engine
  as a submodule), no UI. `HubProtocol` (each app's per-user pipe, `PipeName`; one JSON line asked, one answered),
  `HubMessage` (`hello`, `edit_object`, `object_saved`, `add_object`, `object_changed` for live sync; files by full path, a link id tying a scene object
  to the document modeled), `HubListener` (an app's end; refuses a second copy), `HubClient` (sends, with a short
  timeout: `HubUnavailableException` when the other app isn't there), `HubFiles` (the owner-only `hub/` folder in the
  settings folder for objects handed over without a file) and `AppLauncher` (finds the other program: a setting,
  `AVAMODELER_PATH`/`AVALIGHTWAVE_PATH`, beside this one, a sibling folder, the other's macOS bundle beside this one's
  (`BundleOf`), the PATH; a `Name.app` path means its `Contents/MacOS` program; starts it with `file --hub-link id`).
- `src/AVAModeler.Chat/`: the AI Chat panel's logic, no UI, with two providers (`ChatProvider`): Claude on the
  official Anthropic C# SDK (NuGet `Anthropic`), and any OpenAI-compatible Chat Completions server (Ollama's `/v1`, LM
  Studio, vLLM, llama.cpp, a gateway) on plain `HttpClient` and System.Text.Json (no OpenAI SDK).
  - `ChatSession.cs` is the agent loop, shared by both providers: a streamed request with the MCP server's tools,
    each tool call run through the bridge, results back, until the model stops, 60 tool calls (carrying on by itself
    `AutoContinues` times; the panel's Auto-continue box sets 9 and is remembered in Preferences), or Stop. Changing
    `Provider` starts a new chat. `ChatEntries.cs` is what the panel shows; `ChatErrors.cs` turns failures into one
    plain line.
  - `ChatBackend.cs` is `IChatBackend`, one provider's conversation in its API's shape and one streamed request.
    `AnthropicBackend.cs` is Claude's (content blocks, pictures as image blocks in each `tool_result`, failures as
    `is_error`, cache breakpoints on the system prompt, the last tool and the conversation: Anthropic only).
    `OpenAICompatibleBackend.cs` is the other: tools as `function` definitions from the MCP schemas,
    `tool_choice: "auto"`, `delta.content` and `delta.tool_calls` fragments put together by index, results as
    `role: "tool"` messages, pictures as `image_url` data-URL parts in a user message after them (or a line of text
    when `ModelSeesPictures` is off), arguments that aren't JSON sent back as an error without running, and
    `ChatTools.Core` (in `ChatModels.cs`) when `CoreToolsOnly` is on. `OpenAICompatibleClient.cs` is its HTTP:
    `POST {base}/chat/completions` as server-sent events (or one whole JSON answer), `GET {base}/models`, and every
    failure as an `OpenAICompatibleException` already worded for the person (server named by host and port only).
  - `ChatUsage.cs`: what the chat uses. `TokenUsage` (fresh input, output, cache writes and reads, requests),
    `ModelPrice` and `ChatPricing` (the built-in list prices, dated `AsOf`; the person's own from
    `Preferences.ChatPrices`), `UsageLedger` (day-by-day totals in `chat-usage.json`, counts and dollars only; one
    made without a path keeps them in memory, as tests' do) and `UsageEntry` (the tag after a turn, `RequestUsage` a
    request). Both backends report each request's tokens as they stream (`IChatBackend.ReplyAsync`'s `usage`, then
    `BackendReply.Usage`): Claude's from `message_start` and `message_delta`, an OpenAI-compatible server's from the
    last chunk it sends with `stream_options.include_usage`. `ChatSession` adds them up (`ChatTokens`, `ChatCost`,
    `TurnTokens`, `TurnCost`, `UsageChanged`), keeps them in `StoredChat.Usage` and `Cost`, and stops between
    requests at `Budget` (sending again allows as much more). Old tests that read the chat's lines in order use
    `Shown()`, which leaves the tags out.
  - `ChatHistory.cs`: saved chats. `StoredChat` (the panel's lines as `StoredEntry`s and the conversation as
    provider-neutral `StoredTurn`s: user words, a reply with its `StoredCall`s, the calls' `StoredResult`s), `ChatHistory`
    (one `<id>.json` a chat in a folder, pictures by content hash in `<id>/`, size caps, owner-only files, `List`,
    `Load`, `Save`, `KeepImage`, `ReadImage`, `Delete`, `Clear`) and `ChatMarkdown` (export). `ChatSession` keeps the
    neutral log as it talks (`ToStored`, `Open`): opening a chat with the provider in use gives its backend the turns
    again (`IChatBackend.AddAssistant` puts back a reply in that API's shape); with the other provider it's
    `ReadOnly` until that provider is chosen again. Calls left without results are answered "not run" on opening.
  - The chat's bridge (`IToolBridge`) also carries the server's questions (`Ask`, answered by a `ConfirmEntry` with
    buttons), a call's progress (`ToolEntry.Progress`), `ChangedElsewhere` (the session's notice that the person or
    another agent changed things, which `ChatSession` puts before the next message as `ChangedElsewhereNote`) and
    `CheckpointFolder`. `McpToolBridge` ends its session on dispose.
  - The timeline: `ChatSession.Timeline` (the `ReplyUndoEntry`s, each with its `Summary` from `diff` and a `Before`
    picture from `render_checkpoint`) and `ChatPanel.ShowTimeline`. With history kept (`ChatSession.CheckpointsFolder`,
    the chats folder), reply checkpoints persist under `<chat id>/checkpoints/` and the entries are saved (`"undo"`), so
    the buttons work after reopening.
  - Undo this reply: before a reply's first call to a tool not marked read-only, `ChatSession` calls `checkpoint`
    ("reply N") through the bridge; when the reply ends it asks `diff` and, if anything changed, adds a
    `ReplyUndoEntry` (in `ChatEntries.cs`), which the panel shows as a button. `UndoReplyAsync` calls
    `restore_checkpoint`, marks later entries superseded and puts `ChatSession.UndoNote` before the person's next
    message to the model. A server without checkpoints just means no button. The entries aren't saved with a chat.
  - `ToolBridge.cs`: `McpToolBridge` is an in-process MCP client talking to `ModelerServer` over in-memory pipes, built
    over the app's `LiveHost`, so the chat and outside agents share one code path. `ChatModels.cs` has the model ids
    and `ChatPrompt` (the server's instructions plus a few in-app lines, and notes for the core tool set and for a model
    that can't see pictures), used by both providers. `ApiKeyStore.cs` is the keys: `ForApp` (Anthropic's) and
    `ForServer` (an OpenAI-compatible gateway's, its own file and no environment variable).
- `src/AVAModeler.Modeler.UI/` and `src/AVAModeler.Layout.UI/`: the two workspaces. `Session.cs` holds
  `Preferences`. The Layout workspace shows a `LayoutSession` (from `AVAModeler.Layout`) and keeps no state of its own.
  - `AnimationWindow.cs` is Render › Render Animation (F10), a thin window over `AnimationRender` and `MovieEncoder`.
  - `DopeSheetPanel.cs` is the dope sheet (D, View › Dope Sheet), shown in the graph editor's place: a bar (Channels,
    Copy, Paste, Delete, Scale ×) and `DopeSheetView`, which draws the rows and diamonds and turns clicks, boxes and
    drags into `DopeSheet` calls (`PointOf` gives a key's diamond for tests).
  - `SceneSettingsPanel.cs` is Scene › Scene Settings' contents (frames, ambient, backdrop, ambient occlusion and
    the environment), one undo step on OK; the camera's depth of field and motion blur and the lights' soft-shadow
    settings are in `LayoutWorkspace`'s item panel, with Focus on calling `LayoutSession.FocusOn`.
  - `ItemPropertiesPanel.cs` is that item panel (the chosen item's settings, each change one undo step), with `Extras`
    for a host's own controls; `SceneView.cs` is the view, whose `DragMode` (`ItemDrag`: the default MoveOrRotate,
    or Move, Rotate, Size, Stretch), `Axes` and `CanPick` let a standalone Layout (AVALightWave) have classic Layout's
    mouse modes, axis buttons and edit modes; it never picks or drags a `SceneItem.Locked` item.
  - `MeshInfoPanel.cs` is Mesh Info (W), docked beside the numeric panel and hidden until asked for: a thin view of
    `MeshCheck`, checking again (on the dispatcher, after a burst of changes) whenever the document changes while it's open.
  - `PrintWindow.cs` is File › 3D Print (and the Objects tab's 3D Print…): a thin window over `PrintJob` (the settings
    read into a `PrintSetup` and kept in `Preferences.Print`, slicing a `Document.Copy` on a worker, `LayerPreview`
    drawing one layer on the bed, `PrintPreview3D` the print stacked up to it in 3D through the software renderer's
    overlay lines (bed millimetres to the renderer's metres with `ToScene`), Save G-code). Agents slice with `slice_to_gcode` in `ModelerTools.cs`, which works
    the same way (copy on the host, slice and write off it, inside the working folder).
  - `BackdropPanel.cs` is Backdrop (D), docked the same way: a view chooser, Browse, the numbers and check boxes,
    Fit to Object, Size from Pixels, and Save and Load Setup, each change going straight to `ModelerSession.SetBackdrop`.
    `ModelerSession` keeps backdrops across New, gives an opened object the ones `BackdropMemory` has for its file, and
    writes them there when they change (`RememberBackdrops`); `MainWindow` gives it the real memory only outside tests.
- `src/AVAModeler.Chat.UI/`: `ChatPanel.cs`, the AI Chat panel's controls (a library so another app on this engine,
  AVALightWave, docks the same panel; `ChatWording` names the app in its lines, AVA Modeler's by default, and
  `ChatSession.SystemPrompt`, `CoreTools` and `CoreToolsNote` let that app give its own prompt and core tools).
- `src/AVAModeler/`: the application, one window hosting both workspaces. `Program.cs` sends `--mcp` to the MCP
  server before Avalonia starts; `LiveAgents.cs` is the app's side of live mode (it hands the live host both the
  Modeler's session and the window's `LayoutSession`, which exists before Layout is first shown, and gives the chat
  its own `LiveHost`). The AI Chat panel (`AVAModeler.Chat.UI`'s `ChatPanel`) has its controls (the line saying which provider and model it
  uses, Setup… with the provider, base URL, model and Refresh, Core tools only and Model sees pictures, all kept in
  `Preferences.Chat*`; Edit › Preferences has them too and `ModelerWorkspace.PreferencesApplied` hands them back);
  `MainWindow` docks it on the right of whichever workspace is on screen (F4). Its History (Keep chat history,
  `Preferences.ChatKeepHistory`, off by default; the list, Open, Export…, Delete, Clear History, and the read-only bar)
  works on `ChatPanel.History`, which `MainWindow` sets to `Preferences.ChatsFolder` only outside tests, saving after
  each request, on New Chat and on closing, and opening the last chat on start.
  `ModelerHub.cs` is the app's end of the hub (`MainWindow.Hub`, joined at start while `Preferences.HubEnabled`):
  `edit_object` opens the object (refused over unsaved work) and links the document; live sync (`object_changed`) is a
  debounce on `Document.Changed` (`LiveSyncDelay`), held back while `ModelerSession.ToolDragging`, then a
  `Document.Copy` on the UI thread and the save and send on a worker (`HubFiles.LivePathFor`, `HubFiles.WriteWhole`),
  one send in flight with one more after, a geometry and surface fingerprint so selection-only changes send nothing, and
  no retry while AVALightWave is away; `Status` and `StatusChanged` come from a connection-only presence check every
  `PresenceInterval` plus each send, shown on `StatusBar.HubText` and `LayoutWorkspace.HubText`; `ModelerWorkspace.Saved` sends
  `object_saved`; File › Send to AVALightWave (`ModelerWorkspace.SendToLightWave`) sends `add_object`, or starts
  AVALightWave with the file and `--hub-link`. A window made for tests never joins the hub or reaches a real
  AVALightWave: tests give it pipes, a settings folder and a launcher of their own.
- `samples/`: `StarPlugin` (an example plugin), Lua macro scripts (`rocket-blueprints.lua` sets up backdrops), texture
  images and the rocket blueprints (each drawn by a standard-library Python script beside them), and
  `mcp/carbon_atom.py` (a scene built entirely through the MCP server, with its saved object, scene and render).
- `tests/`: one xUnit v3 project per source project. `AVAModeler.UI.Tests` uses `Avalonia.Headless.XUnit` with
  Skia drawing, so it can capture screenshots.

## Rules that keep it working

- **No UI below the workspaces.** Core, Formats, Geometry, Tools, Rendering, Scene and Layout carry no Avalonia, so
  tools run from tests and macros without a window. Put new behaviour there and keep the UI projects thin: scene
  editing, scene files and what Layout's views draw live in `AVAModeler.Layout` and `AVAModeler.Scene`, not in
  `AVAModeler.Layout.UI`.
- **Tools follow one lifecycle.** A tool's parameters are properties marked `[Param]`, which feed the numeric panel,
  dragging and scripts alike. `Begin`, then `Update` (recomputed from the untouched originals each time), then
  `Commit` (one undo step) or `Cancel`. Any public `Tool` with a parameterless constructor in `AVAModeler.Tools`
  or in a plugin is registered by reflection.
- **Edits go through the document.** Change a mesh through `Document.Edit` (or `Snapshot` and `Commit`) so the
  edit is one undo step and the selection is pruned.
- **LightWave conventions.** The space is left-handed with clockwise winding. Keep LWOB round trips byte-identical:
  `AVAModeler.Formats.Tests` checks this. Right-handed formats convert at the file's edge, never inside: OBJ and glTF
  negate Z (`GltfBuilder.ToGltf`/`FromGltf`), STL swaps Y and Z for Z up and writes millimetres (`Stl.ToStl`/`FromStl`, × and ÷ 1000), and each reverses
  every face's winding, since both are mirrorings. A transform goes over as `F · M · F` with F the Z flip
  (`GltfBuilder.Decompose`). Tests check a known triangle faces the same way after each conversion.
- **Edge and face tools leave a valid mesh.** New faces wind against the faces beside them (LightWave's clockwise way),
  so a closed mesh stays closed with consistent winding and a positive volume; their tests run `MeshCheck` after each
  tool on closed inputs, check UVs on the new points and that undo puts the mesh back exactly. Find holes with the mesh
  check's boundary edges (`Holes.BoundaryLoops`), not a second detector.
- **A tool that can't work on the selection throws.** It throws an `InvalidOperationException` (or
  `ArgumentException`) saying what to select; `Commands.Run` cancels it, agents get the message, and the UI shows it in
  the status bar, also when the error comes from a drag or a numeric-panel edit of an armed tool.
- **Repeatable randomness.** Tools such as Jitter hash a `Seed` parameter rather than using `Random`, so the same
  seed gives the same result. The ray tracer's samples (antialiasing jitter, lens, shutter, occlusion, environment and
  soft-light rays) are hashes of the pixel, the ray and a "dimension" per effect, so a render is the same on any
  number of threads. Procedural textures use `Noise` (Perlin's improved noise with his fixed table, whose
  reference values a test pins), never `Random`, so renders are the same every time; wave sources and phases come
  from the same table.
- **Procedurals have three twins.** `ProceduralTexture.Pattern` (C#), the GLSL `pattern()` in `GlRenderer`'s texture
  shader, and the settings catalog in `Procedurals.All`. Change a pattern's sums in both places (the Rendering tests
  compare the OpenGL picture with the software one, through the shader's C# twin and on a real context); a new kind
  gets a `ProceduralKind` number for the shader, its settings in LWOB slots (TFP0 to TFP3, TIP0) and an entry in
  `ModelerTools.ProceduralKinds` (a test checks the description lists every kind and setting with its default).
- **Render effects are off by default and change nothing when off.** `EffectsBaselineTests` pins the hashes of a busy
  scene rendered before the effects existed: keep every off path's arithmetic as it was (a new effect gets its own
  branch). A new effect setting goes in its record (or the light or camera), `Scene.Copy`, `SceneSnapshot`,
  `SceneJson` (written only when not the default), `.lws` where LightWave has a place for it, `SceneCensus` and the
  MCP tools' descriptions with its units and default, and the README's known limits say where it isn't kept.
- **OpenGL tests may skip, and run one at a time.** `OffscreenGl` (public, in AVAModeler.Rendering, so other apps' tests
  use it too) makes and closes its contexts one at a time under a process-wide lock and terminates the shared EGL
  display only after the last one; the test classes that use it share `[Collection("OpenGL")]`. `OffscreenGl` makes a windowless EGL context where Mesa offers one. Without it, the
  OpenGL comparison tests skip rather than fail.
- **Agents use the command layer, never the mouse.** MCP handlers reach the document only through
  `IModelerHost.RunAsync` and `Commands` (tools by name, `Macros`), and the scene only through
  `IModelerHost.RunSceneAsync` and `LayoutSession`, so the same handlers serve headless and live mode. Every change an
  agent makes to the object is one undo step, and a failed call leaves the document as it was: `Commands.Run` cancels
  a tool that throws, and `Document.Group` makes several edits one step (or none, if they fail). Every Layout tool that
  changes the scene runs through `DoScene`, which makes the call one step on Layout's shared history
  (`LayoutSession.Edit`, named "Agent: …"): if the call throws, the scene is put back as it was and no step is left
  (all or nothing). `undo_scene` and `redo_scene` work on that same history, as the person's Ctrl+Z does. Snapshots
  keep morph targets by reference, so a tool that changes a target puts a new mesh in (`add_morph` and `set_morph`
  copy the layer) and never edits one in place. Errors go
  back as `McpException`s whose messages say what to do instead.
- **A key's new member** goes in `EnvelopeKey` with a default that leaves evaluation unchanged, in SceneJson's `KeyDto`
  (written only when not the default), in `.lws` where LightWave has a place for it, and in `SceneCensus.Keys`.
- **Motion beyond keys goes through `Scene.Motion`** (motion modifiers included: a new modifier kind needs a record with
  `Checked`, `Apply` and `Relinked` if it refers to another item, the `ModifierDto` in SceneJson, the census's
  `Modifier()` and the MCP builder; with no modifiers `MotionSolver` takes its old path unchanged). Anything that moves an item other than its own keys (path
  following, full-time IK) is worked out by `MotionSolver` and reached through `SceneItem.LocalMatrix`, so views, the ray tracer,
  deformation, exports and the MCP census all see it; never write solved values into envelopes except as an explicit
  bake. An item that refers to another (a bone's `IKGoal`, a path's points) has the reference remapped in `Scene.Copy`, kept in
  `SceneSnapshot`, written by index in `.avascene`, and cleared by `Scene.Remove` when that item goes; check what it
  may refer to (`InverseKinematics.GoalProblem`, `FollowPath.Problem`) so it can't chase itself.
- **Agents see the app's numbers.** MCP tools number layers 1 to 10, as the layer buttons and Lua macros do, and give
  every colour as [r, g, b] whole numbers from 0 to 255, as surfaces and the Layout panel do (`Json.Colour`,
  `Json.SceneColour` and `Json.ColourJson`). Convert at the MCP edge: inside, layers are indexed from 0 and Layout's
  colours are 0 to 1. Points and polygons stay indexed from 0.
- **Scene edits are undo steps.** Change the scene inside `LayoutSession.Edit(label, …)` (or between `BeginEdit` and
  `EndEdit` for a drag, press to release), or through the session's own methods (`SetVector`, `CreateKey`,
  `DeleteKey`, `Add`, `Remove`, which are steps already), so the change is one named step on `History` and undo stays
  consistent: a change made straight on the `Scene` isn't a step, and undoing an older step would take it back too.
  Edits nest (an inner one is part of the outer), a failed one is put back, and new or loaded scenes clear the history.
- **Live mode runs on the UI thread.** `LiveHost` marshals every call through `IUiThread` (the Avalonia dispatcher in
  the app), so the views redraw through the usual `Document.Changed` and the person's Ctrl+Z undoes agents' steps (in
  Layout, their scene steps). It waits while a tool is armed or a modal dialog is open (`Dialogs.ShowModal` counts
  them); pictures are drawn from a
  `Document.Copy` (or, for the scene, a `Scene.Copy` with copied documents) off that thread. Scene calls don't switch
  the window to Layout; `LiveAgents.Report` tells Layout to show its item list afresh (`ChangedElsewhere`).
- **A call's work goes through `Do` or `DoScene`**, and through nothing else: they sync the ids, hook the resources,
  run `Guarded` (locks, confirmation) and note the error's kind. A handler that reaches the host another way escapes
  the locks. `undo` and `redo` pass `guarded: false` (a group can't step the history).
- **Asking the person uses the call's own server** (`CallScope.Server`): on a 2026-07-28 session (multi-round-trip
  requests) the SDK only delivers an elicitation made on it. New tools that ask go through `Confirming`.
- **Locks are checked inside the step**, so a refused change leaves nothing: `Guarded` runs inside `DoScene`'s
  `LayoutSession.Edit`. A new kind of agent change to the scene is covered as long as it's in `DoScene`.
- **Batches, checkpoints and ids are the session's.** Nothing of them goes into the object, a scene file or the
  undo history beyond the steps they make (a batch is one step; a restore is one step on the object and one on the
  scene). A call made from inside another (`Reentry`) skips the gate and the busy wait: only a batch's steps should
  do it.
- **The live listener is local and per user.** It listens on a named pipe opened with `PipeOptions.CurrentUserOnly`
  (a Unix socket on Linux and macOS), so no token is needed; it is off until the person allows agents. Paths agents
  give stay inside the working folder (`Workspace`), and nothing is deleted.
- **The network door always asks for its token.** `NetworkListener` (Mcp) is the only network listener: the SDK's
  Streamable HTTP handler (`ModelContextProtocol.AspNetCore`) on Kestrel at `/mcp`, off until the person turns it on
  (`Preferences.AllowNetworkAgents`, or `--mcp --http`). Every request passes `Guard` (a bearer token compared in
  constant time; no `Origin` from another host) before the MCP handler sees it: keep it in front of anything added.
  The token lives only in `mcp-network-token` (`NetworkToken`, owner-only) or comes from `--token` or the profile's
  `TokenVariable`; never write it into preferences, a status line, a log or an exception (the headless server prints
  only one it made itself). Sessions get options from `ModelerServer.Configure`, so the door serves exactly the tools,
  filters and resources the pipe does; `SessionMode` is `StatefulForInitializeClients`. It knows nothing of the
  Modeler (a `configure` callback), so another app on this engine uses it as it is. Tests listen on localhost, port 0.
- **Merged undo steps.** `LayoutSession.Edit(..., merge: true)` (`SceneUndo.Record(before, label, merge)`, `CanMerge`)
  folds a step into the one before when it has the same label, the last thing that happened to the history was that
  step being recorded, the scene is exactly as that step left it, and it isn't the saved state: for repeated updates
  such as AVALightWave applying `object_changed`. Use it for nothing a person would want to undo piece by piece.
- **OpenGL views size from the framebuffer.** `GlSurface` asks `GlFramebuffer` (Rendering) for the bound
  framebuffer's colour attachment size, then the viewport, and only then the bounds times the scaling
  (`GlFramebuffer.Choose`), and sizes the camera from that: the toolkit's framebuffer can differ from bounds × scaling
  (at 2× on Wayland the picture filled only the bottom-left). `LastFramebuffer` and `Description` say which it used.
- **SceneView's OpenGL hook.** `SceneView.DrawsScene` false leaves the scene to a surface beneath it (`CurrentView()`
  gives what it would draw, `Redrawn` says when); it still draws its guides and label and takes the mouse. `GlSurface`
  has `CameraSource`, `Ready` and `Initialised`; where OpenGL can't start, Avalonia never calls `OnOpenGlInit` (no
  `Failed`), so a host checks `Ready` and goes back to software.
- **Sending to a printer contacts only its address.** Send to printer posts the G-code to the OctoPrint or Moonraker
  address the person set and nothing else; the key is never logged, shown beyond `PrintHostKey.Mask`, written to
  preferences.json or put in a message. AI agents have no tool that starts a print: a machine moving is the person's call.
- **The hub is local and per user too.** Each app listens on its own pipe (`HubProtocol.PipeName`), opened with
  `PipeOptions.CurrentUserOnly`; messages name files by full path and never carry geometry or anything else; a
  missing app costs a short timeout, never a hang. Don't add a network listener. Tests use pipe names of their own.
- **The chat never calls the real API or a real model server in tests, and never shows a key.**
  `AVAModeler.Chat.Tests` and the UI tests give the SDK a fake `HttpMessageHandler` (`FakeClaude`, scripted
  server-sent events) and a made-up key, and the OpenAI-compatible client another (`FakeModelServer`, scripted chunks,
  errors and refused connections; the panel's `ServerFactory` takes it); a window made for tests
  (`loadPlugins: false`) reads no environment variable and no key file. The Anthropic key comes from
  `ANTHROPIC_API_KEY`, else the `anthropic-api-key` file beside `preferences.json`; a gateway's key only from the
  `openai-compatible-api-key` file beside it (both written owner-only, chmod 600, on Linux and macOS; never in
  `preferences.json`). Never log either, put it in an exception, a status line, a chat line or a saved chat, or show more than
  `ApiKeyStore.Mask`: `OpenAICompatibleClient` masks any copy a server echoes back, and sends the key only in the
  Authorization header. The OpenAI-compatible provider contacts only the base URL the person set (`…/chat/completions`,
  and `…/models` on Refresh): no other network call, no telemetry. The chat's tools are the MCP server's, unchanged: add a tool to `ModelerTools`/`LayoutTools` and
  the chat has it too (a test checks the lists match).
- **Preferences live in the app-data folder.** `preferences.json`, `backdrops.json`, `chats/`, `plugins/` and
  `autosave/` sit under `AVAModeler` in `SpecialFolder.ApplicationData`. Tests use temporary folders and never touch
  them (a test that needs the backdrop memory gives the session a `BackdropMemory` in a temporary folder, and one that
  needs chat history gives the panel a `ChatHistory` in one; a test window's panel has none). `Preferences.Save()`
  writes only to the file the preferences were loaded from (`Location`): ones made with `new`, as test windows' are,
  save nowhere, so a test that opens or saves a file can't add it to the person's recent files.
- **The screen door has twins.** `Dither.Keeps` (C#, in ViewScene.cs) and the GLSL `dissolved()` in `GlRenderer`
  share `Dither.Bayer` (`Dither.Glsl`); pixels count from the top left and the shader flips `gl_FragCoord.y` with
  `viewHeight`. Change the dither in one place.
- **Never block the UI thread on the pipe or the disk** (live sync, presence checks): copy on the UI thread, work on a
  worker.
- **Backdrops are a display setting, not the object.** They're never written into object or scene files (LWOB round
  trips stay byte-identical) and never undo steps; `Document.Copy` carries them, so pictures drawn off the UI thread
  show them. Both renderers draw them from the same `BackdropQuad` (the software one with `FillTextured`, OpenGL
  through the texture shader), so change how they look in `BackdropDrawing` and `BackdropMapping.Adjusted`, not in a
  renderer. A missing image draws the placeholder checker at full strength and `BackdropMapping.Problems` words the
  status-bar note. Agents' backdrop images come through `Workspace.Resolve` (inside the working folder, image types
  only, read and never written).
- **The icon** is drawn in `src/AVAModeler/Assets/Icon/AppIcon.svg` (and `AppIcon-small.svg` for 16 to 24 px), a pair
  with AVALightWave's (the same cube and floor grid: wireframe here, shaded and lit there); run
  `Assets/Icon/make-icons.sh` after changing either and commit the `.ico`, `.png` and `.icns` it writes. Every window
  gets the icon from a style in `App.axaml`, so new windows need nothing. On macOS the build puts everything published
  in `AVAModeler.app/Contents/MacOS`, with `packaging/macos/Info.plist` (its version follows `Directory.Build.props`)
  and the `.icns`, all on Linux with no codesign step; on Linux, `AVAModeler install-desktop` (`Services/DesktopEntry.cs`,
  run by `Program` before `--mcp` and any window) writes a desktop entry whose `StartupWMClass` is the window's X11
  class, `AVAModeler`.

## Making a change

- Add or update tests in the matching test project with every change. `dotnet test` must pass, with no warnings.
- A new tool goes in the right file of `AVAModeler.Tools`. Its key, tab and numeric panel then come from its
  `Name`, `Tab` and `[Param]` properties. Give it a `Summary` (what it does, for AI agents and the reference) and a
  `Description` on any `[Param]` whose label doesn't say enough; a test checks every tool has a summary.
- A new command an agent should have goes in `ModelerTools.cs` (or, for the scene, `LayoutTools.cs`) as an
  `[McpServerTool]` method with careful `[Description]`s (units, axes, conventions), working through `Do(...)` (or
  `DoScene(...)`) so it runs on the host and its errors are explained. Test it in `AVAModeler.Mcp.Tests` (the handler directly, and through a client where the wiring matters).
  A few of those tests start the built app as a real `--mcp` process (the test project builds it).
- Agents lay procedural textures with `set_procedural` (`Commands.SetProcedural`), macros with `proctex()`; both check
  every setting on a spare layer first, so a bad one changes nothing.
- A new MCP tool also goes in `ToolGroups.Scene` (it needs only the scene, so AVALightWave serves it) or
  `ToolGroups.Modeling` (in `ServerProfile.cs`); `ProfileTests` fails until it's in one.
- A recipe (an MCP prompt) goes in `Recipes.cs`. Write each step's tool call on a line of its own after `→ `,
  with its arguments as JSON (the `Recipe` builder does this). `RecipeTests` fetches every prompt through a client and
  runs its calls through the server, which checks the arguments against each tool's schema, then checks the result:
  add the new one to its cases and to its checks. Prompt arguments arrive as text: read numbers and colours with
  `Recipes.Number`, `Whole` and `Colour`.
- When an agent should check its own work, say so in `ModelerServer.Instructions` and give it something to measure:
  `check_mesh` is how an agent learns that a solid is closed, faces outward and has the volume it meant.
- If the change shows on screen, refresh the screenshots with the command above and look at them.
- Update `README.md` (features, keys, the test table, known limits) to match.

## CI and releases

`.github/workflows/build.yml` builds and tests every push and pull request. It then publishes self-contained
single-file builds for win-x64/x86/arm64, linux-x64/arm64/arm and osx-x64/arm64. Every run keeps the builds as
workflow artifacts. Only pushes to `main` replace the assets of the `latest` pre-release, and a `v*` tag makes a
proper release. The macOS builds are `AVAModeler.app` bundles (see the icon rule above). After a release it asks the
portfolio site to rebuild, if the `SITE_REFRESH_TOKEN` secret is set.
