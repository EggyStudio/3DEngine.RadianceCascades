# The ladder of merges

Measured on 2026-12-16 on the tree of 0450bd8 with the changes committed beside it, every merge the
passes take by name (`IMerge`) run over 11 scenes on the CPU at 2 configurations, as `dotnet test
RadianceCascades.Tests` writes it with `RC_LADDER` naming this file. The module's configuration is
its tests' chain of four levels in one cascade of the field of 64 cells of 0.25. An engine's is one
an engine binds the passes at, five levels of 8 probes a side every 8 cells of the field's five
cascades of 64 cells from 0.125, the finest two traced at 16 texels a side and read at 8, every ray
from its probe to four times its spacing but the last two's to the field's diagonal, each point
gathered from the finest level about it.

That command ran under `systemd-run --user --scope -p MemoryMax=24G` on 16 threads in 3 hours
and 50 minutes. Every row reads as in the merges' reading on the tree of 6a56406 and the cones' on
the tree of ec9ca86, the split store taking a way's texel by a polynomial in place of the
concentric map's angle (`splitSquareOf`). The split store's rows and its walk's were read again
on the tree of d11a434 with a part's start held at origin's height off the point's surface on
either side (`splitPartStart`), by a test not committed that runs the ladder's split loop and reads
the rows of d11a434 itself as this file gave them to the last digit. The ladder asks for no seed,
so its light reads the same on the tree of 1ff08e1.

Each merge runs to a steady state of the bounce. A round runs the whole chain with every hit taking
its surface's own light and what the surface reflects of the light the probes gave it the round
before, gathered at a cell of a grid over the scene's surfaces, every surface reflecting 0.5 of it
but a black one and the lintel's room's 0.352, and nothing kept past that one round. The light
traced to the points follows the same rounds over the same cells by tracing alone. Each loop stops
at the first round that changes its points' light by under a hundredth, or at the 40th.

A part of a scene is read as the light its points take over the light traced to them, after one
gather and at the steady state, and its distance is the steady state's ratio's logarithm taken
whole, 0.105 a tenth over or under. A part the scene sets as shaded, one that takes of a lamp's
light only what the lit surfaces about it send back, as the shadow and the wall's back behind the
thin wall beside a lamp, or one whose traced light on the mean is under 0.02 of the scene's lit
light, the light traced on the mean over the points of its parts not so read, is read instead as its
light on the mean as a share of the lit light, with the trace's own share beside it, and has no
distance, since a ratio against a trace near none would stand for the whole ladder's mean. The gain
a round is the change a loop's last round makes over the change of the round before, the factor a
bounce multiplies an error by. The leak is the most at the steady state of the light the dark room
takes through a wall of one cell beside the lit one and of a part read as a share, each as a share
of the scene's lit light. The cost is a texel's steps past its ray's end, the per-probe stage's
steps among them, and its reads of the probes above, a texel's light, its share of the sky or a
reach texel, on the mean over every level's texels. A merge stands above another at a configuration
where it is nearer on the mean and no worse in its worst part, its leak and its steps and reads
together, over the 10 scenes, and the one standing above every other at every configuration is the
default. The last scene is held out of the standing and read apart, since no merge is tuned on it.

## Standing

| Configuration | Merge | Mean distance | Worst part | Leak | Steps a texel | Reads a texel | Most gain a round | Stands above | Held out, mean and worst |
|---|---|---|---|---|---|---|---|---|---|
| the module's | at the ray's end, `MergeAtRayEnd` | 0.110 | 0.440 | 5.46177 | 1.0 | 6.5 | 0.501 | by reach sight, about its own probe | 0.062 and 0.075 |
| the module's | by reach sight, `MergeByReachSight` | 0.113 | 0.472 | 5.46386 | 1.1 | 6.9 | 0.501 | none | 0.095 and 0.173 |
| the module's | about its own probe, `MergeAboutProbe` | 0.179 | 0.770 | 5.46339 | 0.0 | 7.6 | 0.501 | none | 0.095 and 0.200 |
| the module's | by marched sight, `MergeByMarchedSight` | 0.455 | 1.787 | 5.45432 | 1.0 | 6.6 | 0.475 | none | 0.241 and 0.383 |
| an engine's | at the ray's end, `MergeAtRayEnd` | 0.125 | 0.719 | 3.29763 | 0.6 | 15.1 | 0.501 | by reach sight, about its own probe | 0.055 and 0.069 |
| an engine's | by reach sight, `MergeByReachSight` | 0.135 | 0.719 | 3.29930 | 2.2 | 15.9 | 0.501 | none | 0.061 and 0.094 |
| an engine's | about its own probe, `MergeAboutProbe` | 0.244 | 0.720 | 3.30196 | 0.0 | 16.9 | 0.501 | none | 0.095 and 0.190 |
| an engine's | by marched sight, `MergeByMarchedSight` | 0.299 | 0.837 | 3.29923 | 1.4 | 13.4 | 0.497 | none | 0.137 and 0.232 |

No merge stands above every other at every configuration, so the default stays the merge at the ray's end, `MergeAtRayEnd`.

## Each scene

