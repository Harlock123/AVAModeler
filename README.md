# AVA Modeler

[![Build](https://github.com/Harlock123/AVAModeler/actions/workflows/build.yml/badge.svg)](https://github.com/Harlock123/AVAModeler/actions/workflows/build.yml)

A cross-platform recreation of the classic standalone 3D modeler of the mid-1990s, **inspired by classic LightWave
Modeler** (versions 4 and 5), built with .NET 10 and Avalonia. It keeps the classic workflow (the quad view, points
and n-gon polygons, foreground and background layers, tabbed tool panels, numeric requesters for everything, a
keyboard-driven, grid-snapped way of working) and adds modern touches: shaded and smooth-shaded views, multi-level
undo, edge selection with loops and rings, the edge and face tools Blender users expect (Loop Cut, Inset, Chamfer,
Bridge, Fill Hole), UV maps, and Lua macros. A **Layout** workspace in the same window animates and renders what you
model.

It follows the plan in [Classic 3D Modeler Recreation Plan.md](Classic%203D%20Modeler%20Recreation%20Plan.md), Modeler
phases 0 to 7 and Layout phases L1 to L6.

![The quad view](Images/AVAModeler-spaceship.png)

## Features

### The Modeler

- **The quad view**: Top, Front, Side and Perspective, laid out as classic Modeler had them. Double-click a view (or
  press 0) to fill the window with it. The flat views pan and zoom, with a grid that adapts to the zoom and shows its
  size; the perspective view turns, and is shaded with the wireframe on top. Fit all (A) and fit the selection
  (Shift+A).
- **Classic colours**: black wireframe on grey, background layers dimmed, selections in yellow. The modern touches
  are smooth and flat shading, faces seen from behind tinted blue so flipped polygons stand out, and anti-aliased
  lines.
- **Two renderers behind one interface**: a software rasterizer (the default, works everywhere) and OpenGL 3.3 /
  GLES 3 (in Preferences). Both draw the same picture.
- **The mesh**: points and polygons of any number of points, including 1-point polygons (dots) and 2-point polygons
  (lines). LightWave's left-handed space and clockwise winding are kept.
- **Ten layers**: each can be off, in the foreground (being edited) or in the background (shown, and the operand for
  booleans and drills). The buttons along the bottom set them: the top half for the foreground, the bottom half for
  the background, with Shift to add. The number keys do the same.
- **Selection**: Points, Polygons, Volume and Edges modes. Click to pick, drag a box or right-drag a lasso; Shift
  adds and Ctrl removes. You can also invert, select connected, grow and shrink, and from an edge (or two points joined
  by one) select its **loop** (Alt+L: straight on across quads, round a cylinder or along a grid row; a hole's whole
  rim) or its **ring** (Alt+R: the parallel edges across a strip of quads). In Volume mode, drag a box in two
  views to build a 3D volume. As in the original, a tool given an empty selection works on everything. The status
  bar counts points and polygons by type, and selections survive undo.
- **Tools**: each tool has typed parameters, which feed both the numeric panel and dragging in a view, so the two
  stay in step. The preview is live while you drag; Enter keeps the result as one undo step, and Esc cancels. The
  action centre is the selection, the mouse or the origin, and grid snapping is available. Every key can be
  remapped.
- **The classic tabs**:
  - **Objects**: Box, Ball (globe or tessellated), Disc, Cone, Points, Make Polygon, Text (font outlines, with
    the letters' holes cut in), and curves: Pen (click a curve's points into a view) and Make Curve (through the
    selected points in order), each open or closed and straight or smooth through its points.
  - **Modify**: Move, Rotate, Size, Stretch, Shear, Bend, Twist, Taper, Magnet (its pull fading Smooth, Linear,
    Sharp or Dome), Drag, Jitter, Smooth, Smooth Curve (rounds curves through their points, or lays them out in
    even pieces), Center, Quantize and Shrinkwrap.
  - **Multiply**: Extrude, Lathe, Mirror, Clone, Instance and Freeze Instances, Array (rectangular and radial), Path Extrude, Rail Extrude (along a
    background rail of lines, straight from point to point or smoothed into a curve), Loft (a skin across two or more
    curves in the order they stack: a sheet from open ones, a tube such as a vase or a hull from closed
    cross-sections, straight or smooth through them), Bevel, Smooth Shift, Inset, Chamfer and Bridge.
  - **Polygon**: Flip, Triple, Merge Points, Weld, Spin Edge, Dissolve Edges, Align, Unify, Remove Degenerate, Select Problems, Subdivide (faceted or
    smooth), Metaform, Surface, Make UVs, Merge Polygons, Split, Loop Cut, Knife, Reduce Polygons, Remesh, Quad Remesh, Unwrap UVs, SubPatch, Set Crease, Fill Hole, Spline Patch (a grid of quads across a closed loop of lines in 3
    or 4 sides, cornered where it turns most or at the points chosen, meeting every side exactly) and Remove; and
    Select Loop and Select Ring.
  - **Sculpt**: Draw, Inflate, Smooth, Pinch, Flatten, Crease and Grab brushes.
  - **Maps**: Paint Colors and Set Color for colour maps, and weight maps for bones (Paint Weights, Set Weight, Smooth Weights, Normalize Weights, Mirror Weights and
    Weights from Skelegons), with Show Map and Next Map.
  - **Tools**:
    - Boolean against the background layers: Union, Subtract, Intersect and Add.
    - Drill with the background's outline: Core, Tunnel, Stencil and Slice.
    - Cut, copy and paste between layers, and swapping the foreground and background.
    - Measure, with Keep Ruler and Clear Rulers, and Photo Match.
- **Symmetry** (View › Symmetry, Alt+Y to step through Off, X, Y and Z, or Symmetry in the Display tab): model one
  side and the other follows. While it's on, the selection a tool works on takes in each selected point's and
  polygon's mirror partner, the point at the mirrored place across X = 0 (or Y = 0, or Z = 0), so Extrude, Bevel,
  Smooth Shift and the rest work on both sides. Tools that move points (Move, Rotate, Size, Stretch, Shear, Twist,
  Taper, Bend, Magnet, Drag, Jitter, Center, Quantize) move the partner to the mirror of where its point went, so the
  sides stay matched, and points on the mirror plane stay on it. Clicking, boxing or lassoing in a view picks the
  partners too. Agents use `set_symmetry`, and macros `symmetry("x")`.
- **Sculpting** (the Sculpt tab): brushes you drag over the surface. Draw builds it up along the surface's normal
  (Invert digs in), Inflate swells it along each point's own, Smooth softens, Pinch draws points toward the stroke to
  sharpen edges, Flatten presses the surface onto its plane, Crease cuts a groove (or raises a ridge), and Grab pulls
  what's under it along with the mouse (a nose, an ear). Each has a radius, strength, falloff and pen pressure, works
  on the selection (or everything), lands each dab on the surface as it is now, and is one undo step a stroke. With
  symmetry on, both sides are sculpted. With MetaNURBS on, the brushes move the cage. Agents use `sculpt`.
- **Normal maps and Bake Maps** (Maps tab): a surface's Normal channel takes a tangent-space normal map through a UV
  map, which the ray tracer bends the shading by (glTF writes and reads it). Bake Maps bakes into a PNG through the
  current UV map: Normal (the detailed mesh in the background layers onto the foreground's low one, found along its
  normals; or its own smoothing), Ambient Occlusion, Curvature or Color (the surface's colour, procedurals and UV
  images), with a size, padding, and Hook up to lay the picture on the surface. Model high, copy and Reduce Polygons
  for the low version, Make UVs, bake, and export .glb: a game asset with its normal and occlusion maps. Agents use
  `bake_maps`.
- **Vertex colours**: colour maps (RGB per point) painted with Paint Colors or filled with Set Color, shown in the
  shaded views by Show Map. A surface's **vertex colour map** (in the Surface editor, or `set_surface`
  `vertex_color_map`) multiplies its colour in renders, by its intensity, and goes out to glTF (COLOR_0) and OBJ.
- **Weight maps** (the Maps tab): named per-point weights from 0 to 1, as LightWave 6's, which tell each bone in
  Layout which points it moves. **Weights from Skelegons** makes an automatic rig: one map per skelegon, named as the
  bone it becomes, each point shared among them by distance and normalised. **Paint Weights** is a brush: drag over
  the model to Add, Subtract, Set or Smooth, with a radius, strength, falloff and pen pressure; with symmetry on, the
  mirrored dab paints the map of the opposite name ("Left Arm" and "Right Arm", "Arm.L" and "Arm.R"). Set Weight
  gives the selection a value, Smooth Weights softens edges between bones' areas, Normalize Weights makes the maps
  add to 1, and Mirror Weights copies one side to the other. View › Show Map (Alt+W) colours the shaded views by the
  current map, blue at 0 through green to red at 1. Weight maps are saved in .lwo files (as LWO2's WGHT VMAPs, which
  LWO2 files also bring in) and colour maps (RGB and RGBA) alike.
- **History** (View › History, Ctrl+H): the undo steps by name, newest at the top, with what can be redone above the
  current state; click a step to go back (or forward) to just after it. Agents use `get_history`, and `undo` and
  `redo` take `steps`.
- **Linked copies** (Multiply › Instance): copies of the current layer's mesh, stepped as Clone steps them (offset,
  rotation, scale about a centre), placed in another layer as instances. They're drawn, rendered (in Layout too) and
  checked for size as real geometry and follow every change to the layer they copy, but stay one mesh and the places:
  rows of windows, bolts, fence posts. .lwo files keep them (in a chunk LightWave skips); every other format and 3D
  printing get them as real copies. Freeze Instances makes them real.
- **Photo Match** (Tools tab): match a photo's camera to the model, then model from photos. Open a photo; for six or
  more of the model's points (corners of a box built to the subject's proportions), select the point and click where
  it shows; Solve finds the camera (position, field of view, and how far each mark misses), drawing the marks in gold
  and where the camera puts them in blue. With two matched photos from different sides, Add Point takes a click on the
  same feature in each and adds the point there. Agents use `match_photo` and `point_from_photos`.
- **Reduce Polygons** (Polygon tab): fewer triangles with the shape kept as closely as it can be, by quadric error
  (to a share, or a number of triangles). Open borders, edges between surfaces and UV seams stay put, no face turns
  over, and UVs and weight and colour maps carry over. For game assets, heavy scans and imports.
- **Remesh** (Polygon tab): rebuilds a closed solid as an even skin of quads a voxel size across (surface nets), smoothed
  and pulled back onto the original: a clean base for sculpting, or a repair for messy Boolean results.
- **Quad Remesh** (Polygon tab): rebuilds the selection (or everything) as quads that follow the shape: along sharp
  edges, open edges and the directions the surface curves most, at an edge length you choose. Even triangles are
  laid over the surface, a cross field is combed along its creases and curvature, a square lattice is laid along it
  and the points merged onto its points, the triangles are paired into quads along the field and split once into
  all quads, which are drawn along the field again. On a tilted cylinder nearly all the side edges run up it or round
  it, with few irregular points; a sphere or a torus gets a few more where the lattice can't close up. Closed stays closed, sharp edges and the selection's border stay put, and faces keep their
  surfaces. A good start for SubPatch modeling, sculpting or rigging.
- **Shrinkwrap** (Modify tab): moves the selected points onto the background layers' surface, to the nearest place or
  along their normals (either way), an offset out from it and a share of the way, keeping symmetric partners
  mirrored. Draw a light cage over a sculpt in the background and wrap it on (retopology by hand), or fit armour over a
  body.
- **Clean-up** (Polygon tab): **Spin Edge** turns each selected edge two faces share one step round them (two triangles
  swap their diagonal, two quads turn their shared edge), keeping their point counts, surfaces, winding and UVs.
  **Dissolve Edges** removes selected edges, joining their faces, and the points left in a straight line that nothing
  else uses. **Weld** merges points within a distance as Merge Points does, but with symmetry on it first puts the
  points that near the mirror plane onto it, so a model built in halves joins cleanly down its middle.
- **Measure** (Tools tab): drag a ruler between two places in a view; its ends snap to points nearby, and it's labelled
  with its length and X, Y and Z parts. Keep Ruler leaves it drawn; Clear Rulers takes them away. Mesh Info (W) has a
  Measure section for the selection: the distance between two chosen points, the angle at the middle of three (in the
  order picked), the area (and one polygon's perimeter) of the chosen polygons, and the size of what's active. Agents
  use `measure`.
- **Edge and face tools** of the modern kind, each leaving a closed mesh closed (the tests run the mesh check after
  every one), with UVs interpolated onto the new points and each run one undo step:
  - **Loop Cut** (Polygon tab, Ctrl+Shift+R): from a selected edge, new edge loops across the strip of quads its ring
    crosses (all the way round a box or a cylinder), splitting every quad. Position (0 to 1) places a single cut, and
    dragging slides it; Count spreads several evenly. Triangles and n-gons at the ends of an open strip take the new
    points into their edges. The new loops are left selected.
  - **Knife** (Polygon tab, K): drag a line across a view and the faces under it are cut along it, straight through
    the model along the view's depth, between the line's ends (Shift keeps the line to an axis). Each crossed edge
    gets a new point, which the faces on both sides of it take, and each face crossed from side to side splits in
    two. With symmetry on, the mirrored line cuts too. It runs from scripts with Start, End and Axis.
  - **Inset** (Multiply tab, I): shrinks the selected faces by Thickness, leaving a border band of quads, and moves them
    Depth along their normals. Individual does each face on its own; Group treats each connected region as one, with
    the band only round its outline: with a Depth, that's a **group bevel**, where the classic Bevel works face by face.
  - **Chamfer** (Multiply tab, Ctrl+B): an edge bevel. Each selected edge (every edge, with nothing selected) becomes a
    strip Width across, flat or rounded along a circular arc in Segments; neighbouring chamfered edges share their
    strips' ends, and a corner where three meet (a box's) is closed with one polygon.
  - **Bridge** (Multiply tab, Ctrl+Shift+B): joins two loops (or chains) of selected edges, two selected faces (removed,
    their outlines joined), or with nothing selected the foreground's two holes, with a band of quads Segments deep.
    Points are paired the way that twists least and the band winds to match its neighbours. Both sides must have the
    same number of points; if not, it says so (and suggests Loop Cut or Subdivide) rather than guess.
  - **Fill Hole** (Polygon tab, Ctrl+Shift+F): closes the holes the selection touches (every hole with nothing
    selected) with one polygon each, triangles, or a ladder of quads, wound against the faces round it. It finds the
    holes with the mesh check's own boundary edges, and Mesh Info's hole row has a Fill Hole button.
