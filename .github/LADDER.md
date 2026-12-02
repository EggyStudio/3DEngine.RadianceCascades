# The ladder of merges

Measured on 2026-12-02 on the tree of 5be31a8 with the changes committed beside it, every merge the
passes take by name (`IMerge`) run over 11 scenes on the CPU at 2 configurations, as `dotnet test
RadianceCascades.Tests` writes it with `RC_LADDER` naming this file. The module's configuration is
its tests' chain of four levels in one cascade of the field of 64 cells of 0.25. An engine's is one
an engine binds the passes at, five levels of 8 probes a side every 8 cells of the field's five
cascades of 64 cells from 0.125, the finest two traced at 16 texels a side and read at 8, every ray
from its probe to four times its spacing but the last two's to the field's diagonal, each point
gathered from the finest level about it.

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
| the module's | at the ray's end, `MergeAtRayEnd` | 0.093 | 0.332 | 5.46177 | 1.0 | 6.5 | 0.501 | by reach sight, about its own probe | 0.046 and 0.057 |
| the module's | by reach sight, `MergeByReachSight` | 0.104 | 0.472 | 5.46386 | 1.1 | 6.9 | 0.501 | none | 0.081 and 0.160 |
| the module's | about its own probe, `MergeAboutProbe` | 0.172 | 0.770 | 5.46339 | 0.0 | 7.6 | 0.501 | none | 0.080 and 0.186 |
| the module's | by marched sight, `MergeByMarchedSight` | 0.437 | 1.787 | 5.45432 | 1.0 | 6.6 | 0.475 | none | 0.255 and 0.396 |
| an engine's | at the ray's end, `MergeAtRayEnd` | 0.116 | 0.719 | 3.29763 | 0.6 | 15.1 | 0.501 | by reach sight, about its own probe | 0.048 and 0.057 |
| an engine's | by reach sight, `MergeByReachSight` | 0.123 | 0.719 | 3.29930 | 2.2 | 15.9 | 0.501 | none | 0.058 and 0.071 |
| an engine's | about its own probe, `MergeAboutProbe` | 0.239 | 0.720 | 3.30196 | 0.0 | 16.9 | 0.501 | none | 0.093 and 0.203 |
| an engine's | by marched sight, `MergeByMarchedSight` | 0.292 | 0.837 | 3.29923 | 1.4 | 13.4 | 0.497 | none | 0.138 and 0.245 |

No merge stands above every other at every configuration, so the default stays the merge at the ray's end, `MergeAtRayEnd`.

## Each scene