| Configuration | Scene | Merge | Each part's ratio after one gather | Each part's ratio at the steady state | Rounds | Gain a round | Mean distance | Worst part | Leak | Steps a texel | Reads a texel |
|---|---|---|---|---|---|---|---|---|---|---|---|
| the module's | a room with a door | at the ray's end, `MergeAtRayEnd` | floor 0.980, walls 1.009, ceiling 1.023 | floor 0.970, walls 0.981, ceiling 0.960 | 7 | 0.495 | 0.030 | 0.040 |  | 0.8 | 4.6 |
| the module's | a room with a door | by reach sight, `MergeByReachSight` | floor 0.970, walls 1.060, ceiling 1.006 | floor 0.973, walls 1.013, ceiling 0.964 | 7 | 0.494 | 0.026 | 0.037 |  | 0.9 | 4.6 |
| the module's | a room with a door | by marched sight, `MergeByMarchedSight` | floor 0.899, walls 0.878, ceiling 0.901 | floor 0.847, walls 0.817, ceiling 0.826 | 7 | 0.471 | 0.187 | 0.202 |  | 0.9 | 4.8 |
| the module's | a room with a door | about its own probe, `MergeAboutProbe` | floor 0.939, walls 1.088, ceiling 1.059 | floor 0.967, walls 1.028, ceiling 0.990 | 7 | 0.493 | 0.024 | 0.034 |  | 0.0 | 5.1 |
| the module's | a closed box with one lamp | at the ray's end, `MergeAtRayEnd` | floor 1.001, walls 0.570 | floor 0.943, walls 0.644 | 7 | 0.501 | 0.249 | 0.440 |  | 1.2 | 4.7 |
| the module's | a closed box with one lamp | by reach sight, `MergeByReachSight` | floor 1.230, walls 0.775 | floor 1.203, walls 0.871 | 7 | 0.501 | 0.161 | 0.185 |  | 1.0 | 5.5 |
| the module's | a closed box with one lamp | by marched sight, `MergeByMarchedSight` | floor 1.230, walls 0.775 | floor 1.075, walls 0.737 | 6 | 0.415 | 0.189 | 0.305 |  | 1.0 | 5.2 |
| the module's | a closed box with one lamp | about its own probe, `MergeAboutProbe` | floor 1.230, walls 0.618 | floor 1.110, walls 0.708 | 7 | 0.501 | 0.225 | 0.346 |  | 0.0 | 6.2 |
| the module's | a lit room beside a dark one through a wall of one cell | at the ray's end, `MergeAtRayEnd` | lit floor 0.960, lit walls 0.919 | lit floor 0.958, lit walls 0.941 | 7 | 0.500 | 0.052 | 0.061 | 0.00000 | 1.0 | 3.9 |
| the module's | a lit room beside a dark one through a wall of one cell | by reach sight, `MergeByReachSight` | lit floor 0.962, lit walls 0.942 | lit floor 0.962, lit walls 0.955 | 7 | 0.500 | 0.043 | 0.046 | 0.00000 | 1.0 | 4.7 |
| the module's | a lit room beside a dark one through a wall of one cell | by marched sight, `MergeByMarchedSight` | lit floor 0.924, lit walls 0.869 | lit floor 0.883, lit walls 0.836 | 7 | 0.475 | 0.152 | 0.179 | 0.00000 | 1.0 | 4.6 |
| the module's | a lit room beside a dark one through a wall of one cell | about its own probe, `MergeAboutProbe` | lit floor 0.953, lit walls 0.907 | lit floor 0.953, lit walls 0.933 | 7 | 0.500 | 0.059 | 0.069 | 0.00000 | 0.0 | 5.2 |
| the module's | a room under a lintel | at the ray's end, `MergeAtRayEnd` | by the opening 0.916, between 0.980, deepest 0.916 | by the opening 0.718, between 0.778, deepest 0.730 | 4 | 0.300 | 0.299 | 0.332 |  | 2.0 | 18.4 |
| the module's | a room under a lintel | by reach sight, `MergeByReachSight` | by the opening 1.125, between 0.976, deepest 0.669 | by the opening 0.885, between 0.800, deepest 0.624 | 4 | 0.292 | 0.273 | 0.472 |  | 2.3 | 20.1 |
| the module's | a room under a lintel | by marched sight, `MergeByMarchedSight` | by the opening 0.334, between 0.187, deepest 0.149 | by the opening 0.284, between 0.192, deepest 0.167 | 5 | 0.278 | 1.566 | 1.787 |  | 1.6 | 17.9 |
| the module's | a room under a lintel | about its own probe, `MergeAboutProbe` | by the opening 0.911, between 1.218, deepest 1.111 | by the opening 0.761, between 1.025, deepest 1.013 | 4 | 0.273 | 0.104 | 0.273 |  | 0.0 | 22.5 |
| the module's | an open box under a sky | at the ray's end, `MergeAtRayEnd` | floor 1.048, walls 0.694 | floor 1.018, walls 0.717 | 6 | 0.405 | 0.175 | 0.332 |  | 1.2 | 6.1 |
| the module's | an open box under a sky | by reach sight, `MergeByReachSight` | floor 1.278, walls 0.726 | floor 1.121, walls 0.741 | 6 | 0.393 | 0.207 | 0.300 |  | 1.0 | 6.4 |
| the module's | an open box under a sky | by marched sight, `MergeByMarchedSight` | floor 0.276, walls 0.686 | floor 0.381, walls 0.577 | 5 | 0.329 | 0.758 | 0.965 |  | 1.1 | 6.0 |
| the module's | an open box under a sky | about its own probe, `MergeAboutProbe` | floor 1.422, walls 0.766 | floor 1.190, walls 0.768 | 6 | 0.381 | 0.219 | 0.263 |  | 0.0 | 7.1 |
| the module's | a long hall | at the ray's end, `MergeAtRayEnd` | by the opening 0.912, middle 0.945, far end 0.944 | by the opening 0.914, middle 0.948, far end 0.957 | 7 | 0.489 | 0.063 | 0.089 |  | 0.4 | 5.2 |
| the module's | a long hall | by reach sight, `MergeByReachSight` | by the opening 0.965, middle 0.945, far end 0.943 | by the opening 0.949, middle 0.953, far end 0.959 | 7 | 0.487 | 0.047 | 0.052 |  | 0.8 | 4.4 |
| the module's | a long hall | by marched sight, `MergeByMarchedSight` | by the opening 0.928, middle 0.873, far end 0.849 | by the opening 0.872, middle 0.832, far end 0.806 | 7 | 0.458 | 0.179 | 0.216 |  | 0.8 | 4.9 |
| the module's | a long hall | about its own probe, `MergeAboutProbe` | by the opening 1.120, middle 1.126, far end 0.983 | by the opening 1.053, middle 1.077, far end 1.001 | 7 | 0.482 | 0.042 | 0.074 |  | 0.0 | 4.7 |
| the module's | a vestibule off a sunlit court | at the ray's end, `MergeAtRayEnd` | wall at -z 0.992, wall at +z 0.992, beside the door 1.048, floor 0.911, ceiling 1.068 | wall at -z 0.914, wall at +z 0.914, beside the door 0.965, floor 0.903, ceiling 0.882 | 6 | 0.445 | 0.088 | 0.126 |  | 0.9 | 4.7 |
| the module's | a vestibule off a sunlit court | by reach sight, `MergeByReachSight` | wall at -z 1.106, wall at +z 1.106, beside the door 1.348, floor 0.927, ceiling 1.092 | wall at -z 0.995, wall at +z 0.995, beside the door 1.134, floor 0.943, ceiling 0.917 | 6 | 0.441 | 0.056 | 0.126 |  | 0.9 | 4.7 |
| the module's | a vestibule off a sunlit court | by marched sight, `MergeByMarchedSight` | wall at -z 0.804, wall at +z 0.804, beside the door 0.405, floor 0.824, ceiling 0.963 | wall at -z 0.693, wall at +z 0.693, beside the door 0.456, floor 0.760, ceiling 0.735 | 6 | 0.415 | 0.420 | 0.786 |  | 1.0 | 4.9 |
| the module's | a vestibule off a sunlit court | about its own probe, `MergeAboutProbe` | wall at -z 1.354, wall at +z 1.354, beside the door 1.666, floor 1.060, ceiling 1.365 | wall at -z 1.177, wall at +z 1.176, beside the door 1.362, floor 1.087, ceiling 1.092 | 6 | 0.426 | 0.161 | 0.309 |  | 0.0 | 5.3 |
| the module's | a court lit in a strip between arcades | at the ray's end, `MergeAtRayEnd` | low wall 1.183, high wall 1.488 | low wall 1.000, high wall 1.027 | 5 | 0.445 | 0.014 | 0.027 |  | 1.2 | 6.1 |
| the module's | a court lit in a strip between arcades | by reach sight, `MergeByReachSight` | low wall 1.082, high wall 1.311 | low wall 0.925, high wall 0.895 | 5 | 0.456 | 0.095 | 0.111 |  | 1.1 | 6.7 |
| the module's | a court lit in a strip between arcades | by marched sight, `MergeByMarchedSight` | low wall 0.490, high wall 0.937 | low wall 0.409, high wall 0.569 | 5 | 0.409 | 0.728 | 0.893 |  | 1.1 | 6.2 |
| the module's | a court lit in a strip between arcades | about its own probe, `MergeAboutProbe` | low wall 0.634, high wall 1.552 | low wall 0.530, high wall 0.997 | 5 | 0.390 | 0.319 | 0.635 |  | 0.0 | 7.5 |
| the module's | a wall under a lamp | at the ray's end, `MergeAtRayEnd` | top left 0.990, top middle 1.429, top right 0.990, bottom left 0.850, bottom middle 0.840, bottom right 0.850 | top left 1.031, top middle 1.381, top right 1.036, bottom left 0.992, bottom middle 0.928, bottom right 0.999 | 6 | 0.489 | 0.079 | 0.323 |  | 0.8 | 4.8 |
| the module's | a wall under a lamp | by reach sight, `MergeByReachSight` | top left 1.091, top middle 1.336, top right 1.095, bottom left 0.571, bottom middle 0.884, bottom right 0.817 | top left 1.038, top middle 1.271, top right 1.059, bottom left 0.721, bottom middle 0.934, bottom right 0.909 | 6 | 0.485 | 0.138 | 0.328 |  | 0.9 | 4.7 |
| the module's | a wall under a lamp | by marched sight, `MergeByMarchedSight` | top left 1.079, top middle 1.294, top right 1.083, bottom left 0.569, bottom middle 0.884, bottom right 0.814 | top left 0.993, top middle 1.221, top right 1.013, bottom left 0.674, bottom middle 0.905, bottom right 0.860 | 6 | 0.458 | 0.144 | 0.395 |  | 0.9 | 4.9 |
| the module's | a wall under a lamp | about its own probe, `MergeAboutProbe` | top left 0.869, top middle 1.200, top right 0.871, bottom left 0.431, bottom middle 0.775, bottom right 0.579 | top left 0.847, top middle 1.138, top right 0.862, bottom left 0.599, bottom middle 0.824, bottom right 0.723 | 6 | 0.488 | 0.246 | 0.512 |  | 0.0 | 5.2 |
| the module's | a floor behind a thin wall beside a lamp | at the ray's end, `MergeAtRayEnd` | the shadow's middle 5.47058 of the lit light, traced 0.00000, the shadow's edge 4.30326 of the lit light, traced 0.00000, the floor past it 0.882, the wall's back 0.00000 of the lit light, traced 0.00000 | the shadow's middle 5.46177 of the lit light, traced 0.00473, the shadow's edge 4.29544 of the lit light, traced 0.00359, the floor past it 0.879, the wall's back 0.49682 of the lit light, traced 0.06387 | 4 | 0.068 | 0.129 | 0.129 | 5.46177 | 0.6 | 7.1 |
| the module's | a floor behind a thin wall beside a lamp | by reach sight, `MergeByReachSight` | the shadow's middle 5.47058 of the lit light, traced 0.00000, the shadow's edge 4.30326 of the lit light, traced 0.00000, the floor past it 0.882, the wall's back 0.00000 of the lit light, traced 0.00000 | the shadow's middle 5.46386 of the lit light, traced 0.00473, the shadow's edge 4.29709 of the lit light, traced 0.00359, the floor past it 0.879, the wall's back 0.49572 of the lit light, traced 0.06387 | 4 | 0.068 | 0.129 | 0.129 | 5.46386 | 0.9 | 7.0 |
| the module's | a floor behind a thin wall beside a lamp | by marched sight, `MergeByMarchedSight` | the shadow's middle 5.46127 of the lit light, traced 0.00000, the shadow's edge 4.16343 of the lit light, traced 0.00000, the floor past it 0.463, the wall's back 0.00000 of the lit light, traced 0.00000 | the shadow's middle 5.45432 of the lit light, traced 0.00473, the shadow's edge 4.15813 of the lit light, traced 0.00359, the floor past it 0.462, the wall's back 0.43988 of the lit light, traced 0.06387 | 4 | 0.066 | 0.772 | 0.772 | 5.45432 | 0.9 | 6.5 |
| the module's | a floor behind a thin wall beside a lamp | about its own probe, `MergeAboutProbe` | the shadow's middle 5.46127 of the lit light, traced 0.00000, the shadow's edge 4.16343 of the lit light, traced 0.00000, the floor past it 0.463, the wall's back 0.00000 of the lit light, traced 0.00000 | the shadow's middle 5.46339 of the lit light, traced 0.00473, the shadow's edge 4.16504 of the lit light, traced 0.00359, the floor past it 0.463, the wall's back 0.44058 of the lit light, traced 0.06387 | 4 | 0.067 | 0.770 | 0.770 | 5.46339 | 0.0 | 7.3 |
| the module's | held out, a room with a roof window and a pillar | at the ray's end, `MergeAtRayEnd` | floor 1.073, walls 1.064, ceiling 1.082, pillar 1.047 | floor 1.065, walls 1.060, ceiling 1.078, pillar 1.050 | 7 | 0.492 | 0.062 | 0.075 |  | 0.8 | 4.7 |
| the module's | held out, a room with a roof window and a pillar | by reach sight, `MergeByReachSight` | floor 1.336, walls 1.028, ceiling 1.093, pillar 1.020 | floor 1.189, walls 1.057, ceiling 1.106, pillar 1.051 | 7 | 0.490 | 0.095 | 0.173 |  | 0.9 | 4.6 |
| the module's | held out, a room with a roof window and a pillar | by marched sight, `MergeByMarchedSight` | floor 0.581, walls 0.829, ceiling 1.056, pillar 0.883 | floor 0.682, walls 0.770, ceiling 0.896, pillar 0.810 | 7 | 0.459 | 0.241 | 0.383 |  | 0.9 | 4.8 |
| the module's | held out, a room with a roof window and a pillar | about its own probe, `MergeAboutProbe` | floor 1.403, walls 1.104, ceiling 1.031, pillar 0.909 | floor 1.221, walls 1.100, ceiling 1.081, pillar 0.990 | 7 | 0.488 | 0.095 | 0.200 |  | 0.0 | 5.1 |
| an engine's | a room with a door | at the ray's end, `MergeAtRayEnd` | floor 0.982, walls 1.037, ceiling 1.016 | floor 0.997, walls 1.022, ceiling 1.013 | 7 | 0.494 | 0.013 | 0.022 |  | 0.4 | 15.2 |
| an engine's | a room with a door | by reach sight, `MergeByReachSight` | floor 0.968, walls 1.094, ceiling 1.018 | floor 1.004, walls 1.060, ceiling 1.017 | 7 | 0.493 | 0.027 | 0.058 |  | 2.1 | 15.2 |
| an engine's | a room with a door | by marched sight, `MergeByMarchedSight` | floor 0.860, walls 0.899, ceiling 0.945 | floor 0.884, walls 0.895, ceiling 0.913 | 7 | 0.489 | 0.108 | 0.123 |  | 1.3 | 12.4 |
| an engine's | a room with a door | about its own probe, `MergeAboutProbe` | floor 0.831, walls 0.948, ceiling 0.937 | floor 0.885, walls 0.946, ceiling 0.914 | 7 | 0.496 | 0.089 | 0.122 |  | 0.0 | 15.9 |
| an engine's | a closed box with one lamp | at the ray's end, `MergeAtRayEnd` | floor 0.667, walls 0.683 | floor 0.681, walls 0.707 | 7 | 0.501 | 0.366 | 0.385 |  | 0.6 | 11.0 |
| an engine's | a closed box with one lamp | by reach sight, `MergeByReachSight` | floor 0.749, walls 0.644 | floor 0.744, walls 0.700 | 7 | 0.501 | 0.326 | 0.357 |  | 2.0 | 13.4 |
| an engine's | a closed box with one lamp | by marched sight, `MergeByMarchedSight` | floor 0.749, walls 0.556 | floor 0.721, walls 0.618 | 7 | 0.493 | 0.404 | 0.481 |  | 1.3 | 11.2 |
| an engine's | a closed box with one lamp | about its own probe, `MergeAboutProbe` | floor 0.782, walls 0.676 | floor 0.762, walls 0.715 | 7 | 0.501 | 0.304 | 0.336 |  | 0.0 | 14.4 |
| an engine's | a lit room beside a dark one through a wall of one cell | at the ray's end, `MergeAtRayEnd` | lit floor 0.953, lit walls 0.941 | lit floor 0.955, lit walls 0.950 | 7 | 0.500 | 0.049 | 0.052 | 0.00000 | 0.4 | 14.2 |
| an engine's | a lit room beside a dark one through a wall of one cell | by reach sight, `MergeByReachSight` | lit floor 0.961, lit walls 0.941 | lit floor 0.961, lit walls 0.952 | 7 | 0.500 | 0.044 | 0.049 | 0.00000 | 1.9 | 14.4 |
| an engine's | a lit room beside a dark one through a wall of one cell | by marched sight, `MergeByMarchedSight` | lit floor 0.961, lit walls 0.941 | lit floor 0.956, lit walls 0.947 | 7 | 0.497 | 0.050 | 0.054 | 0.00000 | 1.2 | 11.7 |
| an engine's | a lit room beside a dark one through a wall of one cell | about its own probe, `MergeAboutProbe` | lit floor 0.962, lit walls 0.941 | lit floor 0.962, lit walls 0.953 | 7 | 0.500 | 0.043 | 0.048 | 0.00000 | 0.0 | 14.9 |
| an engine's | a room under a lintel | at the ray's end, `MergeAtRayEnd` | by the opening 0.888, between 0.870, deepest 0.983 | by the opening 0.882, between 0.910, deepest 1.011 | 5 | 0.279 | 0.077 | 0.126 |  | 0.9 | 11.6 |
| an engine's | a room under a lintel | by reach sight, `MergeByReachSight` | by the opening 0.892, between 0.946, deepest 0.958 | by the opening 0.873, between 0.950, deepest 0.921 | 5 | 0.281 | 0.090 | 0.135 |  | 2.0 | 12.9 |
| an engine's | a room under a lintel | by marched sight, `MergeByMarchedSight` | by the opening 0.671, between 0.300, deepest 0.344 | by the opening 0.655, between 0.433, deepest 0.509 | 5 | 0.271 | 0.645 | 0.837 |  | 1.3 | 11.2 |
| an engine's | a room under a lintel | about its own probe, `MergeAboutProbe` | by the opening 0.457, between 0.379, deepest 0.408 | by the opening 0.527, between 0.507, deepest 0.589 | 5 | 0.285 | 0.617 | 0.679 |  | 0.0 | 14.2 |
| an engine's | an open box under a sky | at the ray's end, `MergeAtRayEnd` | floor 1.008, walls 0.976 | floor 0.999, walls 0.989 | 6 | 0.407 | 0.006 | 0.011 |  | 0.7 | 13.4 |
| an engine's | an open box under a sky | by reach sight, `MergeByReachSight` | floor 1.073, walls 0.992 | floor 1.031, walls 1.000 | 6 | 0.403 | 0.016 | 0.031 |  | 2.2 | 15.1 |
| an engine's | an open box under a sky | by marched sight, `MergeByMarchedSight` | floor 0.801, walls 0.941 | floor 0.877, walls 0.937 | 6 | 0.412 | 0.098 | 0.131 |  | 1.4 | 13.1 |
| an engine's | an open box under a sky | about its own probe, `MergeAboutProbe` | floor 0.839, walls 0.951 | floor 0.916, walls 0.958 | 6 | 0.418 | 0.065 | 0.087 |  | 0.0 | 16.5 |
| an engine's | a long hall | at the ray's end, `MergeAtRayEnd` | by the opening 0.793, middle 0.932, far end 0.924 | by the opening 0.900, middle 0.938, far end 0.938 | 7 | 0.486 | 0.078 | 0.105 |  | 0.5 | 20.4 |
| an engine's | a long hall | by reach sight, `MergeByReachSight` | by the opening 0.782, middle 0.924, far end 0.922 | by the opening 0.889, middle 0.923, far end 0.933 | 7 | 0.487 | 0.089 | 0.117 |  | 2.5 | 20.0 |
| an engine's | a long hall | by marched sight, `MergeByMarchedSight` | by the opening 0.673, middle 0.890, far end 0.913 | by the opening 0.771, middle 0.887, far end 0.917 | 7 | 0.485 | 0.156 | 0.260 |  | 1.6 | 16.9 |
| an engine's | a long hall | about its own probe, `MergeAboutProbe` | by the opening 0.781, middle 0.925, far end 0.922 | by the opening 0.889, middle 0.922, far end 0.933 | 7 | 0.487 | 0.090 | 0.118 |  | 0.0 | 20.8 |
| an engine's | a vestibule off a sunlit court | at the ray's end, `MergeAtRayEnd` | wall at -z 0.974, wall at +z 0.974, beside the door 1.022, floor 0.915, ceiling 1.020 | wall at -z 0.997, wall at +z 0.997, beside the door 1.003, floor 0.957, ceiling 0.997 | 7 | 0.448 | 0.011 | 0.043 |  | 0.5 | 15.2 |
| an engine's | a vestibule off a sunlit court | by reach sight, `MergeByReachSight` | wall at -z 1.037, wall at +z 1.037, beside the door 1.087, floor 0.883, ceiling 1.037 | wall at -z 1.024, wall at +z 1.023, beside the door 1.047, floor 0.958, ceiling 1.002 | 7 | 0.445 | 0.027 | 0.046 |  | 2.1 | 15.3 |
| an engine's | a vestibule off a sunlit court | by marched sight, `MergeByMarchedSight` | wall at -z 0.543, wall at +z 0.543, beside the door 0.401, floor 0.507, ceiling 0.748 | wall at -z 0.575, wall at +z 0.576, beside the door 0.472, floor 0.577, ceiling 0.685 | 7 | 0.439 | 0.557 | 0.751 |  | 1.3 | 12.6 |
| an engine's | a vestibule off a sunlit court | about its own probe, `MergeAboutProbe` | wall at -z 0.737, wall at +z 0.737, beside the door 0.661, floor 0.600, ceiling 0.851 | wall at -z 0.763, wall at +z 0.763, beside the door 0.708, floor 0.704, ceiling 0.793 | 7 | 0.450 | 0.294 | 0.351 |  | 0.0 | 16.1 |
| an engine's | a court lit in a strip between arcades | at the ray's end, `MergeAtRayEnd` | low wall 1.295, high wall 1.521 | low wall 1.246, high wall 1.366 | 6 | 0.391 | 0.266 | 0.312 |  | 0.9 | 13.1 |
| an engine's | a court lit in a strip between arcades | by reach sight, `MergeByReachSight` | low wall 1.459, high wall 2.047 | low wall 1.357, high wall 1.676 | 6 | 0.380 | 0.411 | 0.516 |  | 2.2 | 15.4 |
| an engine's | a court lit in a strip between arcades | by marched sight, `MergeByMarchedSight` | low wall 0.960, high wall 2.063 | low wall 0.952, high wall 1.696 | 6 | 0.395 | 0.288 | 0.528 |  | 1.4 | 13.8 |
| an engine's | a court lit in a strip between arcades | about its own probe, `MergeAboutProbe` | low wall 0.990, high wall 2.185 | low wall 0.981, high wall 1.726 | 6 | 0.404 | 0.283 | 0.546 |  | 0.0 | 17.2 |
| an engine's | a wall under a lamp | at the ray's end, `MergeAtRayEnd` | top left 1.041, top middle 1.505, top right 1.041, bottom left 0.609, bottom middle 0.766, bottom right 0.609 | top left 1.063, top middle 1.442, top right 1.064, bottom left 0.834, bottom middle 0.874, bottom right 0.837 | 6 | 0.489 | 0.164 | 0.366 |  | 0.3 | 15.4 |
| an engine's | a wall under a lamp | by reach sight, `MergeByReachSight` | top left 1.096, top middle 1.507, top right 1.096, bottom left 0.844, bottom middle 0.795, bottom right 0.882 | top left 1.157, top middle 1.464, top right 1.163, bottom left 1.030, bottom middle 0.929, bottom right 1.062 | 6 | 0.487 | 0.140 | 0.381 |  | 2.1 | 15.5 |
| an engine's | a wall under a lamp | by marched sight, `MergeByMarchedSight` | top left 1.096, top middle 1.507, top right 1.096, bottom left 0.839, bottom middle 0.795, bottom right 0.877 | top left 1.139, top middle 1.457, top right 1.145, bottom left 0.999, bottom middle 0.918, bottom right 1.032 | 6 | 0.479 | 0.127 | 0.377 |  | 1.3 | 12.6 |
| an engine's | a wall under a lamp | about its own probe, `MergeAboutProbe` | top left 1.335, top middle 1.599, top right 1.335, bottom left 0.787, bottom middle 0.838, bottom right 0.825 | top left 1.342, top middle 1.549, top right 1.348, bottom left 1.017, bottom middle 0.978, bottom right 1.050 | 6 | 0.485 | 0.187 | 0.438 |  | 0.0 | 16.1 |
| an engine's | a floor behind a thin wall beside a lamp | at the ray's end, `MergeAtRayEnd` | the shadow's middle 2.50774 of the lit light, traced 0.00000, the shadow's edge 3.34360 of the lit light, traced 0.00000, the floor past it 2.047, the wall's back 0.00000 of the lit light, traced 0.00000 | the shadow's middle 2.47624 of the lit light, traced 0.00473, the shadow's edge 3.29763 of the lit light, traced 0.00359, the floor past it 2.052, the wall's back 0.46749 of the lit light, traced 0.06387 | 3 | 0.085 | 0.719 | 0.719 | 3.29763 | 0.6 | 21.1 |
| an engine's | a floor behind a thin wall beside a lamp | by reach sight, `MergeByReachSight` | the shadow's middle 2.50774 of the lit light, traced 0.00000, the shadow's edge 3.34360 of the lit light, traced 0.00000, the floor past it 2.047, the wall's back 0.01256 of the lit light, traced 0.00000 | the shadow's middle 2.47755 of the lit light, traced 0.00473, the shadow's edge 3.29930 of the lit light, traced 0.00359, the floor past it 2.053, the wall's back 0.48142 of the lit light, traced 0.06387 | 3 | 0.085 | 0.719 | 0.719 | 3.29930 | 2.5 | 21.8 |
| an engine's | a floor behind a thin wall beside a lamp | by marched sight, `MergeByMarchedSight` | the shadow's middle 2.50774 of the lit light, traced 0.00000, the shadow's edge 3.34360 of the lit light, traced 0.00000, the floor past it 2.047, the wall's back 0.01256 of the lit light, traced 0.00000 | the shadow's middle 2.47750 of the lit light, traced 0.00473, the shadow's edge 3.29923 of the lit light, traced 0.00359, the floor past it 2.053, the wall's back 0.47931 of the lit light, traced 0.06387 | 3 | 0.084 | 0.719 | 0.719 | 3.29923 | 1.7 | 18.5 |
| an engine's | a floor behind a thin wall beside a lamp | about its own probe, `MergeAboutProbe` | the shadow's middle 2.50774 of the lit light, traced 0.00000, the shadow's edge 3.34360 of the lit light, traced 0.00000, the floor past it 2.047, the wall's back 0.04987 of the lit light, traced 0.00000 | the shadow's middle 2.47964 of the lit light, traced 0.00473, the shadow's edge 3.30196 of the lit light, traced 0.00359, the floor past it 2.054, the wall's back 0.51608 of the lit light, traced 0.06387 | 3 | 0.084 | 0.720 | 0.720 | 3.30196 | 0.0 | 22.6 |
| an engine's | held out, a room with a roof window and a pillar | at the ray's end, `MergeAtRayEnd` | floor 1.062, walls 1.056, ceiling 1.037, pillar 0.901 | floor 1.065, walls 1.064, ceiling 1.071, pillar 0.974 | 7 | 0.492 | 0.055 | 0.069 |  | 0.3 | 15.5 |
| an engine's | held out, a room with a roof window and a pillar | by reach sight, `MergeByReachSight` | floor 1.033, walls 1.112, ceiling 1.026, pillar 0.902 | floor 1.062, walls 1.098, ceiling 1.078, pillar 0.986 | 7 | 0.491 | 0.061 | 0.094 |  | 2.1 | 15.4 |
| an engine's | held out, a room with a roof window and a pillar | by marched sight, `MergeByMarchedSight` | floor 0.632, walls 0.909, ceiling 1.025, pillar 0.798 | floor 0.793, walls 0.893, ceiling 0.971, pillar 0.840 | 7 | 0.487 | 0.137 | 0.232 |  | 1.3 | 12.7 |
| an engine's | held out, a room with a roof window and a pillar | about its own probe, `MergeAboutProbe` | floor 0.650, walls 0.963, ceiling 1.041, pillar 0.808 | floor 0.827, walls 0.956, ceiling 1.003, pillar 0.868 | 7 | 0.497 | 0.095 | 0.190 |  | 0.0 | 16.1 |

