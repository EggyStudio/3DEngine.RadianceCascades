# How light is swept through the field

This page explains `rc_sweep.slang`, which works out where the light of a scene goes, how it bounces
and what a surface anywhere takes of it. The scene field gives it the surfaces, as distances in
cells, in cascades about the eye, each with cells twice as wide as the one before's.

## The idea

Light goes along a fixed set of ways, 24, 48 or 96 of them, the same in every cell. To know the
light in a cell along one way it is enough to know the light in the cells before it, so one pass
over the cells, from the side the light comes from to the far one, carries it across the whole
scene.

```
      slice before   slice worked
     +------------+
     |     A      |
     +------------+------------+
     |     B      |    cell    |   light goes right and a little down
     +------------+------------+
```

A way's line through the cell's middle crosses the slice before between A and B, and the cell takes
the light of both, each by how near the line passes. In three dimensions they are four cells
(`sweepCell`). Where a surface stands between the cell and one of the four, that one's light is
stopped, and the light the surface sends stands in for it. That one rule gives shadows, light
through doors and the light of walls. A surface sends none behind itself. Along a way it looks away
from, the cells left open stand in by their shares.

Nothing is drawn at random, so two runs give the same light and none of it flickers.

## What a cell keeps

| Buffer | Holds | Written by |
|---|---|---|
| `stops` | A bit for each of the 26 steps to the cells about it that a surface stops, and a bit where its middle lies in a surface | `sweepWalls`, then `sweepStops` |
| `sent` | The light the surface by it sends into it, in one uint for each set of the ways | `sendLight` |
| `taken` | The light that passed it toward each of the six axes, in two uints each, for each set of the ways | `sweepBlock` |
| `total` | The sum of the sets in one uint for each axis, which a pixel reads | `sumSets` |

The light along each way is not kept in a cell. A thread group holds one way's light for one block
of 8 cells a side while it works it, and only what leaves the block's faces is stored (`passed`).
`SweepShape` counts every buffer, and its `Bytes` come to 104 MB for four cascades of 64 cells a
side at 24 ways, 159 MB at 48 and 270 MB at 96.

## A turn

A cascade reads the next coarser one alone, so two that lie apart can be worked at once, in the
same waves. In a round of 2 turns the second and fourth have one and the first and third the other.
In a round of 4 each has its own, the coarsest first. An engine works a turn a frame or both of a
round of 2, so one, two or four cascades by what a frame can spend, and the light at rest is the
same.

A turn carries light along 24 of the ways, one set, and the next turn of the cascade along the next
set. So more ways cost a frame nothing and take longer to answer a change, four rounds at 96 ways
where 24 take one.

1. Where the field changed, `sweepWalls` reads which steps a surface stops and `sweepStops` puts a
   cell's 26 together from its own and its neighbors'.
2. `sendLight` works out what each surface sends, its own light from the engine (`ISweepSurfaces`)
   and its color's share of the light that reached it in its cascade's last turn, along that turn's
   set alone, which stands for all of them. So light bounces once more each turn of a cascade, with
   no count of bounces set anywhere, and a lamp put out stops lighting the surfaces once one set was
   swept without it.
3. `sweepBlock` carries the light. A block is worked along a way once the blocks before it have
   been, so the blocks go in waves, 22 for a cascade of 64 cells, with a barrier between. Blocks of
   one wave pass nothing to each other and run side by side. Light crosses the cascade within the
   turn.
4. `sumSets` adds the sets up into the light a pixel reads. A surface reads `taken` itself, whose
   steps are finer.

At its edge a cascade takes the light the next coarser one carried there in the turn before. The
step over that edge is read in both cascades and stopped where either finds a surface, since a wall
along the edge may be whole in one of them alone.

## What a pixel reads

`lightOnto` gives a pixel its light, toward the normal the pixel is shaded with, out of two reads,
half a cell off the pixel's face and a cell farther out. `lightAlongBoth` gives it out of the same
two reads toward a second way as well, the one the pixel's view is mirrored along. Each read lies
between the middles of eight cells and mixes their light by how near each middle is, and the light
goes on in a straight line from the two to the face itself.

A cell holds the light onto six faces, one that looks up each axis and one that looks down it, and a
pixel's face may lie between them. What a face takes over what its back does is the light's flow
along its normal, which the six hold whole, and what both its sides take alike is mixed from the
three axes by the squares of its normal (`lightOnFace`). That has a small lamp's light whole but
falls short where other light comes from behind the face. There the three sides the face looks to,
by the same squares, are the greater, and the pixel takes the greater of the two (`lightOnPixel`).