- **Mesh Info** (W, View › Mesh Info, or the Display tab): a panel beside the numeric panel that checks the foreground
  layers as you work and says whether the object is a clean solid, ready for 3D printing, booleans and rendering.
  - The verdict: "Closed and printable (1 shell)", or what's wrong ("Open: 1 hole along 32 edges; inconsistent winding:
    4 edges between neighbours facing opposite ways").
  - The numbers: points and polygons by type, the size (in the grid's units, millimetres for small parts, with metres
    beside), the bounds, the surface area, how many separate shells; and for a closed mesh the enclosed volume and its
    centre of mass (even density). The volume is the sum of signed tetrahedra over each face's triangles, positive for
    LightWave's clockwise faces seen from outside.
  - The problems: boundary edges (used by one polygon: the rims of holes, counted as loops), non-manifold edges (used
    by three or more), neighbours wound against each other, closed shells inside out (an inward shell inside another is
    a cavity, a hollow, and is left alone), degenerate polygons (no area, or a point twice), non-planar polygons,
    duplicate and unused points, and 1- and 2-point polygons.
  - Each kind of problem has a **Select** button (the Select Problems tool: edges, polygons or points, in their own
    mode, one undo step so Ctrl+Z puts the selection back) and, where a tool already fixes it safely, a button for it:
    Fill Hole for holes, Align for flipped faces (it makes each piece's winding agree and turns closed pieces outward),
    Merge Points for duplicates, and Remove Degenerate for faces with no area and unused points.
- **Backdrops** (D, View › Backdrop…, or the Display tab), as classic Modeler's Display Options › Backdrop: a reference
  image (a blueprint, a sketch, a photo) behind each flat view, to model over.
  - Each of Top, Front and Side has its own: an image file (PNG, JPEG, BMP and more), its centre in metres on the view's
    two axes (Top X and Z, Front X and Y, Side Z and Y), its width in metres with its height from the image's shape (or
    one of your own, to stretch it), brightness, contrast, opacity, invert, and Show. The panel changes the views as you
    type.
  - It lies in world space on the view's plane, so it pans and zooms with the view and a car's or a rocket's side, front
    and top drawings line up with each other and with the model. Fit All takes it in.
  - It's drawn under the grid and the wireframe, laid over the grey at its opacity (a half unless changed), so the
    wireframe stays readable; both renderers draw it the same. An image that can't be found shows as the magenta
    checker, and the status bar says which.
  - **Fit to Object** centres and sizes it round the foreground layers; **Size from Pixels** makes it as wide as its
    pixels at a size each (5 mm unless changed).
  - Where it's kept: like LightWave 5, which kept backdrops in Modeler's settings rather than the object, it isn't saved
    in the object file (an LWOB stays byte for byte what LightWave writes) and isn't part of the undo history. It stays
    when you start a new object (a new model over the same blueprints), is remembered for each object file in
    `backdrops.json` beside `preferences.json` (images relative to the object's folder, so they move with it) and comes
    back when that object is opened; **Save Setup…** and **Load Setup…** keep a whole setup in a `.json` file of its
    own (images relative to it), to share or reuse.
  - Macros set them with `backdrop()` and AI agents with `set_backdrop`; agents see them in `render_view`.
- **MetaNURBS**: Tab shows the foreground as the smooth (Catmull–Clark) surface of its cage, with the cage drawn in
  blue. Metaform bakes the smoothing into the mesh.
- **SubPatch surfaces** (LightWave 6's way): the SubPatch tool (Polygon tab) makes the foreground layers cages that are
  always shown, rendered in Layout and exported as their smooth surface, while you edit the few cage polygons.
  - **Set Crease** gives the selected edges a sharpness: 0 smooth, 1 a hard crease, and in between a semi-sharp edge
    that stays sharp a few rounds and then rounds off (DeRose's rules). Creases are kept on points, in the SubPatch
    Crease weight map, so an edge is as sharp as the lesser of its ends and they follow every edit.
  - **Freeze SubPatch** bakes the surface into polygons at a level. .lwo files keep SubPatch layers (an AVSP chunk
    LightWave skips); OBJ, glTF, STL, 3MF and 3D printing get the surface frozen at two rounds.
  - In Layout, a SubPatch object shows at its display level and renders at its render level (2 and 3 by default),
    after its bones, morphs and displacements have moved the cage, as LightWave 6 does.
- **Surfaces**: named polygon groups with colour, diffuse, specular, glossiness, luminosity, transparency,
  reflection, smoothing and smoothing angle. They are edited live in the surface editor, and smooth surfaces are
  smooth-shaded in the views.
- **Surface nodes** (the surface editor's Nodes…): a node graph for a surface, drawn as boxes and wires. Drag from an
  output to an input to link them, from a linked input to unlink it, and a node by its title to move it. The nodes
  are a colour, a value, any of LightWave's procedural textures, fractal noise, a gradient ramp, Mix (mix, add,
  multiply, subtract, screen, difference, lighten, darken), Math (add to smooth step), Position, Incidence (facing
  the eye), Slope, Split and Combine. What's linked into the Surface node takes the place of the surface's own
  colour, diffuse, specular, luminosity, reflection or transparency, and a Bump input tilts its shading by a height.
  A ball beside the graph shows it as you wire it. Renders draw it (the views show the surface's own settings); the
  object file keeps it as a sub-chunk of the surface LightWave skips. Agents use `set_surface_nodes`.

![The node editor: a Noise node wired into a Gradient's value, the Gradient's colour into the Surface node, and a preview ball mottled cream and brown beside the chosen node's ramp](Images/AVAModeler-node-editor.png)
- **Textures**, the LightWave 5 way: a "T" button beside a surface's colour, diffuse, specular, luminosity,
  transparency, reflection or bump opens its texture panel, where each layer's **Texture type** is an image map (by
  projection) or one of LightWave 5's procedurals. Layers of both kinds stack.
  - An image layer has an image (PNG, JPEG, BMP and more), a projection (planar, cylindrical, spherical, cubic, or UV
    through a named UV map), an axis, a centre and size (with Automatic Sizing to fit the surface), tiling across and
    up (reset, repeat, mirror, edge), wrap amounts for cylindrical and spherical, and opacity and blending (normal,
    additive, multiply).
  - **Procedural textures** are patterns worked out in 3D from where each point is, so they need no image and no UV
    map: Checkerboard, Grid, Dots, Fractal Noise, Marble, Wood, Ripples, Underwater, Crumple, Turbulence, Value and
    Bump Array. Each has LightWave's settings (Frequencies, Contrast, Small Power, Turbulence, Vein Spacing and
    Sharpness, Ring Spacing and Sharpness, Line Thickness, Dot Diameter, Fuzziness, Wave Sources, Wavelength, Wave
    Speed, Band Sharpness, Bump Radius and Spacing), a texture colour (on the colour channel) or texture value (on the
    others) laid over the surface by the pattern's amount, a texture centre, size (one pattern unit: a check's width),
    axis and falloff (fading away from the centre), opacity, blending, Negative and world coordinates. On the bump
    channel the amount is a height: a fractal-noise bump roughens a rock, ripples ruffle water.
  - The noise under them is Ken Perlin's improved noise with his fixed permutation table, so the same object renders
    the same every time, on every machine.
  - The perspective view shows colour textures, images and procedurals, in both renderers (procedurals are worked
    out at every pixel, on the GPU too); Layout's view shows them too, and the ray tracer uses every channel, bump
    included.
  - An image that can't be found or read shows as a magenta checker, and the status bar says which.
- **UV maps**: named per-point UVs, with per-polygon-corner UVs where a seam needs them (as LWO2's VMAP and VMAD).
  - **Make UVs** (Polygon tab) lays out the selection by a planar, cylindrical, spherical, cubic or atlas projection,
    into a new or existing map, cutting seams where a wrap needs them and leaving the neighbours' UVs as they were.
  - **Unwrap UVs** (Polygon tab) flattens the selection along seams: select the edges to cut in Edges mode (open
    edges, edges between surfaces and edges sharper than Seam angle are cut too), and each chart is laid flat keeping
    its angles (least-squares conformal maps) at its true size, then the charts are packed into the square a margin
    apart. A piece that can't lie flat (a closed ball, a ring) is split across its longest side until it can, and
    faces come out wound as the views see them, so paint in the UV view lands unmirrored.
  - **The UV view**: U (or View › UV View) turns the view under the mouse into the current UV map, laid out over its
    texture. Points and polygons are picked there as anywhere, and Move, Rotate, Size and the other tools that move
    points move UVs (one undo step each). View › Next UV Map chooses another map.
  - UVs follow every edit: undo and redo, cut and paste, merging points, and mirror, clone, array, extrude, lathe,
    bevel, smooth shift, subdivide, metaform, triple, split, merge polygons, loop cut, inset, chamfer, bridge and fill
    hole carry or interpolate them. Booleans and drills give each cut face the UVs its source face had at the same
    place.
- **Files**:
  - LightWave objects: LWOB (and the LWLO layered form) read and written; an unchanged object writes back
    byte for byte. Surfaces' textures (CTEX, DTEX, STEX, RTEX, TTEX, LTEX, BTEX and their TFLG, TSIZ, TCTR, TIMG,
    TWRP, TFP0/1, TOPC, TAMP… sub-chunks) are read and written, keeping any sub-chunk this doesn't model; so are
    procedural textures ("Fractal Noise", "Marble"… with TCLR, TVAL, TFAL, TFP0 to TFP3 and TIP0), so the procedurals
    in LightWave 5 objects now draw. UV maps go in LWO2-style VMAP and VMAD chunks, which LightWave 5 skips.
  - LWO2 (LightWave 6 and later) is read only, with its UV maps (VMAP and VMAD), image-map textures (BLOK and CLIP)
    and procedural texture blocks (PROC) of the kinds above, with their colour or value, centre, size, falloff and axis.
  - VideoScape GEO is read and written.
  - Wavefront OBJ is read and written, with its .mtl: texture coordinates (`vt`, faces as `v/vt`) and `map_Kd`,
    `map_Ks`, `map_Ke` and `bump` maps, and vertex colours as `v x y z r g b` (read into the colour map "Color",
    written from the current colour map).
  - glTF 2.0 (File › Export glTF…) for game engines, three.js, Blender and the web, as `.glb` (one binary file, images
    inside) or `.gltf` (JSON, its data inside it as base64; agents and the code can also put it in a `.bin` beside it).
    - Written: each layer with faces as a node and mesh, one primitive per surface, triangulated; normals that follow
      each surface's smoothing and smoothing angle (smooth surfaces share normals, flat ones split at every edge);
      a PBR material per surface (colour × diffuse as the base colour in linear light, glossiness as roughness, no
      metal, luminosity as emission, transparency as alpha with blending, double-sided); and the surface's first colour
      image, embedded, with TEXCOORD_0 from the UV map it uses. A planar, cylindrical, spherical or cubic colour map
      is worked out at each corner and written as UVs too, so it looks the same elsewhere. Tiling becomes the
      sampler's wrap mode. A surface with colour procedurals and no image has them baked into a PNG: through its UV
      map (512 × 512) when every face has UVs there, or else as a box map (an atlas of six 256-pixel cells, one per
      side of the surface's bounds). A surface with a vertex colour map writes it as COLOR_0.
    - Read: the default scene's nodes with their transforms, each node with a mesh becoming a layer (past the usual
      ten if need be), triangles, strips and fans, points at the same place merged; materials' base colour, alpha,
      emission, roughness and double-sidedness; TEXCOORD_0 as the UV map "UV"; and the base colour texture, from a
      file beside it or from inside the file. A surface is smooth where the file's normals bend across its faces.
    - The space: glTF is right-handed with +Y up, so Z is negated and every triangle's winding reversed, both ways; a
      model faces the same way in both (a test checks a known triangle).
  - STL (File › Export STL…, binary, or ASCII) for 3D printing, and read back (binary or ASCII, told apart by size,
    with duplicate points merged into a joined mesh). Every face becomes triangles with facet normals. STL is Z up, as
    slicers expect, so LightWave's axes go X → X, Y (up) → Z, Z (away) → Y: the model stands on the bed the way it
    stands on the ground in the Modeler, its front toward you, and the winding is reversed to keep faces outward. STL
    has no units, but slicers read it as millimetres, so metres are written × 1000 (a 2 cm cube prints 20 mm wide)
    and read back ÷ 1000.
  - 3MF (File › Export 3MF…), the format slicers now prefer, and read back: a zip of XML in millimetres, Z up as STL
    is, each layer an object with its name and each surface a base material with its colour. Read from elsewhere, any
    unit is understood, objects made of components are placed, and the build's transforms applied.
  - 3D printing straight to G-code (File › 3D Print…, or 3D Print… in the Objects tab), with no slicer needed:
    - The printer (bed size, build height, nozzle, filament, start and end G-code with placeholders such as
      `{bed_temp}`) and the material (temperatures, retraction, fan, density) come from presets or your own, saved
      beside them. Everything is kept in the preferences. The materials are PLA, PETG, ABS, TPU, PLA+, silk PLA, wood-fill PLA, ASA, nylon,
      polycarbonate and carbon-fibre PETG, each with its temperatures, fan and density and a note where it needs
      more (an enclosure, a dry spool, a hardened nozzle). Besides four
      generic sizes, 47 printers on the market each come with their build volume, filament, extruder (a Bowden
      printer pulls the filament back further than a direct drive), origin (deltas and Sailfish machines have it in
      the middle of the bed, and deltas a round bed) and start and end G-code for their firmware (Marlin, Prusa's,
      Klipper, Sailfish), with a note where the firmware wants more:
      - Prusa: i3 MK3S+, MK4S, MINI+, XL (one head) and CORE One.
      - Creality: Ender 3 / 3 Pro / 3 V2, Ender 3 V3 SE, Ender 3 S1 / S1 Pro, Ender 5 Plus, CR-10, CR-10 S5, K1 and K1 Max.
      - Bambu Lab: X1 Carbon, P1S / P1P, A1 and A1 mini (their sizes: they want Bambu Studio's own start G-code).
      - Anycubic: i3 Mega, Vyper, Kobra 2 and Kobra 2 Max; Elegoo: Neptune 3 Pro, Neptune 4 Pro and Neptune 4 Max.
      - Flashforge: Creator Pro (Sailfish firmware: the window saves .x3g for it), Adventurer 3 and Adventurer 5M.
      - Ultimaker: 2+, S3 and S5 (2.85 mm filament); LulzBot: TAZ 6 and Mini 2 (2.85 mm).
      - Voron: 2.4 (250, 300 and 350) and Trident (300); Sovol: SV06, SV07 and SV08; Artillery: Genius Pro and
        Sidewinder X2; QIDI: X-Plus 3 and Q1 Pro; Raise3D Pro2 (one head); Snapmaker 2.0 A350.
      - Deltas: Anycubic Kossel Linear Plus, FLSUN Q5 and FLSUN V400.
      The sizes are the makers' published figures: check your printer's manual, and save a copy as your own printer
      to change it. The printers' names say which machine a profile is for; AVA Modeler isn't made or endorsed by any
      of their makers.
    - The foreground layers go on the bed as STL export puts them (Y up becomes Z up, 1 m is 1000 mm, times the
      scale), centred or with the origin at the bed's centre, dropped onto it. You're told if it doesn't fit, if the
      mesh check doesn't call it printable, and if holes in the mesh left outlines open. It can go down as modelled,
      on its largest flat face, or on the face you've selected; be turned about the bed's up axis; and be printed as
      several copies in rows with a gap between.
    - Each layer is cut halfway up its height, then printed as walls (inner first, the outer one last, seams at the
      back or nearest), solid top and bottom layers where a surface is near, sparse infill (lines, a grid or a gyroid, on one
      grid for the whole print), optional supports under overhangs (with a gap round them and a layer of air under
      what they hold, topped by dense interface layers laid crossways so the part sits flat and comes away cleanly,
      standing on the bed and the object or on the bed only), and a skirt or a brim on the first layer. Shells that overlap print as one solid.
    - Gap fill puts narrower lines where the walls leave a strip with no room for another loop, and along fins too
      thin for any wall. Solid areas over air are bridged: straight lines across at the angle (tried every 15°) that
      lands most of them on what's below at both ends, slower and with the fan full. A layer quicker than the
      material's shortest layer time is slowed to take it (no slower than its slowest speed), so small parts cool.
      Travel stays inside the object where it can (combing: round holes and notches along the inside of the walls),
      so it needn't retract or cross a wall.
    - Send to printer uploads the G-code to OctoPrint or to Moonraker (Klipper's, behind Mainsail and Fluidd) on your
      network, and starts it printing if you ask. Only the address you give is contacted; the API key is kept in its
      own file beside the preferences, readable only by you, never in preferences.json.
    - A dual printer (the Creator Pro) prints the part on either extruder, and supports on the other in a second
      material: both are heated and waited for, the filament is pulled back before each change, and each is weighed
      by its own density. A prime tower beside the part (15 mm, to its right if there's room) takes what the idle
      nozzle drips: each extruder primes on it after every change, up to the last layer that changes, and the skirt
      goes round it too.
    - For Sailfish printers (MakerBot-style: the Flashforge Creator Pro) it also saves .x3g, the binary file their
      firmware prints from, as GPX would convert the G-code: Save .x3g…, `slice("part.x3g")` or `slice_to_gcode`.
    - Adaptive layer heights choose each layer from the slopes it crosses (0.08 to 0.28 mm by default), so a curve or
      a gentle slope steps by no more than a set amount while straight walls print in thick, quick layers; a layer
      grows by at most half on the one below, so the change doesn't show.
    - Ironing smooths top surfaces (the very top and each step's): a last slow pass of lines 0.1 mm apart crossways
      to the top layer, laying a tenth of the plastic (Fine 0.12 irons).
    - Print profiles set the way it's laid down in one go: Standard 0.20, Draft 0.28, Fine 0.12, Strong (four
      walls, 40% gyroid) or your own (Save as my profile), keeping the object's supports, brim, skirt and extruders.
    - The G-code is Marlin-style (Marlin, Klipper and RepRapFirmware read it), with relative extrusion, heating and
      homing first, retraction and an optional Z hop on long moves, the fan from its layer, and Cura-style comments
      (`;LAYER:n`, `;TYPE:WALL-OUTER`…) so G-code previewers show it. The window shows each layer's lines on the bed
      with a slider through the layers, or (3D) the print stacked up to the chosen layer, to turn, move and zoom
      with the mouse, and the print's time (each move speeding up and slowing down at the printer's
      acceleration, corners at its corner speed, as Klipper plans them), filament and weight. AI agents slice with `slice_to_gcode`.

![The 3D Print window: the print settings down the left, one layer of the spiral stairs on the bed with supports in blue under a tread, and the print's layers, time, filament and weight above](Images/AVAModeler-print.png)

![The 3D Print window's 3D view: the spiral stairs stacked up two thirds of the way, the column and the treads' outer walls in red, a tread's bridged underside in blue and the supports in pale blue under the treads still to come](Images/AVAModeler-print-3d.png)

  - Image paths are stored relative to the object file where they can be, and looked for from it (and LightWave's
    Images folders beside it), then from the working folder.
  - Recent files, auto-save, and crash recovery: if the app didn't close cleanly, it offers the auto-save back.

![Blueprints of a rocket behind the Top, Front and Side views, its body lathed over them and the fins still to do, with the Backdrop panel open on the side view](Images/AVAModeler-backdrops.png)

![Mesh Info on a ball with its top cut off and one face flipped, the hole's rim selected](Images/AVAModeler-mesh-info.png)

![A case with every edge chamfered round and a panel inset into its top, and a tube with three loops just cut round it, selected](Images/AVAModeler-edge-tools.png)

![The still life exported as a .glb, with its images inside, and opened again](Images/AVAModeler-gltf.png)

![MetaNURBS](Images/AVAModeler-metanurbs.png)

![Textures in the perspective view, and the planet's UV map in the UV view](Images/AVAModeler-textures.png)

![Procedural textures in the perspective view: a marble ball, a wooden block and a rock on a checkerboard floor, no images](Images/AVAModeler-procedurals.png)

![The texture panel with Marble chosen as the Texture type, and its settings](Images/AVAModeler-procedural-panel.png)

![The UV view with part of the map chosen to work on](Images/AVAModeler-uv.png)

### Macros and plugins

- **Macros** are Lua scripts (through MoonSharp), in the spirit of classic Modeler's ARexx macros.
  - What they can do: run any tool with any parameters, build geometry point by point, select (edges too, with
    `seledges`, and their loops and rings with `selloop()` and `selring()`), set layers, undo,
    make and choose UV maps, texture surfaces (with images, or with procedurals through `proctex()`), and load and save (in any format above, chosen by the extension:
    `save("ship.glb")`, `load("part.stl")`). Macros › Macro Reference lists every command.
  - Samples: `samples/scripts/spaceship.lua` models a classic spaceship from scratch, `logo.lua` makes bevelled
    flying-logo type, and `still-life.lua` builds a crate, a planet and a floor and textures them three ways (cubic,
    UV and planar), with the images in `samples/images` (drawn by `make_textures.py` there). `procedurals.lua` builds a
    marble ball, a wooden block and a bumpy rock on a checkerboard floor with procedural textures alone.
    `rocket-blueprints.lua` puts a rocket's side, front and top blueprints behind the views (drawn by
    `make_blueprints.py` in `samples/images`, with nothing but Python's standard library) and lathes the body over them,
    leaving the fins to you.
  - `slice(path, options)` slices the foreground for 3D printing and saves the G-code, as File › 3D Print does, from
    its settings (`printer`, `material`, `layer`, `infill`, `walls`, `supports`, `bedonly`, `brim`, `scale`,
    `rotate`, `copies`, `gap` and `layflat` change them for that call), and returns what the print takes (`layers`,
    `time`, `grams`, `size` in mm, `warnings`…): `slice("part.gcode", {scale = 2, supports = true})`.
  - `checkmesh()` checks the foreground as Mesh Info does and returns a table (`verdict`, `printable`, `volume`,
    `area`, `holes`, `boundary_edges`, `flipped_polygons` and the rest, and `report`, its lines of text), so a macro
    can test its own result: `if not checkmesh().printable then tool("Align") end`.
  ```lua
  tool("Box", { Size = {2, 1, 1}, SegmentsX = 4 })
  selmode("polygons"); selbox(-1, 0.4, -1, 1, 1, 1)
  tool("Extrude", { Offset = {0, 0.5, 0} })
  makeuvs("Wrap", "cylindrical", "y")
  texture("Default", "brick.png", { Projection = "uv", UVMap = "Wrap" })
  proctex("Default", "marble", { Color = {60, 80, 70}, Axis = "x", Size = {0.3, 0.3, 0.3}, VeinSpacing = 0.5 })
  proctex("Default", "fractal_noise", { Channel = "bump", Amplitude = 0.2, Size = {0.1, 0.1, 0.1} })
  ```
  `proctex(surface, kind, {…})` (or `texture()` with a procedural's name in place of the image) sets the channel's
  first layer of that kind; its options are Channel, Color, Value, Size, Center, Axis, Falloff, Opacity, Blend,
  Amplitude, Negative, World, NewLayer, and the kind's settings by name (`Frequencies`, `VeinSpacing`…).
  - `backdrop(view, image, {…})` puts a reference image behind `"top"`, `"front"` or `"side"`: Center (`{a, b}` in
    metres on the view's two axes), Size (its width in metres), Height, Fit (`true`: round the foreground), PixelSize
    (metres a pixel covers), Brightness, Contrast, Opacity, Invert and Visible; `nil` as the image changes the settings
    only, and it returns a note if the image can't be found. `nobackdrop(view)` takes one away (all of them with no
    view). A relative path is looked for from the macro's folder.
  ```lua
  backdrop("side", "../images/rocket-side.png", { Center = {0, 1.05}, Size = 1.2, Opacity = 0.7 })
  backdrop("top", "plan.png", { Fit = true, Invert = true })
  ```
- **Plugins** are .NET assemblies.
  - Any public `Tool` class in one becomes a tool in its tab. An `IModelerPlugin` class can also add file formats
    (loaders and savers).
  - Drop the .dll into the plugins folder (`~/.config/AVAModeler/plugins` on Linux, `%APPDATA%\AVAModeler\plugins` on
    Windows), or load one from Macros › Load Plugin.
  - `samples/StarPlugin` is a working example: a Star generator tool and a point-cloud (.xyz) format.

![The logo and the numeric panel](Images/AVAModeler-logo.png)

### AI agents

- **An MCP server**: AI agents such as Claude Code drive AVA Modeler through the Model Context Protocol, with the
  same tools and settings a person uses, each step one undo step. They model, and in Layout they stage, light,
  animate (morphs, displacements and bones from skelegons included) and ray-trace scenes, and render animations
  into MP4 and GIF movies. Saved recipes (MCP prompts) give them step-by-step plans to start from. `AVAModeler --mcp` works headless on a model and scene of its own; with Macros › Allow
  AI Agents on, an agent can also build in the open window while you watch. Agents on other computers can connect
  too, over HTTP with an access token (Edit › Preferences, or `AVAModeler --mcp --http` headless). They can work in steps that hold up
  over a long session: `batch` runs several calls as one undo step, all or nothing; `checkpoint`,
  `restore_checkpoint` and `diff` go back to, or compare with, a named moment without counting undo steps (which,
  in the open window, could take back your own edits too); and every point and polygon has an id that stays with it
  while tools renumber the mesh. They select by what geometry is, check their work with `expect`, preview a batch
  with a dry run, keep what they built as a steps file with parameters to run again, run long renders as background
  jobs with progress, read and subscribe to the object and scene as resources, and work beside you and other agents
  with locks (yours from the Macros menu), a list of who's connected and a question to you before removing most of a
  layer. See [Driving AVA Modeler from an AI agent](#driving-ava-modeler-from-an-ai-agent).

- **AI Chat inside the app** (F4, or Macros › AI Chat): a panel on the right where you ask Claude for something
  ("make a chess pawn", "put it in a scene with a spotlight and render it") and watch it build with the same tools,
  with no outside client. It can also use any model with an OpenAI-compatible API: one on this computer or your network
  (Ollama, LM Studio, vLLM, llama.cpp), so nothing need leave the machine, or OpenAI and other cloud services, or a
  company gateway. See
  [The AI Chat panel](#the-ai-chat-panel).

![A table an AI agent built through MCP, live in the open window](Images/AVAModeler-mcp.png)

### Layout

Layout (F2, or View › Layout) is the second workspace. It shares the object you're modeling live: change it in the
Modeler and Layout shows the change at once.

- **The scene**: objects, nulls, lights, cameras and bones, each with a parent and a pivot. Objects can also be
  loaded from files.
- **Animation**: a key per channel, interpolated by Kochanek–Bartels TCB splines as classic LightWave did.
  - With Auto key on, moving or turning an item in the view keys it at the current frame. An item's first key
    replaces its starting value, so its motion begins at the first frame you key. AI agents' keys follow the same rule.
  - Delete Key leaves a channel's only key, which holds its value.
  - The timeline plays, steps, and shows the chosen item's keys.
  - **The dope sheet** (D, or View › Dope Sheet, in the graph editor's place): every item as a row against the frames
    (and with Channels, each keyed channel as a row of its own), each key a diamond. Click a key to choose it,
    Shift-click to add or take one away, or drag a box round several; drag the chosen keys sideways to move them in
    time, snapped to whole frames (a key they land on is replaced). Delete removes them (a channel's last key stays),
    Ctrl+C and Ctrl+V copy them and paste them at the current frame onto the same channels, Ctrl+A chooses them all,
    the arrow keys nudge them a frame, and Scale × stretches or squeezes their timing about the earliest. Clicking the
    frame numbers moves to that frame. Each change is one undo step, and keys keep their values and TCB settings.
  - **The graph editor** shows every curve the chosen item has (position, rotation, scale, a light's intensity and
    flare intensity, a camera's zoom, an object's dissolve, morph weights and displacement amplitudes, path position).
    Click a name to show it alone, Ctrl- or Shift-click to show several; Keyed shows every keyed curve, All every curve.
    Click, Shift-click or drag a box to choose keys across the shown curves; drag them up and down, or with Ctrl (or
    Time) sideways in whole frames; the arrow keys nudge them (Shift for ten times). The key panel sets frame, value,
    tension, continuity, bias, span and Bezier slopes on every chosen key at once, and what the curves do before and
    after their keys (Reset, Constant, Repeat, Oscillate, Offset Repeat, Linear). Copy, Paste (at the current frame;
    keys copied from one curve paste onto the one curve shown, copying a curve to another channel), Delete and
    Scale × work on the chosen keys. Each change is one undo step.
  - **Key spans**: each key says how the stretch into it is drawn: TCB (Kochanek–Bartels, the default), Linear,
    Stepped (hold, then jump) or Bezier (explicit in and out slopes in value per frame; the same curve as LightWave's
    Hermite and 1D Bézier). Making a key Bezier keeps the curve's shape until its slopes are changed; chosen Bezier keys
    show their slope handles. Spans and slopes are kept in .avascene and .lws (LightWave's Hermite, 1D Bézier and
    stepped keys are read with their tangents, and written as Hermite and stepped).
  - **Motion modifiers**, in the spirit of Layout 5's motion plug-ins, applied in order after keys, path following and
    IK, so the views, the ray tracer, bones and glTF export all see them while the keys stay as they are: **Lag**
    (follow another item some frames behind, fractions allowed, its own keys an offset, with a strength and optionally
    the leader's rotation), **Jitter** (smooth Perlin noise on position and rotation at a frequency in cycles a second,
    repeatable by seed), **Cycle** (like Layout 5's Cyclist: an item's keys play once through as another item's channel
    goes from Low to High, repeating beyond) and **Oscillate** (amplitude · sin(2π(frame − start)/period + phase) ·
    e^(−damping·(frame − start)) on one channel). Kept in .avascene; LightWave scenes and motion files keep only the
    keys, with a warning.
  - **Motion capture** (.bvh, `load_bvh`): a Biovision hierarchy from Mixamo, CMU or a mocap suit, put on an
    object's bones. Each bone is matched to a joint by name (ignoring case, punctuation and a `mixamorig:` style
    prefix) or by a map, and takes the joint's turn away from the capture's rest pose on top of its own rest pose, so
    a capture made in a T-pose drives any rig resting in a T-pose, whatever its proportions. The root's moves move the
    root bone, scaled by the two skeletons' heights; keys every frame (or every few) from a start frame, timed by the
    capture's rate against the scene's, with angles kept continuous. One undo step. In the window, Layout's
    Scene › Load Motion Capture… does it for the chosen object (or the chosen bone's object).
  - **Motion files** (.mot), LightWave's Load and Save Motion: one item's nine channels. Version 1 (Layout 4/5:
    `LWMO`, `1`, `9`, the key count, then per key a line of nine values and a line of `frame linear tension continuity
    bias`, then `EndBehavior`) and version 3 (LightWave 6 on: `LWMO`, `3`, `NumChannels 9`, then per channel
    `Channel n` and a `{ Envelope … }` block with times in seconds) are read; version 3 is written by default (a save
    and a load give back the same motion), version 1 for Layout 4/5. Loading replaces an item's nine channels as one
    undo step.
- **Undo**: Ctrl+Z (Edit › Undo) takes back the last change to the scene, and Ctrl+Shift+Z or Ctrl+Y (Edit › Redo)
  does it again, up to 100 steps. The Edit menu names the step ("Undo Move Camera"). A drag in the view or the graph
  editor is one step, as are a value typed and entered, Create Key, Delete Key, adding or removing an item, Skelegons →
  Bones, parenting, the scene settings, each change in the dope sheet (a drag of keys, a paste, a scale), and each IK
  and path setting, Bake IK and Bake path. AI agents' scene changes are steps on the same history ("Agent: added a
  light"), so your Ctrl+Z takes them back too. New Scene and Load Scene clear it. The object's geometry has the
  Modeler's own undo.
- **Cameras and lights**: the light view (View › Light) looks through the chosen light, or the first, as classic Layout's
  did for aiming spots (a spot's cone wide). The camera view with its picture shape and its action- and title-safe areas, turned by the
  camera's heading, pitch and bank (a banked camera's view tilts just as its ray-traced picture does); zoom factor
  and field of view, and, off until switched on, depth of field (focal distance and LightWave's lens f-stop, with a
  Focus on button that brings a chosen item into focus) and motion blur (the shutter as a fraction of a frame).
  Distant, point, spot and area lights have colour, intensity, cone, soft edge, range and shadows; an area light is
  a rectangle of a size you give, and a point or spot light can have a radius, both casting soft shadows. Layout's
  views draw an area light's rectangle and a soft light's size.
- **Scene files**: classic LightWave .lws scenes (LightWave 4 and 5, and later versions) are read and written, and
  there is a native .avascene format (JSON) that keeps everything, meshes included. An object's particles, hair and
  soft body go in a .lws as plugin sections of LightWave 6's kind (`Plugin CustomObjHandler 1 AVA_Particles` and so
  on, their settings one line of JSON), which LightWave and other programs skip.
- **glTF export** (Scene › Export glTF…): the scene as `.glb` or `.gltf`, its objects, nulls, cameras and lights
  (KHR_lights_punctual) as nodes in their parent hierarchy, converted to glTF's right-handed +Y up space, and keyed
  position, rotation and scale as one animation, sampled at every frame of the scene's range.
- **Rendering**: an offline CPU ray tracer, multithreaded and deterministic.
  - Shading: Phong with glossiness, luminosity, smoothing within each surface's angle, reflection, and transparency
    with refraction.
  - Textures: image layers on every channel, filtered bilinearly between mipmap levels (trilinear) so distant
    textures don't shimmer, and bump maps that tilt the shading by the image's slope. Procedural layers on every
    channel too, worked out in 3D at each hit in the object's coordinates (or the world's), with procedural bumps
    tilting the normal by the pattern's slope (by finite differences): amplitude 1 tilts it 45° where the amount
    rises by 1 over one texture size.
  - Lights and backdrop: ray-traced shadows with soft-edged spots, ambient light, a gradient backdrop, and fog.
  - Antialiasing, and saving to PNG with or without alpha.
  - Render effects, each off until switched on, so a scene renders exactly as before unless you ask (a test checks
    that, pixel for pixel), and each repeatable: the same scene renders the same picture on any number of threads.
    - **Ambient occlusion** (Scene › Scene Settings): the ambient light dims where nearby surfaces hide it, so creases,
      corners and the ground under things darken. Samples, distance (metres) and strength.
    - **Global illumination** (Scene Settings): light bounces off surfaces onto others, path traced. At each hit, rays
      over the hemisphere bring back the light the surfaces they meet reflect (their direct light, ambient and glow,
      and with more bounces their own bounced light), tinted by their colour, so a red wall turns the floor beside it
      pink and a room lit through its window brightens in its corners. Bounces (1 to 4), samples a pixel at the first
      bounce (one ray each bounce after), strength, and whether rays that miss bring the backdrop's light as a sky.
      The denoiser (`render_scene`'s `denoise`) smooths the grain a few samples leave. Kept in .avascene and in .lws
      (a `MasterHandler` plugin section, `AVA_GlobalIllumination`, that other readers skip).
    - **Soft shadows**: area lights (a rectangle in the light's XY plane, shining from its front, sized in metres and
      scaled with the item, as LightWave sizes area lights), and point and spot lights with a radius. Shadow samples
      per light.
    - **Environment** (Scene Settings): a latitude-longitude picture round the scene, a Radiance `.hdr` (high dynamic
      range, read by a small reader of its own, flat or run-length encoded) or a PNG, JPEG or BMP, or the built-in
      `builtin:sky`, `builtin:studio` and `builtin:sun` (a sky lit by the sun at a heading and elevation, hazier with turbidity: `builtin:sun?heading=135&elevation=20&turbidity=3`, through dusk to night when the sun is down). It replaces the backdrop, shows in reflections and through glass, turns by a
      heading and scales by an intensity, and can light the scene as soft light from every direction, shadowed by
      what's in the way. `samples/images/studio.hdr` is a studio drawn by `make_environment.py` beside it.
    - **Depth of field** (the camera): a thin lens, as LightWave 5's was: the focal length is the zoom factor × 7.5 mm
      and the opening that over the f-stop, so small f-stops (0.1 to 0.5) blur strongly at scene scale.
    - **Motion blur** (the camera): each pixel's rays spread over the shutter, centred on the frame, so what moves
      (items, the camera, bones, morphs and displacements, lights) smears along its path; Render Animation and
      `render_animation` honour it.
    - Samples are counted per pixel. Depth of field and motion blur need a ray per lens point or moment, so they raise
      the rays a pixel to their samples (when more than the antialiasing's). Ambient occlusion, environment lighting
      and soft shadows are worked out where each ray hits, sharing their count among the pixel's rays, stratified (a
      shifted Hammersley set per pixel) so the pixel covers it evenly. The environment's lighting counts only the light
      that's hidden from a point (against a table of what each facing gets from the whole sky), so open surfaces come
      out without noise. A 320 × 240 frame of a test scene that takes 1.7 s plain (4 rays a pixel, 8 threads) takes
      2.4 s with ambient occlusion, 3.2 s with environment lighting, 2.4 s with an area light (16 samples each), 5.3 s
      with depth of field and 5.1 s with motion blur (16 rays a pixel), and 10 s with all of them.
  - **Light maps** (`bake_lighting`): an object's lighting baked through its UV map into a PNG: the ambient (with
    occlusion), the environment, every light with its shadows (soft ones sampled), and bounced light when that's on,
    times the surfaces' colours with their glow (or the light alone). It's laid on the object's surfaces at once (the
    colour through the UV map, or multiplied into it for the light alone, with luminosity 1 and diffuse 0), so the
    object keeps its lit look without the lights, in renders and in a game asset's glTF; one undo step. Baking again
    to the same file takes the old map off first, so it never lights the new one; `hook_up: false` only writes the
    PNG. The object changes in the scene, not in its file: an .avascene keeps it, and saving the object keeps it in an
    .lwo.
  - Render › Render Animation (F10) renders a run of frames, with a step, into numbered PNGs (`frame0001.png`…), in
    `<scene>_frames` beside the saved scene by default. Each frame shows as it finishes, with the time left and a
    Cancel button; you can go on working while it renders, as it renders a copy of the scene. If
    [ffmpeg](https://ffmpeg.org) is on the PATH, it also joins the frames into an MP4 (H.264) and a looping GIF.
- **Light effects**, each off until switched on, set per light:
  - **Lens flares**, as LightWave 5's: a glow with a white-hot core, an optional halo ring and a star of streaks
    (repeatable angles), in the light's colour, drawn over the finished picture. They fade behind objects (dimmed
    through transparent ones), off screen and optionally with distance; a distant light flares where the sun would be.
    The intensity is a keyable channel, `flare.intensity`.
  - **Volumetric lights**: spot cones, point-light glows and distant-light shafts in the air, marched along camera rays
    through the part of the beam in view, shadowed (volumetric shadows), jittered per pixel so few samples stay smooth,
    and dimmed by fog. Samples are the quality/speed setting.
  - **Shadow maps** as an alternative to ray-traced shadows: a size and a fuzziness (filtered, soft edges). A spot uses
    one map, a point light a cube of six, a distant light one fitted to the scene. For a soft look they're about five
    times faster than soft ray-traced shadows (a 320 × 240 test frame: 31–40 ms against 192 ms).
  - Rough costs on that frame (8 threads): plain 55 ms; with a flare 63–73 ms; a shadowed beam at 16 samples 209 ms, at
    64 samples 637 ms (177 ms unshadowed, 277 ms shadowed by a shadow map).
- **Object dissolve**: each object has a keyable dissolve (0 solid to 1 gone; the channel `dissolve`). The ray tracer
  lets that share of what's behind it show through, lightens its shadows and lowers the picture's alpha; a wholly
  dissolved object isn't rendered and casts no shadow. Layout's views draw a dissolved object with screen-door
  transparency (an 8 × 8 ordered dither), the same in the software and OpenGL views.
- **Particles** (an object's panel, Emit particles): sparks, fountains, smoke, dust or snow from the object's
  faces (by area, leaving along their normal), its points or its pivot, so many a second between two frames. Each
  leaves at a speed (with some jitter) within a spread of straight out, lives so long, falls under gravity (down the
  world's −Y; negative rises), slows with drag toward a terminal speed, and can stop on a floor; it's a small diamond
  that can grow or shrink over its life, in its colour, glowing as much as you like, and the emitter can be hidden.
  A particle stays where it was born as the emitter moves on. Each frame works every particle out from its birth (a
  hash of its number and the seed) and the closed form of its flight, so scrubbing, rendering in parallel and
  rendering from a copy all agree.
  - **Looks**: small diamonds; **blobs** that melt into one smooth surface where they meet (liquid, lava, goo);
    **puffs**, soft and seen through, lit by the scene's lights (smoke, steam, cloud); **sprites**, flat spots that
    add light (sparks, fireflies); or a copy of **another object** on each (debris, leaves, a flock), sized to the
    particle and turning at random with a spin, or pointed along its flight. The ray tracer draws puffs and sprites
    itself, in reflections and refraction too; puffs cast soft shadows, and a thick cloud is darker on its far side
    from the light. The views show them as small diamonds.
  - **Collisions**: particles can meet the scene's other objects as they move, as well as the floor, and stick
    (riding along with a moving object), bounce (keeping a share of their speed into the surface and losing some
    along it) or die there. Particles that collide are stepped through their lives on half-frame steps, the same
    every time however the frame is reached.
  - **Fluids** (Flow as a liquid): the particles push each other apart to keep about their size between them and
    drag on each other by a viscosity (water to honey), so they pour, splash, pool on the floor and fill what holds
    them (a tank, a bowl). They're worked out together, step by step from the start frame (five steps a frame at 30
    frames a second), and kept frame by frame, at most 8000 alive at once. With the Blob look they're one liquid
    surface.
- **Hair and fur** (an object's panel, Grow hair): strands so many a square metre over the object's faces (or one
  surface's), of a length (with jitter), tapering from a thickness at the root to a point, in so many joints that
  droop under their weight and lean out at random by a frizz, in their colour, combed toward a direction if you
  like. They grow from the deformed surface, so they move with bones, morphs, displacements and a soft body.
  **Comb with the mouse** in the hair settings turns dragging in a view into a brush: the hair under it is combed the
  way the mouse goes (Shift-drag or right-drag uncombs), a brush size and strength beside it, each stroke one undo
  step; Clear combing takes it all away. With **Swing as it moves**, strands lag behind the starts, stops and turns
  of the object and of the bones that move them, and settle again, like weights on springs (a stiffness in Hz and a
  damping). Both are drawn in the views, ray-traced, and kept in .avascene files; AI agents set them with
  `set_particles`, `set_hair` and `comb_hair`.
- **Scatter** (an object's `Scatter`): copies of another object spread over its faces by a seed (trees, rocks,
  flowers), sized and turned at random, upright or along the slope, on one surface, thinned by a picture; copies in
  the frame's mesh (up to 2 million faces), not instances.
- **Render passes and a denoiser**: render_animation saves depth, normal, object ID, albedo, emission, shadow and
  reflection passes beside its frames; render_scene and render_animation denoise few-ray renders, guided by the passes
  (edges, objects and textures kept sharp).
- **Light linking** (`set_item` light_link and light_objects): a light lights only some objects, or every object but
  some, in the ray tracer; its shadows, flares and beams are as without it (the views light everything).
- **A sound track** (the scene's `Audio`: a WAV file, the frame it starts at, its volume): MP4 movies made from the
  frames carry it, lined up with them (Render Animation, render_animation, make_movie); AVALightWave shows and plays it.
- **Expressions** (a motion modifier, `add_motion_modifier` kind `expression`): a channel set by a formula at every
  frame, reading the frame, time, the channel's own value and other items' channels (`[Car.position.z] / 0.3 * 57.3`
  turns a wheel as its car rolls), with the usual maths; it only reads the scene.
- **Rigid bodies** (from the engine's API; AVALightWave has the panel and the agent tools): objects fall, bounce, slide,
  tumble and stack against each other and keyed static ones, as boxes, balls or a convex fit to their points, with mass,
  bounce, friction, a start velocity and spin; the views, renders, particles and soft bodies all see the simulation.
- **Cloth and soft bodies** (an object's panel, Soft body): the object's points fall under gravity, held together by
  its edges (a stiffness) and against folding (a bend), drawn back toward its animated shape by a goal (none for
  cloth, more for something jiggly), slowed by damping, held fast where one surface's faces are (a flag's edge, a
  cape's shoulders), and kept above a floor and out of the scene's other objects as they move. It's worked out step
  by step from a start frame and kept frame by frame, so playing forward costs a frame a frame, and any frame comes
  out the same however it's reached. With **Don't pass through itself**, its points keep apart where it folds or
  falls on itself. Hair grows on the moving surface. Agents use `set_soft_body`.

![Ray-traced in Layout: a fountain of glowing sparks falling round its nozzle beside a ball covered in brown fur, on a grey floor](Images/AVAModeler-particles-hair.png)

![Ray-traced in Layout: green goo poured from the left as blobs that melt together where they land, a soft column of grey smoke rising behind, and a red cloth draped over a wooden ball on the right](Images/AVAModeler-cloth-goo-smoke.png)

![Ray-traced in Layout: blue water poured into a glass tank and lying in it as one smooth surface, beside a marble ball veined brown by a node graph, on a floor checkered by another](Images/AVAModeler-fluid-nodes.png)

- **Images and compositing**: the scene keeps a list of stills and numbered image sequences (a sequence is given by
  any one of its files, `sky0001.png`; frame f shows number f + offset, keeping the digit count, holding its first and
  last file or looping through those on disk). An image texture whose file is a sequence in the list plays it in
  renders. **Compositing** puts a background image where camera rays meet nothing (stretched to the frame), and lays a
  foreground image over the finished render by its alpha, cut out by a colour key (low to high clip colours) or an
  alpha key (its own alpha or a separate alpha image), with a foreground dissolve. Both can be sequences. Kept in
  .avascene and read and written in LightWave scenes (`BGImage`, `FGImage`, `FGAlphaImage`, `ForegroundKey`,
  `LowClipColor`, `HighClipColor`, "(sequence)").
- **Deformation**: bones bend objects, weighted by distance as classic LightWave's were, or by a weight map (a bone's
  Weight map in its settings; Weight map only, the default, uses the map alone, otherwise the map times the distance
  falloff). Skelegons in the Modeler turn into bones, each following the weight map of its name if the object has
  one. Morph targets blend by envelope, and there is wave and ripple displacement.
- **Deformers**: a stack of live deformers on an object, after its morphs, bones and displacements: Bend (a range along
  an axis curls into an arc), Twist, Taper, Shear, Squash (squash and stretch, keeping the volume) and Lattice (a box
  of control points, free-form deformation). Each works over a range along its axis from a centre, and its amount is
  a keyable channel (`deformer.1.amount`), so the dope sheet and graph editor see it: a ball squashing as it lands, a
  reed bending in the wind. They're kept in .avascene files, in .lws scenes (as a plugin section, `AVA_Deformers`,
  which LightWave and other readers skip), in undo and in copies. Agents add them with `add_deformer`.
- **Following a path** (the Path section of any item's settings but a bone's): the item travels along a smooth curve
  (a centripetal Catmull–Rom spline, which doesn't overshoot) through other items, usually nulls placed for it, in
  the item list's order, open or **closed** into a loop; move or animate a null and the path changes with it. Where
  along it the item is, from 0 at the start to 1 at the end (a loop's positions wrap round, so 2 is twice round), is
  a channel of its own, `path.position`, keyed like any other (in the panel, the graph's keys, the dope sheet, and
  agents' `set_key`), measured evenly along the curve's length; **Even speed** keys it once round from the first frame
  to the last. **Align to path** turns its heading and pitch to face along the curve (looking a **look-ahead** in
  metres ahead, or along the tangent), as LightWave's Align to Path did; **Banking** leans it into turns (degrees on
  a 1 m radius turn, less on wider ones). The view draws the path. **Bake path** turns the motion into ordinary
  position and rotation keys.
- **Inverse kinematics** (a bone's settings in the item panel), as LightWave 5 had it: give the bone at the end of a
  chain a **goal** (a null, or any item that doesn't ride on the chain) and the chain (that bone and its parent bones,
  up to one marked **Anchor**, LightWave's "unaffected by IK of descendants") turns so its tip reaches it. With
  **Full-time IK** on, it follows the goal at every frame, in the views, renders, deformation and exports; off, the
  bones play their keys, and **Key IK here** keys the chain's IK pose at the frame (move the goal, then key, as in
  LightWave 5). Each bone can **limit** its heading, pitch and bank (minimum and maximum degrees) and **lock** any of
  them (IK leaves it at its keys). **Bake IK** keys the solved rotations at every frame and turns full-time IK off. A
  goal beyond reach leaves the chain stretched straight toward it. The view draws a line from the bone's tip to its
  goal. The solver is cyclic coordinate descent in each bone's own heading, pitch and bank, starting every frame from
  the keyed pose, so it gives the same answer every time.

### AVALightWave and the hub

[AVALightWave](https://github.com/Harlock123/AVALightWave) is a standalone re-imagining of classic LightWave Layout
built on this engine, as the original package had a modeler and a separate Layout joined by a hub. AVA Modeler is on
the hub unless you turn it off (Edit › Preferences › Link with AVALightWave): a live link over a local pipe that only
your own programs can open (no network).

- **Edit in Modeler** in AVALightWave opens one of its scene's objects here (starting AVA Modeler if it isn't running).
  It won't open over unsaved work: save or discard it, and try again.
- **Saving** that object (Ctrl+S) updates it in AVALightWave's scene at once, keeping its motion; so does saving any
  object AVALightWave's scene uses.
- **File › Send to AVALightWave** puts the open object in AVALightWave's scene (a saved object by its file, an unsaved
  one as a copy in the `hub` folder beside `preferences.json`); sent again, it updates the same scene object. If
  AVALightWave isn't running it's started with the object (found beside AVA Modeler, in a folder beside it, on macOS
  as `AVALightWave.app` beside `AVAModeler.app`, on the PATH, through `AVALIGHTWAVE_PATH`, or where Preferences says;
  a path to `AVALightWave.app` means the program inside it).
- **Live sync**: while the open object is linked to an object in AVALightWave's scene (after Edit in Modeler or Send
  to AVALightWave), every change shows up there a moment after you stop editing, without saving: AVA Modeler writes a
  copy into its hub folder (one file per link, replaced whole each time) and sends `object_changed`. It waits while a
  tool is being dragged, sends one at a time, and doesn't retry while AVALightWave is away, so editing never waits for
  it. Turn it off in Edit › Preferences › Live sync with AVALightWave (on by default). Saving still sends `object_saved`.
- **Hub status**: the right of the Modeler's and Layout's status lines shows "Hub: AVALightWave connected · linked
  pawn · synced 14:02:11", "Hub: on (AVALightWave not running)" or "Hub: off", checked every few seconds and after
  every send.
- Either program works alone: when the other isn't there, nothing waits more than a moment.

![Layout](Images/AVAModeler-layout.png)

![The dope sheet with a bouncing ball's keys from frame 12 to 36 chosen (yellow), its channels shown; above, a toy car following a closed path (pink) through six nulls round the ground](Images/AVAModeler-dope-sheet.png)

![An arm reaching for a ball by inverse kinematics, seen through a camera banked 12° (the floor tilts as in its render), with the forearm bone's IK settings: the ball as its goal, full-time IK, the chain and a heading limit](Images/AVAModeler-ik.png)

![A ray-traced frame](Images/AVAModeler-render.png)

![Rendering an animation](Images/AVAModeler-animation.png)

![A ray-traced still life: a cubic-mapped, bump-mapped crate, a UV-mapped planet and a tiled floor](Images/AVAModeler-textured-render.png)

![Procedural textures ray-traced: a marble ball, a wooden block with its growth rings, a rock with a fractal-noise bump, on a checkerboard floor](Images/AVAModeler-procedural-render.png)

![The render effects: the same still life with a chrome ball, lit by the sample studio HDR and a soft area light, with ambient occlusion where things meet the floor and depth of field focused on the marble ball](Images/AVAModeler-effects-render.png)

![Motion blur: a red ball rolling fast across the floor and a blue bar spinning on the wooden block smear along their paths, while everything standing still stays sharp](Images/AVAModeler-motion-blur.png)

![Scene › Scene Settings with ambient occlusion and the environment](Images/AVAModeler-render-settings.png)

## Download and run

Ready-to-run builds for Windows, macOS and Linux, on both Intel/AMD and ARM, are on the
[Releases page](https://github.com/Harlock123/AVAModeler/releases/tag/latest). **Latest build** is rebuilt on every
push to `main`. Each download is one self-contained executable: no .NET install is needed.

| Platform | Archive |
|---|---|
| Windows | `AVAModeler-win-x64.zip`, `AVAModeler-win-x86.zip`, `AVAModeler-win-arm64.zip` |
| macOS | `AVAModeler-osx-arm64.tar.gz` (Apple silicon), `AVAModeler-osx-x64.tar.gz` (Intel) |
| Linux | `AVAModeler-linux-x64.tar.gz`, `AVAModeler-linux-arm64.tar.gz`, `AVAModeler-linux-arm.tar.gz` |

- **Windows:** unzip and run `AVAModeler.exe`.
- **macOS:** untar and open `AVAModeler.app` (drag it to Applications if you like). It opens as an app, with its icon
  in Finder and the Dock, not in a Terminal window. The builds aren't signed with a developer certificate, so the
  first time, right-click `AVAModeler.app` and choose Open (or run `xattr -dr com.apple.quarantine AVAModeler.app`).
- **Linux:** untar and run `./AVAModeler` (or `./AVAModeler spaceship.lwo`). To put it in the app launcher (Omarchy's
  included) with its icon, and offer it for object files in the file manager, run `./AVAModeler install-desktop`
  once; again if you move it, and `./AVAModeler uninstall-desktop` takes it out. It writes
  `~/.local/share/applications/avamodeler.desktop` and the icon, and needs no root.

```bash
tar -xzf AVAModeler-linux-x64.tar.gz     # or linux-arm64, linux-arm
./AVAModeler                             # or ./AVAModeler spaceship.lwo
./AVAModeler install-desktop             # once: AVA Modeler in the app launcher
```

**The icon** (AVA Modeler's own): a cube in wireframe on a floor grid, its points marked and its top polygon
selected; AVALightWave's is the same cube shaded under a spotlight. It is drawn in
`src/AVAModeler/Assets/Icon/AppIcon.svg` (and `AppIcon-small.svg`, simpler, for 16 to 24 px); `make-icons.sh` beside
them renders `AppIcon.ico` (the Windows .exe's `ApplicationIcon`, and every window's icon by `App.axaml`'s style),
`AppIcon.png` (the desktop entry's) and `AppIcon.icns` (the app bundle's). The build puts the macOS program in
`AVAModeler.app` with the icon and `packaging/macos/Info.plist`, on Linux like everything else: the SDK has already
signed the program ad hoc, which is all Apple silicon asks.

## Using it

| | Mouse | Keys |
|---|---|---|
| Select | Click; drag a box; right-drag a lasso (Shift adds, Ctrl removes) | Space cycles Points / Polygons / Volume / Edges; `/` deselect; `'` invert; `]` connected; Alt+L the edge loop, Alt+R the edge ring |
| Use a tool | Pick it from the tab (or its key), then drag in a view; Shift keeps to one axis | Enter keeps the result, Esc throws it away; N folds the numeric panel to a strip and back (View › Numeric Panel, or its » button) |
| Navigate | Wheel zooms; middle-drag or Alt-drag pans; drag the perspective view to turn it; double-click to maximize | A fit all, Shift+A fit selected, `.` and `,` zoom, 0 maximize, U the UV view |
| Layers | The layer buttons (top half foreground, bottom half background) | 1–9 foreground, Shift adds, Alt background, `\` swaps |
| Backdrops | View › Backdrop…, or the Display tab | D the Backdrop panel |
| Edit | | Ctrl+Z undo, Ctrl+Shift+Z redo, X cut, C copy, Ctrl+V paste, Delete remove; in Layout, Ctrl+Z undoes the scene, Ctrl+Shift+Z or Ctrl+Y redoes |
| Workspaces | | F1 Modeler, F2 Layout, F4 the AI Chat panel, F9 render a frame and F10 an animation (in Layout) |
| Dope sheet (Layout) | Click a key, Shift-click to add, drag a box; drag keys to move them in time; click the frame numbers to go there | D shows it (or the graph editor again); with it focused, Delete, Ctrl+C, Ctrl+V (at the current frame), Ctrl+A, and ← → to nudge a frame |
| Files | File › Send to AVALightWave (the hub) | Ctrl+N new, Ctrl+O open, Ctrl+S save, Ctrl+Q quit (File › Quit) |

The default tool keys follow the classic layout: T Move, Y Rotate, H Size, Shift+H Stretch, Shift+X Box, Shift+O
Ball, Shift+C Disc, P Make Polygon, F Flip, M Merge Points, E Extrude, L Lathe, V Mirror, B Bevel, Tab MetaNURBS, and
W Mesh Info (LightWave's Statistics key), D Backdrop (where LightWave's d opened its Display Options). The newer tools take Blender's keys where they are free: I Inset, Ctrl+B
Chamfer, Ctrl+Shift+R Loop Cut (Ctrl+R is Drill here), K Knife, and Ctrl+Shift+B Bridge and Ctrl+Shift+F Fill Hole.
Alt+Y steps through the symmetry settings, Alt+W shows the current weight or colour map, and Ctrl+H opens History.
Help › Keyboard lists them all, and Edit › Preferences changes any of them.

## The AI Chat panel

![Claude lathing a chess pawn in the chat panel, then staging it](Images/AVAModeler-chat.png)

**F4** (or Macros › AI Chat in the Modeler, AI › Chat in Layout) opens a chat with Claude on the right of the window,
beside whichever workspace is on screen. Ask for something to model or stage, and Claude builds it in the open window
while you watch, with the same tools an outside agent gets through MCP (the app runs its own MCP server in-process, so
nothing listens anywhere and Macros › Allow AI Agents needn't be on).

- **Undo this reply**: under a reply that changed the object or the scene, a button puts both back as they were
  before it, however many steps the reply took. Before a reply's first change the chat takes a checkpoint (one
  `checkpoint` call you don't see); the button restores it as one undo step in the Modeler and one in Layout, so
  Ctrl+Z brings the reply back. It takes later replies' changes with it, and your own edits since then too (the
  button's tooltip says so), and the model is told with your next message, so it doesn't build on what's gone. A
  reply that only looked, or whose calls all failed, has no button. With Keep chat history on, the checkpoints are
  kept on disk with the chat (in its folder in `chats`, the 30 newest; deleted with it), so the buttons still work
  after the chat is reopened, even after the app restarts.
- **Timeline** (the panel's Timeline button): every reply that changed something, newest first, with what it
  changed ("+6 polygons, 8 points moved; scene: Key added") and a picture of the object as it was before it.
  **Preview** draws that larger; **Go Back** goes back to before that reply, as its Undo this reply does (without
  asking again: pressing it is the go-ahead).

  ![The chat's timeline: three replies, each with what it changed and the object before it](Images/AVAModeler-chat-timeline.png)
- **Asking before a big removal**: when Claude's call would remove most of a layer (half its polygons or more, from
  20, or all of them), the chat asks you first, with **Go Ahead** and **Don't**; if you say no, nothing changes and
  Claude is told. Outside agents whose client can ask (MCP elicitation) are asked the same way.

  ![The chat asking before Claude removes every polygon in the layer](Images/AVAModeler-chat-confirm.png)
- **Your edits and other agents'**: if you, or another agent, change the object or the scene while you chat, Claude
  is told with your next message so it looks again before relying on what it saw.
- **Progress**: a long call (a render, an animation, slicing) shows how far it has got on its line.
- **What it shows**: your messages, Claude's replies as they're written, and each tool call as a compact line
  (`▸ run_tool Lathe → Lathe: 314 points, 336 polygons`); click a line to see its full input and result. Pictures
  Claude renders to check its work show as thumbnails.
- **Typing**: Enter sends, Shift+Enter starts a new line. Send becomes **Stop** while Claude works, and stops it at
  once, even while a call is waiting for you. **New Chat** starts a new conversation. The status bar says "Claude is
  working…" and what it just did.
- **History**: with **Keep chat history** ticked (in the panel's History, or Edit › Preferences), each conversation is
  saved on this computer after every request and when the app closes, and the last one opens again when the app
  starts, so you can carry on where you left off. **History** lists the saved chats, newest first, with their model,
  date and length: click one to open it (the one on show is saved first), **Export…** writes it as a Markdown file
  (the person's and the model's words, each tool call with its input, and the pictures in a folder beside it),
  **Delete** removes it, and **Clear History** removes them all. **Export This Chat…** exports the one on show
  whether or not history is kept.
  - Where: one JSON file a chat in the `chats` folder beside `preferences.json`, its pictures in a folder of its own,
    files readable only by you on Linux and macOS. No API key is ever written there (a chat keeps its provider, its
    model and a server's host and port only).
  - Pictures: each is kept once, by its contents, up to 2 MB a picture and 16 MB a chat; beyond that it's left out and
    the chat says so.
  - Off by default: a chat may hold a client's names, files or designs, so nothing is saved until you tick it. Turning
    it off stops saving; what's saved stays until you delete it or press Clear History.
  - A saved chat carries on with the same provider: its messages are sent again in that provider's own format. A chat
    saved with Claude, opened while the chat uses a local server (or the other way round), is shown read-only, with a
    New Chat button; choose its provider again in Setup… and it carries on.

![The AI Chat's history: Keep chat history ticked, and five saved chats with Claude and a local model, each with Export and Delete](Images/AVAModeler-chat-history.png)
- **Undo**: each tool call is one undo step, so Ctrl+Z takes Claude's modeling back step by step. If you have a tool
  armed or a dialog box open, Claude's calls wait (up to 20 seconds) for you to finish.
- **Models**: Claude Opus 5.5 (`claude-opus-5-5`, the default and the most capable), Claude Sonnet 5.5
  (`claude-sonnet-5-5`) and Claude Haiku 4.5 (`claude-haiku-4-5-20251001`), quicker and cheaper.
- **The key**: it needs an Anthropic API key (from [console.anthropic.com](https://console.anthropic.com)). Set the
  `ANTHROPIC_API_KEY` environment variable before starting AVA Modeler, or press **Key…** in the panel and paste one:
  it's kept in `anthropic-api-key` beside `preferences.json` (`~/.config/AVAModeler` on Linux,
  `%APPDATA%\AVAModeler` on Windows), readable only by you on Linux and macOS, and sent only to the Anthropic API.
  The environment variable wins over a saved key. The app never shows the key again in full (only `sk-ant-…1234`).
  Without a key the panel says how to set one.
- **Cost**: the requests go to your own Anthropic API account, which is billed for them. The system prompt and the
  tool definitions are marked for prompt caching, so a conversation's later requests cost much less to send. A busy
  modeling session with Opus and pictures can still use a fair number of tokens.
- **Errors**: no connection, a refused key (401), rate limits (429) and an overloaded API show as a line in the chat
  with a **Retry** button.
- **Long jobs**: one request pauses every 60 tool calls. With **Auto-continue** ticked (beside the model; on unless
  you untick it, and remembered) Claude carries on by itself, saying so in the chat, up to 600 calls in all.
- **What it uses**: the line under the input shows the chat's tokens and estimated cost as the API reports them,
  updating while a request runs ("This chat: 48.2k in (31.0k from cache) · 3.1k out · ≈ $0.21 · this turn ≈
  $0.04"). After each turn a small tag gives its requests (every tool call sends the conversation again), tokens,
  the pictures sent to the model and its estimate; hovering it lists each request. Hovering the line gives today's
  and this month's totals. **Setup…**'s Cost section has the prices (Anthropic's list prices as of October 2026,
  dollars a million tokens for input, output, cache writes and cache reads, each model's changeable, kept in
  Preferences), the totals with **Reset totals**, and **Stop a chat at about $**: past that, the chat stops between
  requests and says so, and sending another message lets it carry on for as much again. Saved chats keep their use;
  the totals are kept in `chat-usage.json` beside the preferences (counts and dollars only). An
  OpenAI-compatible server's tokens are counted when it reports them, with no price.
- **Which model**: the line under the panel's title says what it's using ("Using Claude Opus 5.5 (Anthropic API)", or
  "Using qwen3 on localhost:11434 (OpenAI-compatible, core tools)"). **Setup…** chooses the provider: Claude, or a
  model on an OpenAI-compatible server: local, on your network, or OpenAI and other cloud services (below). The choice is kept in Preferences (Edit › Preferences has it too); changing
  provider starts a new chat, since a conversation can't move between them.

### A local, network or cloud model (OpenAI-compatible)

![A local model (qwen3 on Ollama) building a table from the chat](Images/AVAModeler-chat-local.png)

The chat can also talk to any server that speaks the OpenAI Chat Completions API: [Ollama](https://ollama.com)
(its `/v1`), LM Studio, vLLM, llama.cpp's `llama-server`, on this computer or another on your network; OpenAI itself
and the cloud services with OpenAI-compatible endpoints; or a company's own gateway. The model gets the same MCP
tools and the same system prompt, and builds in the open window the same way: the same model-agnostic tools, with the
model running where the data lives. With a server on your own computer nothing leaves the machine, there's no API bill,
and it works offline.

- **Ollama**: install it, fetch a model that can call tools, and give it room for the tool definitions and system
  prompt, which need more than Ollama's default context:

  ```bash
  ollama pull qwen3                  # or qwen3:14b, llama3.1, mistral-small, qwen2.5…
  OLLAMA_CONTEXT_LENGTH=32768 ollama serve
  ```

  In the chat press **Setup…**, choose **OpenAI-compatible server**, leave the base URL at
  `http://localhost:11434/v1`, and type the model's name (`qwen3`), or press **Refresh** to list the models the server
  has and pick one.
- **LM Studio**: start its server (Developer › Start Server), load a model, and use `http://localhost:1234/v1`.
  llama.cpp's `llama-server --jinja` is at `http://localhost:8080/v1`; vLLM (started with tool calling on) at
  `http://localhost:8000/v1`.
- **Another machine on your network**: run the server there so it listens beyond itself (Ollama:
  `OLLAMA_HOST=0.0.0.0 ollama serve`; LM Studio: *Serve on Local Network*) and use its address, such as
  `http://192.168.1.20:11434/v1`. It usually needs no key.
- **OpenAI or another cloud service**: use `https://api.openai.com/v1` with a model such as `gpt-4.1`, or any service
  with an OpenAI-compatible endpoint (OpenRouter's `https://openrouter.ai/api/v1`, Groq, Together, Mistral, or
  Google's Gemini at `https://generativelanguage.googleapis.com/v1beta/openai`), and press **Key…** to enter that
  service's API key. Your account with that service is billed for what the chat uses; the chat counts the tokens but
  doesn't know its prices. Untick **Core tools only** and tick **Model sees pictures** for a large model that reads
  images.
- **A gateway**: put its base URL in and press **Key…** to enter its API key, if it asks for one. The key is kept like
  the Anthropic key, in a file of its own (`openai-compatible-api-key` beside `preferences.json`, readable only by you
  on Linux and macOS), sent only in the Authorization header to that server, and only ever shown masked. A server on
  `localhost` or your own network usually needs no key.
- **Core tools only** (on unless you untick it): small models choose much better among fewer tools, so the chat
  offers them 23 of the 133 instead of all of them: `run_tool` (any Modeler tool by name, with `list_tools` and
  `describe_tool`), `add_points` and `add_polygons`, a few selection commands, layers, undo, new and save, surfaces,
  `get_document`, `check_mesh`, `render_view`, and the main scene tools (`get_scene`, `add_object`, `add_light`,
  `set_transform`, `look_at`, `set_key`, `render_scene`). Untick it for a large model on a gateway.
- **Model sees pictures** (off unless you tick it): tick it for a vision model (qwen2.5vl, gemma3, llama3.2-vision…)
  and the pictures it renders go back to it as images, in a message after the tool's result. Otherwise the panel
  still shows you the pictures, and the model is told one was made and to check its work with `get_document` and
  `check_mesh` instead.
- **What to expect**: a small local model handles simple jobs (a box, a table, a lathed vase) but is far less
  reliable than Claude at long multi-step work: it may call a tool with wrong arguments (the error goes back to it, as
  it would to Claude), lose track of what it built, or stop early. Bigger models (14B and up) do noticeably better.
  The tool-call limit, Auto-continue, Stop, Retry and Ctrl+Z work the same way. Prompt caching is Anthropic's, so it
  isn't used here.
- **Errors**: a server that isn't running, a wrong base URL, a model that isn't downloaded (404), a model without tool
  support, or a refused key each show as one plain line with **Retry**.
- **Network**: the chat contacts only the base URL you set, for `…/chat/completions` and (when you press Refresh)
  `…/models`. Nothing else, and no telemetry.

![Claude building and animating the carbon atom from the chat, in Layout](Images/AVAModeler-chat-layout.png)

A whole job from one sentence: asked for "a stylized carbon atom: white protons, grey neutrons, and green electrons
whizzing round the nucleus", Claude models the nucleus and three orbit rings in separate layers, then stages them in
Layout: a 120-frame loop, the nucleus keyed to turn once, each ring spinning under a tilted null, a rim light and the
camera aimed with `look_at`. That's over 60 calls, so Auto-continue carries it on past the pause; then it ray-traces
a frame to check its work. (The picture is drawn by the test suite with the sample's own calls, played by a stand-in
for Claude.)

## Driving AVA Modeler from an AI agent

AVA Modeler is an [MCP](https://modelcontextprotocol.io) server, so an AI agent (Claude Code, or any MCP client) can
model with it the way a person does: it runs the same tools with the same parameters, through the same command layer
the menus and Lua macros use, and every step is one undo step. It can then put what it modeled in a Layout scene,
light it, animate it and render it. It doesn't move the mouse or click: it calls the tools. It sees its work by asking
for pictures of the views, Layout's view, or ray-traced frames.

There are three ways to reach it, all from the same program:

- **Headless**: `AVAModeler --mcp` serves MCP on stdin and stdout with no window. The agent's client starts it as a
  command; it has an object and a scene of its own and saves files in its working folder.
- **Live**: `AVAModeler --mcp --attach` connects the agent to the AVA Modeler open on your desktop. Everything it
  does happens in the open object and in Layout's scene: you watch it appear in the views, your edits and its edits
  to the object share one undo history, and Ctrl+Z undoes its steps (in Layout, its scene steps). Its scene changes go to Layout's scene whether or
  not Layout is on screen (the window isn't switched for you; F2 shows it), and Layout's item list follows them. Turn it on with **Macros › Allow AI Agents (MCP)** (or in Edit › Preferences;
  it's off until you do). The app then listens on a local pipe (a Unix domain socket on Linux and macOS, a named pipe
  on Windows) that only your own user account can open, so nothing on the network or from another account can
  connect. If the app isn't open, or agents aren't allowed, the agent's calls say so and say how to turn it on; the
  bridge reconnects by itself once the app is there. While you have a tool armed or a dialog box open, an agent's call
  waits (up to 20 seconds) for you to finish rather than change things under you. The bridge passes everything on:
  tool calls with their progress, the app's resources and subscriptions, and its questions for you (elicitation), and
  the app knows the agent by its client's name.
- **Over the network**: an agent on another computer (or any MCP client that speaks Streamable HTTP) connects with a
  URL and an access token, either to the open app or to a headless server. See
  [From another computer](#from-another-computer).

Working beside the person and other agents:

- **Locks.** Select something finished and choose **Macros › Lock Selection from AI Agents** (in Layout, choose an
  item and **AI › Lock Item from AI Agents**): no agent's call can then change it (one that tries fails, changes
  nothing and says which lock), while your own edits go on as ever. **Macros › Unlock for AI Agents** and **AI ›
  Unlock Items for AI Agents** take your locks off. Agents lock their own work with `lock`; only the one that locked
  something can unlock it, and an agent's locks go when its session ends. Locks hold by place, not by number, so
  tools renumbering the mesh don't loosen them. They're not undo steps and aren't saved with the object.
- **Several agents at once.** The in-app chat and outside agents can work on the same object: `list_agents` shows
  who's connected and what each did last, each has its own checkpoints, ids and recording, a subscription tells one
  when another changes things, and locks keep them off each other's work.
- **Confirmation.** In the open window, a call that would remove most of a layer asks you first through the agent's
  client (MCP elicitation), when it can ask; you can say no.

Options: `--root FOLDER` sets the working folder (the current folder by default), which `open`, `save`, the scene
files and texture paths start from; files stay inside it, only formats AVA Modeler knows are read and written, and a
file is never written over unless asked to. `--no-plugins` skips the plugins folder.

### Setting up Claude Code

Use the downloaded program (or a build: `dotnet build -c Release`, then `src/AVAModeler/bin/Release/net10.0/AVAModeler`).
Don't use `dotnet run` for an MCP server: it prints build messages to the same stream. On macOS the program is inside
the app bundle: `/path/to/AVAModeler.app/Contents/MacOS/AVAModeler`.

```bash
claude mcp add avamodeler -- /path/to/AVAModeler --mcp                  # headless
claude mcp add avamodeler-live -- /path/to/AVAModeler --mcp --attach    # the open app
```

Or, for everyone working in a folder, in its `.mcp.json`:

```json
{
  "mcpServers": {
    "avamodeler": { "type": "stdio", "command": "/path/to/AVAModeler", "args": ["--mcp"] },
    "avamodeler-live": { "type": "stdio", "command": "/path/to/AVAModeler", "args": ["--mcp", "--attach"] }
  }
}
```

### From another computer

The network door serves MCP's Streamable HTTP transport at `/mcp`. Anything on the network can reach a port, so it
is off until you turn it on, and every request must carry the access token in an `Authorization: Bearer <token>`
header; requests without it, or from a web page on another site (an `Origin` header naming another host), are refused.

- **The open app**: in **Edit › Preferences**, tick **Allow AI agents on other computers**. Under it are the address
  to listen on (`0.0.0.0`, every network, by default; `localhost`, or one of the computer's own addresses), the port
  (8765), the working folder for network agents (Documents if empty), and an optional HTTPS certificate and its
  private key (PEM files). **Copy Token** copies the access token and **New Token** replaces it (agents given the old
  one can no longer connect; the door reopens with the new one). The token is kept in `mcp-network-token` beside
  `preferences.json`, readable only by you on Linux and macOS, and never in the preferences themselves. Once you save,
  the window lists the addresses agents can use, and the status bar says when they connect. Network agents work in
  the open object exactly as local ones do: you watch, Ctrl+Z undoes their steps, their calls wait while you're busy,
  and locks and confirmation apply.
- **Headless**: `AVAModeler --mcp --http [ADDRESS:]PORT` serves a model of its own until Ctrl+C, every agent
  connected working on that one model. `--token TOKEN` (or the `AVAMODELER_MCP_TOKEN` environment variable) gives
  the token; without either it makes one and prints it. `--cert FILE --key FILE` serve HTTPS. `--root FOLDER` is the
  working folder, as for stdio.

```bash
AVAMODELER_MCP_TOKEN=$(openssl rand -hex 24) AVAModeler --mcp --http 0.0.0.0:8765 --root ~/models
```

On the other computer, give Claude Code the URL and the token:

```bash
claude mcp add --transport http avamodeler-net http://192.168.1.20:8765/mcp --header "Authorization: Bearer <token>"
```

Or in a `.mcp.json`:

```json
{
  "mcpServers": {
    "avamodeler-net": { "type": "http", "url": "http://192.168.1.20:8765/mcp", "headers": { "Authorization": "Bearer ${AVAMODELER_TOKEN}" } }
  }
}
```

Things to know:

- **Plain HTTP is unencrypted.** On a network you don't trust, give a certificate and key so it serves HTTPS (the
  client must trust the certificate), or put it behind a reverse proxy that does. Never open the port to the internet.
- **An agent with the token can do what a local one can**: build and change the open object and scene, and read and
  write files in its working folder (and only there). Give the token only to agents you'd let use your computer that
  way, and press New Token if it's been shared too widely.
- Your firewall must let the port in (on Windows, it may ask the first time the app listens).
- Clients that use the initialize handshake (protocol 2025-11-25 and earlier) get a session of their own, with
  everything a local agent gets: locks, checkpoints, ids, saved selections, subscriptions and questions for you.
  Clients on the 2026-07-28 revision, which has no sessions, are served each request on its own: their calls work,
  but what lives in a session (in-memory checkpoints, saved selections, locks) lasts only for that request.

### The tools an agent gets

| Tool | What it does |
|---|---|
| `list_tools`, `describe_tool` | Every modeling tool (built in and from plugins) by tab, and one tool's parameters: type, default, unit, limits, choices. Both come from the tools themselves. |
| `run_tool` | Runs a modeling tool with parameters by name, on the selection (or everything in the foreground), as one undo step; returns the point and polygon counts before and after, and the selection. |
| `add_points`, `add_polygons` | Builds geometry point by point in the current layer. |
| `set_selection_mode`, `select_points`, `select_polygons`, `select_box`, `select_all`, `select_none`, `select_invert`, `select_connected` | The selection. |
| `set_symmetry` | Models with symmetry across X, Y or Z (or off): tools act on both sides and keep them matched. |
| `select_edges`, `select_loop`, `select_ring` | Edges by their two points, then the edge loop or ring through them: what Loop Cut, Chamfer, Bridge and Fill Hole (all through `run_tool`) start from. |
| `set_subpatch`, `set_creases` | SubPatch cages on or off or frozen at a level, and creases on edges (0 smooth to 1 hard): model a rough box of quads and let it round off, with sharp panel lines where wanted. |
| `unwrap_uvs` | Unwraps faces into a UV map along seams (point pairs, or the selected edges) and sharp edges: charts flattened keeping their angles, packed into the square; says how many charts, the stretch, the coverage and any flipped faces. |
| `set_layers` | The foreground and background layers. |
| `copy_layer` | Copies a layer into an empty one, points in the same order: the start of a morph target. |
| `compare_to_reference` | The model's outline against a reference picture (from a flat view, placed by its backdrop or fitted; or a matched photo's camera): overlap, what's missing or sticks out and where, and a picture of the difference. |
| `get_history`, `match_photo`, `point_from_photos` | The undo steps by name; a photo's camera from six or more marks; a new point from two matched photos. |
| `batch` | Several tool calls in order as one step, all or nothing: one undo step on the object and one on the scene; if a step fails, the steps before it are taken back and the error names the step. Every step's arguments are checked before any runs. Not for calls that replace, write or render, step the history, or are about the session. |
| `checkpoint`, `list_checkpoints`, `restore_checkpoint`, `diff` | A named moment of the object and the scene (the 30 newest kept, this session only); putting both back exactly as one undo step each, ids and all; and what changed since, by id: points added, removed and moved, polygons added, removed and changed, layers renamed or shown differently, surfaces, the scene's items added, removed and changed, and its settings. |
| `resolve_ids` | Where points and polygons are now by id. `get_points` and `get_polygons` give ids with `with_ids`, a call that makes geometry lists the new ones, and `select_points` and `select_polygons` take `ids`. A point keeps its id while it stays where it was (or the polygons keep their points), a polygon while it joins the same points, and geometry put back exactly gets its id back. |
| `select_where`, `save_selection`, `select_saved`, `list_selections` | Selecting by what geometry is: surface, the side of a plane along an axis, facing a direction (within some degrees), area, vertex count, a weight map's values, near a place, in a box, or in a saved selection; replacing, adding to, removing from or intersecting the selection. Selections kept by name, by id, for selecting again after the mesh is renumbered. |
| `expect` | Checks in one call: watertight, printable, polygon and point counts, bounds and size, symmetric across an axis, volume, surfaces used, given polygons on a surface, selection counts. Each passes or fails with what was expected and found; with `fail` a failed check fails the call (a batch it ends is taken back). |
| `diff` (with `until`, `picture`), `render_checkpoint` | Comparing two checkpoints; drawing the change (added green, changed orange, moved yellow, removed red, the rest grey); drawing a checkpoint's object. `batch` with `dry_run` reports what its steps would change, then takes them back. |
| `get_recording`, `save_steps`, `run_steps` | The session's changes as steps; a `.avasteps.json` file of steps with named parameters (`"${height}"`, `"${height * 1.2}"`); running one again with other values, as one batch (or a dry run). |
| `lock`, `unlock`, `list_locks`, `list_agents` | Keeping geometry or scene items from agents' changes, by place; who's connected and what each did last. |
| `start_job`, `job_status`, `job_result`, `cancel_job` | Long calls in the background, with their progress (renders by row and frame, slicing and baking by stage); progress also goes to a client that sends a progress token. |
| `undo`, `redo`, `new`, `open`, `save` | The history and files: `.lwo`, `.obj`, `.geo`, `.glb`, `.gltf` and `.stl` (and plugin formats), chosen by the extension; `save` takes `ascii` for text STL and `separate_bin` for a `.gltf` with a `.bin` beside it. |
| `set_surface`, `set_texture`, `remove_textures`, `make_uvs`, `set_uv_map` | Surfaces, image textures and UV maps. |
| `set_procedural` | A LightWave 5 procedural texture on a surface's channel (checkerboard, grid, dots, fractal_noise, marble, wood, ripples, underwater, crumple, turbulence, value, bump_array) with its colour or value, size, centre, axis, falloff and settings by name: no image file or UV map needed. |
| `run_lua` | Runs a Lua macro as one undo step, returning what it printed. |
| `get_document`, `get_points`, `get_polygons` | Reads the object: layers, bounds, surfaces, UV maps, selection, history; points and polygons a page at a time. |
| `check_mesh` | Checks the object numerically, changing nothing (Mesh Info's check): a verdict, printable and watertight flags, counts, bounds and size in metres, area, and when closed the volume and centre of mass; holes, boundary and non-manifold edges, shells, flipped faces and inside-out shells, degenerate and non-planar polygons, duplicate and unused points, with example indices per layer and `how_to_fix` naming the tool for each. `run_tool "Select Problems"` selects a kind so `render_view` shows it. |
| `set_backdrop` | A reference image behind the top, front or side view (from the working folder, only read): its centre in metres on the view's axes, width (or height, or `fit` round the foreground, or `pixel_size`), brightness, contrast, opacity, invert, visible; or `clear`. Not part of the object or its undo; `get_document` lists the backdrops. |
| `render_view` | A PNG of the top, front, side or perspective view, as the app draws it (wireframe, shaded or textured), with a flat view's backdrop under the grid (framed to take it in). |
| `render` | A ray-traced PNG of the object, lit and framed. |
| `slice_to_gcode` | Slices the object for 3D printing and saves G-code (into the working folder), changing nothing in the object: a printer and material preset by name, layer height, infill, walls, supports, brim, scale, which way up (as modelled, largest face or selected face down), a turn and copies; returns the print's size in mm, layers, time, filament and grams, and warnings. |

The Layout tools:

| Tool | What it does |
|---|---|
| `get_scene`, `get_keys` | Reads the scene at a frame: the frame range and rate, the current camera, ambient light, backdrop, fog, ambient occlusion and environment; every item's kind, name, parent, position, rotation, scale, settings and animated channels; an object's world bounds; load warnings. And an item's keys, channel by channel, with their TCB settings and end behaviours. |
| `new_scene`, `open_scene`, `save_scene` | Scene files in the working folder: the native `.avascene` (meshes inside it by default) and LightWave `.lws` (objects by their files; the warnings say what it drops). |
| `export_scene` | The scene as glTF 2.0 (`.glb`, or `.gltf`): hierarchy, cameras, lights and keyed motion sampled per frame, for other programs. The scene and its file are left as they are. |
| `add_object` | The Modeler's object, live (later modeling shows in the scene), one of its layers, or an object file. |
| `add_light`, `add_camera`, `add_null`, `add_bone`, `remove_item` | Distant, point, spot and area lights with colour, intensity, cone, range and shadows (an area light's `area_size` in metres, a point or spot light's `radius` for soft shadows, and their `shadow_samples`); cameras by zoom factor or field of view; nulls; bones that bend an object. Lights and cameras can be aimed at a point as they're added. |
| `set_item` | An item's name, parent, pivot, visibility, lock and its own settings (a light's, soft shadows included; a camera's, with depth of field (`focal_distance` in metres or `focus_on` an item, `f_stop` or `aperture` in metres, `dof_samples`) and motion blur (`shutter` as a fraction of a frame, `blur_samples`); an object's shadows and SubPatch levels (`subpatch_level`, `subpatch_render_level`); a bone's rest pose, strength and activity, with Rest Here and resetting its pose). |
| `add_morph`, `set_morph`, `remove_morph` | Morph targets: a copy of a Modeler layer with the object's points in the same order (a mismatch is refused, saying why), blended by a weight channel, `morph.<name>`. |
| `add_deformer`, `set_deformer`, `remove_deformer` | Live bend, twist, taper, shear, squash and lattice deformers over a range along an axis, after the displacements; the amount a channel, `deformer.<number>.amount`. Defaults fit the object. |
| `add_displacement`, `set_displacement`, `remove_displacement` | Wave and ripple displacements: points move along an axis by a travelling sine wave, its amplitude a channel, `displacement.<number>.amplitude`. |
| `set_weights`, `get_weights`, `auto_weights` | Weight maps: give points weights (mirrored with symmetry on), read them, or make one map per skelegon automatically. |
| `sculpt` | A brush (draw, inflate, smooth, pinch, flatten, crease, grab, paint_weights, paint_colors) along a stroke of points on the surface, one undo step. |
| `measure` | Distances (between places or points, with x, y, z parts), the angle at a middle point, and the selection's area and size. |
| `bake_maps` | Normal, ambient occlusion, curvature or colour into a PNG in the working folder through a UV map, laid on the surface. |
| `load_bvh` | A motion capture (.bvh) from the working folder onto an object's bones, matched by name or map and retargeted from the capture's rest pose to the rig's; the root's moves scaled by height. Says which bones matched and which didn't. |
| `bake_lighting` | A scene object's lighting (ambient and occlusion, environment, lights and shadows, bounced light) through its UV map into a PNG light map in the working folder, with or without its colours, laid on its surfaces as one undo step (hook_up); says how bright it got, so a clipped one can be baked again lower. |
| `skelegons_to_bones` | Layout's Skelegons → Bones: a bone for each 2-point polygon on a "Skelegon…" surface, chained where one's base is on another's tip. |
| `set_ik`, `bake_ik` | Inverse kinematics: a bone's goal (its chain reaches for it), full-time IK, anchor, locked channels and heading, pitch and bank limits; and baking the chain's solved rotations into keys over a run of frames. `get_scene` shows each bone's chain, reach, `tip_to_goal` and `ik_rotation`. |
| `set_transform`, `look_at` | Position, rotation and scale at a frame, as keys or as plain values (the rule is in the tool's description); turning anything to face a point or another item. |
| `set_key`, `delete_key`, `set_end_behavior` | One key on one channel with tension, continuity, bias, the linear flag and a span (`tcb`, `linear`, `stepped` or `bezier` with `in_slope` and `out_slope` in units per frame); removing keys; what a channel does before its first key and after its last. `get_keys` shows spans and slopes. |
| `add_motion_modifier`, `set_motion_modifier`, `remove_motion_modifier` | Motion modifiers on an item: lag (behind a `leader` by `delay` frames, with `strength` and `rotation`), jitter (`position_amount`, `rotation_amount`, `frequency`, `seed`), cycle (driven by a `driver`'s `driver_channel` from `low` to `high`) or oscillate (`channel`, `amplitude`, `period`, `phase`, `damping`, `start`); `at` sets a new one's place in the list. `get_scene` lists them and where they move the item. |
| `set_lens_flare`, `set_volumetric_light`, `set_shadow_map` | A light's lens flare (glow, rings, streaks, fades, dissolve; its intensity throughout or keyed at a frame), its beam in the air (intensity, samples, distance, shadows), and its shadows: `raytrace`, `shadow_map` (size, fuzziness) or `off`. |
| `set_dissolve` | An object's dissolve, 0 to 1, at a frame by the keying rule (or `set_key` on `dissolve`). |
| `set_particles`, `set_hair`, `comb_hair`, `set_soft_body` | A particle emitter on an object (from its surface, points or pivot; rate, frames, life, speed, spread, gravity, drag, size, floor, colour, glow, hiding the emitter; its `look`, `gem`, `blob`, `puff`, `sprite` or `object` with `instance_of`, `spin` and `align_to_motion`; `collide` and `on_hit` `stick`, `bounce` or `die`; `fluid` with `viscosity`), hair grown on it (density, length, thickness, joints, droop, frizz, a surface, colour, `comb` and `comb_direction`, `dynamics` with `stiffness` and `damping`; `comb_hair` combs it by hand, near a point or everywhere, or uncombs it), or cloth or a soft body (stiffness, bend, goal, damping, gravity, floor, collide, `self_collide` with `self_distance`, thickness, the surface pinned, start frame, substeps, iterations); `off` takes any away. |
| `load_image`, `remove_image`, `set_compositing` | The scene's image list (a still or a numbered `sequence` with an `offset` and `loop`, from the working folder, only read), and compositing: a `background` and a `foreground` from the list, keyed by `color` (`key_low`, `key_high`, 0–255) or `alpha` (`foreground_alpha`), with `foreground_dissolve`. |
| `set_follow_path`, `bake_path` | Following a path: an item travels along a smooth curve through other items (nulls), open or closed, by its keyable `path.position` channel (`from_frame` and `to_frame` key an even speed), aligned to face along it with a look-ahead, and banking into turns; and baking that into position and rotation keys. `get_scene` shows `follow_path` with the path's length and where it puts the item. |
| `shift_keys`, `scale_keys` | Moving keys in time, as the dope sheet does: an item's keys (or every item's), on one channel or all, between two frames, shifted by whole frames or scaled about a pivot frame (snapped to frames, keeping their values and TCB settings). |
| `set_scene` | The frame range and rate, ambient light, the backdrop (a colour or a gradient), fog, the current camera and the current frame; global illumination (`gi`, `gi_bounces`, `gi_samples`, `gi_strength`, `gi_backdrop`), ambient occlusion (`ao`, samples, distance in metres, strength) and the environment (`environment`: a lat-long `.hdr`, `.png` or `.jpg` in the working folder, or `builtin:sky` or `builtin:studio`; intensity, heading, and `environment_lighting` with its samples). |
| `undo_scene`, `redo_scene` | Layout's undo and redo, on the history the person's Ctrl+Z uses: each scene call is one step ("Agent: …"), and the person's steps can be undone too. |
| `render_scene_view` | A quick picture as Layout's view draws it, through the camera (bank included) or from above, the front, the side or an orbit, with the lights, cameras, nulls and bones drawn; it also says where each item landed in the picture. |
| `render_scene`, `render_animation` | A ray-traced frame through a camera; or a run of frames written as numbered PNGs in the working folder, with a contact sheet back, and optionally joined into an MP4 or a looping GIF (with ffmpeg). Both honour the render effects, and are bounded in size and time (depth of field's and motion blur's samples count as rays a pixel against `render_animation`'s limit). |
| `make_movie` | Joins frames already rendered, from any number of `render_animation` calls, into an MP4 and/or a looping GIF (with ffmpeg). It renders nothing, so it has no frame limit: a long animation is rendered in parts, then joined once. |

The agent is told the conventions when it connects: metres; LightWave's left-handed space with +X right, +Y up and +Z
away from you in the Front view; faces seen from the side where their points run clockwise; layers numbered 1 to 10
as the app's buttons show them, and points and polygons counted from 0; colours as [r, g, b] from 0 to 255
everywhere, for surfaces, lights and the scene alike. Scene channels are named as `get_keys` lists them:
`position.x` to `scale.z`, `heading`, `pitch`, `bank`, a light's `intensity`, a camera's `zoom`, an object's morph
weights (`morph.Smile`: 0 is the base shape, 1 the target), deformer amounts (`deformer.1.amount`) and displacement amplitudes (`displacement.1.amplitude`,
numbered from 1). A morph target is made from a copy of the base layer (`copy_layer`) changed only by moving points, and
the object goes in the scene by its own layer, so the target's layer isn't merged into it. A skelegon is a 2-point
polygon on a surface whose name starts with "Skelegon": its first point is the bone's base, its second the tip, and
one whose base is on another's tip becomes its child. A mistake (an unknown tool, a bad value, an index that isn't there) comes back as an error
that says what was wrong, and changes nothing. Agents are also told to check their models with `check_mesh` after
booleans and hand-built faces and before saving for 3D printing, so they can see numerically that a solid is closed,
faces outward and has the volume they meant. They're told that the person may have a blueprint behind a view, which
`render_view` shows and `set_backdrop` changes, so they can model over a reference sketch. They're told about inverse kinematics (`set_ik`, a bone chain reaching for a goal, with
`tip_to_goal` to check it), path following (`set_follow_path`) and retiming keys (`shift_keys`, `scale_keys`), about
procedural textures (`set_procedural`, no image files needed) and the edge tools too: `select_edges`, `select_loop` and
`select_ring`, and Loop Cut, Chamfer, Inset (Group with a Depth for a group bevel), Bridge and Fill Hole through
`run_tool`.

A short session, as an agent might run it (the table in the picture above):

```text
add_points    {"points": [[0.03,0,0], [0.045,0.05,0], [0.03,0.2,0], [0.025,0.6,0], [0.04,0.68,0], [0.04,0.7,0]]}
add_polygons  {"polygons": [[0,1], [1,2], [2,3], [3,4], [4,5]], "surface": "Wood"}      # a leg's profile, as lines
run_tool      {"name": "Lathe", "params": {"Axis": "Y", "Center": [0,0,0], "Sides": 16}}
run_tool      {"name": "Array", "params": {"CountX": 2, "CountZ": 2, "Spacing": [1.5,1,0.8]}}
run_tool      {"name": "Move",  "params": {"Offset": [-0.75,0,-0.4]}}
run_tool      {"name": "Box",   "params": {"Center": [0,0.725,0], "Size": [1.8,0.05,1], "Surface": "Top"}}
set_surface   {"name": "Wood", "color": [125,78,42], "smoothing": true, "assign": false}
render_view   {"view": "perspective"}                                                  # look at it
save          {"path": "table.lwo"}
```

And then a scene: the table under a warm spotlight, the camera swinging half round it over 60 frames, frame 30 rendered.

```text
add_object        {"name": "Table"}                                                    # the Modeler's object, live
add_light         {"type": "spot", "name": "Warm", "position": [2,3,-2], "look_at": [0,0.4,0],
                   "color": [255,204,140], "intensity": 1.3, "cone_angle": 35}
set_item          {"item": "Light", "intensity": 0.4}                                 # the default light as a fill
set_transform     {"item": "Camera", "frame": 1, "position": [0,1.5,-4], "key": true}
look_at           {"item": "Camera", "target": "Table", "frame": 1, "key": true}
set_transform     {"item": "Camera", "frame": 30, "position": [4,2,0], "key": true}
look_at           {"item": "Camera", "target": "Table", "frame": 30, "key": true}
set_transform     {"item": "Camera", "frame": 60, "position": [0,1.5,4], "key": true}
look_at           {"item": "Camera", "target": "Table", "frame": 60, "key": true}
render_scene_view {"view": "camera", "frame": 30}                                      # quick check of the framing
render_scene      {"frame": 30, "width": 480, "samples": 4}                            # look at it
render_animation  {"step": 6, "width": 160}                                            # frames/frame0001.png… and a contact sheet
save_scene        {"path": "table.avascene"}
```

A complete example is `samples/mcp/carbon_atom.py`: a stylized carbon atom, six white protons and six grey neutrons
in a nucleus with six green electrons whizzing round it on three crossed orbits, modeled, staged, lit and animated
entirely through MCP calls. It needs only Python, as it carries the little MCP client it uses.

```bash
python3 samples/mcp/carbon_atom.py                # headless: writes carbon.lwo, carbon.avascene and carbon.png
python3 samples/mcp/carbon_atom.py --live         # in the open app, with Allow AI Agents on: watch it build
python3 samples/mcp/carbon_atom.py --movie        # also renders it as carbon.mp4 and carbon.gif (needs ffmpeg)
```

The files it writes are in `samples/mcp` too: open `carbon.avascene` in Layout and press Play, or watch
[`carbon.mp4`](samples/mcp/carbon.mp4), the 4-second animation, which loops without a jump.
`--movie` ray-traces all 120 frames with `render_animation`, in batches that each fit its limit, then joins them with
ffmpeg into the MP4 and the looping GIF below.

![The carbon atom sample: electrons whizzing round the nucleus on three crossed orbits, ray-traced](samples/mcp/carbon.gif)

`samples/knight` holds another movie made in AVA Modeler: a chess knight on a table, turning, 12 seconds at 30 frames
a second, as [`knight.mp4`](samples/knight/knight.mp4) and the looping GIF below.

![A chess knight on a wooden table, turning under a spotlight, ray-traced](samples/knight/knight.gif)

A `diff` with `picture` draws what changed since a checkpoint: added polygons green, those touching a moved point
yellow, changed ones orange, removed ones red as they were, the rest grey (here a ball added, a box moved and a face
removed):

![A diff picture: a ball added in green, a moved box in yellow, a removed face in red](Images/AVAModeler-diff.png)

### Answers, errors, resources

- **Answers** that are JSON also come as MCP structured content, so a script can read them without parsing text.
- **Errors** carry a kind in their structured content and `_meta`: `bad_parameter`, `not_found`, `busy`, `locked`,
  `expectation_failed`, `not_allowed`, `invalid_state`, `declined`, `file` or `internal`, besides the message saying
  what to do instead.
- **Resources**: `avamodeler://object` (as `get_document` gives it), `avamodeler://scene`, `avamodeler://history`,
  `avamodeler://checkpoints`, `avamodeler://locks` and `avamodeler://agents`, to read and to subscribe to; a
  subscriber is told when the person or another session changes the object or the scene.
- **Ids in files**: `save` with `keep_ids` writes the points' and polygons' ids into the .lwo, so every later
  session, the in-app chat and AVALightWave number them the same once it's opened.

### Recipes (MCP prompts)

The server also offers saved recipes as MCP prompts (in Claude Code, `/` lists them as
`/mcp__avamodeler__lathed_vase` and so on): short step-by-step plans, each step with its exact tool call, that take
arguments such as a size, a colour or a frame count. The tests follow every one, call by call, so they stay correct.

| Prompt | What it makes |
|---|---|
| `lathed_vase` | A vase: a profile drawn with `add_points` and `add_polygons`, lathed round Y. |
| `table` | A table: a lathed leg cloned to the four corners, under a box top. |
| `chess_pawn` | A chess pawn, lathed from one profile. |
| `three_point_lighting` | Key, fill and rim lights aimed at an item. |
| `turntable_render` | The object on a null turning 360° over N frames, a camera, three-point lighting, and `render_animation` with a movie. |
| `bouncing_ball` | A ball bouncing on a floor, with squash and stretch through its scale keys. |
| `carbon_atom` | The carbon atom of `samples/mcp/carbon_atom.py`. |
| `morph_smile` | A smiley badge whose mouth smiles, through a morph keyed on `morph.Smile`. |
| `wave_flag` | A flag waving on its pole, through a travelling wave displacement with a keyed amplitude. |
| `printable_part` | A block with a hole bored through it by a boolean, checked with `check_mesh` (closed, printable, the volume it should have) and `measure`, saved as STL and sliced to G-code. |
| `model_from_images` | Reference pictures as backdrops at the subject's size, a block shaped with symmetry on, and `compare_to_reference` from each view to refine it. |
| `rigged_character` | A figure with three skelegons, weight maps from them (`auto_weights`), bones that follow the maps, and a test pose. |
| `game_asset` | A detailed, sculpted ball, a reduced copy with UVs, the detail baked into a normal map (`bake_maps`), saved as .glb. |
| `rounded_box` | A box with every edge rounded by Chamfer and a panel sunk into its top by Inset, checked with `check_mesh`. |
| `marble_table` | A table with a marble top and wooden legs on a checkerboard floor with a faint fractal-noise bump, all textured with `set_procedural` (no images), and rendered. |
| `product_shot` | A glossy ball on a floor as a product shot: an environment (an HDR file or a built-in one) lighting it and seen in its reflections, ambient occlusion, a big area light's soft shadow, and depth of field focused on it with `focus_on`. |
| `car_on_loop` | A toy car driving once round an oval loop through six nulls, facing along the road (`set_follow_path` closed with Align to Path and an even speed), seen from above with its path drawn, and rendered. |
| `reaching_arm` | A two-bone arm whose hand follows a keyed, moving ball by full-time IK (the ball is the goal, the elbow's heading limited), checked with `get_scene`'s `tip_to_goal`. |

## Building and testing

```bash
dotnet build AVAModeler.slnx
dotnet run --project src/AVAModeler
dotnet test AVAModeler.slnx
```

It needs the .NET 10 SDK. 1580 tests cover every layer:

| Tests | Count | What they cover |
|---|---|---|
| Core | 86 | Math, the mesh and its edge maps, layers, selection modes, undo and grouped edits; UV maps through edits and undo, every projection's maths, image sampling and tiling, PNG and BMP reading, finding images; the noise (its table a permutation, reference values fixed for good, its range and mean), and each procedural at known points or by its statistics: the checkerboard alternating (a floor on a cube's side not speckling), grid lines at their spacing and thickness, dots' size and fuzziness, fractal noise from 0 to 1 with a mean of a half and contrast spreading it, marble's veins along the axis and wood's rings round it, ripples in circles, falloff, settings by name and their limits, and changing a layer's type; the Radiance HDR reader on hand-built files (flat pixels and their shared exponent, new-style run-length scanlines with runs and literals, the old repeat encoding, bottom-up pictures, exposure, what it refuses) and its writer; backdrops: each flat view's axes, an image's size from its shape or a height, its world corners and where world points fall in it, fitting round a box with a margin, sizing from pixels, settings refused out of range, a document keeping them unmodified and in copies, the picture inverted, contrasted and brightened (made once), a missing image's note, setup files round-tripped with relative images (and moved), and the per-object memory (relative images, forgetting, a damaged file, its capacity) in temporary folders; surface node graphs (only what is linked changes the surface, gradients, mixes and sums, textures and noise the same every time, loops and bad settings refused, the graph copied with its surface and kept as JSON) |
| Formats | 110 | LWOB byte-identical round trips (textures included, and hand-built procedural CTEX/BTEX/DTEX/STEX sub-chunk sets: their colours, values, falloff and settings read, an unknown kind kept, edits rewriting only what changed, new procedurals of every kind written and read back), LWLO layers, detail polygons, LWO2 (UV maps, seams and image blocks), GEO, OBJ (`vt` and .mtl maps), image paths, malformed files; glTF: a .glb's structure checked by hand (header, 4-byte chunk alignment, the JSON, POSITION's min and max, buffer views inside the buffer), round trips as .glb, .gltf and .gltf with a .bin (triangle counts, positions, UVs, materials and the embedded image), a known triangle facing the right way after conversion, smooth and flat normals, projected maps baked into UVs, node transforms, strips and outside files, malformed files; STL binary and ASCII round trips, Z up and winding, a binary file that starts with "solid"; LWO2 procedural blocks (known kinds read, others skipped); colour procedurals baked into glTF images, as a box map (each side's checks where they are on a box and a floor) and through a UV map; 3MF's package, millimetres, objects, colours and winding, its round trip, and a file in inches with components and transforms; a surface's node graph kept in its own LWOB sub-chunk, taken away again, a broken one naming its surface; AVA's AVID chunk: ids round-tripping in one layer and several, none written for an object without them or with ids that no longer fit, and a file without them still byte for byte; SubPatch layers kept in .lwo's AVSP chunk and frozen for the other formats |
| Geometry | 137 | Booleans and drills (exact volumes, watertight results, UVs kept), subdivision, the Multiply algorithms, triangulation; the mesh check on known shapes (a closed box's volume, area and centre, a missing face's 4-edge hole, two holes, two shells, a flipped face, an inside-out box with negative volume, a cavity, duplicate and unused points, degenerate and non-manifold polygons, a ball's volume against 4/3·π·r³, non-planar quads, dots and lines, millimetre sizes) and Remove Degenerate; the edge and face tools, each followed by the mesh check: loops across a grid, round a hole's rim and stopped by a triangle, rings round a cylinder and a box, Loop Cut round a box (one cut and three) and a cylinder and across one into its caps, Fill Hole every way on a box missing a face and as quads on an octagon, Bridge between two open boxes (at every starting rotation, without twist, and in segments), between two faces and between edge loops, refusing 4 points against 8, Inset one face (with a frustum's exact volume) and as a group or face by face, Chamfer of one box edge (the prism's volume), rounded (against a quarter circle), three edges at a corner, every edge and a loop of four; UVs on the new points checked against their positions; UV unwrapping (a flat patch with no stretch, a box into six charts, a closed ball split until it lies flat, a seam opening a tube into one strip, surfaces cut apart, faces wound as the views see them, the same every time) and Quad Remesh (a ball into even quads at the length asked, a box keeping its sharp edges and volume, a tilted cylinder's quads following it within 20° and 10° where a voxel grid can't, at the length asked and with few irregular points, a torus with no creases following its tube and ring, part of an object kept stitched, an open grid kept flat) |
| Rendering | 52 | The four views' projections; a document as the views draw it; the OpenGL camera matrix landing every point where the software one does; shading, smoothing, picking; textures, with the OpenGL renderer's textured picture checked against the software one (on a real OpenGL or OpenGL ES context where there is one); a checkerboard drawn at every pixel of a four-cornered face, value-channel and unknown procedurals leaving the view alone, and marble, fractal noise, wood, dots and a checkerboard drawn by the OpenGL shader as the software renderer draws them (its vertex data and sums, and on a real context); backdrops in the top, front and side views where their world coordinates say (each view's camera axes matching), panning and zooming with the view, not in the other views, under the grid and the wireframe, brightness, contrast, invert and opacity, a missing image's checker, and the OpenGL renderer's backdrop matching the software one (its vertex data and shader sums, and on a real context). The screen door for dissolved layers (dither coverage, faces and wire, the software and OpenGL pictures agreeing); the OpenGL comparison tests share one collection, and `OffscreenGl` makes and closes its contexts one at a time. Sizing an OpenGL view from its framebuffer (the attachment, then the viewport, then the bounds), a real framebuffer's renderbuffer and texture sizes with their bindings put back, and a square drawn at the middle of a framebuffer twice its control's size. |
| Slicing | 158 | Profiles and their checks, placeholders, the setup's JSON; placing a cube on the bed (20 mm from 2 cm, centred or as modelled, scaled, too big or overhanging said, background layers left out); slicing a cube, a tube's hole, separate and overlapping shells, a solid in a hole, a pyramid's shrinking squares, an open mesh's chains, the last layer ending at the top; Clipper2's offsets, unions, differences, clipped lines and islands; toolpaths (wall lengths, solid layers at the top and bottom only, skin and infill spacing, lines turning each layer, grid both ways, walls round holes, seams at the back, a brim touching the object, supports under a T with their gap and none under a cube, short orders); G-code played back as a printer would (heated and homed first, every line on the object, the filament matching the lines' volume, retraction put back, hops round travel, placeholders, speeds by kind, plain ASCII, a whole file); the same safety checks over cubes, a tube, a ball, a T with supports and two blocks with brims, grids, hops, seams, fine layers, a smaller bed and another material (on the bed, under the height, hot before printing, layers rising, retractions put back); a 9000-triangle ball's cuts within 3% of its true circles, sliced in seconds; a solid cube's plastic matching its volume; and a small print against a reference G-code file; gap fill along a fin too thin for a wall and between walls with no room for another loop (with its own width's filament), bridges across an arch at the angle that lands on both posts with the fan full, quick layers slowed to cool, combing round a hole (and when it can't) cutting a tube's retractions, laying a box on its largest or selected face, turning it, copies in rows, rotations, support interface layers crossways and bed-only supports; every printer preset checked and slicing a cube safely on its own bed (in its own coordinates, with its own retraction), the Creator Pro round its middle with Sailfish homing, round beds, and the new printer settings through JSON; .x3g for the Creator Pro byte for byte on a small program and read back command by command for a cube (heated and waited for with no timeout, homed, every move on the bed, every millimetre of filament to the step, G28 refused); uploads to a fake OctoPrint and Moonraker (the path, the key only in its header, print on or off, refusals, busy and unreachable printers as one line with the key masked, the key's owner-only file); gyroid infill's density, curves and shift with height; move times with acceleration and corners; and every material printing a cube at its temperatures; two extruders (supports on the other in a second material, both heated, retracting before each change, weighed apart, the part on the second; in .x3g the change and the B axis; the prime tower beside the part, each extruder priming on it after every change up to the last, the skirt round it, none for one extruder or when off, and a note when the bed has no room for it); print profiles kept and applied; ironing on tops and steps with a tenth of the plastic; adaptive layers thin at a ball's poles and thick round its middle |
| Tools | 144 | Every tool, the numeric parameters and their checks, the command API, Lua macros (and their time limit), a plugin loaded from its own assembly, the spaceship and logo built from scratch; Make UVs, UVs through every kind of edit, the UV space, the texture commands, macros saving and loading glTF and STL; Select Problems for each kind (and its undo), Align fixing what the check calls flipped, Remove Degenerate (and its undo), and `checkmesh()`; `slice()` (its options, the macro's folder, a table back, nothing changed in the object, its mistakes writing nothing); Select Loop and Ring (from an edge or two points), and Loop Cut, Inset (group and individual), Chamfer, Fill Hole and Bridge on UV-mapped boxes: closed, mapped, undone exactly and redone, their errors, and a macro using `seledges`, `selloop`, `selring` and the new tools; `proctex()` and `texture()` with a procedural's name (settings by name, each call one undo step, mistakes changing nothing) and the procedurals sample; `backdrop()` and `nobackdrop()` (options, relative paths from the macro's folder, Fit and PixelSize, mistakes changing nothing, a missing image's note, backdrops kept through new and load) and the rocket blueprints sample. The Lua sandbox for other apps (their own globals and print, the time limit, no os, io or require, errors as `MacroException`, the table helpers). Spline Patch on a square (a flat grid, flipped, curves kept or not), round a disc's 32 points cornered at the points chosen, three-sided into triangles, and its mistakes; Rail Extrude's smooth rail bending off the straight; Magnet's four falloffs, full at the centre and none at the radius. Pen drawing a smooth curve through its clicks (and closed and straight), Make Curve in the order chosen (smooth and closed, and its mistake), Smooth Curve rounding a zigzag and laying it out in even pieces (removing only the points nothing uses), and Loft across open curves either way round and across closed sections into an untwisted tube in the order they stack.; SubPatch, Set Crease (hard, semi-sharp and none) and Freeze SubPatch with their undo; Quad Remesh as one undo step; Shrinkwrap (nearest, along normals, offset, strength, symmetry), Spin Edge, Dissolve Edges and Weld |
| Scene | 366 | Transforms, TCB envelopes, cameras, lights, LWS v1/v3 and JSON scenes, bones, morphs, the ray tracer and its textures, filtering and bump maps; procedurals rendered (a marble ball differing from a plain one and the same every time, a checkerboard moving with its object or staying put in world coordinates, a luminosity procedural, fractal-noise and ripple bumps changing the shading but not the silhouette) and kept in .avascene files; scene snapshots (morph and displacement settings included) and copies, aiming an item at a point, object paths relative to the scene; the render effects: with all of them off a busy scene renders byte for byte as before they existed (pinned hashes), ambient occlusion darkening a corner but not the open floor, an area light's shadow with a penumbra where a point light's is hard (and a radius softening point and spot lights), an area light shining from its front only, the environment as the backdrop in every direction (turned by its heading, scaled by its intensity), in a mirror, and lighting a ball's side facing the bright sky, built-in environments and a missing one's warning, depth of field keeping the focused card's edge sharp and blurring the other, LightWave's lens maths, motion blur smearing a moving ball along its path while a still one stays sharp (and a panning camera), the same picture every time on any threads, and every setting through snapshots, copies, .avascene (an environment file stored relatively) and .lws (LightWave 5's and 6's camera lines and area lights); inverse kinematics: a two-bone arm reaching a goal within reach (and following it as it moves), stretched straight toward one out of reach, joint limits keeping rotations in bounds, locked channels keeping their keys, an anchor stopping the chain, the same answer every time, in copies and on many threads, the solved pose bending the object, full-time IK off playing the keys, baking, what can't be a goal, and the settings through snapshots, .avascene and .lws (LightWave 5's `GoalObject` and limits read); following a path: the spline along a line and round a circle (on it, wrapping, evenly by length, turning by one over its radius), an item where its path.position says at each frame, aligned along the tangent and looking ahead, banking into turns with its bank key added, a parented follower and moving points, what can't be a point, points removed, snapshots, copies, .avascene, the .lws warning, and baking; an item's lock through copies, snapshots and .avascene (written only when set). Key spans (TCB unchanged bit for bit, linear, stepped, Bezier the same as Hermite), continuity at keys, behaviours with every span, slopes and time scaling, .avascene and .lws span round trips; motion modifiers (lag, jitter, cycle, oscillate, loops cut whatever is asked first, copies, snapshots, .avascene, a lagged object rendered where its leader was) and .mot files (version 1 and 3 round trips, a LightWave 5 file, malformed ones refused, applying to another item); light effects: shadow maps against ray-traced shadows (no shadow rays, fuzziness, point and distant lights), lens flares (fades behind and off screen, streaks, the intensity envelope, alpha untouched), volumetric beams (inside the cone only, shadowed shafts, samples, fog), the same bytes on any number of threads, and their files; object dissolve (colour and alpha, shadows, wholly dissolved), image sequences (resolving, holding, looping, offsets), sequence textures, background and foreground compositing with colour and alpha keys, warnings, and their copies, snapshots and files; copying items into a scene (`CopyItems`: within it and from another, bones with their object, links among the copies). Particles born at their rate, living their life and gone; the same at a frame however it's reached; falling under gravity in closed form, slowed by drag to no more than terminal speed, stopping on a floor; staying where they were born as the emitter moves; leaving a surface along its normal; hair at its density, standing or drooping, only on its surface; both through copies, snapshots and .avascene; and both in a render. Particles sticking to, bouncing off and dying on an object, riding along with one that moves, bouncing on the floor and agreeing however a stepped frame is reached; blobs (a closed ball alone, melting together when close); copies of an object (sized, aligned, on their own surfaces, diamonds when it is missing); puffs hiding the backdrop and sprites adding light, with the views' diamonds never rendered; combed hair, hair swinging on after a stop and settling; cloth falling at ½gt² onto the floor, a pinned flag hanging with its edges kept, the same however a frame is reached, a full goal following the animation, a sheet draped over a ball; the new settings through copies, snapshots and files.; cloth falling on itself kept off itself, puffs casting shadows and seen in mirrors, hair combed by hand and swinging with its bones, fluids spreading into a puddle and filling a tank the same however the frame is reached, particles, hair and soft bodies kept in .lws plugin sections, node graphs colouring and bumping a render; rigid bodies: a ball falling, bouncing and resting on its floor, a tilted box (as a box and as a hull) settling flat on a static ground, a stack of three boxes staying stacked, a pushed domino knocking the rest over, a thrown ball carrying its keyed speed, and the settings through .avascene, .lws, copies and snapshots; the scene's extras kept in files, copies and snapshots; expressions (a wheel turning with its car, a bob on its keys, a gate opening past a point, mistakes said where they are, loops cut, kept in files, copies and snapshots); the sun sky (blue overhead and brightest at the sun by day, dark at night, warm on the sun's side at sunset, greyer with haze, bad names refused); scattering (copies on an object's faces by area, only on one surface, thinned by a picture); SubPatch objects at their display and render levels; deformers (each kind's sums, the range, keying, files, .lws plugin sections, snapshots and copies); global illumination tinting a floor beside a red wall and off changing nothing, and kept in .lws; light maps brightest under the light and dark in a shadow; BVH files read and retargeted (an arm lifted, hips stepped at the rig's scale, names matched by a map, keys at the scene's rate) |
| Layout | 96 | Layout's session without its controls: how values become keys (the controls' and agents' alike), the modified flag, loading and saving scenes, looking through a camera, what the views draw (a colour procedural moving with its object); undo and redo of every kind of step, a drag as one step, the depth limit, clearing on a new or loaded scene, undoing back to the saved scene; rendering animations (numbering and step, progress, cancelling, the scene copy) and joining them into movies with ffmpeg (its arguments, finding it, doing without it, and a real MP4 and GIF where it's installed); glTF scene export (the hierarchy, a camera and lights, a heading turning the same way, keyed motion sampled every frame, a .gltf with its .bin, and what it leaves out, an area light as a wide spot); the render effects' undo, Focus on (an object's middle, a null, refusing one behind the camera), the area light's and soft light's drawings, a missing environment among the image problems, and Render Animation with motion blur; a banked camera's view tilting a horizon as the ray-traced render does (and its axes where the render has them); IK's Bake and Key IK as undo steps and the goal's line in the view; the dope sheet's rows, choosing keys by click, Shift and box, moving them snapped to frames as one undo step keeping their TCB, replacing keys they land on, scaling about the earliest or a pivot (keys merging), copying and pasting at a frame, deleting all but a channel's last key, and lights' and morphs' channels; path following's Even speed, path.position keyed by the usual rule and in the dope sheet, baking, and the path drawn in the view. `CurveEditor` (curves from SceneChannels, showing and choosing curves, keys across curves and boxes, dragging and nudging, fields, spans and behaviours on several keys, copy and paste onto another channel or item, delete and scale with slopes, each one undo step), keying and retiming keeping spans; motion modifiers and LoadMotion as undo steps, glTF export of modified motion; the light effects' undo steps and view hints; dissolve in the views, SetDissolve, SetImages and SetCompositing as undo steps; undo steps that merge (same name, nothing in between, never across an undo, redo or the saved scene); a Layout scene drawn with OpenGL offscreen matching the software picture. |
| Mcp | 203 | Every MCP tool group with its errors and undo, the Layout tools included (unknown items and channels, frames out of range, paths outside the working folder, a failed call leaving the scene as it was and no undo step, undo_scene and redo_scene on the shared history, the look-at maths, keys read between frames); morphs (targets copied, mismatches refused, weights keyed), displacements (the wave's maths, renumbering), skelegons → bones and bones' rest settings, each undone; render_animation's movies (with ffmpeg, and without it) and make_movie joining frames rendered in parts (missing frames, mixed sizes); every recipe (prompt) followed call by call through the server and its result checked; whole agent sessions building a table and then staging, animating, rendering, saving and reopening a scene; the live mode through a pipe and the bridge, its UI-thread marshalling, the person's undo taking back an agent's scene step, and its waiting for a busy person; the built app as an MCP server and as a bridge, as real processes; saving and opening .glb, .gltf (with and without a .bin) and .stl (binary and ASCII) through the handlers, a macro and a client, never over someone else's .bin, and export_scene; check_mesh (volumes in m³, inside-out and open meshes with their fixes, layers from 1, bad arguments) and an agent checking, selecting, fixing and checking again through a client; `select_edges`, `select_loop` and `select_ring` (and their mistakes), Loop Cut through `run_tool` as one undo step, and an agent bridging two boxes, rounding every edge and filling a hole through a client, checking each time; `set_procedural` (settings by name, the same layer or a new one, values and amplitudes, its mistakes changing nothing, its description naming every kind and setting with its default) and an agent texturing a floor through a client, seen in render_view and render; the marble table recipe; the render effects through set_scene (one undo step, built-in and file environments), add_light and set_item (area lights, radii, depth of field with focus_on, f-stop or aperture, motion blur), their mistakes changing nothing, render_scene and render_animation honouring them (the rays a pixel counted against the limit), a client reaching them, and the product shot recipe; set_backdrop (placing, changing, fitting, sizing from pixels and clearing, no undo step, paths outside the working folder and files that aren't pictures refused, mistakes changing nothing), render_view showing and framing a backdrop, get_document listing them, and an agent using them through a client; render_scene_view's camera view turning with the camera's bank; set_ik (goals, limits, locks, anchors, full time, its mistakes changing nothing, undo) and bake_ik, directly and through a client; shift_keys and scale_keys (one item or all, one channel, a range, replacing keys, their mistakes); set_follow_path (a closed loop timed by from_frame and to_frame, facing along it, path.position through get_keys and set_key, its mistakes) and bake_path; and the reaching_arm and car_on_loop recipes; set_item's lock (shown only when set, undone); server profiles: every tool in the scene or the modeling group, AVA Modeler's own profile unchanged, and another app's Layout-only server (its tools, recipes, descriptions, instructions and version, add_object asking for a file, its own live pipe and bridge, and its command line). set_key's spans and slopes; add, set and remove_motion_modifier; set_lens_flare, set_volumetric_light and set_shadow_map; load_image, remove_image, set_compositing and set_dissolve; each with errors that change nothing, and undo. set_particles and set_hair (settings, alive and strand counts, the census, undo, their mistakes changing nothing). slice_to_gcode (a box at a scale to G-code with PETG's temperatures, no undo step; wrong presets, settings and extensions, paths outside the working folder and someone else's file refused, writing nothing; too big for the bed warned of; nothing to print; laid flat, turned, copied and bed-only supports; `slice()` in an agent's macro kept to the working folder). set_particles' looks and hits, set_hair's comb and swing, and set_soft_body with its census and mistakes.; comb_hair, fluids and self-collision through set_particles and set_soft_body, set_surface_nodes wiring a graph as one undo step with its mistakes changing nothing; ids kept by a polygon when others before it are removed, by every point when they move, by a flipped polygon, and given back by undo, never used twice, selection by id and its mistakes; batches as one undo step on the object and on the scene, a failing step taking the batch back and naming itself, arguments and forbidden tools refused before anything runs, and a batch run on the live app's UI thread; restore_checkpoint putting the object (ids too) and the scene back as one undo step each, undone and restored again; diff naming points, polygons, surfaces, items and settings changed, and the oldest checkpoints going after 30; select_where (facing, sides, removing, points), a saved selection following its polygons after renumbering; expect passing and failing, and failing a batch; dry runs changing nothing; diff between two checkpoints, its picture and render_checkpoint; the recording, a steps file with ${…} parameters run again with other values and as a dry run; locks on geometry and items held against two sessions, only the owner unlocking, the person's locks theirs; list_agents and a session's locks going when it ends; a background render with its progress and answer, and progress notifications; structured content and error kinds; resources listed, read and announced to a subscriber when another session changes the object, not for its own change; the live app asking before a big removal (declined, then accepted) through elicitation; ids kept in a .lwo the same in another session; a checkpoint kept on disk restored by a later session; the README's diff picture; the network door over the SDK's own HTTP client on localhost (every tool, sessions of their own, a lock going when its agent disconnects, the newest protocol without a session, no token or a wrong one refused with 401, another site's page with 403, HTTPS with a certificate made for the test, bad settings and a port in use said plainly, the token's owner-only file, `[ADDRESS:]PORT` read, and the built app as `--mcp --http` serving a client and never printing a token it was given); unwrap_uvs, set_subpatch, set_creases, the deformers, set_scene's gi, bake_lighting and load_bvh, each with its mistakes and undo; a light map laid on a scene object's surface (a changed copy, undo_scene putting the old one back), baked again to the same file with the old map off, multiplied in when baked without colour, left off with hook_up false, and on the Modeler's own object as a Modeler undo step |
| Hub | 12 | The hub's wire on pipes of the tests' own: a message answered, a refusal and a handler's failure coming back as their reasons, bad messages refused before the app sees them, one listener a pipe (and starting again after stopping), an app that isn't there said quickly, per-app per-user pipe names, the owner-only hand-over folder and its file names, and finding the other program (a setting, beside this one, a sibling folder, the PATH, a development .dll run with dotnet) and its command line, never started for real. `object_changed` on the wire (full paths only), one live file per link, files written whole. |
| Chat | 68 | The chat's agent loop against a fake Anthropic API (no real calls): a conversation that makes a ball, looks at it and answers, with the picture going back as an image block; the tools sent being exactly the MCP server's; prompt-cache breakpoints; tool errors, 401, 429, 529, 500 and network failures with Retry; the step cap, and Auto-continue carrying on past it by itself, then stopping at its ceiling; Stop while a reply streams and while a call waits for a busy person; New Chat in the middle of a request; the API key's file (owner-only) and masking. The same against a fake OpenAI-compatible server (no real server): streamed text, tool calls whose names and arguments arrive in pieces put together and run, several calls in one turn, the request's tools, tool messages and image parts checked as JSON, pictures as a note for a model that can't see them, the core tool set, 401, 404 (model not found), 400 (no tool support, no images), 429, 500 and a refused connection as one line with Retry, a gateway's key only in its header and masked even when echoed back, Stop mid-reply, the tool limit and Auto-continue, arguments that aren't JSON, an answer that isn't streamed, a reply cut short, a missing model or bad base URL, switching provider, model lists in OpenAI's and Ollama's shapes, and the gateway key's own owner-only file; chat history in a temporary folder: a Claude chat saved, opened in a new session and carried on with the same tool_use ids, results and picture in Anthropic's format, and an OpenAI-compatible one in its own (tool_calls and tool messages); another provider's chat read-only until that provider is chosen again; no key (Anthropic's or a gateway's) in any file, and owner-only files; pictures over the limit left out and said to be; newest first, delete, clear, damaged files and bad ids; Markdown export with pictures beside it; a chat saved mid-request carrying on with its calls answered; another app's own system prompt and core tools for both providers, its profile's tools, and its name in exported chats; usage: a turn's requests added up live and tagged after it with its picture and estimate, today's total, kept in a saved chat and carried on after opening it, prices of one's own; Undo this reply (the object and the scene back as before the reply, one undo step, the model told with the next message, later replies undone with an earlier one, no button after a reply that only looked or failed); the budget stopping a chat between requests and another message carrying it on; an OpenAI-compatible server asked for usage (cached tokens apart, no price) and one that reports none; the totals' file, months, Reset and a damaged file; the chat asking before a big removal and no changing nothing; another agent's change told to the model with the next message; the timeline's summary and picture; a saved chat's Undo this reply working after reopening |
| UI | 148 | The window, mouse and keyboard driven through a headless window, the numeric panel folding (N) and a requester opening it, the chat's Auto-continue box, the UV view, the texture panel (its Texture type list turning a layer into a procedural and back, the procedural's settings shown, one undo step, an unknown kind shown as not drawn), Layout (its Ctrl+Z, Ctrl+Shift+Z and Ctrl+Y, and Edit › Undo and Redo) and its Render Animation window, an AI agent working in the open window and in its Layout scene, the AI Chat panel (a fake Claude making a ball that Ctrl+Z undoes, a missing key, Retry, Stop while the person is busy; switching to a fake local server in Setup…, Refresh listing its models, building with it and switching back; Preferences reaching the panel; a server that isn't running), the chat settings' preferences round trip, Mesh Info (W, following the object, its Select button and Ctrl+Z, its Align button sparing a cavity, the menu and tabs), the new tools' buttons, keys (Alt+L, Alt+R, I, Ctrl+B) and menu items, a Loop Cut dragged with no edge saying why and changing nothing, Mesh Info's Fill Hole button, and the screenshots (one of the still life opened again from a .glb, one of Mesh Info, one of the edge tools, one of the chat on a local model, the procedurals in the view, the texture panel and a ray-traced frame); Scene Settings' ambient occlusion and environment (one undo step, bad values and a missing picture refused), the camera panel's depth of field, Focus on and motion blur, the light panel's area size, radius and shadow samples, and the render effects' screenshots (the showcase, a motion-blurred frame and the settings panel); the Backdrop panel (D, the Display tab, typed numbers changing the view at once, the height and Keep shape, Fit to Object, Size from Pixels, a missing image's note, Clear), Save and Load Setup, backdrops kept through New, remembered for an object's file (in a temporary folder) and back when it's opened, a missing one's checker and note, and the blueprints screenshot; the IK settings in the bone panel (goal choices, limits typed in, locks, anchor, Bake IK and Ctrl+Z); the dope sheet (D and View › Dope Sheet, click, Shift-click, dragging keys in time, a box, arrows, Delete, Ctrl+C and Ctrl+V, Ctrl+A and Scale ×, scrubbing the frames); the item panel's path (points chosen, Follow a path, Closed, Even speed, Bake path, undo); chat history (off by default, Keep chat history saving at once and after each request, History's list, opening, exporting, deleting and clearing, the last chat back in a new window, another provider's read-only and back); and the screenshots of the dope sheet with a car on its path, an IK arm through a banked camera, and the chat history; Layout's view for other hosts (the mouse modes, the axes, the edit-mode pick filter, locked items left alone, the light view) and the item panel's extras; the chat panel's wording for another app; and the hub in a window on pipes of the tests' own (Edit in Modeler opening an object and linking it, refused over unsaved work, a save telling AVALightWave with the link, Send to AVALightWave handing over an unsaved object as a copy and keeping its link, and starting AVALightWave, faked, when it isn't there). The graph editor (the curve list, click, Shift and box choosing, value and time drags, arrows, the key panel on two keys as one step, spans, behaviours, copying onto another channel, Scale ×, Ctrl+Z); live sync to a stand-in AVALightWave (debounced, a readable copy, not when unlinked or turned off, not during a drag, never holding up edits) and the hub status line; SceneView drawing no scene for an OpenGL surface under it, and GlSurface where OpenGL can't start. The 3D Print window (File › 3D Print and the Objects tab, one window; slicing on a worker and the layer slider; the setup kept in the preferences; out of date after an edit or a change of setting; bad numbers said and nothing sliced; Save G-code slicing first; your own printer and material beside the presets, a preset's name refused; an open mesh and an empty object reported; copies; the 3D view stacking layers, turning and going back; choosing the Creator Pro and a delta from the presets, their notes and beds, saving .x3g, a material's notes, and Send to printer to a fake OctoPrint keeping the key out of the preferences; a print profile filling the settings and your own saved; the Creator Pro's second extruder for supports) and its screenshots. Layout's item panel turning particles and hair on (each one undo step, Emit from, Hide emitter) and a ray-traced spark fountain beside a furry ball. The item panel setting a look, an object to copy, collisions, a bounce, hair swing and cloth with its pin and floor, each an undo step; goo, smoke and cloth rendered for the README.; the node editor wiring nodes with the mouse (a loop refused, a wire picked up, a node moved, one undo step), the hair brush combing and uncombing in a view as undo steps, and water poured into a tank beside a node-shaded ball; the chat's usage line and turn tag, and Setup…'s Cost section (the built-in prices, today's total, a budget and prices of one's own, nonsense refused, Reset totals); the person locking a selection (Macros) and a Layout item (AI menu) from agents and unlocking them; the chat's question with Go Ahead in the window; the timeline in the panel and going back to before a reply; the README's pictures of the timeline and the question; the window's network door (an agent with the token building in the open object and Ctrl+Z undoing it, New Token shutting out the old one, turning it off, a folder that isn't there said, and Preferences showing the settings masked and keeping them); Scene › Load Motion Capture putting a .bvh on the chosen object's bones (a chosen bone standing for its object), Ctrl+Z, and a bad file or a boneless object said |

The screenshots are drawn by the tests in a real (headless) window:

```bash
AVAMODELER_SHOTS=$PWD/Images dotnet test tests/AVAModeler.UI.Tests --filter Screenshot
```

## How it's built

Core, Geometry and Tools carry no UI, so tools are tested without a window, scripts and AI agents drive them, and
Layout reuses them.

| Project | What's in it |
|---|---|
| `AVAModeler.Core` | Double-precision math, the mesh (indexed points and n-gon polygons, with lazy edge and adjacency maps, and UV maps), layers, surfaces and their texture layers, the projections, the procedural textures and their noise, texture images (PNG and BMP read here) and Radiance HDR pictures, selection, undo (copy-on-write snapshots of the layers an edit changes), the document, the backdrops' settings, placing maths and setup files, PNG writing |
| `AVAModeler.Formats` | LWOB/LWLO read and write, LWO2 read, VideoScape GEO, OBJ, glTF 2.0 (written by hand with System.Text.Json, colour procedurals baked into images) and STL |
| `AVAModeler.Geometry` | Triangulation (LibTessDotNet), BSP booleans and drills, Catmull–Clark subdivision, the extrude/lathe/bevel family, the mesh check (Mesh Info and `check_mesh`) |
| `AVAModeler.Slicing` | 3D printing: printer and material profiles, placing the object on the bed, slicing it into layers, polygon offsetting and clipping (Clipper2) |
| `AVAModeler.Tools` | The tool framework and every tool, Make UVs and UV space, the command API, Lua macros (MoonSharp) and their sandbox for other apps, plugins, SkiaSharp image reading |
| `AVAModeler.Rendering` | `IRenderer`, the software and OpenGL renderers and their shared texturing (backdrops included), the view cameras, picking |
| `AVAModeler.Scene` | Layout: the scene graph, envelopes, cameras, lights, bones and their inverse kinematics, path following, LWS and JSON scenes, the ray tracer and its render effects (ambient occlusion, soft and area lights, environment pictures, depth of field, motion blur, lens flares, volumetric lights, shadow maps, object dissolve, compositing), key spans, motion modifiers, the image list, .mot motion files and .bvh motion capture, deformers, global illumination and light maps |
| `AVAModeler.Layout` | Layout's state without its controls (the scene being worked on, its frame and chosen item, its undo history, scene files and glTF scene export, what the views draw, the dope sheet, the graph editor's curve editing and moving keys in time, rendering animations and joining them into movies with ffmpeg), shared by the Layout workspace and the MCP server |
| `AVAModeler.Modeler.UI` | The Modeler workspace: the quad view, tool tabs, numeric panel, Mesh Info and Backdrop panels, layers, surface editor, preferences |
| `AVAModeler.Layout.UI` | The Layout workspace: the scene view, items (with IK and path settings), timeline, graph editor, dope sheet, render and animation windows |
| `AVAModeler.Mcp` | The MCP server for AI agents: the Modeler and Layout tool handlers (shared by both modes), the headless host, the live host and its local-pipe listener, the `--attach` bridge, and server profiles (another app serving a chosen set of the tools) |
| `AVAModeler.Chat` | The AI Chat's conversation and agent loop, with two providers: Claude on the Anthropic C# SDK (streaming, prompt caching), and any OpenAI-compatible Chat Completions server (HttpClient and System.Text.Json, streamed tool calls); the bridge to the MCP server's tools through an in-process MCP client, the API keys' stores, and saved chats (history and Markdown export). No UI |
| `AVAModeler.Chat.UI` | The AI Chat panel's controls, shared with [AVALightWave](https://github.com/Harlock123/AVALightWave) |
| `AVAModeler.Hub` | The hub: the live link with AVALightWave over a per-user local pipe (messages, live sync, listener, client, hand-over folder, finding the other program) |
| `AVAModeler` | The application: one window hosting both workspaces, the AI Chat panel, and its end of the hub |

## Known limits

- **Ids and checkpoints.** Points' and polygons' ids, and checkpoints, are the MCP session's (the chat's own, or an
  outside agent's) unless kept: `save` with `keep_ids` keeps ids in the .lwo file (AVA's AVID chunk, which LightWave
  skips; saving such a file from the app's own menus keeps them only while the counts still fit), and `checkpoint`
  with `persist` keeps a checkpoint in `.avacheckpoints` in the working folder (never deleted by the app). A point
  that a tool moves while it renumbers the mesh (a Bevel's cap, a smoothed subdivision) gets a new id, and two points
  less than a micrometre apart may swap ids when both move. A checkpoint holds a whole copy of the object, so 30 of a
  very large one use memory; one restored from disk replaces the scene, whose undo history then starts again. A batch
  runs on the UI thread in the open window, so the window waits until it's done.
- **Locks** compare places to a micrometre: an agent moving something else onto exactly where a locked point was
  isn't caught. The person's edits are never stopped by them.
- **Subscriptions** tell a subscriber about the person's and other sessions' changes, not its own. A client on the
  2026-07-28 revision listens with `subscriptions/listen` (the SDK's), an older one subscribes with
  `resources/subscribe`.

- **The OpenGL renderer** is off by default. The software renderer draws the same picture and is fast enough for
  models of tens of thousands of polygons. The OpenGL path's camera is tested against the software one point for
  point, but it hasn't been tried on every GPU and driver; if a context can't be had, the views fall back to software.
  Layout's view is drawn in software; `SceneView` can leave its scene to an OpenGL surface beneath it (AVALightWave
  does), and the Modeler's own OpenGL preference shows a blank view, with no fallback, where a context can't start.
- **Booleans** use floating-point BSP. Faces whose planes nearly match (within 5 millionths of the models' size, so
  10 µm on a 2 m model) are cut as one plane, and the background's points that nearly meet the foreground's faces
  or points are moved onto them, so near-coplanar faces don't leave slivers or cracks (the Boolean tool's Weld,
  on by default). Faces further apart than that are cut as they are, and the background moves by up to that much.
  Both solids should be closed and face outward. Coplanar pieces of different faces stay separate (Merge Polygons
  tidies them).
- **compare_to_reference** compares outlines only (not depth or detail inside them), at the reference picture's
  resolution, finding the picture's subject by its difference from the corners' colour (or by transparency): a busy
  or uneven background needs a cut-out picture or a higher threshold.
- **Instances** copy one layer that has no instances of its own (no instances of instances), aren't picked or edited
  in the views (edit the source), and aren't part of Mesh Info's check; glTF and the other exports get real copies,
  not shared meshes. **Photo Match** solves a pinhole camera (no lens distortion) from six or more marks at different
  depths: marks all on one plane are refused. Matched photos and their marks are kept while the object is open, not in
  its file; the History panel lists at most the 100 steps the undo history keeps.
- **Reduce Polygons** leaves triangles (not quads) and works on whole layers' worth of faces at once (selected, or
  all); a seam or border keeps all its points, so a mesh made mostly of seams reduces little. **Remesh** needs closed
  solids, keeps no UVs or weight and colour maps (do them after), and follows the voxel grid, so its quads are even but
  don't flow along the shape; detail smaller than a voxel is lost and the grid is at most 400 voxels a side. **Quad
  Remesh** keeps no UVs or maps either; its quads follow the shape over most of the surface (on a tilted cylinder,
  98% of the side edges run along it or round it within 20° and 91% within 10°, against 46% within 20° for Remesh's
  grid) but not everywhere: its lattice is flooded over the surface, so where the flood's fronts meet (round a closed
  tube, or where the field turns) a seam of slanting quads and points with three or five edges remains, which a
  global parameterisation (or Instant Meshes' hierarchy) would close up. Rulers
  are a display setting: they aren't kept in the object file.
- **Byte-identical LWOB round trips** are tested on hand-built files covering every chunk type. Files with more than
  one SRFS chunk, or a repeated PNTS/POLS in a layer, read correctly but are rewritten in the standard order.
- **Bevel** works per face, as LightWave 5's did; Inset's Group mode (with a Depth) is the group bevel.
- **The edge and face tools**:
  - Loops and rings follow quads only: a loop stops at any point that isn't four quads round it (a pole, a triangle,
    an n-gon), a ring at anything that isn't a quad. Loop Cut's Position places a single cut; several are always
    evenly spaced. A cut at 0 or 1 is kept a hair inside the edge.
  - Bridge needs the same number of points on both sides (it doesn't resample) and joins edges with a face on one side
    only (rims) or none (lines); bridging loops that cross makes a twisted band.
  - Chamfer works on edges with a face on each side. Width isn't checked against the faces: one wider than a face
    makes overlapping geometry. A corner where three or more chamfered edges meet is closed with one flat polygon
    (with Segments above 1, an n-gon round the curved strips' ends, not a rounded corner patch), as is the small gap
    where a chamfer ends at a point with four or more edges. Slides along an edge are limited to most of it (half of
    it when both ends slide).
  - Inset's Thickness isn't limited either: too much folds the inset face over. In Group mode a point the region
    shares with other faces only at a corner (not along an edge) stays put. The strip and corner polygons of a rounded
    chamfer, and Bridge's band, take UVs interpolated between their sides rather than laid out afresh.
- **Textures**: the views show colour layers (up to four a surface, images and procedurals together); the other
  channels and bump maps show in the ray tracer. Cylindrical and spherical maps are worked out per corner in the views
  (and exactly per pixel in the ray tracer), so a big face can differ slightly. Procedurals are worked out at every
  pixel, which makes a view with many of them on screen slower to draw; the OpenGL renderer does it in single
  precision, so the edges of checks and dots can fall a pixel differently from the software renderer's. LightWave 5's
  Brick, Veins, Crust, Smoky and other procedurals this doesn't draw are kept from LWOB files and written back but not
  drawn. Grid, Dots, Bump Array and Wood's rings are seen down the texture axis (straight through along it), rather
  than as LightWave's fully 3D lattice; Ripples' and Underwater's wave speed is kept but the waves don't move; and the
  patterns are this program's own sums on Perlin noise, so they look like LightWave's rather than match them pixel
  for pixel. LWO2's procedurals come in at their kind's default settings (each LWO2 kind keeps its own in a layout of
  its own, which isn't read), and its gradient, unknown procedural and front-projection layers are skipped. LWOB has
  nowhere for a layer's blending mode, so it isn't saved there (the native .avascene keeps it). Tools that make new geometry from nothing (Box, Text and so on)
  leave it without UVs, and a swept wall takes its edge's UVs at both ends rather than new ones.

- **glTF and STL** are for exchange, not for keeping work: save as .lwo to keep everything. Writing glTF leaves out
  points, 2-point lines and detail polygons, every texture but each surface's first colour image or its baked colour
  procedurals, its first normal map and a colour layer that multiplies (as occlusion) where they share the colour
  image's UV map (no specular, bump, luminosity or transparency maps, procedurals on other channels, or blending modes;
  a box-map bake is exact for faces lying on the surface's bounding box, a floor or a box, and an approximation on
  curved ones; a layer in world coordinates is baked in the object's), and LightWave's specular level beyond
  roughness; images that aren't PNG or JPEG are re-encoded as PNG. Reading glTF takes meshes, base colour, normal,
  occlusion (multiplied into the colour) and emissive textures, metallic-roughness as a specular map (its brightness,
  inverted, so roughly), vertex colours, skins (each joint a skelegon, from its place to its first child joint, and a
  weight map of its name from JOINTS_0 and WEIGHTS_0) and morph targets (each a layer, point for point with the base);
  not extra UV sets, points or lines, animations, cameras or lights, sparse accessors or Draco and other compression
  extensions. A skinned mesh is placed by its node, as an unskinned one is, so its joints line up with it only when the
  file's bind pose is its rest pose;
  KHR_texture_transform is ignored. An image inside a .glb or .gltf is kept in memory under a made-up path beside the
  file, so saving the object as .lwo afterwards refers to an image that isn't on disk: save the picture out (or
  re-export as .glb) to keep it. glTF has no smoothing angle: a surface read back is smooth or flat as its normals
  show, at the usual 89.5°. STL keeps nothing but triangles (no surfaces, layers or UVs); the colour bits some
  binary STL writers use aren't read. The Scene export writes each object's undeformed mesh (no bones, morphs or
  displacements), the first frame's zoom and light intensity, hidden items as ordinary nodes, light intensity as
  LightWave's 100% = 1 (not in physical units), and motion sampled linearly every frame, not as TCB curves. glTF has
  no shear, so a non-uniform scale under a turned parent comes out slightly different. There's no Khronos validator
  in the tests; the files are checked structurally (header, chunk alignment, accessor bounds, buffer views).

- **Symmetry** finds partners by position: a point without a mirror partner within 0.01 mm moves on its own
  (`set_symmetry` counts them). The mirror plane is always through the origin. With both partners chosen, the
  one the tool moves more leads, then the one on the positive side. Tools that make geometry (Extrude, Bevel, Knife)
  work on both sides because the selection does, so a mirrored result stays mirrored only when the tool's own result
  is symmetric. Tools that run on a point's neighbours (Smooth) work on each side as it is. Symmetry isn't an undo
  step and isn't kept in the object. The Knife's cut runs along the axis nearest the view's depth, so in the
  perspective view it is the axis it looks most along.
- **Mesh Info and `check_mesh`** check the whole foreground layers (not the selection), each layer on its own. They
  don't find faces that cross each other (self-intersections) or walls too thin to print. An inward shell counts as
  a cavity when its bounding box lies inside another closed shell's, which is a quick test rather than a proof. Align run on
  everything turns cavities outward too; Mesh Info's Align button leaves them out. A face that uses one
  point twice is reported as degenerate and left out of the edge counts. The Fix buttons clear the selection first,
  so the tool acts on everything in the foreground. Fill Hole closes holes with flat polygons (or triangles); a rim that
  lies on top of another is duplicate points, for Merge Points, not a hole to fill.

- **3D printing** is a straightforward slicer, not a match for a dedicated one. It prints one extruder with
  Marlin-style G-code (no other flavours, no arcs, no firmware retraction), uses one line width and one speed per
  kind of line, and fills with lines, a grid or a gyroid (no honeycomb or adaptive infill). There's no pressure advance; gap fill lays straight pieces a few millimetres long (not one line along a curve),
  bridges are found only over air (not over sparse infill), and combing keeps to one island (travel between islands
  retracts). Supports are columns of straight lines under overhangs (no tree supports), with
  interface layers on top but not under them where they stand on the object. The time follows the printer's acceleration and corner speed but not firmware that plans further ahead or limits its own speeds, so it's close rather than exact. Copies are all the same
  way up and turned alike, laid out in a grid rather than packed. The 3D view draws lines (not
  shaded plastic), later layers over earlier ones, and only the outer walls of layers more than 40 below the chosen
  one. For anything beyond this, export STL for a dedicated slicer.
- **Backdrops** are behind the Top, Front and Side views only: the perspective view (and Layout) shows none, as a
  picture fixed to the screen wouldn't line up with anything there. One image per view. The grid is drawn over them at
  full strength. Pictures are sampled bilinearly without mipmaps, so a large blueprint shown much smaller than its
  pixels can look a little rough (draw blueprints with lines a few pixels wide). Size from Pixels takes a size per pixel
  rather than reading DPI from the file. Backdrops are kept in no object or scene file (not .lwo, .avascene or .lws):
  they're remembered per object by its full path, so a moved or renamed object file comes back without them unless
  its setup was saved with Save Setup (or the object is saved again). Changing them isn't an undo step, for agents
  either; agents' backdrop images must be in the working folder.

- **Render Animation** needs ffmpeg on the PATH for MP4 and GIF (it isn't bundled); without it, the PNG frames are
  still written. Frames are numbered from 1 in the order rendered, not by scene frame. It renders frames one after
  another (each one multithreaded), with motion blur when the camera has it, and no field rendering.
- **The render effects** are sampled, so too few samples look grainy: raise them (and the render time) rather than
  expecting the picture to clear by itself. Ambient occlusion dims only the ambient light (as LightWave's later
  ambient occlusion did), so with ambient at 0 it does nothing; every surface it meets hides light, transparent ones
  too. The environment's lighting gathers from a 64 × 32 blurred copy of the picture, so it's soft: a small, very
  bright sun in an HDR lights like a bigger, dimmer patch and casts soft shadows (add a distant light for a crisp sun
  shadow); it lights diffusely, and only reflections (not highlights) show the environment's detail. Motion blur
  works the scene out at up to 32 moments across the shutter, rather than per ray, and the lens's zoom is taken at the
  frame, not across the shutter; depth of field focuses on a flat plane at the focal distance. Area lights shine from
  their front only and aren't seen by the camera or in reflections, and distant lights stay hard-edged. In `.lws`
  files an area light is written as LightWave 6's (light type 4) and a camera's depth of field and motion blur as
  LightWave's own `DepthOfField`, `FocalDistance`, `LensFStop`, `MotionBlur` and `BlurLength`; an area light's size,
  a light's radius, the effects' sample counts, ambient occlusion and the environment have no place there and are
  kept only in `.avascene`. glTF export leaves them all out.

- **Following a path**: the path runs through items (nulls, usually), in the order given (in the panel, the item
  list's order); a Modeler layer's lines or another item's motion path can't be used as a path. Bones can't follow
  paths. Align to Path sets heading and pitch from the curve, so an item looking straight up or down along it can
  spin about the vertical; banking is worked out from how fast the curve turns seen from above, over a stretch of it,
  so it eases rather than following every wobble, and a spline through few points turns a little faster near its
  points than between them. While an item follows a path its position keys (and, aligned, its heading and pitch keys)
  are kept but not used. LightWave scenes have no place for path following: `.lws` gets the item's own keys and a
  warning (bake the path first); `.avascene` keeps it, and glTF export writes the motion it makes.
- **An item's lock** (`set_item` `locked`, and a scene editor's lock) only keeps the mouse off it in the views: it isn't
  picked or dragged there, but its numbers, keys and agents still change it. `.avascene` keeps it; `.lws` and glTF have no
  place for it.
- **The dope sheet** always fits the scene's frames across its width (there's no zooming in on a stretch of frames),
  and shows only keys inside them; channels never keyed (holding a constant) have no row or keys. Keys move by whole
  frames only. Scaling that brings keys of one channel onto the same frame keeps the later one. Copied keys paste onto
  the same items' channels (not onto another item), and the clipboard is the dope sheet's own, not the system's.
- **Inverse kinematics** is for bones: objects, nulls, lights and cameras have no goals (LightWave's IK on any item,
  goal strength and matching the goal's orientation aren't there). A chain has one goal, on its end bone; where two
  chains share bones, the first in the scene turns them. The solver starts each frame from the keyed pose, so which
  way an elbow bends comes from the keys (or rest pose): limit or lock a channel to keep it bending the right way.
  Limits are applied to heading, pitch and bank as numbers, so close to a pitch of ±90° (where heading and bank turn
  about the same axis) they can behave unexpectedly. In `.lws` files a bone's goal is written as `GoalItem` (LightWave
  5's `GoalObject` is read too), with `FullTimeIK` and `HLimits`, `PLimits` and `BLimits`; the anchor and locked
  channels have no place there and are kept only in `.avascene`. glTF export writes the bones' solved motion only as
  it moves the items exported (bones themselves aren't exported); bake the IK first for programs that need keys.
- **Layout's undo** covers the scene only: not the object's geometry (that's the Modeler's undo), the current frame or
  which item is chosen. A morph target's mesh is kept by reference, so to be undoable it is replaced rather than
  edited in place. The depth is a fixed 100 steps (the Undo Levels preference is the Modeler's).
- **Key spans and the graph editor**: LightWave's 2D Bézier keys (span type 5) are still read as plain TCB keys, with
  a warning. .lws Hermite tangents are read and written as slopes in value per second; LightWave itself rescales them
  by the lengths of the neighbouring spans, so a Hermite curve from LightWave can differ slightly. Slope handles are
  shown but not dragged (type the slopes); scaling time divides the moved keys' slopes by the factor, so keys scaled
  beside keys that aren't keep their slopes' ratio only approximately. The Pre and Post combos act on the curves with
  chosen keys, or every shown curve when none are chosen.
- **Motion modifiers**: lag's rotation adds heading, pitch and bank component by component (approximate under parents
  with non-uniform scale). Jitter is smooth noise, not Layout 5's frame-to-frame jitter, and reaches its amount only
  roughly. Cycle uses the driver's value as it moves (in its own space), replaces only the keyed part of the item's
  pose, and its key range is over channels with two keys or more. Loops longer than a direct back-reference aren't
  refused when made; they're cut while solving (the keys stand in). Modifiers aren't kept in .lws or .mot.
- **Motion files**: version 1 keys all nine channels at the union of their key frames, with one TCB or linear shape a
  frame and one after-behaviour (reset, stop or repeat) for them all, and no before-behaviour (a warning says what
  didn't fit). Neither version holds paths, modifiers, IK or Bezier spans other than as LightWave's own shapes.
- **Light effects**: flares never change alpha (a flare over the backdrop is lost when compositing on alpha), are drawn
  over the compositing foreground, and ignore the pixel aspect. In `.lws` only `LensFlare`, `FlareIntensity`,
  `FlareNominalDistance` and `FlareDissolve` are LightWave's own as written: the bits of `LensFlareFade` and
  `LensFlareOptions` are a best guess, an enveloped `FlareDissolve` reads back as its first value, and the flare's sizes
  and streaks and volumetric lights aren't kept (a save warning says so). Volumetric beams are seen by camera rays only
  (not in reflections or through glass), don't change alpha and scatter evenly; area lights have none. With a shadow
  map every shadow-casting surface is opaque, a point or spot light with a radius is lit as a point, area lights keep
  ray-traced shadows, cube faces are capped at 2048 pixels, a distant light's map covers the whole scene, and a map
  costs size² × 4 bytes per view per motion-blur moment. `ShadowType 2` with `ShadowMapSize` and `ShadowFuzziness` are
  LightWave's keywords; fuzziness here is the filter's radius in map pixels.
- **Weight maps**: Weights from Skelegons weighs by straight-line distance to each skelegon, not along the surface,
  so a point near a bone it isn't attached to (a hand resting on a hip) takes some of it: paint that away. Tools that
  make points from scratch (Box, Lathe, Subdivide, Metaform and the like) leave the new points out of every map
  (weight 0); tools that copy or cut points (Clone, Mirror, Extrude, Knife, Loop Cut) carry or blend their weights.
  A bone's weight map is looked up by name in the object as it is in Layout, so renaming the map in the Modeler loses
  it (`get_scene` says `weight_map_missing`). Hair swinging with weight-mapped bones uses the map only where a strand's
  root is on one of the mesh's points. The brushes reach points within their radius in space, through thin parts too.
  glTF, OBJ, STL and 3MF don't keep weight maps.
- **Normal maps and baking**: the views don't show normal maps (only renders and glTF do). A normal bake looks for the
  detailed surface along the low one's normals within its distance: where that misses (too short a distance, or the
  detail further out), the low surface's own normal is baked. The tangent space is each triangle's own (from its UVs),
  not MikkTSpace, so other programs' renders of the map can show faint seams between triangles. Baking with no
  background layer bakes the foreground's smoothing for use on a flat surface. Occlusion sees the foreground and
  background; curvature is worked out per point; colour takes colour procedurals and UV images through the same map
  only. Faces overlapping in the UV map are baked by the first.
- **Sculpting** moves the mesh's points: it doesn't add any (no dynamic subdivision), so detail needs points there
  first (Subdivide, or a finer Ball). A dab reaches every point within its radius in space, through thin parts too, and
  lands where the mouse's ray first meets the foreground's faces (in the perspective view, or a flat view's). With
  MetaNURBS on, the brushes work on the cage, not the smooth surface shown. The views don't show vertex colours unless
  Show Map is on, and glTF writes a surface's colour map with the intensity baked in.
- **Particles and hair** are geometry made fresh at each frame: particles (but fluids) don't push each other or
  follow forces other than gravity and drag, and a colliding particle meets objects as they are at the frame worked
  out (their bones and morphs then), moved as they move; bounces ignore the speed of what they hit. Puffs shade
  surfaces and each other through the ray tracer's shadow rays, not shadow maps; ambient occlusion doesn't see them,
  and the views draw them as diamonds. Blobs are worked out on a grid of at most 3 million points, coarser when
  particles spread far apart; copies of an object add at most 2 million faces, carried by every n-th particle past
  that. At most 20000 particles are alive at once; an object grows at most 30000 strands. Hair swings with the
  object's motion and its bones (each by its weight at the root's rest place), not its morphs, and strands don't
  collide; hair on a soft body swings with the object alone. Combing is kept by point, in the object's own
  coordinates: on an object bent far by bones, combed hair keeps its unbent way.
- **Fluids** push only (no surface tension, so a thin stream breaks into drops) and a step's push is at most a
  quarter of a particle's size, so particles born much closer than their size spread out rather than burst; they
  meet objects by their centres, as other particles do. Space them about their size apart as they leave (the rate,
  speed and the emitter's size together).
- **Cloth and soft bodies** keep off themselves by their points (with Don't pass through itself: an edge can still
  slip through another edge where points are far apart), meet other objects by their points only (an edge can cut
  through a thin object), and have at most 20000 points. Any change to the scene starts the simulation again from
  its start frame.
- **Surface nodes** are drawn only by the ray tracer: the views, the OpenGL view and glTF, STL and 3MF exports use
  the surface's own settings, and LWO2 files' nodes aren't read. An LWOB surface's graph is at most 64 KB of JSON.
- **Dissolve and compositing**: dissolve mixes shading per hit, not per light sample, and ambient occlusion counts a
  dissolved surface as hiding (1 − dissolve) as much; in the views the selection highlight and points of a dissolved
  object aren't dithered. The views show a sequence texture's base image (renders play the sequence). The background
  image replaces the backdrop for camera rays only (reflections and refraction see the ordinary backdrop) and doesn't
  make the alpha opaque; the foreground is sampled once a pixel, at its centre, and where it's laid the alpha becomes
  w + alpha × (1 − w). Sequences resolve per whole frame. In `.lws` a sequence's offset and loop, and list images
  compositing doesn't use, aren't kept (a save warning says so); `FGDissolve` and the "(sequence)" mark are this
  program's reading of LightWave's files.
- **Live sync**: selection changes aren't sent, and a change to a texture's settings alone doesn't count until another
  change; an AVALightWave that takes more than a second to answer counts as not running until the next change. It holds
  back while a tool is dragged but not while a dialog is open.
- **AI agents (MCP)**: Points and Drag work only with the mouse, so agents use `add_points` and Move instead.
  `undo_scene` can't go back across `new_scene` or `open_scene`, which clear the scene's history.
  `render_animation` does at most 120 frames and 20 million rays a call, so the agent renders a long animation in
  parts and joins them with `make_movie` (Layout's Render Animation window has no such limit). `render` uses a fixed camera rig and
  lights round the object. Only one AVA Modeler per user takes agents at a time. Inside `run_lua`, `undo()` and
  `redo()` aren't allowed (the macro is one undo step) and a macro stops after 30 seconds unless given longer. Texture
  image paths may point outside the working folder (they're only read). The live pipe is tested on Linux; Windows and
  macOS use the same .NET pipe code but haven't been tried.

- **AI Chat**: with Claude it needs your own Anthropic API key and internet access, and your API account pays for it. One
  request pauses every 60 tool calls; with Auto-continue ticked (beside the model, on unless you untick it) it
  carries on by itself, up to 600 calls in all, and without it you say "continue". Stop ends a request at any time. A
  conversation is kept only with Keep chat history ticked (off by default); one interrupted by the app closing
  mid-request opens with its unfinished calls marked as not run. Pictures over the size limits aren't kept, so a
  reopened chat's later requests don't send them. A conversation isn't trimmed: a very long chat grows slower and
  dearer, so start a New Chat for a new job; a chat can't move between providers (the other's opens read-only). The
  Markdown export is for reading, not for opening again. The usage figures are estimates from the tokens the API
  reports and the prices in Setup… (the Anthropic Console has the bill); a request cut off by Stop or an error counts
  what was reported of it, and the budget is checked between requests, so a chat can go a request past it. Claude's files go in
  your Documents folder (the chat's working folder). It's tested against a fake API only; the real API's behaviour
  (and its model names) can change.
- **AI Chat on a local or self-hosted model**: how well it works depends on the model. Small local models use tools
  far less reliably than Claude (wrong arguments, losing track, stopping early) and are best at simple jobs; give
  Ollama a long enough context (`OLLAMA_CONTEXT_LENGTH`), or the tool definitions crowd out the conversation. Pictures
  reach the model only if it's a vision model and the box is ticked; servers differ in what they accept (some take no
  images, or no tool calls while streaming). It's tested against a fake server only, built to the OpenAI Chat
  Completions format; real servers' quirks (Ollama, LM Studio, vLLM, llama.cpp) haven't all been tried. Changing
  provider starts a new chat. A model that writes its thinking into the reply as `<think>` text (qwen3 on older
  Ollama versions) shows that text in the chat; a separate reasoning field is ignored.

## About and licence

AVA Modeler © 2026 Lonnie Watson, under the [MIT License](LICENSE).

LightWave is a trademark of its current owner, LightWave Digital. AVA Modeler is an independent project inspired by
classic LightWave Modeler; it isn't affiliated with or endorsed by its owners. It reads and writes the classic object
and scene formats for compatibility. Lua support uses MoonSharp; polygon triangulation uses LibTessDotNet; the slicer's polygon offsetting and clipping
uses Clipper2 (Angus Johnson, Boost Software License); the views
use Avalonia, SkiaSharp and Silk.NET.