## The traced loop

| Scene | Cells | Rounds | Gain a round |
|---|---|---|---|
| a room with a door | 4852 | 7 | 0.494 |
| a closed box with one lamp | 5768 | 7 | 0.500 |
| a lit room beside a dark one through a wall of one cell | 6372 | 7 | 0.500 |
| a room under a lintel | 4468 | 5 | 0.272 |
| an open box under a sky | 4868 | 6 | 0.408 |
| a long hall | 2392 | 7 | 0.485 |
| a vestibule off a sunlit court | 6202 | 7 | 0.449 |
| a court lit in a strip between arcades | 9048 | 6 | 0.425 |
| a wall under a lamp | 3784 | 6 | 0.488 |
| a floor behind a thin wall beside a lamp | 2782 | 4 | 0.173 |
| held out, a room with a roof window and a pillar | 4052 | 7 | 0.493 |

## The vestibule round by round

Its two walls' light each round over the first round's, traced and by each merge.

| Configuration | Merge | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
|---|---|---|---|---|---|---|---|---|
| every one | traced | 1.000 | 1.498 | 1.729 | 1.834 | 1.880 | 1.901 | 1.911 |
| the module's | at the ray's end, `MergeAtRayEnd` | 1.000 | 1.428 | 1.621 | 1.706 | 1.744 | 1.761 |  |
| the module's | by reach sight, `MergeByReachSight` | 1.000 | 1.408 | 1.590 | 1.670 | 1.705 | 1.720 |  |
| the module's | by marched sight, `MergeByMarchedSight` | 1.000 | 1.383 | 1.544 | 1.610 | 1.637 | 1.648 |  |
| the module's | about its own probe, `MergeAboutProbe` | 1.000 | 1.384 | 1.549 | 1.618 | 1.648 | 1.661 |  |
| an engine's | at the ray's end, `MergeAtRayEnd` | 1.000 | 1.523 | 1.766 | 1.876 | 1.925 | 1.947 | 1.957 |
| an engine's | by reach sight, `MergeByReachSight` | 1.000 | 1.483 | 1.710 | 1.812 | 1.857 | 1.878 | 1.887 |
| an engine's | by marched sight, `MergeByMarchedSight` | 1.000 | 1.550 | 1.819 | 1.940 | 1.993 | 2.017 | 2.027 |
| an engine's | about its own probe, `MergeAboutProbe` | 1.000 | 1.525 | 1.777 | 1.893 | 1.945 | 1.968 | 1.979 |