| Configuration | Scene | Merge | Each part's ratio after one gather | Each part's ratio at the steady state | Rounds | Gain a round | Mean distance | Worst part | Leak | Steps a texel | Reads a texel |
|---|---|---|---|---|---|---|---|---|---|---|---|
| the module's | a room with a door | at the ray's end, `MergeAtRayEnd` | floor 1.002, walls 1.002, ceiling 1.013 | floor 0.980, walls 0.976, ceiling 0.953 | 7 | 0.495 | 0.030 | 0.048 |  | 0.8 | 4.6 |
| the module's | a room with a door | by reach sight, `MergeByReachSight` | floor 0.992, walls 1.053, ceiling 0.996 | floor 0.983, walls 1.008, ceiling 0.956 | 7 | 0.494 | 0.023 | 0.045 |  | 0.9 | 4.6 |
| the module's | a room with a door | by marched sight, `MergeByMarchedSight` | floor 0.920, walls 0.872, ceiling 0.892 | floor 0.856, walls 0.813, ceiling 0.820 | 7 | 0.471 | 0.187 | 0.207 |  | 0.9 | 4.8 |
| the module's | a room with a door | about its own probe, `MergeAboutProbe` | floor 0.961, walls 1.080, ceiling 1.049 | floor 0.977, walls 1.023, ceiling 0.982 | 7 | 0.493 | 0.021 | 0.023 |  | 0.0 | 5.1 |
| the module's | a closed box with one lamp | at the ray's end, `MergeAtRayEnd` | floor 0.944, walls 0.777 | floor 0.907, walls 0.831 | 7 | 0.501 | 0.141 | 0.185 |  | 1.2 | 4.7 |
| the module's | a closed box with one lamp | by reach sight, `MergeByReachSight` | floor 1.161, walls 1.032 | floor 1.157, walls 1.104 | 7 | 0.501 | 0.122 | 0.146 |  | 1.0 | 5.5 |
| the module's | a closed box with one lamp | by marched sight, `MergeByMarchedSight` | floor 1.161, walls 0.986 | floor 1.034, walls 0.923 | 6 | 0.415 | 0.057 | 0.081 |  | 1.0 | 5.2 |
| the module's | a closed box with one lamp | about its own probe, `MergeAboutProbe` | floor 1.161, walls 0.820 | floor 1.068, walls 0.892 | 7 | 0.501 | 0.090 | 0.115 |  | 0.0 | 6.2 |
| the module's | a lit room beside a dark one through a wall of one cell | at the ray's end, `MergeAtRayEnd` | lit floor 0.960, lit walls 0.919 | lit floor 0.958, lit walls 0.941 | 7 | 0.500 | 0.052 | 0.061 | 0.00000 | 1.0 | 3.9 |
| the module's | a lit room beside a dark one through a wall of one cell | by reach sight, `MergeByReachSight` | lit floor 0.962, lit walls 0.942 | lit floor 0.962, lit walls 0.955 | 7 | 0.500 | 0.043 | 0.046 | 0.00000 | 1.0 | 4.7 |
| the module's | a lit room beside a dark one through a wall of one cell | by marched sight, `MergeByMarchedSight` | lit floor 0.924, lit walls 0.869 | lit floor 0.883, lit walls 0.836 | 7 | 0.475 | 0.152 | 0.179 | 0.00000 | 1.0 | 4.6 |
| the module's | a lit room beside a dark one through a wall of one cell | about its own probe, `MergeAboutProbe` | lit floor 0.953, lit walls 0.907 | lit floor 0.953, lit walls 0.933 | 7 | 0.500 | 0.059 | 0.069 | 0.00000 | 0.0 | 5.2 |
| the module's | a room under a lintel | at the ray's end, `MergeAtRayEnd` | by the opening 0.916, between 0.980, deepest 0.916 | by the opening 0.718, between 0.778, deepest 0.730 | 4 | 0.300 | 0.299 | 0.332 |  | 2.0 | 18.4 |
| the module's | a room under a lintel | by reach sight, `MergeByReachSight` | by the opening 1.125, between 0.976, deepest 0.669 | by the opening 0.885, between 0.800, deepest 0.624 | 4 | 0.292 | 0.273 | 0.472 |  | 2.3 | 20.1 |
| the module's | a room under a lintel | by marched sight, `MergeByMarchedSight` | by the opening 0.334, between 0.187, deepest 0.149 | by the opening 0.284, between 0.192, deepest 0.167 | 5 | 0.278 | 1.566 | 1.787 |  | 1.6 | 17.9 |
| the module's | a room under a lintel | about its own probe, `MergeAboutProbe` | by the opening 0.911, between 1.218, deepest 1.111 | by the opening 0.761, between 1.025, deepest 1.013 | 4 | 0.273 | 0.104 | 0.273 |  | 0.0 | 22.5 |
| the module's | an open box under a sky | at the ray's end, `MergeAtRayEnd` | floor 1.029, walls 1.002 | floor 1.010, walls 1.001 | 6 | 0.405 | 0.006 | 0.010 |  | 1.2 | 6.1 |
| the module's | an open box under a sky | by reach sight, `MergeByReachSight` | floor 1.255, walls 1.048 | floor 1.112, walls 1.035 | 6 | 0.393 | 0.070 | 0.106 |  | 1.0 | 6.4 |
| the module's | an open box under a sky | by marched sight, `MergeByMarchedSight` | floor 0.271, walls 1.029 | floor 0.378, walls 0.840 | 5 | 0.327 | 0.574 | 0.973 |  | 1.1 | 6.0 |
| the module's | an open box under a sky | about its own probe, `MergeAboutProbe` | floor 1.396, walls 1.110 | floor 1.181, walls 1.073 | 6 | 0.381 | 0.118 | 0.166 |  | 0.0 | 7.1 |
| the module's | a long hall | at the ray's end, `MergeAtRayEnd` | by the opening 0.961, middle 0.993, far end 0.993 | by the opening 0.937, middle 0.972, far end 0.983 | 7 | 0.489 | 0.037 | 0.065 |  | 0.4 | 5.2 |
| the module's | a long hall | by reach sight, `MergeByReachSight` | by the opening 1.017, middle 0.994, far end 0.992 | by the opening 0.973, middle 0.977, far end 0.986 | 7 | 0.487 | 0.022 | 0.028 |  | 0.8 | 4.4 |
| the module's | a long hall | by marched sight, `MergeByMarchedSight` | by the opening 0.978, middle 0.917, far end 0.893 | by the opening 0.894, middle 0.854, far end 0.828 | 7 | 0.458 | 0.153 | 0.189 |  | 0.8 | 4.9 |
| the module's | a long hall | about its own probe, `MergeAboutProbe` | by the opening 1.181, middle 1.184, far end 1.034 | by the opening 1.079, middle 1.105, far end 1.029 | 7 | 0.482 | 0.068 | 0.100 |  | 0.0 | 4.7 |
| the module's | a vestibule off a sunlit court | at the ray's end, `MergeAtRayEnd` | wall at -z 1.000, wall at +z 1.000, beside the door 1.021, floor 0.962, ceiling 1.030 | wall at -z 0.915, wall at +z 0.915, beside the door 0.946, floor 0.927, ceiling 0.864 | 6 | 0.445 | 0.091 | 0.146 |  | 0.9 | 4.7 |
| the module's | a vestibule off a sunlit court | by reach sight, `MergeByReachSight` | wall at -z 1.114, wall at +z 1.114, beside the door 1.313, floor 0.979, ceiling 1.053 | wall at -z 0.996, wall at +z 0.996, beside the door 1.112, floor 0.968, ceiling 0.899 | 6 | 0.441 | 0.051 | 0.107 |  | 0.9 | 4.7 |
| the module's | a vestibule off a sunlit court | by marched sight, `MergeByMarchedSight` | wall at -z 0.810, wall at +z 0.810, beside the door 0.395, floor 0.870, ceiling 0.928 | wall at -z 0.694, wall at +z 0.694, beside the door 0.446, floor 0.780, ceiling 0.720 | 6 | 0.415 | 0.423 | 0.806 |  | 1.0 | 4.9 |
| the module's | a vestibule off a sunlit court | about its own probe, `MergeAboutProbe` | wall at -z 1.364, wall at +z 1.364, beside the door 1.623, floor 1.120, ceiling 1.316 | wall at -z 1.178, wall at +z 1.178, beside the door 1.335, floor 1.115, ceiling 1.070 | 6 | 0.426 | 0.159 | 0.289 |  | 0.0 | 5.3 |
| the module's | a court lit in a strip between arcades | at the ray's end, `MergeAtRayEnd` | low wall 1.073, high wall 1.212 | low wall 0.947, high wall 0.902 | 5 | 0.443 | 0.079 | 0.103 |  | 1.2 | 6.1 |
| the module's | a court lit in a strip between arcades | by reach sight, `MergeByReachSight` | low wall 0.982, high wall 1.068 | low wall 0.876, high wall 0.785 | 5 | 0.455 | 0.187 | 0.242 |  | 1.1 | 6.7 |
| the module's | a court lit in a strip between arcades | by marched sight, `MergeByMarchedSight` | low wall 0.444, high wall 0.763 | low wall 0.388, high wall 0.500 | 5 | 0.408 | 0.821 | 0.948 |  | 1.1 | 6.2 |
| the module's | a court lit in a strip between arcades | about its own probe, `MergeAboutProbe` | low wall 0.575, high wall 1.264 | low wall 0.502, high wall 0.875 | 5 | 0.389 | 0.411 | 0.689 |  | 0.0 | 7.5 |
| the module's | a wall under a lamp | at the ray's end, `MergeAtRayEnd` | top left 0.990, top middle 1.429, top right 0.990, bottom left 0.850, bottom middle 0.840, bottom right 0.850 | top left 1.031, top middle 1.381, top right 1.036, bottom left 0.992, bottom middle 0.928, bottom right 0.999 | 6 | 0.489 | 0.079 | 0.323 |  | 0.8 | 4.8 |
| the module's | a wall under a lamp | by reach sight, `MergeByReachSight` | top left 1.091, top middle 1.336, top right 1.095, bottom left 0.571, bottom middle 0.884, bottom right 0.817 | top left 1.038, top middle 1.271, top right 1.059, bottom left 0.721, bottom middle 0.934, bottom right 0.909 | 6 | 0.485 | 0.138 | 0.328 |  | 0.9 | 4.7 |
| the module's | a wall under a lamp | by marched sight, `MergeByMarchedSight` | top left 1.079, top middle 1.294, top right 1.083, bottom left 0.569, bottom middle 0.884, bottom right 0.814 | top left 0.993, top middle 1.221, top right 1.013, bottom left 0.674, bottom middle 0.905, bottom right 0.860 | 6 | 0.458 | 0.144 | 0.395 |  | 0.9 | 4.9 |
| the module's | a wall under a lamp | about its own probe, `MergeAboutProbe` | top left 0.869, top middle 1.200, top right 0.871, bottom left 0.431, bottom middle 0.775, bottom right 0.579 | top left 0.847, top middle 1.138, top right 0.862, bottom left 0.599, bottom middle 0.824, bottom right 0.723 | 6 | 0.488 | 0.246 | 0.512 |  | 0.0 | 5.2 |
| the module's | a floor behind a thin wall beside a lamp | at the ray's end, `MergeAtRayEnd` | the shadow's middle 5.47058 of the lit light, traced 0.00000, the shadow's edge 4.30326 of the lit light, traced 0.00000, the floor past it 0.882, the wall's back 0.00000 of the lit light, traced 0.00000 | the shadow's middle 5.46177 of the lit light, traced 0.00473, the shadow's edge 4.29544 of the lit light, traced 0.00359, the floor past it 0.879, the wall's back 0.49682 of the lit light, traced 0.06387 | 4 | 0.068 | 0.129 | 0.129 | 5.46177 | 0.6 | 7.1 |
| the module's | a floor behind a thin wall beside a lamp | by reach sight, `MergeByReachSight` | the shadow's middle 5.47058 of the lit light, traced 0.00000, the shadow's edge 4.30326 of the lit light, traced 0.00000, the floor past it 0.882, the wall's back 0.00000 of the lit light, traced 0.00000 | the shadow's middle 5.46386 of the lit light, traced 0.00473, the shadow's edge 4.29709 of the lit light, traced 0.00359, the floor past it 0.879, the wall's back 0.49572 of the lit light, traced 0.06387 | 4 | 0.068 | 0.129 | 0.129 | 5.46386 | 0.9 | 7.0 |
| the module's | a floor behind a thin wall beside a lamp | by marched sight, `MergeByMarchedSight` | the shadow's middle 5.46127 of the lit light, traced 0.00000, the shadow's edge 4.16343 of the lit light, traced 0.00000, the floor past it 0.463, the wall's back 0.00000 of the lit light, traced 0.00000 | the shadow's middle 5.45432 of the lit light, traced 0.00473, the shadow's edge 4.15813 of the lit light, traced 0.00359, the floor past it 0.462, the wall's back 0.43988 of the lit light, traced 0.06387 | 4 | 0.066 | 0.772 | 0.772 | 5.45432 | 0.9 | 6.5 |
| the module's | a floor behind a thin wall beside a lamp | about its own probe, `MergeAboutProbe` | the shadow's middle 5.46127 of the lit light, traced 0.00000, the shadow's edge 4.16343 of the lit light, traced 0.00000, the floor past it 0.463, the wall's back 0.00000 of the lit light, traced 0.00000 | the shadow's middle 5.46339 of the lit light, traced 0.00473, the shadow's edge 4.16504 of the lit light, traced 0.00359, the floor past it 0.463, the wall's back 0.44058 of the lit light, traced 0.06387 | 4 | 0.067 | 0.770 | 0.770 | 5.46339 | 0.0 | 7.3 |
| the module's | held out, a room with a roof window and a pillar | at the ray's end, `MergeAtRayEnd` | floor 1.052, walls 1.026, ceiling 1.049, pillar 1.030 | floor 1.051, walls 1.036, ceiling 1.058, pillar 1.042 | 7 | 0.492 | 0.046 | 0.057 |  | 0.8 | 4.7 |
| the module's | held out, a room with a roof window and a pillar | by reach sight, `MergeByReachSight` | floor 1.310, walls 0.991, ceiling 1.060, pillar 1.017 | floor 1.173, walls 1.033, ceiling 1.086, pillar 1.050 | 7 | 0.490 | 0.081 | 0.160 |  | 0.9 | 4.6 |
| the module's | held out, a room with a roof window and a pillar | by marched sight, `MergeByMarchedSight` | floor 0.570, walls 0.799, ceiling 1.024, pillar 0.880 | floor 0.673, walls 0.753, ceiling 0.880, pillar 0.809 | 7 | 0.459 | 0.255 | 0.396 |  | 0.9 | 4.8 |
| the module's | held out, a room with a roof window and a pillar | about its own probe, `MergeAboutProbe` | floor 1.375, walls 1.064, ceiling 0.999, pillar 0.914 | floor 1.205, walls 1.075, ceiling 1.061, pillar 0.997 | 7 | 0.488 | 0.080 | 0.186 |  | 0.0 | 5.1 |
| an engine's | a room with a door | at the ray's end, `MergeAtRayEnd` | floor 1.005, walls 1.030, ceiling 1.006 | floor 1.008, walls 1.018, ceiling 1.006 | 7 | 0.494 | 0.010 | 0.017 |  | 0.4 | 15.2 |
| an engine's | a room with a door | by reach sight, `MergeByReachSight` | floor 0.990, walls 1.086, ceiling 1.009 | floor 1.015, walls 1.055, ceiling 1.010 | 7 | 0.493 | 0.026 | 0.054 |  | 2.1 | 15.2 |
| an engine's | a room with a door | by marched sight, `MergeByMarchedSight` | floor 0.879, walls 0.893, ceiling 0.936 | floor 0.894, walls 0.891, ceiling 0.906 | 7 | 0.489 | 0.109 | 0.116 |  | 1.3 | 12.4 |
| an engine's | a room with a door | about its own probe, `MergeAboutProbe` | floor 0.850, walls 0.942, ceiling 0.928 | floor 0.895, walls 0.942, ceiling 0.907 | 7 | 0.496 | 0.089 | 0.111 |  | 0.0 | 15.9 |
| an engine's | a closed box with one lamp | at the ray's end, `MergeAtRayEnd` | floor 0.629, walls 0.662 | floor 0.654, walls 0.691 | 7 | 0.501 | 0.397 | 0.424 |  | 0.6 | 11.0 |
| an engine's | a closed box with one lamp | by reach sight, `MergeByReachSight` | floor 0.707, walls 0.673 | floor 0.716, walls 0.712 | 7 | 0.501 | 0.337 | 0.340 |  | 2.0 | 13.4 |
| an engine's | a closed box with one lamp | by marched sight, `MergeByMarchedSight` | floor 0.707, walls 0.608 | floor 0.693, walls 0.645 | 7 | 0.493 | 0.403 | 0.438 |  | 1.3 | 11.2 |
| an engine's | a closed box with one lamp | about its own probe, `MergeAboutProbe` | floor 0.738, walls 0.667 | floor 0.733, walls 0.706 | 7 | 0.501 | 0.330 | 0.349 |  | 0.0 | 14.4 |
| an engine's | a lit room beside a dark one through a wall of one cell | at the ray's end, `MergeAtRayEnd` | lit floor 0.953, lit walls 0.941 | lit floor 0.955, lit walls 0.950 | 7 | 0.500 | 0.049 | 0.052 | 0.00000 | 0.4 | 14.2 |
| an engine's | a lit room beside a dark one through a wall of one cell | by reach sight, `MergeByReachSight` | lit floor 0.961, lit walls 0.941 | lit floor 0.961, lit walls 0.952 | 7 | 0.500 | 0.044 | 0.049 | 0.00000 | 1.9 | 14.4 |
| an engine's | a lit room beside a dark one through a wall of one cell | by marched sight, `MergeByMarchedSight` | lit floor 0.961, lit walls 0.941 | lit floor 0.956, lit walls 0.947 | 7 | 0.497 | 0.050 | 0.054 | 0.00000 | 1.2 | 11.7 |
| an engine's | a lit room beside a dark one through a wall of one cell | about its own probe, `MergeAboutProbe` | lit floor 0.962, lit walls 0.941 | lit floor 0.962, lit walls 0.953 | 7 | 0.500 | 0.043 | 0.048 | 0.00000 | 0.0 | 14.9 |
| an engine's | a room under a lintel | at the ray's end, `MergeAtRayEnd` | by the opening 0.888, between 0.870, deepest 0.983 | by the opening 0.882, between 0.910, deepest 1.011 | 5 | 0.279 | 0.077 | 0.126 |  | 0.9 | 11.6 |
| an engine's | a room under a lintel | by reach sight, `MergeByReachSight` | by the opening 0.892, between 0.946, deepest 0.958 | by the opening 0.873, between 0.950, deepest 0.921 | 5 | 0.281 | 0.090 | 0.135 |  | 2.0 | 12.9 |
| an engine's | a room under a lintel | by marched sight, `MergeByMarchedSight` | by the opening 0.671, between 0.300, deepest 0.344 | by the opening 0.655, between 0.433, deepest 0.509 | 5 | 0.271 | 0.645 | 0.837 |  | 1.3 | 11.2 |
| an engine's | a room under a lintel | about its own probe, `MergeAboutProbe` | by the opening 0.457, between 0.379, deepest 0.408 | by the opening 0.527, between 0.507, deepest 0.589 | 5 | 0.285 | 0.617 | 0.679 |  | 0.0 | 14.2 |
| an engine's | an open box under a sky | at the ray's end, `MergeAtRayEnd` | floor 0.990, walls 1.002 | floor 0.991, walls 0.998 | 6 | 0.407 | 0.006 | 0.009 |  | 0.7 | 13.4 |
| an engine's | an open box under a sky | by reach sight, `MergeByReachSight` | floor 1.054, walls 1.011 | floor 1.023, walls 1.006 | 6 | 0.403 | 0.015 | 0.023 |  | 2.2 | 15.1 |
| an engine's | an open box under a sky | by marched sight, `MergeByMarchedSight` | floor 0.786, walls 0.963 | floor 0.870, walls 0.948 | 6 | 0.412 | 0.097 | 0.139 |  | 1.4 | 13.1 |
| an engine's | an open box under a sky | about its own probe, `MergeAboutProbe` | floor 0.824, walls 0.968 | floor 0.909, walls 0.965 | 6 | 0.418 | 0.066 | 0.095 |  | 0.0 | 16.5 |
| an engine's | a long hall | at the ray's end, `MergeAtRayEnd` | by the opening 0.986, middle 0.980, far end 0.990 | by the opening 0.975, middle 0.963, far end 0.971 | 7 | 0.487 | 0.031 | 0.038 |  | 0.5 | 20.4 |
| an engine's | a long hall | by reach sight, `MergeByReachSight` | by the opening 0.974, middle 0.971, far end 0.988 | by the opening 0.963, middle 0.947, far end 0.966 | 7 | 0.488 | 0.042 | 0.054 |  | 2.5 | 20.0 |
| an engine's | a long hall | by marched sight, `MergeByMarchedSight` | by the opening 0.823, middle 0.936, far end 0.978 | by the opening 0.828, middle 0.910, far end 0.949 | 7 | 0.486 | 0.112 | 0.189 |  | 1.6 | 16.9 |
| an engine's | a long hall | about its own probe, `MergeAboutProbe` | by the opening 0.974, middle 0.972, far end 0.988 | by the opening 0.963, middle 0.946, far end 0.966 | 7 | 0.488 | 0.043 | 0.055 |  | 0.0 | 20.8 |
| an engine's | a vestibule off a sunlit court | at the ray's end, `MergeAtRayEnd` | wall at -z 0.981, wall at +z 0.981, beside the door 0.996, floor 0.966, ceiling 0.983 | wall at -z 0.998, wall at +z 0.998, beside the door 0.983, floor 0.983, ceiling 0.977 | 7 | 0.448 | 0.012 | 0.023 |  | 0.5 | 15.2 |
| an engine's | a vestibule off a sunlit court | by reach sight, `MergeByReachSight` | wall at -z 1.044, wall at +z 1.044, beside the door 1.059, floor 0.933, ceiling 0.999 | wall at -z 1.025, wall at +z 1.025, beside the door 1.026, floor 0.983, ceiling 0.981 | 7 | 0.445 | 0.022 | 0.026 |  | 2.1 | 15.3 |
| an engine's | a vestibule off a sunlit court | by marched sight, `MergeByMarchedSight` | wall at -z 0.546, wall at +z 0.546, beside the door 0.391, floor 0.535, ceiling 0.721 | wall at -z 0.576, wall at +z 0.576, beside the door 0.462, floor 0.592, ceiling 0.672 | 7 | 0.440 | 0.559 | 0.771 |  | 1.3 | 12.6 |
| an engine's | a vestibule off a sunlit court | about its own probe, `MergeAboutProbe` | wall at -z 0.742, wall at +z 0.742, beside the door 0.644, floor 0.634, ceiling 0.820 | wall at -z 0.764, wall at +z 0.764, beside the door 0.694, floor 0.723, ceiling 0.777 | 7 | 0.450 | 0.296 | 0.365 |  | 0.0 | 16.1 |
| an engine's | a court lit in a strip between arcades | at the ray's end, `MergeAtRayEnd` | low wall 1.175, high wall 1.240 | low wall 1.181, high wall 1.199 | 6 | 0.391 | 0.174 | 0.181 |  | 0.9 | 13.1 |
| an engine's | a court lit in a strip between arcades | by reach sight, `MergeByReachSight` | low wall 1.324, high wall 1.668 | low wall 1.286, high wall 1.471 | 6 | 0.380 | 0.319 | 0.386 |  | 2.2 | 15.4 |
| an engine's | a court lit in a strip between arcades | by marched sight, `MergeByMarchedSight` | low wall 0.871, high wall 1.681 | low wall 0.902, high wall 1.489 | 6 | 0.395 | 0.250 | 0.398 |  | 1.4 | 13.8 |
| an engine's | a court lit in a strip between arcades | about its own probe, `MergeAboutProbe` | low wall 0.899, high wall 1.780 | low wall 0.929, high wall 1.515 | 6 | 0.404 | 0.244 | 0.416 |  | 0.0 | 17.2 |
| an engine's | a wall under a lamp | at the ray's end, `MergeAtRayEnd` | top left 1.041, top middle 1.505, top right 1.041, bottom left 0.609, bottom middle 0.766, bottom right 0.609 | top left 1.063, top middle 1.442, top right 1.064, bottom left 0.834, bottom middle 0.874, bottom right 0.837 | 6 | 0.489 | 0.164 | 0.366 |  | 0.3 | 15.4 |
| an engine's | a wall under a lamp | by reach sight, `MergeByReachSight` | top left 1.096, top middle 1.507, top right 1.096, bottom left 0.844, bottom middle 0.795, bottom right 0.882 | top left 1.157, top middle 1.464, top right 1.163, bottom left 1.030, bottom middle 0.929, bottom right 1.062 | 6 | 0.487 | 0.140 | 0.381 |  | 2.1 | 15.5 |
| an engine's | a wall under a lamp | by marched sight, `MergeByMarchedSight` | top left 1.096, top middle 1.507, top right 1.096, bottom left 0.839, bottom middle 0.795, bottom right 0.877 | top left 1.139, top middle 1.457, top right 1.145, bottom left 0.999, bottom middle 0.918, bottom right 1.032 | 6 | 0.479 | 0.127 | 0.377 |  | 1.3 | 12.6 |
| an engine's | a wall under a lamp | about its own probe, `MergeAboutProbe` | top left 1.335, top middle 1.599, top right 1.335, bottom left 0.787, bottom middle 0.838, bottom right 0.825 | top left 1.342, top middle 1.549, top right 1.348, bottom left 1.017, bottom middle 0.978, bottom right 1.050 | 6 | 0.485 | 0.187 | 0.438 |  | 0.0 | 16.1 |
| an engine's | a floor behind a thin wall beside a lamp | at the ray's end, `MergeAtRayEnd` | the shadow's middle 2.50774 of the lit light, traced 0.00000, the shadow's edge 3.34360 of the lit light, traced 0.00000, the floor past it 2.047, the wall's back 0.00000 of the lit light, traced 0.00000 | the shadow's middle 2.47624 of the lit light, traced 0.00473, the shadow's edge 3.29763 of the lit light, traced 0.00359, the floor past it 2.052, the wall's back 0.46749 of the lit light, traced 0.06387 | 3 | 0.085 | 0.719 | 0.719 | 3.29763 | 0.6 | 21.1 |
| an engine's | a floor behind a thin wall beside a lamp | by reach sight, `MergeByReachSight` | the shadow's middle 2.50774 of the lit light, traced 0.00000, the shadow's edge 3.34360 of the lit light, traced 0.00000, the floor past it 2.047, the wall's back 0.01256 of the lit light, traced 0.00000 | the shadow's middle 2.47755 of the lit light, traced 0.00473, the shadow's edge 3.29930 of the lit light, traced 0.00359, the floor past it 2.053, the wall's back 0.48142 of the lit light, traced 0.06387 | 3 | 0.085 | 0.719 | 0.719 | 3.29930 | 2.5 | 21.8 |
| an engine's | a floor behind a thin wall beside a lamp | by marched sight, `MergeByMarchedSight` | the shadow's middle 2.50774 of the lit light, traced 0.00000, the shadow's edge 3.34360 of the lit light, traced 0.00000, the floor past it 2.047, the wall's back 0.01256 of the lit light, traced 0.00000 | the shadow's middle 2.47750 of the lit light, traced 0.00473, the shadow's edge 3.29923 of the lit light, traced 0.00359, the floor past it 2.053, the wall's back 0.47931 of the lit light, traced 0.06387 | 3 | 0.084 | 0.719 | 0.719 | 3.29923 | 1.7 | 18.5 |
| an engine's | a floor behind a thin wall beside a lamp | about its own probe, `MergeAboutProbe` | the shadow's middle 2.50774 of the lit light, traced 0.00000, the shadow's edge 3.34360 of the lit light, traced 0.00000, the floor past it 2.047, the wall's back 0.04987 of the lit light, traced 0.00000 | the shadow's middle 2.47964 of the lit light, traced 0.00473, the shadow's edge 3.30196 of the lit light, traced 0.00359, the floor past it 2.054, the wall's back 0.51608 of the lit light, traced 0.06387 | 3 | 0.084 | 0.720 | 0.720 | 3.30196 | 0.0 | 22.6 |
| an engine's | held out, a room with a roof window and a pillar | at the ray's end, `MergeAtRayEnd` | floor 1.041, walls 1.017, ceiling 1.012, pillar 1.048 | floor 1.051, walls 1.040, ceiling 1.046, pillar 1.058 | 7 | 0.492 | 0.048 | 0.057 |  | 0.3 | 15.5 |
| an engine's | held out, a room with a roof window and a pillar | by reach sight, `MergeByReachSight` | floor 1.013, walls 1.072, ceiling 1.004, pillar 1.045 | floor 1.048, walls 1.073, ceiling 1.053, pillar 1.067 | 7 | 0.491 | 0.058 | 0.071 |  | 2.1 | 15.4 |
| an engine's | held out, a room with a roof window and a pillar | by marched sight, `MergeByMarchedSight` | floor 0.619, walls 0.876, ceiling 1.002, pillar 0.886 | floor 0.782, walls 0.872, ceiling 0.947, pillar 0.890 | 7 | 0.487 | 0.138 | 0.245 |  | 1.3 | 12.7 |
| an engine's | held out, a room with a roof window and a pillar | about its own probe, `MergeAboutProbe` | floor 0.637, walls 0.928, ceiling 1.025, pillar 0.895 | floor 0.816, walls 0.934, ceiling 0.983, pillar 0.918 | 7 | 0.497 | 0.093 | 0.203 |  | 0.0 | 16.1 |