```
     face      near read      far read
      |            a              b
      |
   a + (a - b) / 2                on a face in line with the cells
```

The near read alone would be the light half a cell before the wall, and a coarse cell is wide, so by
a ledge or a strip of sun it is another light than the wall's. Each read changes evenly along a
wall, and so does the line through them. One group of eight cells carried on past itself would step
on a slanted wall, wherever the next group takes over.

Beside a small bright thing the light falls so fast toward the wall that the line would end at no
light or under it. Where the light falls it ends on a curve in the line's place, `a * a / (a - d)`
with `d` the line's change from `a` to the face. The curve leaves `a` by the line's slope and never
comes to 0.

The cells a surface stands before are passed over, so no light comes through a wall. The open ones
stand in for them, and the read then lies elsewhere than the line has it, so the line counts for
less by the share of each read that is open.

One cell says which are open, by its stops. It has to be clear of every wall, since a cell whose
middle lies in one sees nothing.

```
     | second wall
     |  x         the cell out along the normal, its middle in the second wall
     |     o      the cell the pushed point lies in, clear of both
     +------------
       pixel's wall
```

By an edge the cell out along the normal lies in or behind the second wall however far out it is
taken, and a pixel that asked it would read nothing, a dark band along every edge of a room. So the
cell asked holds a point pushed off the second wall too, along the field's slope, twice at the most.
The push picks that cell alone. Were the light read at the pushed point, it would step along a line
where the push sets in.

A point a cell off the face may lie past a sheet that hangs before it, and a push goes on through a
floor that the field, in cells wider than the floor is thick, takes for one above the point. The
cells there hold the far side's light. So the pushes read the field of the place's own cascade, also
where they find a cell of the coarser one. From a pushed point the way back to the face is walked in
steps too short to pass over a surface, and where one lies on it no cell is asked. Nor is one asked
where the pushes off a box have sent the point back through the pixel's own wall. Between walls so
close that no cell is clear, the pixel is told that nothing was read and takes its neighbor's light.
The coarser cascade's cells would not serve, since they see past more walls than the finer one's.

A cascade's light goes over into the next coarser one's between 16 and 21 of its cells from the eye
(`SweepFade`, `SweepReach`). While the field follows the eye that is the eye's distance alone, so
nothing shifts on a wall when a cascade moves. A cascade the eye has run ahead of, by a jump or
under a small budget for the field, is left 30 cells from its middle, before its side
(`SweepTrail`), and one that does not hold the place gives nothing to it.

## When a cascade is worked

A cascade is swept whole or not at all. Each keeps one number, the last turn in which the light its
surfaces send moved by more than `SweepBound`, three quarters of the step the stored value is
rounded to. It is swept in that turn, along the set that light goes along, and along each set once
after the scene changed, the field, a lamp, the sun, the sky or a surface's color, as the engine
says (`SweepPass.changed`). The finer cascades are swept after it for as long, each a turn after the
next coarser one, whose light comes in at its edge. That is one rule, `isDue`.

Its surfaces are asked for their light where it was swept in its last turn or the scene changed. In
a scene at rest nothing is swept and no surface is asked.

The bound lies above half a step because a value rounded to the nearest is up to half a step off,
and two walls lighting each other could otherwise trade one step forever. `taken` has two uints for
the same reason, since a surface reads it and coarser steps there would come back as whole steps of
the light it sends.

## When the eye moves

A cascade follows the eye by 16 of its cells at a time (`SceneFieldPlan.SnapCells`), two of its
blocks and one of the next coarser cascade's, so its sides lie along the sides of coarser blocks. A
cell is kept at its place in the world, wrapped at the cascade's side (`storedIndex`). One that
stays in the cascade keeps its light where it is, and one that comes in takes the place of one that
left. The light kept there is not its own, so in the cascade's first turn it takes that of the
coarser cascade's cell about it (`takeCoarser`), which stands until the sweep has gone along each
set. The coarsest cascade has no coarser one, so there it takes the light of the nearest cell that
stayed, or none after a jump that left no cell in the cascade.

A cascade moves in its own turn alone. The next coarser one has the turn before, in which it keeps
the light at the edge of the place the finer one is about to take, so the engine says a turn ahead
where a cascade will lie (`cornerOf`). A move is a change of the scene, after which every cascade is
swept along every set.

## What it leaves out

- A surface past the coarsest cascade stops nothing, a thin one right at its side among them. The
  engine gives the light that comes in from there (`entering`).
- Light goes along the volume's ways alone and spreads a little at each slice, so a small lamp's
  light can show as streaks along the ways, and shadows soften with distance.
- A mirror's reflection needs one way seen sharply, which the volume does not hold.