## On the split probes

The split store, `ProbeLayout.Split`, runs over each scene at each configuration on the field, the
light and the bounce the merges run on, at its default shape with 8,192 slots to its finest pool and
6 cascades on grids fixed in the world, the finest 0.25 apart and each above twice as far, in 530.0
MB. Each round a store anew sees the scene's points and the places of the bounce's cells, runs 64
frames with each hit taking its surface's own light and what the surface reflects of the light the
round before's store gives the hit half a finest spacing off its face, `splitHitLight`, and gathers
at the scene's points, the irradiance the dense passes' gather keeps. Its parts are read as the
merges' are, the dense grid's by the default merge, at the ray's end, beside them, and the store's
probes standing in each cascade at the last round's last frame, the finest asked for at that frame
and the rays a frame each of those takes, a ray a seen point, at the mean.

| Configuration | Merge | Mean distance | Worst part | Leak | Most gain a round | Held out, mean and worst |
|---|---|---|---|---|---|---|
| the module's | the split store's, `mergeSplitCascade` | 0.062 | 0.318 | 0.06353 | 0.506 | 0.004 and 0.009 |
| the module's | at the ray's end, `MergeAtRayEnd` | 0.110 | 0.440 | 5.46177 | 0.501 | 0.062 and 0.075 |
| an engine's | the split store's, `mergeSplitCascade` | 0.075 | 0.442 | 0.05993 | 0.504 | 0.012 and 0.016 |
| an engine's | at the ray's end, `MergeAtRayEnd` | 0.125 | 0.719 | 3.29763 | 0.501 | 0.055 and 0.069 |