## The traced loop

| Scene | Cells | Rounds | Gain a round |
|---|---|---|---|
| a room with a door | 4852 | 7 | 0.494 |
| a closed box with one lamp | 5768 | 7 | 0.500 |
| a lit room beside a dark one through a wall of one cell | 6372 | 7 | 0.500 |
| a room under a lintel | 4468 | 5 | 0.272 |
| an open box under a sky | 4868 | 6 | 0.408 |
| a long hall | 2392 | 7 | 0.484 |
| a vestibule off a sunlit court | 6202 | 7 | 0.449 |
| a court lit in a strip between arcades | 9048 | 6 | 0.423 |
| a wall under a lamp | 3784 | 6 | 0.488 |
| a floor behind a thin wall beside a lamp | 2782 | 4 | 0.173 |
| held out, a room with a roof window and a pillar | 4052 | 7 | 0.493 |

## The vestibule round by round

Its two walls' light each round over the first round's, traced and by each merge.

| Configuration | Merge | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
|---|---|---|---|---|---|---|---|---|
| every one | traced | 1.000 | 1.506 | 1.740 | 1.845 | 1.892 | 1.913 | 1.923 |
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
6 cascades on grids fixed in the world, the finest 0.25 apart and each above twice as far, in 267.4
MB. Each round a store anew sees the scene's points and the places of the bounce's cells, runs 64
frames with each hit taking its surface's own light and what the surface reflects of the light the
round before's store gives the hit half a finest spacing off its face, `splitHitLight`, and gathers
at the scene's points, the irradiance the dense passes' gather keeps. Its parts are read as the
merges' are, the dense grid's by the default merge, at the ray's end, beside them, and the store's
probes standing in each cascade at the last round's last frame, the finest asked for at that frame
and the rays a frame each of those takes, a ray a seen point, at the mean.