| Configuration | Scene | Each part's ratio after one gather | Each part's ratio at the steady state | Rounds | Gain a round | Mean distance | Worst part | Leak | The dense grid's mean and worst | Probes standing by cascade | Asked with no entry by cascade | The finest asked | Rays a probe |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| the module's | a room with a door | floor 1.001, walls 1.009, ceiling 1.000 | floor 0.996, walls 1.003, ceiling 0.993 | 7 | 0.491 | 0.005 | 0.007 |  | 0.030 and 0.040 | 4597, 1262, 327, 85, 24, 8 | 0, 0, 0, 0, 0, 0 | 4597 | 1.1 |
| the module's | a closed box with one lamp | floor 0.880, walls 0.742 | floor 0.803, walls 0.728 | 7 | 0.506 | 0.269 | 0.318 |  | 0.249 and 0.440 | 5525, 1489, 361, 85, 19, 8 | 0, 0, 0, 0, 0, 0 | 5525 | 1.1 |
| the module's | a lit room beside a dark one through a wall of one cell | lit floor 0.952, lit walls 0.954 | lit floor 0.954, lit walls 0.956 | 7 | 0.496 | 0.046 | 0.047 | 0.00001 | 0.052 and 0.061 | 6094, 1665, 406, 100, 20, 8 | 0, 0, 0, 0, 0, 0 | 6094 | 1.1 |
| the module's | a room under a lintel | by the opening 0.963, between 0.919, deepest 0.928 | by the opening 0.998, between 1.013, deepest 1.051 | 5 | 0.255 | 0.021 | 0.050 |  | 0.299 and 0.332 | 4532, 4516, 1176, 272, 64, 24 | 0, 0, 0, 0, 0, 0 | 4532 | 1.0 |
| the module's | an open box under a sky | floor 1.009, walls 0.993 | floor 1.004, walls 0.994 | 6 | 0.408 | 0.005 | 0.006 |  | 0.175 and 0.332 | 4747, 1264, 312, 76, 18, 8 | 0, 0, 0, 0, 0, 0 | 4747 | 1.1 |
| the module's | a long hall | by the opening 1.054, middle 1.019, far end 1.012 | by the opening 1.057, middle 1.035, far end 1.019 | 7 | 0.475 | 0.036 | 0.055 |  | 0.063 and 0.089 | 2242, 629, 183, 48, 8, 4 | 0, 0, 0, 0, 0, 0 | 2242 | 1.1 |
| the module's | a vestibule off a sunlit court | wall at -z 1.033, wall at +z 1.013, beside the door 1.010, floor 1.073, ceiling 1.072 | wall at -z 1.040, wall at +z 1.032, beside the door 1.023, floor 1.055, ceiling 1.088 | 7 | 0.441 | 0.046 | 0.085 |  | 0.088 and 0.126 | 5922, 1602, 379, 108, 36, 8 | 0, 0, 0, 0, 0, 0 | 5922 | 1.1 |
| the module's | a court lit in a strip between arcades | low wall 0.964, high wall 0.973 | low wall 0.963, high wall 0.924 | 6 | 0.423 | 0.058 | 0.079 |  | 0.014 and 0.027 | 8192, 2253, 565, 126, 30, 8 | 181, 0, 0, 0, 0, 0 | 8192 | 1.1 |
| the module's | a wall under a lamp | top left 1.091, top middle 0.889, top right 0.862, bottom left 1.138, bottom middle 0.958, bottom right 0.973 | top left 1.084, top middle 0.915, top right 0.906, bottom left 1.090, bottom middle 0.964, bottom right 0.974 | 6 | 0.488 | 0.070 | 0.099 |  | 0.079 and 0.323 | 3561, 985, 237, 55, 12, 8 | 0, 0, 0, 0, 0, 0 | 3561 | 1.1 |
| the module's | a floor behind a thin wall beside a lamp | the shadow's middle 0.00681 of the lit light, traced 0.00000, the shadow's edge 0.03887 of the lit light, traced 0.00000, the floor past it 0.787, the wall's back 0.00000 of the lit light, traced 0.00000 | the shadow's middle 0.02010 of the lit light, traced 0.00473, the shadow's edge 0.04956 of the lit light, traced 0.00359, the floor past it 0.809, the wall's back 0.06353 of the lit light, traced 0.06387 | 4 | 0.170 | 0.212 | 0.212 | 0.06353 | 0.129 and 0.129 | 2739, 898, 264, 68, 20, 8 | 0, 0, 0, 0, 0, 0 | 2739 | 1.0 |
| the module's | held out, a room with a roof window and a pillar | floor 1.007, walls 1.001, ceiling 0.987, pillar 1.013 | floor 0.997, walls 0.998, ceiling 0.991, pillar 1.002 | 7 | 0.487 | 0.004 | 0.009 |  | 0.062 and 0.075 | 3742, 1043, 256, 60, 16, 8 | 0, 0, 0, 0, 0, 0 | 3742 | 1.1 |
| an engine's | a room with a door | floor 1.005, walls 1.009, ceiling 1.001 | floor 0.998, walls 1.003, ceiling 0.994 | 7 | 0.491 | 0.004 | 0.006 |  | 0.013 and 0.022 | 4598, 1262, 327, 85, 24, 8 | 0, 0, 0, 0, 0, 0 | 4598 | 1.1 |
| an engine's | a closed box with one lamp | floor 0.798, walls 0.745 | floor 0.747, walls 0.719 | 7 | 0.504 | 0.311 | 0.329 |  | 0.366 and 0.385 | 5525, 1489, 361, 85, 19, 8 | 0, 0, 0, 0, 0, 0 | 5525 | 1.1 |
| an engine's | a lit room beside a dark one through a wall of one cell | lit floor 0.952, lit walls 0.953 | lit floor 0.953, lit walls 0.955 | 7 | 0.496 | 0.047 | 0.049 | 0.00001 | 0.049 and 0.052 | 6158, 1665, 406, 100, 20, 8 | 0, 0, 0, 0, 0, 0 | 6158 | 1.1 |
| an engine's | a room under a lintel | by the opening 0.960, between 0.919, deepest 0.928 | by the opening 0.996, between 1.013, deepest 1.050 | 5 | 0.258 | 0.022 | 0.049 |  | 0.077 and 0.126 | 4532, 4516, 1176, 272, 64, 24 | 0, 0, 0, 0, 0, 0 | 4532 | 1.0 |
| an engine's | an open box under a sky | floor 1.009, walls 0.991 | floor 1.003, walls 0.993 | 6 | 0.407 | 0.005 | 0.007 |  | 0.006 and 0.011 | 4747, 1264, 312, 76, 18, 8 | 0, 0, 0, 0, 0, 0 | 4747 | 1.1 |
| an engine's | a long hall | by the opening 1.043, middle 1.021, far end 1.013 | by the opening 1.054, middle 1.039, far end 1.020 | 7 | 0.473 | 0.037 | 0.053 |  | 0.078 and 0.105 | 2304, 629, 183, 48, 8, 4 | 0, 0, 0, 0, 0, 0 | 2304 | 1.1 |
| an engine's | a vestibule off a sunlit court | wall at -z 1.031, wall at +z 1.012, beside the door 1.009, floor 1.086, ceiling 1.074 | wall at -z 1.040, wall at +z 1.032, beside the door 1.024, floor 1.061, ceiling 1.091 | 7 | 0.438 | 0.048 | 0.087 |  | 0.011 and 0.043 | 5922, 1602, 379, 108, 36, 8 | 0, 0, 0, 0, 0, 0 | 5922 | 1.1 |
| an engine's | a court lit in a strip between arcades | low wall 0.963, high wall 0.921 | low wall 0.957, high wall 0.891 | 6 | 0.423 | 0.080 | 0.116 |  | 0.266 and 0.312 | 8192, 2253, 565, 126, 30, 8 | 243, 0, 0, 0, 0, 0 | 8192 | 1.1 |
| an engine's | a wall under a lamp | top left 1.096, top middle 0.896, top right 0.867, bottom left 1.134, bottom middle 0.961, bottom right 0.975 | top left 1.077, top middle 0.912, top right 0.900, bottom left 1.076, bottom middle 0.956, bottom right 0.966 | 6 | 0.486 | 0.071 | 0.105 |  | 0.164 and 0.366 | 3561, 985, 237, 55, 12, 8 | 0, 0, 0, 0, 0, 0 | 3561 | 1.1 |
| an engine's | a floor behind a thin wall beside a lamp | the shadow's middle 0.00064 of the lit light, traced 0.00000, the shadow's edge 0.01989 of the lit light, traced 0.00000, the floor past it 0.639, the wall's back 0.00000 of the lit light, traced 0.00000 | the shadow's middle 0.00840 of the lit light, traced 0.00473, the shadow's edge 0.02795 of the lit light, traced 0.00359, the floor past it 0.643, the wall's back 0.05993 of the lit light, traced 0.06387 | 4 | 0.121 | 0.442 | 0.442 | 0.05993 | 0.719 and 0.719 | 2748, 919, 264, 68, 20, 8 | 0, 0, 0, 0, 0, 0 | 2748 | 1.0 |
| an engine's | held out, a room with a roof window and a pillar | floor 0.992, walls 0.993, ceiling 0.987, pillar 1.007 | floor 0.986, walls 0.988, ceiling 0.984, pillar 0.994 | 7 | 0.491 | 0.012 | 0.016 |  | 0.055 and 0.069 | 3760, 1043, 256, 60, 16, 8 | 0, 0, 0, 0, 0, 0 | 3760 | 1.1 |

## The corridor walked

A corridor along x, 2.5 wide and 3.5 high inside, its walls fixed, under a sun through a gap 2 wide
across its roof and a lamp in the roof beside it, its points on the floor and on one wall from -6 to
6. The eye walks along it in quarter steps, from -8 to 8 at an engine's configuration, the field's
cascades and the levels snapped to their spacing about it, and from -4 to 4 at the module's, its
levels snapped about it in the field's one cascade, which holds still. Each point is gathered from
the finest level about it within half its spacing past its edge probes. The swing is each point's
light at every eye over its mean over the walk, taken whole, and the step each step's change over
that mean, each the worst and the 99th part. At an engine's configuration by reach sight the walk is
read again with the levels and then the field held still about its middle. On the split probes the
store runs 256 frames at the first eye and 4 at each step after, its cascades on grids fixed in the
world, the points it sees the corridor's faces within 16 of the eye along it.

| Configuration | Merge | Held still | Worst swing | Swing at the 99th part | Worst step | Step at the 99th part |
|---|---|---|---|---|---|---|
| the module's | at the ray's end, `MergeAtRayEnd` | nothing | 3.141 | 2.938 | 3.702 | 0.503 |
| the module's | by reach sight, `MergeByReachSight` | nothing | 3.141 | 2.884 | 3.702 | 0.558 |
| the module's | by marched sight, `MergeByMarchedSight` | nothing | 3.637 | 3.299 | 4.304 | 0.656 |
| the module's | about its own probe, `MergeAboutProbe` | nothing | 3.141 | 2.635 | 3.702 | 0.620 |
| an engine's | at the ray's end, `MergeAtRayEnd` | nothing | 3.496 | 2.297 | 3.534 | 1.305 |
| an engine's | by reach sight, `MergeByReachSight` | nothing | 3.594 | 2.466 | 3.558 | 1.299 |
| an engine's | by marched sight, `MergeByMarchedSight` | nothing | 4.870 | 2.934 | 5.190 | 1.348 |
| an engine's | about its own probe, `MergeAboutProbe` | nothing | 3.653 | 2.628 | 3.617 | 1.377 |
| an engine's | by reach sight, `MergeByReachSight` | the levels | 0.631 | 0.246 | 0.692 | 0.084 |
| an engine's | by reach sight, `MergeByReachSight` | the field | 3.633 | 2.437 | 3.601 | 1.311 |
| the module's | the split store's, `mergeSplitCascade` | nothing | 0.011 | 0.006 | 0.005 | 0.003 |
| an engine's | the split store's, `mergeSplitCascade` | nothing | 0.022 | 0.015 | 0.009 | 0.004 |