| Configuration | Merge | Mean distance | Worst part | Leak | Most gain a round | Held out, mean and worst |
|---|---|---|---|---|---|---|
| the module's | the split store's, `mergeSplitCascade` | 0.065 | 0.404 | 1.16487 | 0.501 | 0.018 and 0.036 |
| the module's | at the ray's end, `MergeAtRayEnd` | 0.093 | 0.332 | 5.46177 | 0.501 | 0.046 and 0.057 |
| an engine's | the split store's, `mergeSplitCascade` | 0.068 | 0.376 | 0.72629 | 0.500 | 0.023 and 0.039 |
| an engine's | at the ray's end, `MergeAtRayEnd` | 0.116 | 0.719 | 3.29763 | 0.501 | 0.048 and 0.057 |

| Configuration | Scene | Each part's ratio after one gather | Each part's ratio at the steady state | Rounds | Gain a round | Mean distance | Worst part | Leak | The dense grid's mean and worst | Probes standing by cascade | Asked with no entry by cascade | The finest asked | Rays a probe |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| the module's | a room with a door | floor 0.968, walls 0.976, ceiling 0.991 | floor 0.982, walls 0.990, ceiling 0.989 | 7 | 0.495 | 0.013 | 0.018 |  | 0.030 and 0.048 | 5022, 1368, 402, 94, 24, 8 | 0, 0, 0, 0, 0, 0 | 5022 | 1.0 |
| the module's | a closed box with one lamp | floor 0.786, walls 0.637 | floor 0.748, walls 0.668 | 7 | 0.491 | 0.347 | 0.404 |  | 0.141 and 0.185 | 5926, 1594, 449, 104, 20, 8 | 0, 0, 0, 0, 0, 0 | 5926 | 1.0 |
| the module's | a lit room beside a dark one through a wall of one cell | lit floor 0.953, lit walls 0.952 | lit floor 0.956, lit walls 0.958 | 7 | 0.501 | 0.044 | 0.045 | 0.00000 | 0.052 and 0.061 | 6576, 1793, 476, 112, 20, 8 | 0, 0, 0, 0, 0, 0 | 6576 | 1.0 |
| the module's | a room under a lintel | by the opening 1.021, between 0.904, deepest 0.891 | by the opening 1.048, between 0.996, deepest 1.020 | 5 | 0.271 | 0.024 | 0.046 |  | 0.299 and 0.332 | 4532, 4516, 1176, 272, 64, 24 | 0, 0, 0, 0, 0, 0 | 4532 | 1.0 |
| the module's | an open box under a sky | floor 1.004, walls 0.990 | floor 1.004, walls 0.996 | 6 | 0.407 | 0.004 | 0.004 |  | 0.006 and 0.010 | 5028, 1369, 400, 100, 20, 8 | 0, 0, 0, 0, 0, 0 | 5028 | 1.0 |
| the module's | a long hall | by the opening 1.054, middle 1.042, far end 1.017 | by the opening 1.046, middle 1.048, far end 1.017 | 7 | 0.482 | 0.036 | 0.047 |  | 0.037 and 0.065 | 2432, 669, 196, 48, 8, 4 | 0, 0, 0, 0, 0, 0 | 2432 | 1.0 |
| the module's | a vestibule off a sunlit court | wall at -z 1.031, wall at +z 1.086, beside the door 0.981, floor 1.052, ceiling 1.036 | wall at -z 1.034, wall at +z 1.077, beside the door 1.004, floor 1.046, ceiling 1.061 | 7 | 0.449 | 0.043 | 0.074 |  | 0.091 and 0.146 | 6280, 1679, 442, 117, 36, 8 | 0, 0, 0, 0, 0, 0 | 6280 | 1.0 |
| the module's | a court lit in a strip between arcades | low wall 0.927, high wall 0.963 | low wall 0.953, high wall 0.922 | 6 | 0.411 | 0.065 | 0.081 |  | 0.079 and 0.103 | 8192, 2258, 613, 138, 32, 8 | 655, 0, 0, 0, 0, 0 | 8192 | 1.0 |
| the module's | a wall under a lamp | top left 1.258, top middle 1.129, top right 1.017, bottom left 1.039, bottom middle 1.048, bottom right 1.035 | top left 1.208, top middle 1.115, top right 1.030, bottom left 1.054, bottom middle 1.038, bottom right 1.038 | 6 | 0.489 | 0.076 | 0.189 |  | 0.079 and 0.323 | 3780, 985, 237, 55, 12, 8 | 0, 0, 0, 0, 0, 0 | 3780 | 1.1 |
| the module's | a floor behind a thin wall beside a lamp | the shadow's middle 0.25966 of the lit light, traced 0.00000, the shadow's edge 1.15146 of the lit light, traced 0.00000, the floor past it 0.912, the wall's back 0.00000 of the lit light, traced 0.00000 | the shadow's middle 0.29157 of the lit light, traced 0.00473, the shadow's edge 1.16487 of the lit light, traced 0.00359, the floor past it 0.931, the wall's back 0.16708 of the lit light, traced 0.06387 | 4 | 0.086 | 0.072 | 0.072 | 1.16487 | 0.129 and 0.129 | 2756, 898, 264, 68, 20, 8 | 0, 0, 0, 0, 0, 0 | 2756 | 1.0 |
| the module's | held out, a room with a roof window and a pillar | floor 0.906, walls 0.976, ceiling 0.966, pillar 0.991 | floor 0.965, walls 0.988, ceiling 0.978, pillar 0.997 | 7 | 0.498 | 0.018 | 0.036 |  | 0.046 and 0.057 | 4194, 1147, 327, 68, 16, 8 | 0, 0, 0, 0, 0, 0 | 4194 | 1.0 |
| an engine's | a room with a door | floor 0.950, walls 0.976, ceiling 0.986 | floor 0.972, walls 0.988, ceiling 0.985 | 7 | 0.498 | 0.019 | 0.028 |  | 0.010 and 0.017 | 5022, 1368, 402, 94, 24, 8 | 0, 0, 0, 0, 0, 0 | 5022 | 1.0 |
| an engine's | a closed box with one lamp | floor 0.895, walls 0.669 | floor 0.816, walls 0.687 | 7 | 0.495 | 0.289 | 0.376 |  | 0.397 and 0.424 | 5926, 1594, 449, 104, 20, 8 | 0, 0, 0, 0, 0, 0 | 5926 | 1.0 |
| an engine's | a lit room beside a dark one through a wall of one cell | lit floor 0.953, lit walls 0.949 | lit floor 0.955, lit walls 0.956 | 7 | 0.500 | 0.046 | 0.046 | 0.00000 | 0.049 and 0.052 | 6576, 1793, 476, 112, 20, 8 | 0, 0, 0, 0, 0, 0 | 6576 | 1.0 |
| an engine's | a room under a lintel | by the opening 1.020, between 0.904, deepest 0.890 | by the opening 1.047, between 0.996, deepest 1.020 | 5 | 0.272 | 0.023 | 0.046 |  | 0.077 and 0.126 | 4532, 4516, 1176, 272, 64, 24 | 0, 0, 0, 0, 0, 0 | 4532 | 1.0 |
| an engine's | an open box under a sky | floor 0.991, walls 0.987 | floor 0.997, walls 0.992 | 6 | 0.406 | 0.005 | 0.008 |  | 0.006 and 0.009 | 5028, 1369, 400, 100, 20, 8 | 0, 0, 0, 0, 0, 0 | 5028 | 1.0 |
| an engine's | a long hall | by the opening 1.030, middle 1.041, far end 1.015 | by the opening 1.035, middle 1.046, far end 1.016 | 7 | 0.480 | 0.032 | 0.045 |  | 0.031 and 0.038 | 2432, 669, 196, 48, 8, 4 | 0, 0, 0, 0, 0, 0 | 2432 | 1.0 |
| an engine's | a vestibule off a sunlit court | wall at -z 1.016, wall at +z 1.079, beside the door 0.963, floor 1.051, ceiling 1.026 | wall at -z 1.029, wall at +z 1.074, beside the door 0.996, floor 1.044, ceiling 1.057 | 7 | 0.444 | 0.040 | 0.071 |  | 0.012 and 0.023 | 6280, 1679, 442, 117, 36, 8 | 0, 0, 0, 0, 0, 0 | 6280 | 1.0 |
| an engine's | a court lit in a strip between arcades | low wall 0.927, high wall 0.949 | low wall 0.949, high wall 0.912 | 6 | 0.410 | 0.072 | 0.092 |  | 0.174 and 0.181 | 8192, 2258, 613, 138, 32, 8 | 655, 0, 0, 0, 0, 0 | 8192 | 1.0 |
| an engine's | a wall under a lamp | top left 1.275, top middle 1.133, top right 1.032, bottom left 1.030, bottom middle 1.035, bottom right 1.034 | top left 1.219, top middle 1.118, top right 1.041, bottom left 1.047, bottom middle 1.029, bottom right 1.038 | 6 | 0.487 | 0.077 | 0.198 |  | 0.164 and 0.366 | 3780, 985, 237, 55, 12, 8 | 0, 0, 0, 0, 0, 0 | 3780 | 1.1 |
| an engine's | a floor behind a thin wall beside a lamp | the shadow's middle 0.21590 of the lit light, traced 0.00000, the shadow's edge 0.72728 of the lit light, traced 0.00000, the floor past it 0.767, the wall's back 0.00000 of the lit light, traced 0.00000 | the shadow's middle 0.23018 of the lit light, traced 0.00473, the shadow's edge 0.72629 of the lit light, traced 0.00359, the floor past it 0.766, the wall's back 0.13161 of the lit light, traced 0.06387 | 4 | 0.071 | 0.266 | 0.266 | 0.72629 | 0.719 and 0.719 | 2756, 898, 264, 68, 20, 8 | 0, 0, 0, 0, 0, 0 | 2756 | 1.0 |
| an engine's | held out, a room with a roof window and a pillar | floor 0.901, walls 0.970, ceiling 0.967, pillar 0.982 | floor 0.961, walls 0.983, ceiling 0.976, pillar 0.990 | 7 | 0.499 | 0.023 | 0.039 |  | 0.048 and 0.057 | 4194, 1147, 327, 68, 16, 8 | 0, 0, 0, 0, 0, 0 | 4194 | 1.0 |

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
| the module's | the split store's, `mergeSplitCascade` | nothing | 0.023 | 0.013 | 0.005 | 0.003 |
| an engine's | the split store's, `mergeSplitCascade` | nothing | 0.047 | 0.034 | 0.006 | 0.003 |

## The cones by roughness

Measured on 2026-12-02 on the tree of 5be31a8 with the changes committed beside it, the cone a rough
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
| the module's | 0.1 | 0.579 | 0.232 | 4.785 | 0.398 | 0.000 | +0.167 | 0.00000 | 166 |
| the module's | 0.2 | 0.460 | 0.180 | 4.091 | 0.269 | 0.003 | +0.142 | 0.00000 | 166 |
| the module's | 0.3 | 0.318 | 0.162 | 2.769 | 0.078 | 0.009 | +0.134 | 0.00000 | 166 |
| the module's | 0.5 | 0.380 | 0.118 | 4.171 | 0.000 | 0.016 | +0.160 | 0.00000 | 329 |
| the module's | 0.7 | 0.791 | 0.103 | 14.161 | 0.000 | 0.014 | +0.592 | 0.00000 | 329 |
| the module's | 1.0 | 1.883 | 0.070 | 37.290 | 0.000 | 0.020 | +1.648 | 0.00000 | 329 |
| an engine's | 0.1 | 0.634 | 0.250 | 7.906 | 0.398 | 0.000 | -0.314 | 0.02060 | 170 |
| an engine's | 0.2 | 0.610 | 0.290 | 7.221 | 0.269 | 0.003 | -0.339 | 0.02060 | 170 |
| an engine's | 0.3 | 0.576 | 0.341 | 5.841 | 0.078 | 0.009 | -0.348 | 0.02060 | 170 |
| an engine's | 0.5 | 0.289 | 0.183 | 1.334 | 0.000 | 0.016 | +0.043 | 0.00000 | 101 |
| an engine's | 0.7 | 0.415 | 0.095 | 4.381 | 0.000 | 0.014 | +0.191 | 0.00000 | 101 |
| an engine's | 1.0 | 0.708 | 0.082 | 9.330 | 0.000 | 0.020 | +0.477 | 0.00000 | 101 |