## The cones by roughness

Measured on 2026-12-16 on the tree of 0450bd8 with the changes committed beside it, the cone a rough
surface reflects read from the cascades by `ConeAtProbes` (`IConeRead`) over 13 scenes, the ladder's
and two of their own, on the CPU at 2 configurations after one gather, as `dotnet test
RadianceCascades.Tests` writes it with `RC_LADDER` naming this file. Each point of a scene reflects
toward an eye 45 degrees off its normal, at each roughness of 0.1, 0.2, 0.3, 0.5, 0.7, 1.0, the lobe
of a GGX surface whose alpha is the roughness squared, and the trace draws the same lobe's ways with
4,096 rays a cone, each taking the light of the surface it meets or the sky's.

A part's difference is the sum over its points of the reading less the trace, taken whole, over the
count of its points times the scene's light, its traced light on the mean over its points at
roughness 1.0, the channels of the red wall's scene summed alike, so a scene whose narrow cones
mostly see nothing is read against the light it holds. The median scene is the median over the
scenes of each one's mean over its parts. The reading less the trace is the same sum signed, over a
scene's points. The trace's own noise is the same difference of half the two halves of its rays,
those of a checkerboard's black squares against its white ones, about how far the trace lies from
the lobe's light. The cone widened is the difference the trace makes at the alpha the read takes,
never under half the width of a texel of the level it reads, against the trace at its own alpha, the
part of the difference the cascades' count of directions makes alone. The leak is the light the dark
room's cones take through the wall of one cell, as a share of the lit room's traced cones. The reads
are a cone's reads of a texel or a reach texel. A mark is the least roughness from which on every
roughness reads within a tenth, and the leak is the dark room's cones' light over the lit room's
light.

| Configuration | Roughness | Mean difference | Median scene | Worst part | Of it the cone widened | The trace's own noise | Reading less the trace | Leak | Reads a point |
|---|---|---|---|---|---|---|---|---|---|
| the module's | 0.1 | 0.608 | 0.263 | 4.785 | 0.399 | 0.000 | +0.191 | 0.00000 | 157 |
| the module's | 0.2 | 0.484 | 0.214 | 4.091 | 0.263 | 0.003 | +0.171 | 0.00000 | 157 |
| the module's | 0.3 | 0.348 | 0.162 | 2.769 | 0.074 | 0.009 | +0.157 | 0.00000 | 157 |
| the module's | 0.5 | 0.411 | 0.147 | 4.171 | 0.000 | 0.017 | +0.157 | 0.00000 | 311 |
| the module's | 0.7 | 0.823 | 0.154 | 14.161 | 0.000 | 0.014 | +0.579 | 0.00000 | 311 |
| the module's | 1.0 | 1.919 | 0.141 | 37.290 | 0.000 | 0.021 | +1.631 | 0.00000 | 311 |
| an engine's | 0.1 | 0.662 | 0.342 | 7.906 | 0.399 | 0.000 | -0.271 | 0.10871 | 164 |
| an engine's | 0.2 | 0.629 | 0.332 | 7.221 | 0.263 | 0.003 | -0.291 | 0.10871 | 164 |
| an engine's | 0.3 | 0.605 | 0.419 | 5.841 | 0.074 | 0.009 | -0.305 | 0.10871 | 164 |
| an engine's | 0.5 | 0.320 | 0.279 | 1.334 | 0.000 | 0.017 | +0.024 | 0.00000 | 95 |
| an engine's | 0.7 | 0.456 | 0.209 | 4.381 | 0.000 | 0.014 | +0.171 | 0.00000 | 95 |
| an engine's | 1.0 | 0.754 | 0.185 | 9.330 | 0.000 | 0.021 | +0.462 | 0.00000 | 95 |

The cones read within a tenth of their trace on the median scene at no roughness of the six at the module's configuration and at no roughness of the six at an engine's, and on the mean over every part at no roughness of the six and at no roughness of the six.

### Each scene's mark

| Scene | From the module's configuration | From an engine's configuration |
|---|---|---|
| a room with a door | 0.3 | 0.5 |
| a closed box with one lamp | none | none |
| a lit room beside a dark one through a wall of one cell | 0.1 | 0.1 |
| a room under a lintel | 1.0 | 1.0 |
| an open box under a sky | none | none |
| a long hall | none | none |
| a vestibule off a sunlit court | 0.5 | 0.7 |
| a court lit in a strip between arcades | none | none |
| a wall under a lamp | none | none |
| a floor behind a thin wall beside a lamp | none | none |
| held out, a room with a roof window and a pillar | none | none |
| a low room lit by a small bright light | none | none |
| a red wall beside a gray floor | 0.3 | 0.5 |

### Each scene's cones

| Configuration | Scene | Roughness | Each part's difference | Each part's reading less its trace | The scene's reading less its trace |
|---|---|---|---|---|---|
| the module's | a room with a door | 0.1 | 0.007, 0.580, 0.006 | +0.007, -0.008, +0.006 | -0.001 |
| the module's | a room with a door | 0.2 | 0.005, 0.335, 0.005 | +0.005, +0.007, +0.005 | +0.006 |
| the module's | a room with a door | 0.3 | 0.005, 0.224, 0.005 | -0.004, +0.047, +0.001 | +0.025 |
| the module's | a room with a door | 0.5 | 0.014, 0.105, 0.007 | -0.005, +0.055, +0.005 | +0.029 |
| the module's | a room with a door | 0.7 | 0.030, 0.066, 0.019 | -0.010, +0.028, +0.015 | +0.016 |
| the module's | a room with a door | 1.0 | 0.057, 0.043, 0.047 | -0.022, +0.019, +0.037 | +0.014 |
| the module's | a closed box with one lamp | 0.1 | 0.394, 1.001 | +0.394, +1.001 | +0.816 |
| the module's | a closed box with one lamp | 0.2 | 0.321, 0.952 | +0.321, +0.938 | +0.750 |
| the module's | a closed box with one lamp | 0.3 | 0.202, 0.872 | +0.096, +0.775 | +0.569 |
| the module's | a closed box with one lamp | 0.5 | 0.256, 0.525 | -0.029, +0.099 | +0.060 |
| the module's | a closed box with one lamp | 0.7 | 0.205, 0.547 | -0.014, -0.256 | -0.182 |
| the module's | a closed box with one lamp | 1.0 | 0.150, 0.572 | +0.001, -0.398 | -0.277 |
| the module's | a lit room beside a dark one through a wall of one cell | 0.1 | 0.002, 0.088 | -0.002, -0.088 | -0.036 |
| the module's | a lit room beside a dark one through a wall of one cell | 0.2 | 0.002, 0.088 | -0.002, -0.088 | -0.036 |
| the module's | a lit room beside a dark one through a wall of one cell | 0.3 | 0.002, 0.088 | -0.002, -0.088 | -0.036 |
| the module's | a lit room beside a dark one through a wall of one cell | 0.5 | 0.010, 0.088 | -0.010, -0.088 | -0.041 |
| the module's | a lit room beside a dark one through a wall of one cell | 0.7 | 0.027, 0.068 | -0.027, -0.068 | -0.044 |
| the module's | a lit room beside a dark one through a wall of one cell | 1.0 | 0.050, 0.048 | -0.050, -0.048 | -0.049 |
| the module's | a room under a lintel | 0.1 | 4.785, 3.214, 1.114 | -2.237, -1.264, +1.114 | -1.034 |
| the module's | a room under a lintel | 0.2 | 4.091, 2.371, 1.020 | -1.551, -0.601, +0.893 | -0.584 |
| the module's | a room under a lintel | 0.3 | 2.769, 1.204, 0.818 | -0.172, +0.338, +0.811 | +0.265 |
| the module's | a room under a lintel | 0.5 | 0.829, 0.450, 0.210 | -0.824, -0.436, -0.209 | -0.525 |
| the module's | a room under a lintel | 0.7 | 0.254, 0.125, 0.095 | -0.254, -0.113, -0.095 | -0.162 |
| the module's | a room under a lintel | 1.0 | 0.116, 0.042, 0.052 | -0.114, -0.033, -0.052 | -0.068 |
| the module's | an open box under a sky | 0.1 | 0.306, 0.220 | +0.306, -0.022 | +0.078 |
| the module's | an open box under a sky | 0.2 | 0.219, 0.209 | +0.219, -0.046 | +0.034 |
| the module's | an open box under a sky | 0.3 | 0.102, 0.184 | +0.102, -0.111 | -0.046 |
| the module's | an open box under a sky | 0.5 | 0.048, 0.223 | +0.041, -0.197 | -0.124 |
| the module's | an open box under a sky | 0.7 | 0.032, 0.277 | +0.016, -0.263 | -0.178 |
| the module's | an open box under a sky | 1.0 | 0.021, 0.335 | -0.003, -0.330 | -0.231 |
| the module's | a long hall | 0.1 | 0.178, 0.022, 0.003 | -0.054, +0.022, +0.003 | -0.012 |
| the module's | a long hall | 0.2 | 0.156, 0.022, 0.005 | -0.075, +0.015, -0.001 | -0.023 |
| the module's | a long hall | 0.3 | 0.139, 0.018, 0.021 | -0.134, -0.017, -0.021 | -0.060 |
| the module's | a long hall | 0.5 | 0.204, 0.086, 0.090 | -0.204, -0.086, -0.090 | -0.129 |
| the module's | a long hall | 0.7 | 0.205, 0.117, 0.127 | -0.205, -0.117, -0.127 | -0.152 |
| the module's | a long hall | 1.0 | 0.172, 0.119, 0.132 | -0.172, -0.119, -0.132 | -0.143 |
| the module's | a vestibule off a sunlit court | 0.1 | 2.518, 0.066, 0.531, 0.041, 0.038 | -1.963, +0.007, +0.531, +0.039, +0.033 | -0.251 |
| the module's | a vestibule off a sunlit court | 0.2 | 1.747, 0.050, 0.387, 0.035, 0.033 | -1.393, +0.005, +0.387, +0.033, +0.029 | -0.174 |
| the module's | a vestibule off a sunlit court | 0.3 | 0.812, 0.031, 0.193, 0.020, 0.020 | -0.675, -0.012, +0.186, +0.004, +0.009 | -0.092 |
| the module's | a vestibule off a sunlit court | 0.5 | 0.239, 0.012, 0.096, 0.021, 0.027 | -0.172, -0.004, +0.083, -0.009, +0.023 | -0.017 |
| the module's | a vestibule off a sunlit court | 0.7 | 0.120, 0.011, 0.055, 0.045, 0.060 | -0.090, +0.001, +0.044, -0.044, +0.054 | -0.008 |
| the module's | a vestibule off a sunlit court | 1.0 | 0.062, 0.027, 0.038, 0.087, 0.122 | -0.045, -0.001, +0.029, -0.087, +0.116 | +0.004 |
| the module's | a court lit in a strip between arcades | 0.1 | 2.975, 0.027 | +2.975, +0.027 | +1.501 |
| the module's | a court lit in a strip between arcades | 0.2 | 2.191, 0.023 | +2.191, +0.023 | +1.107 |
| the module's | a court lit in a strip between arcades | 0.3 | 1.611, 0.006 | +1.490, +0.005 | +0.747 |
| the module's | a court lit in a strip between arcades | 0.5 | 0.998, 0.045 | +0.550, +0.045 | +0.298 |
| the module's | a court lit in a strip between arcades | 0.7 | 0.511, 0.166 | +0.324, +0.166 | +0.245 |
| the module's | a court lit in a strip between arcades | 1.0 | 0.324, 0.402 | +0.324, +0.402 | +0.363 |
| the module's | a wall under a lamp | 0.1 | 0.011, 0.632, 0.547, 0.000, 0.011, 0.059 | +0.011, +0.632, +0.533, 0.000, +0.011, +0.059 | +0.208 |
| the module's | a wall under a lamp | 0.2 | 0.011, 0.544, 0.466, 0.000, 0.011, 0.050 | +0.011, +0.544, +0.163, 0.000, +0.011, +0.050 | +0.130 |
| the module's | a wall under a lamp | 0.3 | 0.018, 0.321, 0.717, 0.017, 0.024, 0.022 | -0.006, +0.305, -0.590, -0.017, -0.024, +0.015 | -0.053 |
| the module's | a wall under a lamp | 0.5 | 0.038, 0.604, 0.755, 0.009, 0.029, 0.045 | +0.022, +0.604, -0.697, -0.009, -0.026, -0.020 | -0.021 |
| the module's | a wall under a lamp | 0.7 | 0.079, 0.856, 0.469, 0.025, 0.065, 0.075 | +0.035, +0.856, -0.202, -0.024, -0.045, -0.048 | +0.095 |
| the module's | a wall under a lamp | 1.0 | 0.166, 1.036, 0.322, 0.042, 0.176, 0.081 | +0.086, +1.036, +0.138, -0.003, +0.057, +0.027 | +0.224 |
| the module's | a floor behind a thin wall beside a lamp | 0.1 | 0.318, 0.243, 0.027, 0.000 | +0.318, +0.243, +0.027, 0.000 | +0.174 |
| the module's | a floor behind a thin wall beside a lamp | 0.2 | 0.318, 0.243, 0.027, 0.000 | +0.318, +0.243, +0.027, 0.000 | +0.174 |
| the module's | a floor behind a thin wall beside a lamp | 0.3 | 0.318, 0.243, 0.088, 0.000 | +0.318, +0.243, -0.088, 0.000 | +0.145 |
| the module's | a floor behind a thin wall beside a lamp | 0.5 | 4.171, 3.325, 0.427, 0.000 | +4.171, +3.325, +0.229, 0.000 | +2.279 |
| the module's | a floor behind a thin wall beside a lamp | 0.7 | 14.161, 11.379, 1.624, 0.000 | +14.161, +11.379, +1.538, 0.000 | +7.949 |
| the module's | a floor behind a thin wall beside a lamp | 1.0 | 37.290, 30.518, 5.824, 0.000 | +37.290, +30.518, +5.824, 0.000 | +21.516 |
| the module's | held out, a room with a roof window and a pillar | 0.1 | 0.276, 0.150, 0.723, 0.252 | +0.276, +0.150, +0.058, +0.252 | +0.161 |
| the module's | held out, a room with a roof window and a pillar | 0.2 | 0.167, 0.131, 0.435, 0.170 | +0.167, +0.123, +0.202, +0.150 | +0.151 |
| the module's | held out, a room with a roof window and a pillar | 0.3 | 0.075, 0.109, 0.202, 0.201 | +0.071, +0.082, +0.199, -0.109 | +0.098 |
| the module's | held out, a room with a roof window and a pillar | 0.5 | 0.064, 0.091, 0.166, 0.266 | +0.061, +0.035, +0.155, -0.165 | +0.060 |
| the module's | held out, a room with a roof window and a pillar | 0.7 | 0.064, 0.094, 0.126, 0.228 | +0.063, +0.047, +0.099, -0.041 | +0.059 |
| the module's | held out, a room with a roof window and a pillar | 1.0 | 0.058, 0.096, 0.091, 0.235 | +0.054, +0.068, +0.064, +0.007 | +0.062 |
| the module's | a low room lit by a small bright light | 0.1 | 3.524, 0.019, 0.000 | +3.524, +0.006, 0.000 | +0.825 |
| the module's | a low room lit by a small bright light | 0.2 | 2.960, 0.066, 0.000 | +2.902, -0.054, 0.000 | +0.649 |
| the module's | a low room lit by a small bright light | 0.3 | 2.525, 0.187, 0.000 | +2.372, -0.175, 0.000 | +0.460 |
| the module's | a low room lit by a small bright light | 0.5 | 2.177, 0.400, 0.000 | +1.493, -0.343, 0.000 | +0.165 |
| the module's | a low room lit by a small bright light | 0.7 | 1.553, 0.519, 0.000 | +0.562, -0.446, 0.000 | -0.107 |
| the module's | a low room lit by a small bright light | 1.0 | 1.075, 0.465, 0.000 | +0.127, -0.416, 0.000 | -0.193 |
| the module's | a red wall beside a gray floor | 0.1 | 0.263, 0.226, 0.128 | -0.017, +0.119, +0.005 | +0.061 |
| the module's | a red wall beside a gray floor | 0.2 | 0.215, 0.154, 0.092 | 0.000, +0.072, +0.022 | +0.044 |
| the module's | a red wall beside a gray floor | 0.3 | 0.108, 0.056, 0.045 | +0.034, +0.005, +0.029 | +0.017 |
| the module's | a red wall beside a gray floor | 0.5 | 0.051, 0.037, 0.027 | +0.039, -0.021, +0.021 | +0.003 |
| the module's | a red wall beside a gray floor | 0.7 | 0.034, 0.035, 0.018 | +0.011, -0.025, +0.014 | -0.007 |
| the module's | a red wall beside a gray floor | 1.0 | 0.028, 0.038, 0.016 | -0.006, -0.029, +0.010 | -0.015 |
| an engine's | a room with a door | 0.1 | 0.086, 1.016, 0.005 | +0.086, +0.416, +0.005 | +0.243 |
| an engine's | a room with a door | 0.2 | 0.086, 0.904, 0.005 | +0.085, +0.430, +0.004 | +0.250 |
| an engine's | a room with a door | 0.3 | 0.090, 0.807, 0.005 | +0.076, +0.471, 0.000 | +0.269 |
| an engine's | a room with a door | 0.5 | 0.013, 0.105, 0.010 | -0.006, +0.031, +0.007 | +0.017 |
| an engine's | a room with a door | 0.7 | 0.028, 0.068, 0.020 | -0.009, +0.053, +0.018 | +0.030 |
| an engine's | a room with a door | 1.0 | 0.060, 0.052, 0.050 | -0.022, +0.046, +0.047 | +0.030 |
| an engine's | a closed box with one lamp | 0.1 | 0.197, 0.204 | +0.197, +0.204 | +0.202 |
| an engine's | a closed box with one lamp | 0.2 | 0.135, 0.145 | +0.123, +0.141 | +0.135 |
| an engine's | a closed box with one lamp | 0.3 | 0.154, 0.191 | -0.101, -0.021 | -0.046 |
| an engine's | a closed box with one lamp | 0.5 | 0.477, 0.456 | -0.115, -0.019 | -0.048 |
| an engine's | a closed box with one lamp | 0.7 | 0.541, 0.603 | -0.339, -0.292 | -0.306 |
| an engine's | a closed box with one lamp | 1.0 | 0.391, 0.652 | -0.293, -0.421 | -0.382 |
| an engine's | a lit room beside a dark one through a wall of one cell | 0.1 | 0.000, 0.075 | 0.000, -0.075 | -0.030 |
| an engine's | a lit room beside a dark one through a wall of one cell | 0.2 | 0.000, 0.075 | 0.000, -0.075 | -0.030 |
| an engine's | a lit room beside a dark one through a wall of one cell | 0.3 | 0.000, 0.075 | 0.000, -0.075 | -0.030 |
| an engine's | a lit room beside a dark one through a wall of one cell | 0.5 | 0.012, 0.050 | -0.012, -0.050 | -0.027 |
| an engine's | a lit room beside a dark one through a wall of one cell | 0.7 | 0.031, 0.046 | -0.031, -0.046 | -0.037 |
| an engine's | a lit room beside a dark one through a wall of one cell | 1.0 | 0.055, 0.032 | -0.055, -0.032 | -0.046 |
| an engine's | a room under a lintel | 0.1 | 7.906, 3.748, 0.431 | -7.906, -3.475, +0.084 | -4.247 |
| an engine's | a room under a lintel | 0.2 | 7.221, 3.078, 0.541 | -7.221, -2.813, -0.137 | -3.797 |
| an engine's | a room under a lintel | 0.3 | 5.841, 2.134, 0.613 | -5.841, -1.874, -0.219 | -2.948 |
| an engine's | a room under a lintel | 0.5 | 1.091, 0.446, 0.162 | -1.091, -0.438, -0.154 | -0.612 |
| an engine's | a room under a lintel | 0.7 | 0.403, 0.164, 0.061 | -0.403, -0.162, -0.059 | -0.227 |
| an engine's | a room under a lintel | 1.0 | 0.148, 0.084, 0.033 | -0.147, -0.075, -0.032 | -0.091 |
| an engine's | an open box under a sky | 0.1 | 0.397, 0.231 | +0.397, +0.231 | +0.281 |
| an engine's | an open box under a sky | 0.2 | 0.309, 0.207 | +0.309, +0.207 | +0.238 |
| an engine's | an open box under a sky | 0.3 | 0.193, 0.162 | +0.193, +0.142 | +0.158 |
| an engine's | an open box under a sky | 0.5 | 0.041, 0.245 | +0.008, -0.167 | -0.114 |
| an engine's | an open box under a sky | 0.7 | 0.037, 0.277 | -0.008, -0.258 | -0.182 |
| an engine's | an open box under a sky | 1.0 | 0.028, 0.341 | -0.022, -0.338 | -0.242 |
| an engine's | a long hall | 0.1 | 1.317, 0.574, 0.574 | +0.054, -0.574, -0.574 | -0.350 |
| an engine's | a long hall | 0.2 | 1.342, 0.581, 0.578 | +0.033, -0.581, -0.578 | -0.361 |
| an engine's | a long hall | 0.3 | 1.415, 0.613, 0.597 | -0.027, -0.613, -0.597 | -0.398 |
| an engine's | a long hall | 0.5 | 0.634, 0.117, 0.086 | -0.537, -0.117, -0.086 | -0.256 |
| an engine's | a long hall | 0.7 | 0.561, 0.170, 0.134 | -0.537, -0.170, -0.134 | -0.288 |
| an engine's | a long hall | 1.0 | 0.450, 0.166, 0.153 | -0.450, -0.166, -0.153 | -0.263 |
| an engine's | a vestibule off a sunlit court | 0.1 | 4.373, 0.283, 0.599, 0.053, 0.036 | -4.100, +0.271, +0.599, +0.053, +0.036 | -0.549 |
| an engine's | a vestibule off a sunlit court | 0.2 | 3.657, 0.279, 0.455, 0.048, 0.033 | -3.531, +0.268, +0.455, +0.047, +0.032 | -0.472 |
| an engine's | a vestibule off a sunlit court | 0.3 | 2.872, 0.262, 0.357, 0.055, 0.035 | -2.812, +0.251, +0.255, +0.018, +0.012 | -0.389 |
| an engine's | a vestibule off a sunlit court | 0.5 | 0.676, 0.015, 0.150, 0.038, 0.043 | -0.534, +0.004, -0.067, +0.014, +0.040 | -0.078 |
| an engine's | a vestibule off a sunlit court | 0.7 | 0.250, 0.016, 0.079, 0.036, 0.061 | -0.199, +0.001, +0.001, -0.033, +0.060 | -0.025 |
| an engine's | a vestibule off a sunlit court | 1.0 | 0.117, 0.036, 0.048, 0.078, 0.147 | -0.109, -0.003, +0.010, -0.078, +0.147 | +0.002 |
| an engine's | a court lit in a strip between arcades | 0.1 | 0.287, 0.018 | +0.232, +0.018 | +0.125 |
| an engine's | a court lit in a strip between arcades | 0.2 | 0.736, 0.014 | -0.552, +0.014 | -0.269 |
| an engine's | a court lit in a strip between arcades | 0.3 | 1.260, 0.017 | -1.253, -0.004 | -0.629 |
| an engine's | a court lit in a strip between arcades | 0.5 | 1.063, 0.094 | +1.036, +0.093 | +0.564 |
| an engine's | a court lit in a strip between arcades | 0.7 | 0.771, 0.272 | +0.771, +0.272 | +0.521 |
| an engine's | a court lit in a strip between arcades | 1.0 | 0.798, 0.592 | +0.798, +0.592 | +0.695 |
| an engine's | a wall under a lamp | 0.1 | 0.014, 0.124, 0.187, 0.002, 0.035, 0.077 | +0.014, +0.124, +0.187, +0.002, +0.035, +0.077 | +0.073 |
| an engine's | a wall under a lamp | 0.2 | 0.014, 0.084, 0.309, 0.002, 0.035, 0.067 | +0.014, +0.036, -0.184, +0.002, +0.035, +0.067 | -0.005 |
| an engine's | a wall under a lamp | 0.3 | 0.012, 0.215, 0.936, 0.014, 0.021, 0.034 | -0.003, -0.203, -0.936, -0.014, 0.000, +0.033 | -0.187 |
| an engine's | a wall under a lamp | 0.5 | 0.048, 1.328, 0.991, 0.016, 0.033, 0.091 | +0.040, +1.328, -0.195, -0.015, -0.014, -0.085 | +0.176 |
| an engine's | a wall under a lamp | 0.7 | 0.094, 1.189, 0.605, 0.053, 0.082, 0.172 | +0.071, +1.189, -0.125, -0.052, -0.046, -0.154 | +0.147 |
| an engine's | a wall under a lamp | 1.0 | 0.228, 1.393, 0.443, 0.110, 0.182, 0.141 | +0.166, +1.393, +0.263, -0.092, +0.003, -0.062 | +0.279 |
| an engine's | a floor behind a thin wall beside a lamp | 0.1 | 0.000, 0.000, 0.000, 2.460 | 0.000, 0.000, 0.000, +2.460 | +0.410 |
| an engine's | a floor behind a thin wall beside a lamp | 0.2 | 0.000, 0.000, 0.000, 2.460 | 0.000, 0.000, 0.000, +2.460 | +0.410 |
| an engine's | a floor behind a thin wall beside a lamp | 0.3 | 0.000, 0.000, 0.115, 2.460 | 0.000, 0.000, -0.115, +2.460 | +0.381 |
| an engine's | a floor behind a thin wall beside a lamp | 0.5 | 1.000, 1.334, 0.456, 0.000 | +1.000, +1.334, +0.456, 0.000 | +0.781 |
| an engine's | a floor behind a thin wall beside a lamp | 0.7 | 3.286, 4.381, 2.217, 0.000 | +3.286, +4.381, +2.217, 0.000 | +2.745 |
| an engine's | a floor behind a thin wall beside a lamp | 1.0 | 6.998, 9.330, 6.144, 0.000 | +6.998, +9.330, +6.144, 0.000 | +6.201 |
| an engine's | held out, a room with a roof window and a pillar | 0.1 | 0.081, 0.577, 0.702, 0.008 | -0.033, +0.501, -0.591, -0.008 | +0.121 |
| an engine's | held out, a room with a roof window and a pillar | 0.2 | 0.177, 0.562, 0.512, 0.110 | -0.142, +0.474, -0.447, -0.110 | +0.111 |
| an engine's | held out, a room with a roof window and a pillar | 0.3 | 0.256, 0.572, 0.480, 0.368 | -0.238, +0.433, -0.450, -0.368 | +0.058 |
| an engine's | held out, a room with a roof window and a pillar | 0.5 | 0.131, 0.103, 0.096, 0.183 | +0.057, +0.038, +0.070, -0.138 | +0.043 |
| an engine's | held out, a room with a roof window and a pillar | 0.7 | 0.079, 0.090, 0.087, 0.172 | +0.061, +0.051, +0.061, -0.053 | +0.051 |
| an engine's | held out, a room with a roof window and a pillar | 1.0 | 0.058, 0.112, 0.067, 0.200 | +0.052, +0.087, +0.045, +0.176 | +0.073 |
| an engine's | a low room lit by a small bright light | 0.1 | 0.038, 0.020, 0.000 | -0.038, -0.020, 0.000 | -0.020 |
| an engine's | a low room lit by a small bright light | 0.2 | 0.659, 0.080, 0.000 | -0.659, -0.080, 0.000 | -0.197 |
| an engine's | a low room lit by a small bright light | 0.3 | 1.190, 0.202, 0.000 | -1.190, -0.202, 0.000 | -0.385 |
| an engine's | a low room lit by a small bright light | 0.5 | 1.067, 0.390, 0.000 | +0.215, -0.390, 0.000 | -0.158 |
| an engine's | a low room lit by a small bright light | 0.7 | 1.363, 0.527, 0.000 | +0.272, -0.527, 0.000 | -0.218 |
| an engine's | a low room lit by a small bright light | 1.0 | 1.081, 0.503, 0.000 | +0.053, -0.503, 0.000 | -0.256 |
| an engine's | a red wall beside a gray floor | 0.1 | 0.323, 0.639, 0.118 | +0.147, +0.375, -0.051 | +0.223 |
| an engine's | a red wall beside a gray floor | 0.2 | 0.284, 0.567, 0.083 | +0.164, +0.329, -0.033 | +0.206 |
| an engine's | a red wall beside a gray floor | 0.3 | 0.268, 0.459, 0.045 | +0.198, +0.262, -0.027 | +0.180 |
| an engine's | a red wall beside a gray floor | 0.5 | 0.033, 0.064, 0.047 | +0.004, +0.026, +0.044 | +0.025 |
| an engine's | a red wall beside a gray floor | 0.7 | 0.027, 0.035, 0.070 | +0.003, -0.010, +0.069 | +0.012 |
| an engine's | a red wall beside a gray floor | 1.0 | 0.026, 0.038, 0.089 | -0.010, -0.023, +0.087 | +0.006 |