The cones read within a tenth of their trace on the median scene from roughness 1.0 up at the module's configuration and from roughness 0.7 up at an engine's, and on the mean over every part at no roughness of the six and at no roughness of the six.

### Each scene's mark

| Scene | From the module's configuration | From an engine's configuration |
|---|---|---|
| a room with a door | 0.3 | 0.5 |
| a closed box with one lamp | none | none |
| a lit room beside a dark one through a wall of one cell | 0.1 | 0.1 |
| a room under a lintel | 1.0 | 1.0 |
| an open box under a sky | 0.3 | 0.5 |
| a long hall | 0.1 | 0.5 |
| a vestibule off a sunlit court | 0.5 | 0.7 |
| a court lit in a strip between arcades | none | none |
| a wall under a lamp | none | none |
| a floor behind a thin wall beside a lamp | none | none |
| held out, a room with a roof window and a pillar | 1.0 | 0.7 |
| a low room lit by a small bright light | none | none |
| a red wall beside a gray floor | 0.3 | 0.5 |

### Each scene's cones

| Configuration | Scene | Roughness | Each part's difference | Each part's reading less its trace | The scene's reading less its trace |
|---|---|---|---|---|---|
| the module's | a room with a door | 0.1 | 0.007, 0.471, 0.006 | +0.007, -0.023, +0.006 | -0.009 |
| the module's | a room with a door | 0.2 | 0.006, 0.366, 0.005 | +0.006, -0.006, +0.005 | -0.001 |
| the module's | a room with a door | 0.3 | 0.005, 0.206, 0.005 | -0.002, +0.037, +0.001 | +0.019 |
| the module's | a room with a door | 0.5 | 0.012, 0.099, 0.006 | +0.001, +0.041, +0.003 | +0.023 |
| the module's | a room with a door | 0.7 | 0.026, 0.064, 0.013 | +0.004, +0.021, +0.008 | +0.014 |
| the module's | a room with a door | 1.0 | 0.051, 0.043, 0.032 | -0.001, +0.015, +0.021 | +0.013 |
| the module's | a closed box with one lamp | 0.1 | 0.364, 0.796 | +0.364, +0.796 | +0.665 |
| the module's | a closed box with one lamp | 0.2 | 0.291, 0.731 | +0.291, +0.731 | +0.597 |
| the module's | a closed box with one lamp | 0.3 | 0.189, 0.627 | +0.066, +0.564 | +0.412 |
| the module's | a closed box with one lamp | 0.5 | 0.256, 0.394 | -0.081, +0.133 | +0.068 |
| the module's | a closed box with one lamp | 0.7 | 0.206, 0.390 | -0.070, -0.086 | -0.081 |
| the module's | a closed box with one lamp | 1.0 | 0.123, 0.385 | -0.032, -0.186 | -0.139 |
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
| the module's | an open box under a sky | 0.1 | 0.303, 0.128 | +0.303, +0.128 | +0.182 |
| the module's | an open box under a sky | 0.2 | 0.197, 0.104 | +0.197, +0.104 | +0.132 |
| the module's | an open box under a sky | 0.3 | 0.085, 0.040 | +0.078, +0.039 | +0.051 |
| the module's | an open box under a sky | 0.5 | 0.034, 0.021 | +0.032, +0.010 | +0.017 |
| the module's | an open box under a sky | 0.7 | 0.025, 0.019 | +0.022, +0.009 | +0.013 |
| the module's | an open box under a sky | 1.0 | 0.023, 0.016 | +0.023, +0.003 | +0.009 |
| the module's | a long hall | 0.1 | 0.239, 0.025, 0.003 | +0.124, +0.025, +0.003 | +0.052 |
| the module's | a long hall | 0.2 | 0.152, 0.022, 0.002 | +0.051, +0.022, +0.002 | +0.025 |
| the module's | a long hall | 0.3 | 0.053, 0.006, 0.006 | -0.035, +0.002, -0.006 | -0.014 |
| the module's | a long hall | 0.5 | 0.096, 0.023, 0.037 | -0.093, -0.023, -0.036 | -0.053 |
| the module's | a long hall | 0.7 | 0.097, 0.033, 0.050 | -0.097, -0.032, -0.049 | -0.061 |
| the module's | a long hall | 1.0 | 0.073, 0.029, 0.041 | -0.071, -0.025, -0.038 | -0.046 |
| the module's | a vestibule off a sunlit court | 0.1 | 2.424, 0.078, 0.523, 0.041, 0.038 | -1.870, +0.010, +0.523, +0.039, +0.033 | -0.236 |
| the module's | a vestibule off a sunlit court | 0.2 | 1.666, 0.051, 0.343, 0.035, 0.033 | -1.304, +0.007, +0.343, +0.034, +0.029 | -0.163 |
| the module's | a vestibule off a sunlit court | 0.3 | 0.763, 0.025, 0.161, 0.020, 0.019 | -0.614, -0.010, +0.135, +0.008, +0.008 | -0.086 |
| the module's | a vestibule off a sunlit court | 0.5 | 0.220, 0.009, 0.077, 0.021, 0.019 | -0.144, 0.000, +0.053, +0.006, +0.017 | -0.012 |
| the module's | a vestibule off a sunlit court | 0.7 | 0.116, 0.011, 0.051, 0.024, 0.036 | -0.081, +0.005, +0.024, -0.011, +0.029 | -0.005 |
| the module's | a vestibule off a sunlit court | 1.0 | 0.058, 0.025, 0.032, 0.045, 0.076 | -0.039, +0.004, +0.012, -0.042, +0.055 | -0.001 |
| the module's | a court lit in a strip between arcades | 0.1 | 2.541, 0.023 | +2.541, +0.023 | +1.282 |
| the module's | a court lit in a strip between arcades | 0.2 | 1.894, 0.020 | +1.894, +0.020 | +0.957 |
| the module's | a court lit in a strip between arcades | 0.3 | 1.331, 0.004 | +1.236, +0.001 | +0.618 |
| the module's | a court lit in a strip between arcades | 0.5 | 0.787, 0.021 | +0.356, +0.019 | +0.187 |
| the module's | a court lit in a strip between arcades | 0.7 | 0.349, 0.081 | +0.113, +0.081 | +0.097 |
| the module's | a court lit in a strip between arcades | 1.0 | 0.154, 0.198 | +0.126, +0.198 | +0.162 |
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
| the module's | held out, a room with a roof window and a pillar | 0.1 | 0.238, 0.145, 0.732, 0.230 | +0.238, +0.145, +0.015, +0.230 | +0.140 |
| the module's | held out, a room with a roof window and a pillar | 0.2 | 0.149, 0.125, 0.462, 0.142 | +0.094, +0.116, +0.078, +0.142 | +0.104 |
| the module's | held out, a room with a roof window and a pillar | 0.3 | 0.093, 0.102, 0.188, 0.153 | +0.018, +0.070, +0.108, -0.091 | +0.061 |
| the module's | held out, a room with a roof window and a pillar | 0.5 | 0.052, 0.085, 0.114, 0.223 | +0.032, +0.021, +0.107, -0.181 | +0.035 |
| the module's | held out, a room with a roof window and a pillar | 0.7 | 0.055, 0.080, 0.089, 0.189 | +0.041, +0.021, +0.064, -0.131 | +0.030 |
| the module's | held out, a room with a roof window and a pillar | 1.0 | 0.045, 0.078, 0.066, 0.175 | +0.039, +0.041, +0.037, -0.125 | +0.034 |
| the module's | a low room lit by a small bright light | 0.1 | 3.217, 0.018, 0.000 | +3.217, +0.006, 0.000 | +0.754 |
| the module's | a low room lit by a small bright light | 0.2 | 2.730, 0.075, 0.000 | +2.217, -0.063, 0.000 | +0.483 |
| the module's | a low room lit by a small bright light | 0.3 | 2.231, 0.191, 0.000 | +1.910, -0.179, 0.000 | +0.350 |
| the module's | a low room lit by a small bright light | 0.5 | 1.899, 0.395, 0.000 | +1.298, -0.347, 0.000 | +0.118 |
| the module's | a low room lit by a small bright light | 0.7 | 1.349, 0.518, 0.000 | +0.408, -0.449, 0.000 | -0.144 |
| the module's | a low room lit by a small bright light | 1.0 | 0.986, 0.530, 0.000 | +0.106, -0.483, 0.000 | -0.233 |
| the module's | a red wall beside a gray floor | 0.1 | 0.337, 0.227, 0.133 | -0.109, +0.119, 0.000 | +0.038 |
| the module's | a red wall beside a gray floor | 0.2 | 0.242, 0.153, 0.100 | -0.055, +0.072, +0.005 | +0.027 |
| the module's | a red wall beside a gray floor | 0.3 | 0.115, 0.054, 0.046 | -0.012, +0.007, +0.011 | +0.003 |
| the module's | a red wall beside a gray floor | 0.5 | 0.038, 0.030, 0.021 | +0.018, -0.013, +0.009 | -0.001 |
| the module's | a red wall beside a gray floor | 0.7 | 0.020, 0.020, 0.013 | +0.012, -0.010, +0.006 | -0.001 |
| the module's | a red wall beside a gray floor | 1.0 | 0.019, 0.017, 0.011 | +0.010, -0.011, +0.004 | -0.002 |
| an engine's | a room with a door | 0.1 | 0.059, 0.504, 0.007 | +0.059, -0.109, +0.007 | -0.043 |
| an engine's | a room with a door | 0.2 | 0.059, 0.436, 0.006 | +0.058, -0.092, +0.006 | -0.034 |
| an engine's | a room with a door | 0.3 | 0.057, 0.351, 0.004 | +0.051, -0.049, +0.001 | -0.014 |
| an engine's | a room with a door | 0.5 | 0.012, 0.105, 0.010 | 0.000, +0.017, +0.005 | +0.010 |
| an engine's | a room with a door | 0.7 | 0.026, 0.063, 0.016 | +0.005, +0.046, +0.012 | +0.028 |
| an engine's | a room with a door | 1.0 | 0.053, 0.049, 0.036 | -0.001, +0.041, +0.032 | +0.029 |
| an engine's | a closed box with one lamp | 0.1 | 0.182, 0.189 | +0.182, +0.189 | +0.187 |
| an engine's | a closed box with one lamp | 0.2 | 0.123, 0.135 | +0.108, +0.124 | +0.119 |
| an engine's | a closed box with one lamp | 0.3 | 0.163, 0.192 | -0.117, -0.044 | -0.066 |
| an engine's | a closed box with one lamp | 0.5 | 0.456, 0.447 | -0.160, +0.113 | +0.030 |
| an engine's | a closed box with one lamp | 0.7 | 0.514, 0.504 | -0.370, -0.153 | -0.219 |
| an engine's | a closed box with one lamp | 1.0 | 0.382, 0.511 | -0.304, -0.283 | -0.290 |
| an engine's | a lit room beside a dark one through a wall of one cell | 0.1 | 0.001, 0.053 | -0.001, -0.053 | -0.021 |
| an engine's | a lit room beside a dark one through a wall of one cell | 0.2 | 0.001, 0.053 | -0.001, -0.053 | -0.021 |
| an engine's | a lit room beside a dark one through a wall of one cell | 0.3 | 0.001, 0.053 | -0.001, -0.053 | -0.021 |
| an engine's | a lit room beside a dark one through a wall of one cell | 0.5 | 0.012, 0.050 | -0.012, -0.050 | -0.027 |
| an engine's | a lit room beside a dark one through a wall of one cell | 0.7 | 0.031, 0.046 | -0.031, -0.046 | -0.037 |
| an engine's | a lit room beside a dark one through a wall of one cell | 1.0 | 0.055, 0.032 | -0.055, -0.032 | -0.046 |
| an engine's | a room under a lintel | 0.1 | 7.906, 3.748, 0.431 | -7.906, -3.475, +0.084 | -4.247 |
| an engine's | a room under a lintel | 0.2 | 7.221, 3.078, 0.541 | -7.221, -2.813, -0.137 | -3.797 |
| an engine's | a room under a lintel | 0.3 | 5.841, 2.134, 0.613 | -5.841, -1.874, -0.219 | -2.948 |
| an engine's | a room under a lintel | 0.5 | 1.091, 0.446, 0.162 | -1.091, -0.438, -0.154 | -0.612 |
| an engine's | a room under a lintel | 0.7 | 0.403, 0.164, 0.061 | -0.403, -0.162, -0.059 | -0.227 |
| an engine's | a room under a lintel | 1.0 | 0.148, 0.084, 0.033 | -0.147, -0.075, -0.032 | -0.091 |
| an engine's | an open box under a sky | 0.1 | 0.395, 0.230 | +0.395, +0.230 | +0.280 |
| an engine's | an open box under a sky | 0.2 | 0.289, 0.206 | +0.289, +0.206 | +0.231 |
| an engine's | an open box under a sky | 0.3 | 0.184, 0.161 | +0.170, +0.141 | +0.150 |
| an engine's | an open box under a sky | 0.5 | 0.040, 0.061 | -0.001, +0.060 | +0.042 |
| an engine's | an open box under a sky | 0.7 | 0.026, 0.027 | -0.002, +0.021 | +0.014 |
| an engine's | an open box under a sky | 1.0 | 0.015, 0.022 | +0.003, -0.002 | 0.000 |
| an engine's | a long hall | 0.1 | 1.282, 0.638, 0.638 | +0.243, -0.638, -0.638 | -0.324 |
| an engine's | a long hall | 0.2 | 1.364, 0.642, 0.640 | +0.171, -0.642, -0.640 | -0.351 |
| an engine's | a long hall | 0.3 | 1.483, 0.661, 0.648 | +0.084, -0.661, -0.648 | -0.390 |
| an engine's | a long hall | 0.5 | 0.162, 0.058, 0.027 | -0.023, -0.058, -0.027 | -0.034 |
| an engine's | a long hall | 0.7 | 0.144, 0.092, 0.049 | -0.083, -0.091, -0.049 | -0.073 |
| an engine's | a long hall | 1.0 | 0.118, 0.078, 0.049 | -0.110, -0.077, -0.049 | -0.079 |
| an engine's | a vestibule off a sunlit court | 0.1 | 4.106, 0.139, 0.346, 0.265, 0.031 | -3.872, +0.103, +0.346, +0.265, +0.031 | -0.503 |
| an engine's | a vestibule off a sunlit court | 0.2 | 3.410, 0.130, 0.181, 0.260, 0.027 | -3.306, +0.099, +0.166, +0.260, +0.027 | -0.430 |
| an engine's | a vestibule off a sunlit court | 0.3 | 2.667, 0.108, 0.135, 0.238, 0.009 | -2.616, +0.082, -0.041, +0.234, +0.006 | -0.352 |
| an engine's | a vestibule off a sunlit court | 0.5 | 0.656, 0.014, 0.166, 0.042, 0.036 | -0.504, +0.008, -0.097, +0.029, +0.034 | -0.073 |
| an engine's | a vestibule off a sunlit court | 0.7 | 0.245, 0.015, 0.084, 0.022, 0.036 | -0.189, +0.005, -0.020, +0.001, +0.035 | -0.022 |
| an engine's | a vestibule off a sunlit court | 1.0 | 0.112, 0.032, 0.048, 0.038, 0.087 | -0.102, +0.002, -0.007, -0.033, +0.086 | -0.002 |
| an engine's | a court lit in a strip between arcades | 0.1 | 0.314, 0.020 | +0.288, +0.020 | +0.154 |
| an engine's | a court lit in a strip between arcades | 0.2 | 0.625, 0.018 | -0.359, +0.018 | -0.171 |
| an engine's | a court lit in a strip between arcades | 0.3 | 1.041, 0.016 | -1.017, -0.002 | -0.510 |
| an engine's | a court lit in a strip between arcades | 0.5 | 0.794, 0.063 | +0.770, +0.059 | +0.414 |
| an engine's | a court lit in a strip between arcades | 0.7 | 0.494, 0.173 | +0.494, +0.172 | +0.333 |
| an engine's | a court lit in a strip between arcades | 1.0 | 0.529, 0.360 | +0.529, +0.360 | +0.444 |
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
| an engine's | held out, a room with a roof window and a pillar | 0.1 | 0.113, 0.142, 0.737, 0.006 | -0.045, -0.034, -0.584, -0.006 | -0.157 |
| an engine's | held out, a room with a roof window and a pillar | 0.2 | 0.226, 0.163, 0.620, 0.094 | -0.188, -0.062, -0.520, -0.094 | -0.193 |
| an engine's | held out, a room with a roof window and a pillar | 0.3 | 0.282, 0.206, 0.547, 0.327 | -0.264, -0.108, -0.490, -0.327 | -0.236 |
| an engine's | held out, a room with a roof window and a pillar | 0.5 | 0.124, 0.100, 0.097, 0.141 | +0.029, +0.023, +0.032, +0.006 | +0.026 |
| an engine's | held out, a room with a roof window and a pillar | 0.7 | 0.067, 0.079, 0.062, 0.134 | +0.039, +0.025, +0.034, -0.042 | +0.028 |
| an engine's | held out, a room with a roof window and a pillar | 1.0 | 0.045, 0.091, 0.053, 0.081 | +0.037, +0.059, +0.024, -0.012 | +0.044 |
| an engine's | a low room lit by a small bright light | 0.1 | 0.165, 0.007, 0.000 | -0.165, -0.007, 0.000 | -0.042 |
| an engine's | a low room lit by a small bright light | 0.2 | 1.166, 0.076, 0.000 | -1.166, -0.076, 0.000 | -0.313 |
| an engine's | a low room lit by a small bright light | 0.3 | 1.472, 0.192, 0.000 | -1.472, -0.192, 0.000 | -0.446 |
| an engine's | a low room lit by a small bright light | 0.5 | 0.929, 0.392, 0.000 | +0.084, -0.392, 0.000 | -0.189 |
| an engine's | a low room lit by a small bright light | 0.7 | 1.160, 0.526, 0.000 | +0.132, -0.526, 0.000 | -0.250 |
| an engine's | a low room lit by a small bright light | 1.0 | 0.988, 0.565, 0.000 | +0.036, -0.565, 0.000 | -0.293 |
| an engine's | a red wall beside a gray floor | 0.1 | 0.350, 0.594, 0.131 | -0.109, +0.349, -0.038 | +0.152 |
| an engine's | a red wall beside a gray floor | 0.2 | 0.252, 0.519, 0.099 | -0.054, +0.302, -0.033 | +0.141 |
| an engine's | a red wall beside a gray floor | 0.3 | 0.124, 0.412, 0.058 | -0.012, +0.237, -0.027 | +0.117 |
| an engine's | a red wall beside a gray floor | 0.5 | 0.047, 0.061, 0.034 | -0.018, +0.035, +0.027 | +0.020 |
| an engine's | a red wall beside a gray floor | 0.7 | 0.016, 0.022, 0.038 | +0.004, +0.005, +0.038 | +0.012 |
| an engine's | a red wall beside a gray floor | 1.0 | 0.015, 0.017, 0.045 | +0.006, -0.004, +0.044 | +0.009 |
