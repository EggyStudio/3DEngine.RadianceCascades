// The bounced light kept in the cells of the voxel store, in passes an engine dispatches one after
// another each frame with its device's writes made visible between them.
//
// A light cell is one side of a plane in a cell of the store. It keeps where its rays ended and not
// the light they brought, and it reads the light at those ends anew while anything changes, so a
// lamp that goes off is gone from every bounce a few frames later and no old light fades out of a
// mean. A ray is sent once, and what it found is a link. A scene that stands still sends no rays,
// reads no links and gives the same light to the bit.
//
// There are two kinds. A view's cell is one the pixels read, with room for 64 links. An end is one
// the links end in, with room for 16 of its own, and it takes the light of the sun and of the lamps
// at the places the links met. Ends link to ends, two rings of them behind the view's cells, and a
// third ring has the light of the lamps alone.
//
// A pixel sends no rays. It reads the four view's cells about it in its own plane, and where one is
// missing it asks for it, so the cells follow the eye. A cell beside a wall never takes light from
// the wall's other side, since a cell of the pool is found by its side too, and a short ray joins
// two places of one cell before they share one light.
//
// A cell on a copy of what moves (rc_voxel_copies) is counted in the space of the copy's thing, so
// it goes along with the copy, and its rays leave from where the copy stands in the frame. The
// light a face sends of its own is not taken into the links.
module rc_voxel_light;

__exported import rc_voxel_copies;
import rc_voxel_walk;
import rc_probes;

// The sizes of the pool and of a frame's lists, which the C# VoxelLightShape gives. View is the
// cells the pixels read and ends those the links end in. Slots is the table's count of slots less
// one, a power of two less one. Rays is the most a frame sends and asks the most cells a frame's
// pixels ask for, no fewer than the rays.
public struct VoxelLightShape
{
    public uint view;
    public uint ends;
    public uint slots;
    public uint rays;
    public uint asks;
};

// A frame's eye, its picture and its lights, and the settings an engine may change from the C#
// VoxelLightSettings' defaults.
public struct VoxelLightFrame
{
    // The eye, and how wide a pixel is at a length of 1 in a picture of the height the cells' width
    // is chosen for, so a finer picture keeps the cells of a coarser one.
    public float3 eye;
    public float pixel;

    // The way of depth 1 to the corner of the picture's first pixel, and the steps from a pixel to
    // the next one to the right and down.
    public float3 corner;
    public float3 right;
    public float3 down;

    // The picture's width and height, and the count of frames before this one.
    public uint2 size;
    public uint number;

    // Whether the sun, a lamp or the sky changed since the frame before, or the store did.
    public bool changed;

    // The way to the sun and its light, and whether there is one.
    public bool sun;
    public float3 sunWay;
    public float3 sunLight;

    // How many pixels wide a view's cell and an end are at least.
    public float cellPixels;
    public float endPixels;

    // The part of a level's reach over which a pixel mixes its light with the next level's.
    public float band;

    // The part of the ends' pool kept for the links of the view's cells.
    public float kept;

    // How many times what chance explains two cells beside one another may differ and still mix.
    public float noises;

    // The asks of a frame past which the eye has jumped, and the frames after a jump that send all
    // the rays there is room for. The others send a fourth of them.
    public uint jumpAsks;
    public uint jumpFrames;

    // The most rays a frame sends again for copies that move and nothing else.
    public uint movingRays;

    // One more than the index of the last lamp that stands, VoxelLamps at most.
    public uint lamps;

    // Whether the cells the pixels read ask the lamps too, so that a pixel gets their own light. An
    // engine that lights its pixels by its lamps itself leaves it unset.
    public bool pixelLamps;

    // Whether a pixel's face is taken from the slope of the depth, for a renderer whose normals are
    // bent by a normal map.
    public bool slope;

    // A number that gives every ray another way within its part, 0 for an engine.
    public uint draw;
};

// A lamp as the bounces take it.
public struct VoxelLamp
{
    // Its place, and how far about it the faces are its own, which stop none of its light.
    public float3 place;
    public float size;

    // Its light in this frame, and the greatest part of a color it may give, by which the cells
    // choose their lamps. A lamp that is switched off keeps the one and has none of the other, so
    // its light is there at once when it goes on.
    public float3 light;
    public float most;

    // Whether a lamp stands at the index.
    public bool stands;

    // Whether the turn found that it moved or came, and whether it came back to where it stood.
    public bool moved;
    public bool back;
};

// The lamps whose light the bounces take, and the pixels where a frame says so, which an engine
// gives by index.
public interface IVoxelLamps
{
    // The lamp at an index below VoxelLamps.
    VoxelLamp lampAt(uint index);
}
public static const uint VoxelLamps = 256u;

// A lamp from its two rows of the table the C# VoxelLightChanges writes, its place and the most it
// may give, then its light and a number of the three bits and the size in steps of 1/1024.
public VoxelLamp voxelLampOf(float4 first, float4 second)
{
    uint held = uint(second.w + 0.5);
    VoxelLamp lamp;
    lamp.place = first.xyz;
    lamp.size = float(held >> 3) / 1024.0;
    lamp.light = second.xyz;
    lamp.most = first.w;
    lamp.stands = (held & 1u) != 0u;
    lamp.moved = (held & 2u) != 0u;
    lamp.back = (held & 4u) != 0u;
    return lamp;
}

// The most boxes a turn names.
public static const uint VoxelLightBoxes = 8u;

// The frames of a turn, the first half of which go over the ends and the others over the view's
// cells.
static const uint TurnFrames = 4u;

// What changed, which the C# VoxelLightChanges gathers into turns of four frames.
public struct VoxelLightTurn
{
    // Which of the turn's four frames this one is, from 0.
    public uint part;

    // How many boxes of the store changed, VoxelLightBoxes at most.
    public uint boxes;

    // Whether the sun moved, and whether it came back to where it stood.
    public bool sun;
    public bool sunBack;

    // Whether any lamp did either, which the lamps say themselves.
    public bool lamps;

    // Whether more changed than in the turn before, so the frames after it send all the rays.
    public bool opens;

    // Whether nothing changed but the places of copies that stood before.
    public bool moves;
};

// A box of the world in which a walk reads something else than before, and how much wider a link's
// way is held against it, a cell of the store as an eye farther off may have walked it.
public struct VoxelLightBox
{
    public float3 low;
    public float3 high;
    public float margin;

    // One more than the number of the copy that went on in it and changed nothing else, or
    // VoxelLightSeveral where several did, 0 for a change of the store and a copy that came or
    // went. The box of a copy holds every place it took since it was named last, since a cell may
    // have asked while it stood at any of them.
    public uint copy;
};
public static const uint VoxelLightSeveral = 0xFFFFFFFFu;

// A turn's boxes, which an engine gives by index.
public interface IVoxelLightBoxes
{
    // The box at an index below the turn's boxes.
    VoxelLightBox boxAt(uint index);

    // The box about all of them with the widest of their margins, which the C# VoxelLightTurn
    // makes. Most cells lie far from all boxes, and it tells so at once.
    VoxelLightBox about();
}

// The rays the light sends, through the store by VoxelStoreRays or by a walk of an engine's own.
public interface IVoxelRays
{
    // What a ray that leaves a face meets, from a place along a way of length 1 to a length along
    // it.
    VoxelMet met(float3 origin, float3 way, float to, float3 face, uint seed);
}

// The rays through a store by the library's walk.
public struct VoxelStoreRays<S : IVoxelStore> : IVoxelRays
{
    public S store;

    public VoxelMet met(float3 origin, float3 way, float to, float3 face, uint seed)
    {
        return walkVoxels(store, origin, way, to, face, true, seed);
    }
};

// The rays through a store and the copies of what moves, by the library's walk.
public struct VoxelCopyRays<S : IVoxelStore, C : IVoxelReads> : IVoxelRays
{
    public S store;
    public VoxelCopyShape shape;
    public C copies;

    public VoxelMet met(float3 origin, float3 way, float to, float3 face, uint seed)
    {
        return walkVoxelsAndCopies(store, shape, copies, origin, way, to, face, true, seed);
    }
};

// The picture whose pixels read the light.
public interface IVoxelPicture
{
    // A pixel's depth along the middle of the view, 0 where nothing is seen.
    float depthAt(uint2 pixel);

    // The way of a pixel's face in the low 16 bits and in the high 16 the way it is shaded by, each
    // as voxelWayBits gives it, the same where no normal map bends it.
    uint waysAt(uint2 pixel);

    // One more than the number of the copy a pixel shows, or 0 where it shows what stands still.
    uint copyAt(uint2 pixel);
}

// A light cell's uints, two of key, the point it stands for, its state, when it was last needed,
// and by the kind of cell a view's wide cell or an end's count of links and places, then an end's
// sums of the shares of the two lamps it names and their names, or a view's sights of the cells
// beside it and its noise.
static const uint CellUints = 8u;
static const uint CellPoint = 2u;
static const uint CellState = 3u;
static const uint CellLife = 4u;
static const uint CellWide = 5u;
static const uint CellMet = 5u;
static const uint CellLamps = 6u;
static const uint CellNames = 7u;
static const uint CellSights = 6u;
static const uint CellNoise = 7u;

// A view's cell keeps one more than its wide cell in the low 20 bits of CellWide. The 8 above them
// say what it asks of the lamps, the next which of the two lists of what waits that stands in, and
// the last three which places of its side beside its own are in sight from there.
static const uint WideCell = 0xFFFFFu;
static const uint ViewWaitsAt = 20u;
static const uint ViewList = 1u << 28;
static const uint ViewSeenAt = 29u;

// A state's bits beside its way in the low 16 and the count of links it sent in 7, a view's cell
// that finer ones lean on, a cell in use, which of the four points of its key it is in 2 bits, and
// in the highest 5 the last bits of the frame its links last changed in.
static const uint StateWide = 1u << 23;
static const uint StateAlive = 1u << 24;

// A link's low 20 bits name the end it found, or the sky, a ray on its way, or an end without a
// cell. Its high 12 hold its length.
static const uint LinkSky = 0xFFFFFu;
static const uint LinkPending = 0xFFFFEu;
static const uint LinkLost = 0xFFFFDu;
static const uint LinkEnd = 0xFFFFFu;

// The links a view's cell and an end have room for.
static const uint ViewLinks = 64u;
static const uint EndLinks = 16u;

// The places an end keeps of those its links gave it, a byte each, the cell of a grid of 16 by 16
// on its own plane.
static const uint EndPlaces = 4u;

// The bits of CellMet that count the links an end met, the first four of which give it a place and
// then one in four of them up to a most.
static const uint MetLinks = (1u << 18) - 1u;
static const uint MetMost = 220u;

// What an end waits for, a bit each for the sun, for the two lamps it names, for the draw from the
// others and for a new choice of all, then which of the two lists of what waits it stands in,
// whether the turn emptied it, and whether the sun did not stand when it took a place, which it
// asks for once the sun comes back.
static const uint WaitsSun = 1u;
static const uint WaitsFirst = 2u;
static const uint WaitsSecond = 4u;
static const uint WaitsRest = 8u;
static const uint WaitsAnew = 16u;
static const uint WaitsFor = 31u;
static const uint WaitsList = 1u << 8;
static const uint WaitsEmpty = 1u << 9;
static const uint WaitsLacks = 10u;

// The 8 bits above these say what is left of the ask an end is at.
static const uint EndAsksAt = 16u;
static const uint EndAsks = 255u << EndAsksAt;

// What a view's cell waits for has the bits of an end's, two more for its third and fourth lamp and
// one for the places beside its own. In the place of the sun's stands one that says that it has
// asked no lamp yet.
static const uint WaitsNew = 1u;
static const uint WaitsThird = 32u;
static const uint WaitsFourth = 64u;
static const uint WaitsPlaces = 128u;
static const uint WaitsAgain = 126u;

// An ask goes over some frames, one part of it in each, and what a cell waits for meanwhile stands
// apart from what is left of the ask. While an ask says so in the bit of a cell's first ask, it has
// yet to look which places beside the cell's own are in sight.
static const uint AsksSights = WaitsNew;

// A frame's rays stand in a list, its links first, each a cell with the number of the link in the
// low 6 bits, and from the end of the list on back the asks of the lights, each a cell with what is
// left to ask in the low 8.

// The first uints of the lists, one a count.
static const uint ListAsked = 0u;       // the asks of the pixels
static const uint ListRound = 1u;       // the asks the round goes over
static const uint ListShares = 2u;      // the places lamps are asked from
static const uint ListHalf = 3u;        // which of a frame's two rounds is next
static const uint ListRays = 4u;        // the rays sent
static const uint ListCut = 5u;         // the step of the order the rays run out at
static const uint ListLeft = 6u;        // the cells that still take that step
static const uint ListGot = 7u;         // the cells that asked to
static const uint ListFreeView = 8u;    // the free numbers of the view's cells
static const uint ListNewView = 9u;     // the numbers of theirs given out for the first time
static const uint ListFreeEnds = 10u;   // the ends' free numbers
static const uint ListNewEnds = 11u;    // and theirs given out for the first time
static const uint ListRead = 12u;       // whether the light is read this frame
static const uint ListMoved = 13u;      // whether an end's light still moves
static const uint ListReach = 14u;      // how far from the eye fine cells are made
static const uint ListFarthest = 15u;   // the farthest a pixel asked from
static const uint ListSeenFrom = 16u;   // the eye of the frame before
static const uint ListWideOnes = 19u;   // the wide cells to mix
static const uint ListFineOnes = 20u;   // the fine cells to mix
static const uint ListQuiet = 21u;      // the frames since anything changed
static const uint ListLeads = 22u;      // the view's cells whose links are read
static const uint ListLit = 23u;        // the frames since a light changed
static const uint ListLooks = 24u;      // the rays sent from cell to cell beside it
static const uint ListEndOnes = 25u;    // the ends whose links are read
static const uint ListJump = 26u;       // the frames left that send all the rays
static const uint ListSwept = 27u;      // the rays the sweeps came to in this frame
static const uint ListSweptMost = 28u;  // and the most there is room for
static const uint ListLinks = 29u;      // the links of them, which stand first in their list
static const uint ListAskers = 30u;     // the asks
static const uint ListAskRays = 31u;    // and their rays, which stand last
static const uint ListSteps = 32u;      // the links wanted at each step of the order
static const uint StepCount = 144u;
static const uint ListServed = 177u;    // which list of what waits is served
static const uint ListNext = 178u;      // the list a turn that starts would mark in
static const uint ListInto = 179u;      // the list the turn marks in
static const uint ListWaits = 180u;     // the links and ends that wait in either
static const uint ListWanted = 181u;    // the rays the served one asks for in this frame
static const uint ListHeld = 182u;      // whether some of it is left after this frame
static const uint ListIdle = 183u;      // the frames since one last wanted any
static const uint ListCalm = 184u;      // the frames since the last of a turn
static const uint ListAgainCut = 185u;  // the step the rays of what waits run out at
static const uint ListAgainLeft = 186u; // the rays left for that step
static const uint ListAgainGot = 187u;  // and those asked for
static const uint ListStill = 188u;     // the frames since a ray came or a light changed
static const uint ListMoving = 189u;    // the most rays of what waits for copies that move, or 0
static const uint ListAgain = 192u;     // the rays of what waits at each step of the order
static const uint ListAlong = 337u;     // the rays the links on copies wait for while those go on
static const uint ListAsking = 340u;    // and those the picture's cells wait for with a name
static const uint ListGoing = 343u;     // and those of the next parts of asks under way
static const uint ListGone = 346u;      // the rays of those that were sent
static const uint ListGoneMost = 347u;  // and the most of them the frame may send
static const uint ListCopyAsks = 348u;  // the lamps the copies that go on ask in this frame
static const uint ListCopyFrom = 349u;  // where in their round they stand
static const uint ListCopies = 350u;    // how many copies those are
static const uint ListCopyLamps = 351u; // and how many lamps each asks, 0 in a frame without a turn
static const uint ListDrawing = 352u;   // the rays of all asks that go behind the names
static const uint ListHeads = 355u;

// A sweep keeps three of them, the rays its cells wait for, where it stands and how far it goes in
// this frame.
static const uint SweepFrom = 1u;
static const uint SweepPart = 2u;

// The frames without a turn after which what moved counts as standing.
static const uint StandsAfter = 8u;

// What an ask is for, an end of a link, a cell that finer ones lean on, a cell a pixel reads, or
// nothing.
static const uint AskEnd = 0u;
static const uint AskWide = 1u;
static const uint AskFine = 2u;
static const uint AskNone = 3u;

// An ask's uints, its place, its face's way with the level, the kind and one more than the rows its
// cell lies over the place, a link and its length with the color met, what the ask found, a cell, a
// slot of its own or the ask whose slot it shares, with its cell, and the copy it lies on as a key
// holds it. Its place and way are those of the space its cell is counted in, since a copy goes on
// between the frame that asks and the one that answers.
static const uint AskUints = 9u;
static const uint AskWay = 3u;
static const uint AskRowsAt = 21u;
static const uint AskLink = 4u;
static const uint AskMet = 5u;
static const uint AskGot = 6u;
static const uint AskCell = 7u;
static const uint AskCopy = 8u;
static const uint GotCell = 1u << 30;
static const uint GotSlot = 2u << 30;
static const uint GotAsk = 3u << 30;
static const uint GotNumber = (1u << 30) - 1u;

// A place the lamps are asked from, with its end and the color there.
static const uint ShareUints = 5u;

// The marks of the cells asked for in a frame, and those of the columns of cells whose light
// changed, each found by a hash.
static const uint SeenSlots = 32768u;
static const uint StampSlots = 262144u;

// The frames the passes go on for after the last change, so all that waited for its turn has had
// it.
static const uint LongestTurn = 16u;

// The frames without a ray after which an end's light takes no change below its own rounding, by
// when it has read its links some 16 times and moves by its rounding alone.
static const uint StillFrames = 64u;

// The part of a cell's light a change passes before the cells beside it are mixed anew at once, and
// the most rays from cell to cell in a frame.
static const float StirringPart = 0.0625;
static const uint MostLooks = 8192u;

// The parts the pool is swept in, one a frame. Four rounds over them are an epoch.
static const uint SweepParts = 4u;

// The slots of a key's neighborhood in the table, and the points a key may have. A key whose
// neighborhood is taken gets no cell and is asked for in every frame, which wakes every pass, so a
// neighborhood is longer than the runs of taken slots in a table half full.
static const uint KeySlots = 64u;
static const uint KeyPoints = 4u;

uint freeAt(VoxelLightShape shape, bool end) { return ListHeads + (end ? shape.view : 0u); }
uint raysAt(VoxelLightShape shape) { return ListHeads + shape.view + shape.ends; }
uint asksAt(VoxelLightShape shape) { return raysAt(shape) + shape.rays; }
uint sharesAt(VoxelLightShape shape) { return asksAt(shape) + AskUints * shape.asks; }
uint seenAt(VoxelLightShape shape) { return sharesAt(shape) + ShareUints * shape.rays; }
uint stampsAt(VoxelLightShape shape) { return seenAt(shape) + SeenSlots; }
uint onesAt(VoxelLightShape shape) { return stampsAt(shape) + StampSlots; }

// The light's parts, the ends' light, their light as a frame makes it, the sums of their colors,
// the mean of a view's cell's links, the mean way of that light with the sky's share, what the cell
// shows a pixel, light and way, the ends' places, the lamps drawn from those they do not name, and
// four uints for the lamps of a view's cell. These are its four names, the part of its places each
// reaches in twelfths, 4 bits each, with the codes of the least and of what is left, and two for
// its eight draws.
uint tintAt(VoxelLightShape shape) { return 2u * shape.ends; }
uint meanAt(VoxelLightShape shape) { return 3u * shape.ends; }
uint shownAt(VoxelLightShape shape) { return 3u * shape.ends + 2u * shape.view; }
uint placesAt(VoxelLightShape shape) { return 3u * shape.ends + 4u * shape.view; }
uint restAt(VoxelLightShape shape) { return 4u * shape.ends + 4u * shape.view; }
uint namesAt(VoxelLightShape shape, uint cell) { return 5u * shape.ends + 4u * shape.view + 4u * cell; }

// What is known of a view's cell's draws, a bit each. The low eight say that a ray comes through
// from the draw's lamp, the next that the lamp was drawn by `ScarceChance` of its weight, and the
// next that the cell sent that ray itself. Above them stands whether a turn chose names and draws,
// and then a bit for each name whose part the cell's own rays found.
uint drawnAt(VoxelLightShape shape, uint cell) { return 5u * shape.ends + 8u * shape.view + cell; }
static const uint DrawnScarce = 8u;
static const uint DrawnOwn = 16u;
static const uint DrawnByTurn = 1u << 24;
static const uint NamedOwn = 25u;
static const float ScarceChance = 0.125;

uint linkAt(VoxelLightShape shape, uint cell)
{
    return cell < shape.view ? ViewLinks * cell : ViewLinks * shape.view + EndLinks * (cell - shape.view);
}
uint cellOfLink(VoxelLightShape shape, uint link)
{
    uint ends = ViewLinks * shape.view;
    return link < ends ? link / ViewLinks : shape.view + (link - ends) / EndLinks;
}

// The marks of the links a cell sends again, behind all links, two lists of 64 bits for a view's
// cell and two of 16 in one uint for an end, whose second uint holds what it waits for.
static const uint ViewMarks = 4u;
static const uint EndMarks = 2u;
uint marksAt(VoxelLightShape shape, uint cell)
{
    uint first = ViewLinks * shape.view + EndLinks * shape.ends;
    return cell < shape.view ? first + ViewMarks * cell : first + ViewMarks * shape.view + EndMarks * (cell - shape.view);
}
uint waitsAt(VoxelLightShape shape, uint cell) { return marksAt(shape, cell) + 1u; }

// What a cell's ask holds while it chooses anew, two uints behind all marks, the names with what
// the rays found of them so far. The cell shows its last ones until all of the new are asked. A
// view's cell has in the second the code of the least and in the high 8 bits what is left to ask.
static const uint AskedUints = 2u;
uint askedAt(VoxelLightShape shape, uint cell) { return marksAt(shape, shape.view + shape.ends) + AskedUints * cell; }
uint leftToAsk<K : IVoxelReads>(VoxelLightShape shape, K links, uint cell)
{
    return cell < shape.view ? links.load(askedAt(shape, cell) + 1u) >> 24 : links.load(waitsAt(shape, cell)) >> EndAsksAt & 255u;
}
uint2 marksOf<K : IVoxelReads>(VoxelLightShape shape, K links, uint cell, uint list)
{
    uint at = marksAt(shape, cell);
    if (cell < shape.view)
        return uint2(links.load(at + 2u * list), links.load(at + 2u * list + 1u));
    return uint2(links.load(at) >> (16u * list) & 0xFFFFu, 0u);
}
void setMarks<K : IVoxelWrites>(VoxelLightShape shape, K links, uint cell, uint list, uint2 marks)
{
    uint at = marksAt(shape, cell);
    if (cell < shape.view)
    {
        links.store(at + 2u * list, marks.x);
        links.store(at + 2u * list + 1u, marks.y);
    }
    else
        links.store(at, links.load(at) & 0xFFFFu << (16u * (1u - list)) | marks.x << (16u * list));
}
uint countOf(uint2 marks) { return countbits(marks.x) + countbits(marks.y); }

// The round of epochs a frame lies in, and what a view's cell keeps of the frame it was last read
// in, four frames alike.
uint epochOf(VoxelLightFrame frame) { return frame.number / (4u * SweepParts) + 2u; }
uint clockOf(VoxelLightFrame frame) { return frame.number / 4u + 2u; }

// What an end keeps of the epoch it was marked in and its ring, less the later the epoch and the
// nearer the ring, so the least of the marks of several threads is the one that counts.
uint lifeOf(VoxelLightFrame frame, uint ring) { return (0xFFFFFFu - epochOf(frame)) << 8 | ring; }

uint sentOf(uint state) { return state >> 16 & 127u; }

// A light in a uint, three parts of 9 bits with one exponent, and back.
public uint voxelLightCode(float3 light)
{
    light = clamp(light, 0.0, 65408.0);
    float most = max(max(light.x, light.y), light.z);
    if (most < 1e-9)
        return 0u;
    int e = max(-16, int(floor(log2(most)))) + 1;
    float scale = exp2(float(9 - e));
    if (floor(most * scale + 0.5) >= 512.0)
    {
        e++;
        scale *= 0.5;
    }
    uint3 q = uint3(floor(light * scale + 0.5));
    return q.x | q.y << 9 | q.z << 18 | uint(e + 15) << 27;
}
public float3 voxelLightOf(uint code)
{
    return float3(float(code & 511u), float(code >> 9 & 511u), float(code >> 18 & 511u)) * exp2(float(code >> 27) - 24.0);
}
float brightness(float3 light) { return dot(light, float3(0.2126, 0.7152, 0.0722)); }

// The side a way looks to, two of each axis, the one toward the axis' end the odd one.
uint sideOf(float3 n)
{
    float3 m = abs(n);
    return m.x > m.y && m.x > m.z ? (n.x > 0.0 ? 1u : 0u) : m.y > m.z ? (n.y > 0.0 ? 3u : 2u) : (n.z > 0.0 ? 5u : 4u);
}

// A light cell's key, the place of its cell in the world in 19 bits an axis, its level, its side
// and its kind.
uint2 keyOf(int3 at, uint level, uint side, bool end)
{
    uint3 q = uint3(at + (1 << 18)) & 0x7FFFFu;
    return uint2(q.x | q.y << 19, q.y >> 13 | q.z << 6 | level << 25 | side << 28 | (end ? 1u << 31 : 0u));
}

// The level that says a cell lies on a copy, past the last one a store the light is kept in has.
// The key then holds the place in the copy's own space in 9 bits an axis and the copy in 30, the
// width of the cell in 3, each width twice the last from the thing's finest cells on, the copy's
// number in 14 and in 13 the count that tells it from the ones that had its number before.
static const uint OnCopy = 7u;
static const uint WidestOnCopy = 7u;
static const uint CopyNumberAt = 3u;
static const uint CopyCountAt = 17u;
static const uint CopyCountMost = (1u << 13) - 1u;

uint2 keyOnCopy(int3 at, uint copy, uint side, bool end)
{
    uint3 q = uint3(at + 256) & 511u;
    return uint2(q.x | q.y << 9 | q.z << 18 | copy << 27, copy >> 5 | OnCopy << 25 | side << 28 | (end ? 1u << 31 : 0u));
}
uint copyOfKey(uint2 key) { return key.x >> 27 | (key.y & 0x1FFFFFFu) << 5; }
uint numberOf(uint copy) { return copy >> CopyNumberAt & (1u << (CopyCountAt - CopyNumberAt)) - 1u; }
int3 placeOfKey(uint2 key)
{
    if ((key.y >> 25 & 7u) == OnCopy)
        return int3(int(key.x & 511u), int(key.x >> 9 & 511u), int(key.x >> 18 & 511u)) - 256;
    return int3(int(key.x & 0x7FFFFu), int(key.x >> 19 | (key.y & 63u) << 13), int(key.y >> 6 & 0x7FFFFu)) - (1 << 18);
}
uint levelOfKey(uint2 key) { return key.y >> 25 & 7u; }
uint sideOfKey(uint2 key) { return key.y >> 28 & 7u; }
uint hashOf(uint2 key, uint point) { return voxelMix(key.x ^ voxelMix(key.y + point * 0x9E3779B9u)); }

// The space cells are counted in, the world's or a copy's own, whose places start at the corner of
// its thing's cells. Holds the copy as a key does but for the width of the cell.
struct Space
{
    bool moves;
    uint copy;
    VoxelPose pose;
};
Space spaceOf<L : IVoxelPlaces>(L levels, bool moves, uint number)
{
    Space s;
    s.moves = moves && levels.moves();
    s.copy = 0u;
    s.pose = voxelNoPose();
    if (s.moves)
    {
        s.pose = levels.poseOf(number);
        s.copy = number << CopyNumberAt | (s.pose.count & CopyCountMost) << CopyCountAt;
    }
    return s;
}

// The space of a copy as a key holds it. One that is gone, whose number another copy may have, has
// no size.
Space spaceNamed<L : IVoxelPlaces>(L levels, bool moves, uint copy)
{
    Space s = spaceOf(levels, moves, copy >> CopyNumberAt & ((1u << VoxelCopyBits) - 1u));
    if (moves && s.copy >> CopyNumberAt != copy >> CopyNumberAt)
        s.pose.scale = 0.0;
    return s;
}
bool gone(Space s) { return s.moves && s.pose.scale <= 0.0; }

// A place and a face's way taken from the world into a space and back.
float3 placeIn(Space s, float3 p)
{
    float4 q = float4(p, 1.0);
    return s.moves ? float3(dot(s.pose.inX, q), dot(s.pose.inY, q), dot(s.pose.inZ, q)) - s.pose.low : p;
}
float3 wayIn(Space s, float3 n)
{
    return s.moves ? normalize(s.pose.outX.xyz * n.x + s.pose.outY.xyz * n.y + s.pose.outZ.xyz * n.z) : n;
}
float3 placeOut(Space s, float3 p)
{
    float4 q = float4(p + s.pose.low, 1.0);
    return s.moves ? float3(dot(s.pose.outX, q), dot(s.pose.outY, q), dot(s.pose.outZ, q)) : p;
}
float3 wayOut(Space s, float3 n)
{
    return s.moves ? normalize(s.pose.inX.xyz * n.x + s.pose.inY.xyz * n.y + s.pose.inZ.xyz * n.z) : n;
}

// The width of a space's cells at a level, or on a copy at a width, in the space and in the world,
// and the widest there is.
float cellIn<L : IVoxelLevels>(L levels, Space s, uint level)
{
    return s.moves ? s.pose.cell * float(1u << level) : levels.levelAt(level).cell;
}
float cellOut<L : IVoxelLevels>(L levels, Space s, uint level)
{
    return s.moves ? cellIn(levels, s, level) * s.pose.scale : levels.levelAt(level).cell;
}
uint widestOf<L : IVoxelLevels>(L levels, Space s) { return s.moves ? WidestOnCopy : levels.levels() - 1u; }
uint2 keyIn(Space s, int3 at, uint level, uint side, bool end)
{
    return s.moves ? keyOnCopy(at, s.copy | level, side, end) : keyOf(at, level, side, end);
}

// The level of a key's cell, or its width on a copy, and the space it is counted in.
uint widthOfKey(uint2 key)
{
    uint level = levelOfKey(key);
    return level == OnCopy ? copyOfKey(key) & 7u : level;
}
Space spaceOfKey<L : IVoxelPlaces>(L levels, uint2 key) { return spaceNamed(levels, levelOfKey(key) == OnCopy, copyOfKey(key)); }

// The place and the way a light cell stands for in the world, a way along its face from which those
// of its links are turned, the width of the cell and its level and side. Beside them the place, the
// way and the width in the space the cell is counted in, the same for what stands still.
struct Spot
{
    float3 place;
    float3 way;
    float3 edge;
    float cell;
    uint level;
    uint side;
    float3 own;
    float3 up;
    float wide;
    Space space;
};
float3 edgeOf(float3 n) { return normalize(abs(n.x) > 0.5 ? cross(n, float3(0.0, 1.0, 0.0)) : cross(n, float3(1.0, 0.0, 0.0))); }
Spot spotAt<L : IVoxelPlaces>(L levels, Space space, uint level, uint side, float3 own, float3 up)
{
    Spot s;
    s.space = space;
    s.level = level;
    s.side = side;
    s.own = own;
    s.up = up;
    s.wide = cellIn(levels, space, level);
    s.cell = cellOut(levels, space, level);
    s.place = placeOut(space, own);
    s.way = wayOut(space, up);
    s.edge = edgeOf(up);
    // The matrix takes a way along the face to one along it, so the links keep their ways on a
    // thing that turns.
    if (space.moves)
        s.edge = normalize(float3(dot(space.pose.outX.xyz, s.edge), dot(space.pose.outY.xyz, s.edge), dot(space.pose.outZ.xyz, s.edge)));
    return s;
}

// A point in 32 bits, its place along the cell's side in 10 bits an axis and its height over it in
// 12, finer, since the height is read along the plane's way. An end's height is its plane's at the
// place as it is kept. A view's cell has the row in which the plane crosses the middle of its
// column, so its height is the plane's there, while the place may lie in the row beside. Either may
// be an eighth of a cell outside the cell.
uint pointIn(float3 place, uint way, float width, uint2 key)
{
    float3 f = place / width - float3(placeOfKey(key)), n = voxelWayOf(way);
    int m = int(sideOfKey(key) >> 1), a = (m + 1) % 3, b = (m + 2) % 3;
    uint u = min(uint(f[a] * 1024.0), 1023u), v = min(uint(f[b] * 1024.0), 1023u);
    float2 to = key.y >> 31 != 0u ? (float2(float(u), float(v)) + 0.5) / 1024.0 : float2(0.5);
    float h = f[m] - ((to.x - f[a]) * n[a] + (to.y - f[b]) * n[b]) / n[m];
    return u | v << 10 | uint(round(saturate((h + 0.125) / 1.25) * 4095.0)) << 20;
}
uint2 keyAt<C : IVoxelReads>(C cells, uint cell)
{
    return uint2(cells.load(CellUints * cell), cells.load(CellUints * cell + 1u));
}
Spot spotOf<L : IVoxelPlaces, C : IVoxelReads>(L levels, C cells, uint cell)
{
    uint2 key = keyAt(cells, cell);
    uint at = cells.load(CellUints * cell + CellPoint), level = widthOfKey(key), side = sideOfKey(key);
    float3 up = voxelWayOf(cells.load(CellUints * cell + CellState) & 0xFFFFu);
    Space space = spaceOfKey(levels, key);
    int m = int(side >> 1), a = (m + 1) % 3, b = (m + 2) % 3;
    float3 f = float3(0.0);
    f[a] = (float(at & 1023u) + 0.5) / 1024.0;
    f[b] = (float(at >> 10 & 1023u) + 0.5) / 1024.0;
    f[m] = float(at >> 20) / 4095.0 * 1.25 - 0.125;
    if (key.y >> 31 == 0u)
        f[m] -= ((f[a] - 0.5) * up[a] + (f[b] - 0.5) * up[b]) / up[m];
    return spotAt(levels, space, level, side, (float3(placeOfKey(key)) + f) * cellIn(levels, space, level), up);
}

// A way of the half sphere about a normal by two numbers from 0 to 1, spread by the cosine and
// turned from a way u along the face.
float3 around(float3 n, float3 u, float a, float b)
{
    float3 v = cross(n, u);
    float r = sqrt(a), t = 2.0 * 3.14159265 * b;
    return normalize(u * (r * cos(t)) + v * (r * sin(t)) + n * sqrt(max(0.0, 1.0 - a)));
}

// The part of the half sphere a link of a cell goes to, in the upper three bits of two numbers. The
// first 16 links and all 64 each part it evenly. Four cells beside one another in a plane take four
// shifts of one order, so a cell mixed with the eight about it has all four quarters by one link of
// each, 16 parts by four and all 64 by 16. From one block of four cells to the next a chance turns
// the order, so a small bright place is not met by the same links all over a wall.
uint2 partOfLink(VoxelLightFrame frame, uint2 key, uint link)
{
    int m = int(sideOfKey(key) >> 1);
    int3 at = placeOfKey(key);
    uint y = reversebits(link), x = 0u;
    for (uint r = link, d = 1u << 31; r != 0u; r >>= 1, d ^= d >> 1)
        if ((r & 1u) != 0u)
            x ^= d;
    int a = at[(m + 1) % 3], b = at[(m + 2) % 3];
    uint i = uint(a) & 1u, j = uint(b) & 1u;
    uint turn = voxelMix(uint(a >> 1) ^ voxelMix(uint(b >> 1) + (key.y >> 25) * 0x9E3779B9u + frame.draw * 0x27D4EB2Fu));
    x ^= (j << 31) ^ (turn & 0xE0000000u);
    y ^= (i << 31 | j << 30) ^ (turn << 3 & 0xE0000000u);
    return uint2(x, y);
}

// The way of a link within its part. The four cells beside one another take the four quarters of
// it, which quarter each by the part, and a chance places the way in its quarter.
float3 wayInPart(VoxelLightFrame frame, uint2 key, Spot s, uint link, uint2 part)
{
    int m = int(sideOfKey(key) >> 1);
    int3 at = placeOfKey(key);
    uint j = voxelMix(hashOf(key, 7u) ^ link * 0x85EBCA6Bu ^ frame.draw * 0x27D4EB2Fu);
    uint turn = voxelMix((part.x >> 29 | part.y >> 29 << 3) * 0x9E3779B9u + 1u);
    // The 16 links of an end have no part so fine, and chance alone places them.
    if (key.y >> 31 != 0u)
        turn = voxelMix(j);
    uint x = (part.x & 0xE0000000u) | ((uint(at[(m + 1) % 3]) ^ turn) & 1u) << 28 | (j & 0xFFFFu) << 12;
    uint y = (part.y & 0xE0000000u) | ((uint(at[(m + 2) % 3]) ^ turn >> 1) & 1u) << 28 | (j >> 16) << 12;
    return around(s.way, s.edge, voxelChance(x), voxelChance(y));
}
float3 wayOfLink(VoxelLightFrame frame, uint2 key, Spot s, uint link)
{
    return wayInPart(frame, key, s, link, partOfLink(frame, key, link));
}

// A length in 12 bits, in steps of 0.3% from 0.004 units to over 1,000.
uint lengthBits(float t) { return uint(clamp(round((log2(max(t, 1e-6)) + 8.0) * 227.5), 0.0, 4095.0)); }
float lengthOf(uint link) { return exp2(float(link >> 20) / 227.5 - 8.0); }

// What a slot of the table holds where a cell stands, its number and 10 bits of its key's hash. A
// slot let go holds 1 until the one after it is empty, and one claimed in this round has the
// highest bit with the point and the ask that claimed it.
uint slotOfCell(uint hash, uint cell) { return 1u << 30 | hash >> 22 << 20 | cell; }

// The cell of a key's point, as GotCell with its number, or 0 where there is none. Gives its slot
// too.
uint findCell<C : IVoxelReads, T : IVoxelReads>(VoxelLightShape shape, C cells, T table, uint2 key, uint point, out uint slot)
{
    uint h = hashOf(key, point), named = slotOfCell(h, 0u);
    slot = h & shape.slots;
    for (uint k = 0u; k < KeySlots; k++)
    {
        slot = (h + k) & shape.slots;
        uint v = table.load(slot);
        if (v == 0u)
            return 0u;
        if ((v & 0xFFF00000u) != named)
            continue;
        uint cell = v & 0xFFFFFu;
        if (all(keyAt(cells, cell) == key) && (cells.load(CellUints * cell + CellState) >> 25 & 3u) == point)
            return GotCell | cell;
    }
    return 0u;
}

// A cell whose links came to nothing, nor any beside it, shows its wide cell's light, and a pixel
// reads the wide one in its place. The bits of a shown way, set where the cell has light to show,
// the sky's share in 8, whether it leans on its wide cell, whether it is one of those bare ones,
// whether it was ever mixed, and in the last 4 how much light its own face gives back, one more
// than that many fourteenths.
static const uint ShownStands = 1u << 16;
static const uint ShownLeans = 1u << 25;
static const uint ShownBare = 1u << 26;
static const uint ShownMixed = 1u << 27;
static const uint ShownGivesAt = 28u;
static const float GivesParts = 14.0;

uint shownWay<G : IVoxelReads>(VoxelLightShape shape, G light, uint cell)
{
    return light.load(shownAt(shape) + shape.view + cell);
}
uint wideOf<C : IVoxelReads>(C cells, uint cell) { return cells.load(CellUints * cell + CellWide) & WideCell; }
uint shownCell<C : IVoxelReads, G : IVoxelReads>(VoxelLightShape shape, C cells, G light, uint cell)
{
    uint wide = wideOf(cells, cell);
    return wide != 0u && (shownWay(shape, light, cell) & ShownBare) != 0u ? wide - 1u : cell;
}
bool shows<C : IVoxelReads, G : IVoxelReads>(VoxelLightShape shape, C cells, G light, uint cell)
{
    return (shownWay(shape, light, shownCell(shape, cells, light, cell)) & ShownStands) != 0u;
}
float shareOf(uint shown) { return float(shown >> 17 & 255u) / 255.0; }

float3 askedPlace<I : IVoxelReads>(I lists, uint at)
{
    return float3(asfloat(lists.load(at)), asfloat(lists.load(at + 1u)), asfloat(lists.load(at + 2u)));
}
uint kindOfAsk(uint way) { return way >> 19 & 3u; }
Space askedSpace<L : IVoxelPlaces, I : IVoxelReads>(L levels, I lists, uint at)
{
    return spaceNamed(levels, (lists.load(at + AskWay) >> 16 & 7u) == OnCopy, lists.load(at + AskCopy));
}

// The level an ask names, or the width on a copy, its key, and the spot its cell would have there.
uint levelOfAsk<I : IVoxelReads>(I lists, uint at)
{
    uint level = lists.load(at + AskWay) >> 16 & 7u;
    return level == OnCopy ? lists.load(at + AskCopy) & 7u : level;
}
uint2 askedKey<L : IVoxelPlaces, I : IVoxelReads>(L levels, I lists, uint at)
{
    uint w = lists.load(at + AskWay), l = levelOfAsk(lists, at);
    uint side = sideOf(voxelWayOf(w & 0xFFFFu));
    Space space = askedSpace(levels, lists, at);
    int3 own = int3(floor(askedPlace(lists, at) / cellIn(levels, space, l)));
    own[side >> 1] += int(w >> AskRowsAt & 3u) - 1;
    return keyIn(space, own, l, side, kindOfAsk(w) == AskEnd);
}
Spot askedSpot<L : IVoxelPlaces, I : IVoxelReads>(L levels, I lists, uint at)
{
    float3 up = voxelWayOf(lists.load(at + AskWay) & 0xFFFFu);
    return spotAt(levels, askedSpace(levels, lists, at), levelOfAsk(lists, at), sideOf(up), askedPlace(lists, at), up);
}

// Writes the place, the way and the cell an ask is for, a level's or a width on a copy, which may
// lie a row over the place or under it.
void asksFor<I : IVoxelWrites>(I lists, uint at, Space space, uint level, float3 own, uint up, uint kind, int rows)
{
    lists.store(at, asuint(own.x));
    lists.store(at + 1u, asuint(own.y));
    lists.store(at + 2u, asuint(own.z));
    lists.store(at + AskWay, up | (space.moves ? OnCopy : level) << 16 | kind << 19 | uint(rows + 1) << AskRowsAt);
    lists.store(at + AskCopy, space.moves ? space.copy | level : 0u);
}

// What the copies that go on see of the lamps, behind all lists. A copy has the place its number
// comes to, so of two that come to one place the first has it. Behind the copies by their numbers
// from 1 stand what their poses came to at the turn before, whether they go on, and the places in
// the order the copies ask in. Then for each place a uint a lamp, a bit for each of eight rays that
// came through and, above them, one for each that was sent.
static const uint CopyPlaces = 64u;
static const uint CopyLamps = 256u;
static const uint CopyRays = 2u;
uint copiesAt(VoxelLightShape shape) { return onesAt(shape) + max(shape.view, shape.ends); }
uint sightAt(VoxelLightShape shape, uint place, uint lamp) { return copiesAt(shape) + 4u * CopyPlaces + CopyLamps * place + lamp; }

// Where the copies that go on stand, behind what they see and by the same places. One holds the
// copy's number from 1, whether its pose of the turn before is known, the rows that take a place of
// the world to the thing in the last turn and in the one before, how far it may have been from both
// between them, and the corners of its box in the world in the last turn.
static const uint WentUints = 33u;
static const uint WentKnown = 1u;
static const uint WentNow = 2u;
static const uint WentBefore = 14u;
static const uint WentReach = 26u;
static const uint WentLow = 27u;
static const uint WentHigh = 30u;
uint wentAt(VoxelLightShape shape, uint copy) { return sightAt(shape, CopyPlaces, 0u) + WentUints * (copy % CopyPlaces); }

// Where an ask of the frame stands with what it waits for and the first of its rays, and a ray.
uint askersAt(VoxelLightShape shape, uint ask) { return copiesAt(shape) + (4u + CopyLamps + WentUints) * CopyPlaces + 2u * ask; }
uint askRayAt(VoxelLightShape shape, uint ray) { return raysAt(shape) + shape.rays - 1u - ray; }

// Whether a cell lies on a copy whose turns choose its names, while they go on. They do in each
// frame a turn goes over, and the pass that does so says it itself, as it ends the calm meanwhile.
bool rides<C : IVoxelReads, I : IVoxelReads>(VoxelLightShape shape, C cells, I lists, uint cell, bool turns)
{
    uint2 key = keyAt(cells, cell);
    if (lists.load(ListMoving) == 0u || !turns || levelOfKey(key) != OnCopy)
        return false;
    uint number = numberOf(copyOfKey(key)), at = copiesAt(shape) + number % CopyPlaces;
    return lists.load(at) == number + 1u && lists.load(at + 2u * CopyPlaces) != 0u;
}

// The eight parts of a copy's box its rays start from, cut in two three times across what is then
// its longest side, so a long thing has them in a row. Where a place in the box lies between their
// middles is how much each counts for it.
uint3 cutOfBox(float3 size)
{
    uint3 parts = uint3(1u);
    for (uint i = 0u; i < 3u; i++)
    {
        float3 each = size / float3(parts);
        if (each.x >= each.y && each.x >= each.z)
            parts.x *= 2u;
        else if (each.y >= each.z)
            parts.y *= 2u;
        else
            parts.z *= 2u;
    }
    return parts;
}
uint3 partOfBox(uint3 parts, uint k) { return uint3(k % parts.x, k / parts.x % parts.y, k / (parts.x * parts.y)); }
struct PartsNear
{
    float4 low;
    float4 high;
};
PartsNear partsNear(Spot s)
{
    float3 size = max(s.space.pose.most - s.space.pose.least, 1e-6);
    uint3 parts = cutOfBox(size);
    float3 at = clamp((s.own + s.space.pose.low - s.space.pose.least) / size * float3(parts) - 0.5, 0.0, float3(parts - 1u));
    PartsNear near;
    for (uint k = 0u; k < 8u; k++)
    {
        float3 off = saturate(1.0 - abs(at - float3(partOfBox(parts, k))));
        if (k < 4u)
            near.low[k] = off.x * off.y * off.z;
        else
            near.high[k - 4u] = off.x * off.y * off.z;
    }
    return near;
}

// The part of a lamp in sight about a place by its copy's rays, a half while none was sent there.
float sightOf(PartsNear near, uint bits)
{
    float4 low = near.low * float4(bits >> uint4(8u, 9u, 10u, 11u) & 1u), high = near.high * float4(bits >> uint4(12u, 13u, 14u, 15u) & 1u);
    float sent = dot(low, float4(1.0)) + dot(high, float4(1.0));
    float open = dot(low, float4(bits >> uint4(0u, 1u, 2u, 3u) & 1u)) + dot(high, float4(bits >> uint4(4u, 5u, 6u, 7u) & 1u));
    return sent > 1e-3 ? open / sent : 0.5;
}
static const float SeenPart = 0.5;

// Starts a round of asks, by one thread. A frame has two, one for what its pixels asked for in the
// frame before and one for the ends of the rays it sent. The second settles whether the light is
// read this frame. The first takes the turn renewVoxelLights goes over after it, one of no boxes in
// a frame without any.
public void turnVoxelLight<L : IVoxelPlaces, B : IVoxelLightBoxes, I : IVoxelAtomics>(VoxelLightShape shape, VoxelLightFrame frame, VoxelLightTurn turn, L levels, B boxes, I lists)
{
    if (lists.load(ListHalf) == 0u)
    {
        if (turn.part == 0u)
            keepsWent(shape, turn, levels, boxes, lists);
        uint round = min(lists.load(ListAsked), shape.asks) & ~1u;
        lists.store(ListRound, round);
        lists.store(ListAsked, 0u);
        lists.store(ListShares, 0u);
        lists.store(ListRays, 0u);
        lists.store(ListLinks, 0u);
        lists.store(ListAskers, 0u);
        lists.store(ListAskRays, 0u);
        // An eye that jumps asks for more cells at once than one that walks. The frames after the
        // jump send all the rays there is room for, so a room it comes to is lit in a few frames.
        uint jump = round > frame.jumpAsks ? frame.jumpFrames : max(lists.load(ListJump), 1u) - 1u;
        // What waits is sent with all the rays too once no turn follows the last one.
        uint calm = min(lists.load(ListCalm) + 1u, 255u), wanted = lists.load(ListWanted);
        lists.store(ListCalm, calm);
        lists.store(ListJump, wanted != 0u && calm > 1u && lists.load(ListMoving) == 0u ? max(jump, 1u) : jump);
        lists.store(ListGot, 0u);
        for (uint s = 0u; s <= StepCount; s++)
        {
            lists.store(ListSteps + s, 0u);
            lists.store(ListAgain + s, 0u);
        }
        // What waits stands in two lists. One is served until it is empty and the other takes what
        // a turn marks meanwhile, so what was served and is marked again goes behind all that
        // waits. With both empty a turn marks in the one that is served.
        uint served = lists.load(ListServed), idle = wanted != 0u ? 0u : min(lists.load(ListIdle) + 1u, 255u);
        if (lists.load(ListHeld) == 0u && lists.load(ListWaits) != 0u)
            served ^= 1u;
        lists.store(ListServed, served);
        lists.store(ListIdle, idle);
        lists.store(ListNext, idle > 1u ? served : served ^ 1u);
        lists.store(ListWanted, 0u);
        lists.store(ListAgainGot, 0u);
        lists.store(ListAlong, 0u);
        lists.store(ListGoing, 0u);
        lists.store(ListCopyLamps, 0u);
        lists.store(ListGone, 0u);
        lists.store(ListAsking, 0u);
        lists.store(ListDrawing, 0u);
        lists.store(ListSwept, 0u);
        // The farthest fine cells give way while the view's part of the pool is nearly full, and
        // come back once a quarter of it is free, so an eye that rests comes to rest between.
        uint kept = lists.load(ListReach);
        float reach = kept == 0u ? 1e4 : asfloat(kept);
        uint used = lists.load(ListNewView) - lists.load(ListFreeView);
        if (used > shape.view / 16u * 15u)
        {
            // The sweep comes by every cell in 4 frames, and 2% a frame gives it the time to let go
            // of what fell out.
            reach = reach > 4e3 ? max(asfloat(lists.load(ListFarthest)), 1.0) : reach * 0.98;
        }
        else if (used < shape.view / 4u * 3u)
            reach = min(reach * 1.005, 1e4);
        lists.store(ListReach, asuint(reach));
        lists.store(ListFarthest, 0u);
        lists.store(ListHalf, 1u);
        return;
    }
    uint rays = lists.load(ListLinks) + lists.load(ListAskRays);
    lists.store(ListRays, rays);
    lists.store(ListRound, rays);
    // The mirrored way of every cell turns with the eye's place, and the sky's share along it is
    // summed anew.
    uint3 from = asuint(frame.eye);
    bool stepped = lists.load(ListSeenFrom) != from.x || lists.load(ListSeenFrom + 1u) != from.y || lists.load(ListSeenFrom + 2u) != from.z;
    lists.store(ListSeenFrom, from.x);
    lists.store(ListSeenFrom + 1u, from.y);
    lists.store(ListSeenFrom + 2u, from.z);
    bool stirred = frame.changed || lists.load(ListMoved) != 0u || rays != 0u || stepped || lists.load(ListLooks) >= MostLooks;
    uint quiet = stirred ? 0u : min(lists.load(ListQuiet) + 1u, 255u);
    lists.store(ListQuiet, quiet);
    lists.store(ListLit, frame.changed ? 0u : min(lists.load(ListLit) + 1u, 255u));
    lists.store(ListStill, frame.changed || rays != 0u ? 0u : min(lists.load(ListStill) + 1u, 255u));
    lists.store(ListWideOnes, 0u);
    lists.store(ListFineOnes, 0u);
    lists.store(ListLeads, 0u);
    lists.store(ListEndOnes, 0u);
    lists.store(ListLooks, 0u);
    lists.store(ListRead, quiet < LongestTurn ? 1u : 0u);
    lists.store(ListMoved, 0u);
    lists.store(ListHalf, 0u);
}

// The asks of a round in an order that parts those beside one another. The first to come to a cell
// gives it its point, and rays beside one another in the list end beside one another.
uint shuffled(uint i, uint count) { return i * (count % 7919u != 0u ? 7919u : 7907u) % count; }

// How far a place is lifted off its face for a ray to others of one cell, over what the store keeps
// a plane off by.
float liftOf(float cell) { return min(0.125 * cell, 0.1); }

// Whether a short ray between two places of one cell meets nothing, each lifted off its face.
bool sees<R : IVoxelRays>(R rays, Spot from, Spot to, uint seed)
{
    float lift = liftOf(from.cell);
    float3 a = from.place + from.way * lift, d = to.place + to.way * lift - a;
    float t = length(d);
    return t < 1e-3 || rays.met(a, d / t, t, from.way, seed).kind == VoxelMissed;
}

// Whether a cell's point lies in the plane a place lies in, near enough and faced alike.
bool fits(float3 p, float3 n, float3 q, float3 m, float cell) { return dot(m, n) >= 0.7 && abs(dot(n, q - p)) <= 0.5 * cell; }

// Finds the cell an ask belongs to or claims a slot for it, a thread an ask of the round. A key has
// up to four points, and an ask joins the first that lies in its plane, for a pixel's own cell, or
// that a short ray from it sees, so no two rooms that a cell reaches into share a point. A point is
// empty again once its cell is let go, so whoever looks for a cell looks past the empty ones too.
public void claimVoxelLights<L : IVoxelPlaces, R : IVoxelRays, C : IVoxelReads, T : IVoxelClaims, I : IVoxelAtomics>(VoxelLightShape shape, L levels, R rays, C cells, T table, I lists, uint thread)
{
    uint round = lists.load(ListRound);
    if (thread >= round)
        return;
    uint i = shuffled(thread, round), at = asksAt(shape) + AskUints * i, w = lists.load(at + AskWay), kind = kindOfAsk(w);
    lists.store(at + AskGot, 0u);
    if (kind == AskNone)
        return;
    uint2 key = askedKey(levels, lists, at);
    Spot mine = askedSpot(levels, lists, at);
    // The copy a pixel of the frame before showed may be gone.
    if (gone(mine.space))
        return;
    // A pixel's own cell may stand behind a point that is empty, so all are looked through before
    // one is claimed. An end made twice costs its links again and nothing else.
    for (uint j = 0u; j < KeyPoints && kind == AskFine; j++)
    {
        uint slot, got = findCell(shape, cells, table, key, j, slot);
        if (got == 0u)
            continue;
        Spot stands = spotOf(levels, cells, got & GotNumber);
        if (fits(mine.place, mine.way, stands.place, stands.way, mine.cell))
        {
            lists.store(at + AskGot, got);
            return;
        }
    }
    for (uint j = 0u; j < KeyPoints; j++)
    {
        uint h = hashOf(key, j), got = 0u;
        for (uint again = 0u; again < 16u && got == 0u; again++)
        {
            uint spare = ~0u, was = 0u;
            for (uint k = 0u; k < KeySlots && got == 0u; k++)
            {
                uint slot = (h + k) & shape.slots, v = table.load(slot);
                if (v <= 1u && spare == ~0u)
                {
                    spare = slot;
                    was = v;
                }
                if (v == 0u)
                    break;
                if (v >> 31 != 0u)
                {
                    uint a = v & 0x1FFFFFFFu;
                    if ((v >> 29 & 3u) == j && all(askedKey(levels, lists, asksAt(shape) + AskUints * a) == key))
                        got = GotAsk | a;
                }
                else if ((v & 0xFFF00000u) == slotOfCell(h, 0u))
                {
                    uint c = v & 0xFFFFFu;
                    if (all(keyAt(cells, c) == key) && (cells.load(CellUints * c + CellState) >> 25 & 3u) == j)
                        got = GotCell | c;
                }
            }
            if (got != 0u)
                break;
            if (spare == ~0u)
                return;
            // A swap may give the value it was to find and write nothing, so the slot is read
            // again. A claim names its ask, and none but the thread that wrote it changes it in
            // this pass.
            uint claim = 1u << 31 | j << 29 | i;
            if (table.swap(spare, was, claim) == was && table.load(spare) == claim)
            {
                lists.store(at + AskGot, GotSlot | j);
                lists.store(at + AskCell, spare);
                return;
            }
        }
        if (got == 0u)
            return;
        Spot first;
        if (got >> 30 == 1u)
            first = spotOf(levels, cells, got & GotNumber);
        else
            first = askedSpot(levels, lists, asksAt(shape) + AskUints * (got & GotNumber));
        bool joins = kind == AskFine ? fits(mine.place, mine.way, first.place, first.way, mine.cell) : sees(rays, mine, first, h + i);
        // The fourth point takes in whoever is left, but for a pixel's own cell.
        if (joins || j == KeyPoints - 1u && kind != AskFine)
        {
            lists.store(at + AskGot, got);
            return;
        }
    }
}

// The ring an ask's cell is made in, 0 for the view's own.
uint ringOfAsk<C : IVoxelReads, I : IVoxelReads>(VoxelLightShape shape, C cells, I lists, uint at, uint kind)
{
    if (kind != AskEnd)
        return 0u;
    uint owner = cellOfLink(shape, lists.load(at + AskLink));
    return owner < shape.view ? 1u : (cells.load(CellUints * owner + CellLife) & 255u) + 1u;
}

// How much light a face gives back, in the bits of a shown way, found once for a cell by a short
// ray onto the place it stands for. Half where the ray meets nothing.
uint givesOf<R : IVoxelRays>(R rays, Spot s, uint seed)
{
    VoxelMet met = rays.met(s.place + s.way * s.cell, -s.way, 2.0 * s.cell, s.way, seed);
    float gives = met.kind == VoxelMissed ? 0.5 : saturate(brightness(met.color));
    return 1u + uint(gives * GivesParts + 0.5) << ShownGivesAt;
}

// Gives each claimed slot a cell, a thread an ask. A part of the ends' pool is kept for the view's
// links, an eighth before it from the third ring, and the last 32nd of the view's part from its
// fine cells, so what lies nearest to the eye is made last to go without.
public void makeVoxelLights<L : IVoxelPlaces, R : IVoxelRays, C : IVoxelWrites, G : IVoxelWrites, T : IVoxelWrites, I : IVoxelAtomics>(VoxelLightShape shape, VoxelLightFrame frame, L levels, R rays, C cells, G light, T table, I lists, uint thread)
{
    if (thread >= lists.load(ListRound))
        return;
    uint at = asksAt(shape) + AskUints * thread, got = lists.load(at + AskGot);
    if (got >> 30 != 2u)
        return;
    uint w = lists.load(at + AskWay), kind = kindOfAsk(w), slot = lists.load(at + AskCell), ring = ringOfAsk(shape, cells, lists, at, kind), j = got & 3u, n = ~0u;
    bool end = kind == AskEnd;
    uint heads = end ? ListFreeEnds : ListFreeView, fresh = end ? ListNewEnds : ListNewView;
    uint most = end ? shape.ends : shape.view, used = lists.load(fresh) - lists.load(heads);
    if (end ? ring < 2u || float(used) < float(most) * (1.0 - frame.kept - (ring < 3u ? 0.0 : 0.125)) : kind == AskWide || used < most / 32u * 31u)
    {
        uint left = lists.add(heads, ~0u);
        if (int(left) > 0)
            n = lists.load(freeAt(shape, end) + left - 1u);
        else
        {
            lists.add(heads, 1u);
            uint next = lists.add(fresh, 1u);
            if (next < most)
                n = next + (end ? shape.view : 0u);
            else
                lists.add(fresh, ~0u);
        }
    }
    if (n == ~0u)
    {
        table.store(slot, 1u);
        lists.store(at + AskGot, 0u);
        lists.store(at + AskCell, ~0u);
        return;
    }
    uint2 key = askedKey(levels, lists, at);
    uint c = CellUints * n;
    Spot s = askedSpot(levels, lists, at);
    cells.store(c, key.x);
    cells.store(c + 1u, key.y);
    cells.store(c + CellPoint, pointIn(s.own, w & 0xFFFFu, s.wide, key));
    cells.store(c + CellState, (w & 0xFFFFu) | StateAlive | j << 25 | (kind == AskWide ? StateWide : 0u));
    cells.store(c + CellLife, end ? lifeOf(frame, ring) : clockOf(frame));
    cells.store(c + CellWide, end ? 0u : WaitsNew << ViewWaitsAt);
    cells.store(c + CellLamps, 0u);
    cells.store(c + CellNames, 0u);
    if (end)
    {
        uint e = n - shape.view;
        light.store(e, 0u);
        light.store(shape.ends + e, 0u);
        light.store(tintAt(shape) + e, 0u);
        light.store(placesAt(shape) + e, 0u);
        light.store(restAt(shape) + e, 0u);
    }
    else
    {
        for (uint k = 0u; k < 3u; k++)
            light.store(meanAt(shape) + k * shape.view + n, 0u);
        for (uint k = 0u; k < 4u; k++)
            light.store(namesAt(shape, n) + k, 0u);
        light.store(drawnAt(shape, n), 0u);
        light.store(shownAt(shape) + shape.view + n, givesOf(rays, s, n));
    }
    table.store(slot, slotOfCell(hashOf(key, j), n));
    lists.store(at + AskCell, n);
}

// The cell an ask came to in its round, or ~0.
uint cellOfAsk<I : IVoxelReads>(VoxelLightShape shape, I lists, uint at)
{
    uint got = lists.load(at + AskGot), kind = got >> 30;
    if (kind == 0u)
        return ~0u;
    if (kind == 1u)
        return got & GotNumber;
    return lists.load((kind == 2u ? at : asksAt(shape) + AskUints * (got & GotNumber)) + AskCell);
}

// Writes what the asks came to, a thread an ask, a cell's wide one, or a link with its end's count
// of links. An end without a cell is the next wider one that stands there. The first four links of
// an end give it places the lamps are asked from, and one of four after them, by chance, since
// links beside one another in the order end beside one another.
public void tieVoxelLights<L : IVoxelPlaces, C : IVoxelClaims, K : IVoxelWrites, T : IVoxelReads, I : IVoxelAtomics>(VoxelLightShape shape, VoxelLightFrame frame, L levels, C cells, K links, T table, I lists, uint thread)
{
    uint round = lists.load(ListRound);
    if (thread >= round)
        return;
    uint i = shuffled(thread, round), at = asksAt(shape) + AskUints * i, w = lists.load(at + AskWay), kind = kindOfAsk(w);
    if (kind == AskNone)
        return;
    uint n = cellOfAsk(shape, lists, at);
    if (kind == AskWide)
    {
        if (n == ~0u)
            return;
        if ((cells.load(CellUints * n + CellState) & StateWide) == 0u)
            cells.join(CellUints * n + CellState, StateWide);
        // The sweep keeps a wide cell for each fine one that leans on it, once in four frames.
        // Until it first comes by a new one the wide cell stands by this, or its number would go to
        // a cell of another place.
        cells.store(CellUints * n + CellLife, clockOf(frame));
        return;
    }
    if (kind == AskFine)
    {
        uint wide = cellOfAsk(shape, lists, at - AskUints);
        if (n != ~0u && lists.load(at + AskGot) >> 30 == 2u && wide != n)
            cells.store(CellUints * n + CellWide, cells.load(CellUints * n + CellWide) & ~WideCell | wide + 1u);
        return;
    }
    uint link = lists.load(at + AskLink);
    if (n == ~0u)
    {
        float3 p = askedPlace(lists, at);
        Space space = askedSpace(levels, lists, at);
        uint side = sideOf(voxelWayOf(w & 0xFFFFu)), slot;
        for (uint l = levelOfAsk(lists, at) + 1u; l <= widestOf(levels, space) && n == ~0u; l++)
        {
            uint f = findCell(shape, cells, table, keyIn(space, int3(floor(p / cellIn(levels, space, l))), l, side, true), 0u, slot);
            if (f != 0u)
                n = f & GotNumber;
        }
    }
    if (n == ~0u)
    {
        links.store(link, LinkLost);
        return;
    }
    uint met = lists.load(at + AskMet), leads = (n - shape.view) | (met & 0xFFFu) << 20, led = links.load(link);
    links.store(link, leads);
    cells.least(CellUints * n + CellLife, lifeOf(frame, ringOfAsk(shape, cells, lists, at, AskEnd)));
    // A link sent again that ends where it did was counted when it first came. One whose end was
    // emptied since has lost its length and counts anew.
    uint c = CellUints * n + CellMet;
    if (led == leads || (cells.load(c) & MetLinks) >= 0x3F000u)
        return;
    uint before = cells.add(c, 1u) & MetLinks;
    if (before < EndPlaces || (voxelMix(link ^ 0x2545F491u) & 3u) == 0u && before < MetMost)
    {
        uint s = sharesAt(shape) + ShareUints * lists.add(ListShares, 1u);
        for (uint k = 0u; k < 3u; k++)
            lists.store(s + k, lists.load(at + k));
        lists.store(s + 3u, n);
        lists.store(s + 4u, met >> 12);
    }
}

// The order the rays go out in, in steps, 8 links of each wide cell, 4 of each end, then the rest
// of the wide cells', of the ends' and the fine cells'. Each cell takes its next link after every
// like cell took its last, so a frame short of rays gives every new cell a few before any takes
// many.
static const uint KindWide = 0u;
static const uint KindEnd = 1u;
static const uint KindFine = 2u;
static const uint KindRests = 3u;

uint kindOfCell<C : IVoxelReads>(VoxelLightShape shape, VoxelLightFrame frame, C cells, uint cell, uint state)
{
    if ((state & StateAlive) == 0u)
        return KindRests;
    uint life = cells.load(CellUints * cell + CellLife);
    if (cell < shape.view)
    {
        if ((state & StateWide) != 0u)
            return KindWide;
        // A fine cell that no pixel has read for some frames sends nothing until one reads it
        // again.
        return life + 2u < clockOf(frame) ? KindRests : KindFine;
    }
    return (life & 255u) < 3u && life >> 8 <= 0xFFFFFFu - epochOf(frame) + 1u ? KindEnd : KindRests;
}

// The links a cell has sent once the first steps of the order are done.
uint linksBy(uint kind, uint step)
{
    if (kind == KindWide)
        return step <= 8u ? step : step <= 12u ? 8u : min(ViewLinks, step - 4u);
    if (kind == KindEnd)
        return step <= 8u ? 0u : step <= 12u ? step - 8u : step <= 68u ? 4u : min(EndLinks, step - 64u);
    return kind == KindFine && step > 80u ? min(ViewLinks, step - 80u) : 0u;
}
void wants<I : IVoxelAtomics>(I lists, uint steps, uint from, uint to)
{
    if (from < to)
    {
        lists.add(steps + from, 1u);
        lists.add(steps + to, ~0u);
    }
}

void wantsAsk<I : IVoxelAtomics>(I lists, uint step, uint cost)
{
    lists.add(step, cost);
    lists.add(step + 1u, 0u - cost);
}

// Counts a cell's links from one count to another at the steps of the order linksBy gives them.
void wantsLinks<I : IVoxelAtomics>(I lists, uint steps, uint kind, uint from, uint to)
{
    if (kind == KindWide)
    {
        wants(lists, steps, from, min(to, 8u));
        wants(lists, steps, max(from, 8u) + 4u, to + 4u);
    }
    if (kind == KindEnd)
    {
        wants(lists, steps, from + 8u, min(to, 4u) + 8u);
        wants(lists, steps, max(from, 4u) + 64u, to + 64u);
    }
    if (kind == KindFine)
        wants(lists, steps, from + 80u, to + 80u);
}

// The step after the last of a cell's links that wait where copies alone went on. The cells that
// wait for the most go first until all wait for as many, since those are the cells beside the copy,
// and the cells the picture reads go before the ends.
uint lastAgain(uint kind) { return kind == KindEnd ? ViewLinks + EndLinks : ViewLinks; }

// The links of those a cell waits for that are sent once the first steps of the order are done.
uint againBy(bool moving, uint kind, uint all, uint step)
{
    return min(all, moving ? max(step + all, lastAgain(kind)) - lastAgain(kind) : linksBy(kind, step));
}

// The step at which a cell asks the lights again, with the first links of the ends.
static const uint AskStep = 8u;

// What the eye sees goes first, so the ends ask a step later than the view's cells.
uint askStep(bool view) { return view ? AskStep : AskStep + 1u; }

// The bit of a lamp a cell names, those of all it names, and what it waits for where it asks for a
// new choice.
uint nameWaits(uint k) { return k < 2u ? WaitsFirst << k : WaitsThird << (k - 2u); }
uint allNames(uint many) { return many > 2u ? WaitsFirst | WaitsSecond | WaitsThird | WaitsFourth : WaitsFirst | WaitsSecond; }

// What an ask starts with for what a cell waits for. One from the places beside a cell's own asks
// all lamps from there, and those it asks from all places besides, for which it chooses anew.
uint asksOf(bool view, uint waits)
{
    if (!view || (waits & WaitsPlaces) == 0u)
        return waits;
    return waits | AsksSights | allNames(ViewNames) | ((waits & allNames(ViewNames)) != 0u ? WaitsAnew | WaitsRest : 0u);
}

// Whether an ask is a view's cell's first, from its own place, and whether it looks which of the
// places beside that one are in sight.
bool isFirst(bool view, uint asks) { return view && (asks & (WaitsNew | WaitsPlaces)) == WaitsNew; }
bool looksFor(bool view, uint asks) { return view && (asks & (AsksSights | WaitsPlaces)) == (AsksSights | WaitsPlaces); }

// The rays of an ask go by fours, one from each place. These are the fours to its names and those
// to the sun and to the lamps drawn.
uint nameFours(uint asks) { return countbits(asks & allNames(ViewNames)); }
uint restFours(bool view, uint asks)
{
    uint rest = (asks & WaitsRest) != 0u ? 1u : 0u;
    return view ? (asks & WaitsPlaces) != 0u ? 1u + rest : 2u * rest : rest + (asks & WaitsSun);
}

// The fours an ask that chooses anew starts with. How many lamps it has to ask hangs on which of
// them it knows, and what those leave goes to the lamps next in line.
static const uint AnewFours = 4u;

// The fours a frame sends of an ask. The draws hang on the names, so they go once those stand. All
// passes of a frame count an ask by these, since each of its rays has a place of its own in their
// list.
uint foursOf(bool view, uint asks, bool starts)
{
    if (isFirst(view, asks))
        return 2u;
    if (starts && (asks & (WaitsAnew | (view ? WaitsPlaces : 0u))) == WaitsAnew)
        return view ? AnewFours : EndNames;
    uint names = nameFours(asks), looks = looksFor(view, asks) ? 1u : 0u;
    uint later = (asks & WaitsAnew) != 0u ? names : 0u;
    return looks + (names != 0u ? names + later : looks == 0u ? restFours(view, asks) : 0u);
}
uint frameCost(bool view, uint asks, bool starts) { return EndPlaces * foursOf(view, asks, starts); }

// What a view's cell asks of the lamps before all else, a ray from its own place to each it names
// and to each draw, so that it shows them in the frame it is made in, and after its first links the
// lamps from the places beside its own. A wide cell asks before the fine ones, which show its lamps
// until they have asked theirs, and for that its own place is enough.
uint asksFirst<K : IVoxelReads>(VoxelLightShape shape, VoxelLightFrame frame, K links, uint cell, uint kind, uint held)
{
    uint waits = held >> ViewWaitsAt & 255u;
    if (!frame.pixelLamps || frame.lamps == 0u)
        return 0u;
    if ((waits & WaitsNew) != 0u)
        return WaitsNew;
    return waits == WaitsPlaces && kind == KindFine && leftToAsk(shape, links, cell) == 0u ? asksOf(true, WaitsPlaces) : 0u;
}
uint firstStep(uint kind, uint asks) { return asks != WaitsNew ? 96u : kind == KindWide ? 0u : 8u; }

// How many draws a view's cell holds, the first half until it has asked from all its places.
uint drawsOf(uint held) { return (held >> ViewWaitsAt & WaitsPlaces) != 0u ? EndPlaces : ViewDraws; }

// Whether a view's cell waits to ask lamps again it asked before.
bool waitsAgain(uint held) { return (held >> ViewWaitsAt & WaitsAgain) != 0u; }

// What is left of a cell's ask, or what it waits for of the list that is served, 0 for an end that
// no link has found lately, which is let go soon, and for a view's cell no pixel reads.
uint asksAgain<C : IVoxelReads, K : IVoxelReads, I : IVoxelReads>(VoxelLightShape shape, VoxelLightFrame frame, C cells, K links, I lists, uint cell, uint state, uint kind)
{
    bool list = lists.load(ListServed) != 0u, both = lists.load(ListMoving) != 0u;
    uint left = leftToAsk(shape, links, cell);
    if (cell < shape.view)
    {
        uint held = cells.load(CellUints * cell + CellWide);
        if (kind == KindRests || !frame.pixelLamps || left != 0u)
            return kind == KindRests || !frame.pixelLamps ? 0u : left;
        uint waits = held >> ViewWaitsAt & (rides(shape, cells, lists, cell, lists.load(ListCalm) == 0u) ? 255u & ~WaitsAnew : 255u);
        return waitsAgain(held) && (both || ((held & ViewList) != 0u) == list) ? asksOf(true, waits) : 0u;
    }
    if ((state & StateAlive) == 0u || cells.load(CellUints * cell + CellLife) >> 8 > 0xFFFFFFu - epochOf(frame) + 1u)
        return 0u;
    uint waits = links.load(waitsAt(shape, cell));
    return left != 0u ? left : both || ((waits & WaitsList) != 0u) == list ? waits & WaitsFor : 0u;
}

// While copies go on three sweeps share the rays with the links of all other cells. One goes over
// the links on the copies, which a turn marks whole each time, and two over what the lights are
// asked again for. Each goes on from where it stood by the part of its cells there are rays for, in
// an order that lies evenly over them, so a cell has its turn within one round of it however much
// waits.
bool sweeps<I : IVoxelReads>(I lists, uint sweep, uint cell)
{
    return cell * 0x9E3779B9u - lists.load(sweep + SweepFrom) < lists.load(sweep + SweepPart);
}

// The sweep of an ask that has not started. A name holds the most of a cell's light, so a cell of
// the picture that waits for one goes before the draws and the ends. A cell on a copy names its
// lamps without a ray while that goes on, and asks with the others once it stood for a turn.
uint sweepOf<I : IVoxelReads>(I lists, bool view, bool along, uint asks)
{
    bool names = (asks & (allNames(ViewNames) | WaitsPlaces)) != 0u;
    return view && names && (!along || lists.load(ListCalm) >= TurnFrames) ? ListAsking : ListDrawing;
}

// Takes a sweep on, and what is left of the rays for `others`, which may have half of them.
uint sweptOn<I : IVoxelWrites>(I lists, uint sweep, uint room, uint others)
{
    uint wanted = lists.load(sweep), rays = min(wanted, max(room / 2u, room - min(room, others)));
    lists.store(sweep + SweepFrom, lists.load(sweep + SweepFrom) + lists.load(sweep + SweepPart));
    lists.store(sweep + SweepPart, rays == wanted ? ~0u : uint(float(rays) / float(wanted) * 4294967040.0));
    return room - rays;
}

// Whether a cell stands on a copy while copies go on.
bool goesAlong<C : IVoxelReads, I : IVoxelReads>(C cells, I lists, uint cell)
{
    return lists.load(ListMoving) != 0u && levelOfKey(keyAt(cells, cell)) == OnCopy;
}

// Counts the links wanted at each step of the order, a thread a cell of the pool, and apart from
// them those of the list that is served, a cell's first marked link as its first and so on.
public void wantVoxelLinks<C : IVoxelReads, K : IVoxelReads, I : IVoxelAtomics>(VoxelLightShape shape, VoxelLightFrame frame, C cells, K links, I lists, uint cell)
{
    if (cell >= shape.view + shape.ends)
        return;
    uint state = cells.load(CellUints * cell + CellState), kind = kindOfCell(shape, frame, cells, cell, state), sent = sentOf(state);
    wantsLinks(lists, ListSteps, kind, sent, cell < shape.view ? ViewLinks : EndLinks);
    uint first = cell < shape.view && kind != KindRests ? asksFirst(shape, frame, links, cell, kind, cells.load(CellUints * cell + CellWide)) : 0u;
    if (first != 0u)
        wantsAsk(lists, ListSteps + firstStep(kind, first), frameCost(true, first, true));
    if (lists.load(ListWaits) == 0u)
        return;
    uint list = lists.load(ListServed), again = kind == KindRests ? 0u : countOf(marksOf(shape, links, cell, list));
    bool along = goesAlong(cells, lists, cell);
    if (along)
        again += kind == KindRests ? 0u : countOf(marksOf(shape, links, cell, 1u - list));
    else if (lists.load(ListMoving) != 0u)
        wants(lists, ListAgain, lastAgain(kind) - again, lastAgain(kind));
    else
        wantsLinks(lists, ListAgain, kind, 0u, again);
    uint asks = asksAgain(shape, frame, cells, links, lists, cell, state, kind), others = 0u;
    if (asks != 0u)
    {
        // While copies go on an ask counts as the part it sends in this frame. One under way sends
        // one in every frame, which goes off the room before the sweeps share it.
        bool goes = lists.load(ListMoving) != 0u && leftToAsk(shape, links, cell) != 0u;
        uint cost = frameCost(cell < shape.view, asks, leftToAsk(shape, links, cell) == 0u);
        if (lists.load(ListMoving) == 0u)
            wantsAsk(lists, ListAgain + askStep(cell < shape.view), cost);
        else if (goes)
        {
            lists.add(ListGoing, cost);
            lists.add(ListWanted, cost);
            cost = 0u;
        }
        else
            lists.add(sweepOf(lists, cell < shape.view, along, asks), cost);
        others = cost;
    }
    if (along && again != 0u)
        lists.add(ListAlong, again);
    if (again + others != 0u)
        lists.add(ListWanted, again + others);
}

// Finds the step some rays run out at and how many are left for it, by the rays each step asks for.
uint2 cutOf<I : IVoxelReads>(I lists, uint steps, uint most)
{
    uint wanted = 0u, all = 0u, step = 0u;
    for (; step < StepCount; step++)
    {
        wanted += lists.load(steps + step);
        if (all + wanted > most)
            break;
        all += wanted;
    }
    return uint2(step, most - all);
}

// Lays out the copies that go on and how many of their lamps the frame asks, each by two rays. A
// frame asks all of them once, so in the four of a turn each part of a copy's box has its ray, or
// goes on in the next frame from where there were too many.
uint copiesAsk<I : IVoxelWrites>(VoxelLightShape shape, I lists, uint room)
{
    uint at = copiesAt(shape), many = 0u, each = lists.load(ListMoving) != 0u ? lists.load(ListCopyLamps) : 0u;
    for (uint i = 0u; i < CopyPlaces && each != 0u; i++)
        if (lists.load(at + i) != 0u && lists.load(at + 2u * CopyPlaces + i) != 0u)
        {
            lists.store(at + 3u * CopyPlaces + many, i);
            many++;
        }
    uint asks = min(many * each, room);
    lists.store(ListCopyFrom, lists.load(ListCopyFrom) + lists.load(ListCopyAsks));
    lists.store(ListCopyAsks, asks);
    lists.store(ListCopies, many);
    return asks;
}

// Finds the step the frame's rays run out at, by one thread. What waits to be sent again takes half
// of them at most while cells want as many for links they never sent.
public void cutVoxelLinks<I : IVoxelWrites>(VoxelLightShape shape, I lists)
{
    // Beside copies that move a frame may send as many rays as they are given, else a fourth.
    uint most = lists.load(ListJump) != 0u ? shape.rays : clamp(lists.load(ListMoving), shape.rays / 4u, shape.rays), again = lists.load(ListWanted);
    uint sights = CopyRays * copiesAsk(shape, lists, most / 4u / CopyRays), all = shape.rays - sights;
    most -= sights;
    if (again != 0u)
    {
        uint2 fresh = cutOf(lists, ListSteps, most);
        uint room = max(most / 2u, fresh.x == StepCount ? fresh.y : 0u), moving = lists.load(ListMoving);
        if (moving != 0u && lists.load(ListJump) == 0u && lists.load(ListCalm) <= StandsAfter)
            room = min(room, moving);
        uint along = lists.load(ListAlong), asks = lists.load(ListAsking), draws = lists.load(ListDrawing), goes = lists.load(ListGoing), left = room, under = 0u;
        if (moving != 0u)
        {
            // What is under way goes first and leaves a fourth, so that new asks start as well.
            under = min(goes, room / 4u * 3u);
            sweptOn(lists, ListGoing, under, 0u);
            lists.store(ListGoneMost, under);
            // The links keep three eighths of what that leaves.
            uint links = again - goes - asks - draws, kept = min(links, (room - under) * 3u / 8u);
            left = sweptOn(lists, ListAsking, room - under - kept, draws + links - kept);
            left = sweptOn(lists, ListDrawing, left, links - kept) + kept;
            left = sweptOn(lists, ListAlong, left, links - along);
        }
        uint2 cut = cutOf(lists, ListAgain, left);
        lists.store(ListAgainCut, cut.x);
        lists.store(ListAgainLeft, cut.y);
        most -= min(again, room);
        // A sweep comes to about as many rays as it was given, so the list of them has to hold it.
        lists.store(ListSweptMost, all - most - under - min(again - goes - along - asks - draws, left));
    }
    lists.store(ListHeld, again != 0u && lists.load(ListAgainCut) < StepCount ? 1u : 0u);
    uint2 cut = cutOf(lists, ListSteps, most);
    lists.store(ListCut, cut.x);
    lists.store(ListLeft, cut.y);
}

// Lists an ask with room for the rays it sends in this frame, which no other has.
void sendsAsk<I : IVoxelAtomics>(VoxelLightShape shape, I lists, uint cell, uint asks, uint cost)
{
    uint at = askersAt(shape, lists.add(ListAskers, 1u));
    lists.store(at, cost / EndPlaces << 28 | cell << 8 | asks);
    lists.store(at + 1u, lists.add(ListAskRays, cost));
}

// Empties what an ask found, which the next one starts from, with what is left to ask of it.
void emptiesAsk<K : IVoxelWrites>(VoxelLightShape shape, K links, uint cell, uint left)
{
    for (uint k = 0u; k < AskedUints; k++)
        links.store(askedAt(shape, cell) + k, 0u);
    if (cell < shape.view)
        links.store(askedAt(shape, cell) + 1u, left << 24);
}

// Takes what a cell waits to ask off its marks, with what is left to ask from now on. The pixels
// take half of a view's cell's draws while it waits for the places beside its own.
void startsAsk<C : IVoxelWrites, K : IVoxelWrites, I : IVoxelReads>(VoxelLightShape shape, C cells, K links, I lists, uint cell, uint left)
{
    uint at = waitsAt(shape, cell);
    emptiesAsk(shape, links, cell, left);
    if (cell < shape.view && !rides(shape, cells, lists, cell, lists.load(ListCalm) == 0u))
        cells.store(CellUints * cell + CellWide, cells.load(CellUints * cell + CellWide) & ~(WaitsAgain << ViewWaitsAt | ViewList));
    else if (cell < shape.view)
        return;
    else
        links.store(at, links.load(at) & WaitsSun << WaitsLacks | left << EndAsksAt);
}

// Sends the links of a cell that wait in the served list as far as its step goes, and what it asks
// the lights again for. While copies go on the asks go as their sweep comes by, and so do the links
// of a cell on a copy. Whether it sent any.
bool sendsAgain<C : IVoxelWrites, K : IVoxelWrites, I : IVoxelAtomics>(VoxelLightShape shape, VoxelLightFrame frame, C cells, K links, I lists, uint cell, uint state, uint kind)
{
    uint list = lists.load(ListServed), step = lists.load(ListAgainCut), left = lists.load(ListAgainLeft);
    bool moving = lists.load(ListMoving) != 0u, along = goesAlong(cells, lists, cell);
    uint2 marks = kind == KindRests ? uint2(0u) : marksOf(shape, links, cell, list);
    if (along && kind != KindRests)
        marks |= marksOf(shape, links, cell, 1u - list);
    uint all = countOf(marks), asks = asksAgain(shape, frame, cells, links, lists, cell, state, kind), cost = asks != 0u ? frameCost(cell < shape.view, asks, leftToAsk(shape, links, cell) == 0u) : 0u, to = 0u;
    bool under = asks != 0u && leftToAsk(shape, links, cell) != 0u, starts = asks != 0u && !under, sends = false, comes = false, goes = false;
    // An ask that has started sends a part in every frame, or in its turn where there are too many.
    if (moving && under && sweeps(lists, ListGoing, cell))
        goes = lists.add(ListGone, cost) + cost <= lists.load(ListGoneMost);
    if (moving && along && all != 0u && sweeps(lists, ListAlong, cell))
        sends = lists.add(ListSwept, all) + all <= lists.load(ListSweptMost);
    if (moving && starts && sweeps(lists, sweepOf(lists, cell < shape.view, along, asks), cell))
    {
        comes = lists.add(ListSwept, cost) + cost <= lists.load(ListSweptMost);
        // What a turn comes to is not quite what there is room for. An ask that finds none left
        // counts as one under way from now on, so it goes in the next frame and not a round later.
        if (!comes)
            startsAsk(shape, cells, links, lists, cell, asks);
        goes = goes || comes;
    }
    if (along)
        to = sends ? all : 0u;
    else
    {
        uint next = StepCount > step ? againBy(moving, kind, all, step + 1u) : 0u;
        to = againBy(moving, kind, all, step);
        if (next > to && lists.add(ListAgainGot, 1u) < left)
            to = next;
    }
    if (to != 0u)
    {
        uint at = raysAt(shape) + lists.add(ListLinks, to);
        for (uint i = 0u; i < to; i++)
        {
            uint k = marks.x != 0u ? firstbitlow(marks.x) : 32u + firstbitlow(marks.y);
            lists.store(at + i, cell << 6 | k);
            if (marks.x != 0u)
                marks.x &= marks.x - 1u;
            else
                marks.y &= marks.y - 1u;
        }
        setMarks(shape, links, cell, list, marks);
        if (along)
            setMarks(shape, links, cell, 1u - list, marks);
    }
    bool asked = false;
    if (asks != 0u && (moving ? goes : step > askStep(cell < shape.view) || step == askStep(cell < shape.view) && lists.add(ListAgainGot, cost) + cost <= left))
    {
        if (starts)
            startsAsk(shape, cells, links, lists, cell, 0u);
        sendsAsk(shape, lists, cell, asks, cost);
        asked = true;
    }
    if (to != 0u)
        lists.add(ListWaits, 0u - to);
    return to != 0u || asked;
}

// Writes the rays each cell sends up to that step, a thread a cell of the pool. A link that is sent
// again keeps its end until the ray has found the new one.
public void sendVoxelLinks<C : IVoxelWrites, K : IVoxelWrites, I : IVoxelAtomics>(VoxelLightShape shape, VoxelLightFrame frame, C cells, K links, I lists, uint cell)
{
    if (cell >= shape.view + shape.ends)
        return;
    uint state = cells.load(CellUints * cell + CellState), kind = kindOfCell(shape, frame, cells, cell, state), sent = sentOf(state);
    bool waits = lists.load(ListWaits) != 0u && lists.load(ListWanted) != 0u;
    if (kind == KindRests && !waits)
        return;
    uint step = lists.load(ListCut), to = linksBy(kind, step), next = StepCount > step ? linksBy(kind, step + 1u) : to;
    uint held = cells.load(CellUints * cell + CellWide), first = cell < shape.view && kind != KindRests ? asksFirst(shape, frame, links, cell, kind, held) : 0u;
    if (first != 0u)
    {
        uint askAt = firstStep(kind, first), cost = frameCost(true, first, true);
        if (step > askAt || step == askAt && lists.add(ListGot, cost) + cost <= lists.load(ListLeft))
        {
            emptiesAsk(shape, links, cell, 0u);
            sendsAsk(shape, lists, cell, first, cost);
            if (first == WaitsNew)
                cells.store(CellUints * cell + CellWide, held & ~(255u << ViewWaitsAt) | WaitsPlaces << ViewWaitsAt);
            else
                lists.add(ListWaits, 1u);
        }
    }
    if (next > to && sent <= to && lists.add(ListGot, 1u) < lists.load(ListLeft))
        to = next;
    uint more = max(to, sent) - sent;
    if (more != 0u)
    {
        uint at = raysAt(shape) + lists.add(ListLinks, more), link = linkAt(shape, cell);
        for (uint k = sent; k < to; k++)
        {
            lists.store(at + k - sent, cell << 6 | k);
            links.store(link + k, LinkPending);
        }
    }
    bool again = waits && sendsAgain(shape, frame, cells, links, lists, cell, state, kind);
    if (more != 0u || again)
        cells.store(CellUints * cell + CellState, ((state + (more << 16)) & 0x07FFFFFFu) | frame.number << 27);
}

// What a lamp gives a place on a face, by the face's angle and the lamp's distance.
float lampAt(float3 p, float3 n, float3 lamp)
{
    float3 d = lamp - p;
    float s = max(dot(d, d), 1e-6);
    return max(dot(n, d), 0.0) / (3.14159265 * s * sqrt(s));
}

// The most a lamp gives a cell's side, at the place of its plane nearest to the lamp, and no more
// than 64 times what it gives the cell's own place. The side may reach far past the face. Where a
// lamp comes through the plane there, or the plane turns past a lamp, the nearest place is at the
// lamp and not on the face, while what the lamp gives the face itself goes to nothing. A cell keeps
// parts of this number and a sum of it until it asks again, and they are read by the number as it
// stands then, so it may not grow by more than the light on the face can. A part of nothing that
// is rounded up by chance stays small by it as well.
static const float MostOver = 64.0;
float lampMost(Spot s, float3 lamp)
{
    float3 to = placeIn(s.space, lamp), low = floor(s.own / s.wide) * s.wide, q = to - s.up * dot(s.up, to - s.own);
    int m = int(s.side >> 1), a = (m + 1) % 3, b = (m + 2) % 3;
    q[a] = clamp(q[a], low[a], low[a] + s.wide);
    q[b] = clamp(q[b], low[b], low[b] + s.wide);
    q[m] = s.own[m] - (s.up[a] * (q[a] - s.own[a]) + s.up[b] * (q[b] - s.own[b])) / s.up[m];
    return min(lampAt(placeOut(s.space, q), s.way, lamp), MostOver * lampAt(s.place, s.way, lamp));
}

// A place's part of the most, in 10 bits. A place off the cell's plane, or one far nearer to the
// lamp than the cell's own, may have twice the most.
static const float PartOf = 1023.0 / 2.0;

// The most a lamp may give a cell's side, by which the cell chooses, 0 where none stands or the
// side faces away.
float lampWeight(Spot s, VoxelLamp lamp) { return lamp.stands ? lamp.most * lampMost(s, lamp.place) : 0.0; }

// A weight in 8 bits, in steps of a sixth of its doubling, rounded by chance, and the weight a code
// stands for. The least codes say that nothing is chosen yet, that no lamp stood for the choice,
// and that a weight is 0.
static const uint CodeNone = 1u;
static const uint CodeZero = 2u;
uint weightCode(float w, float chance) { return w > 0.0 ? uint(clamp(floor(log2(w) * 6.0 + 130.0 + chance), 3.0, 255.0)) : CodeZero; }
float weightOf(uint code) { return code <= CodeZero ? 0.0 : exp2((float(code) - 130.0) / 6.0); }

// The lamps a cell names, a byte each, those that may give it the most of those a ray came through
// from, or the first again where there is no other. An end has room for two and a view's cell for
// four. Beside them the code of the least weight the choice came to and that of what all lamps
// below it may give together. A lamp above the least that has no name was given up, since no ray
// came through from any place of the cell.
struct Named
{
    uint lamps;
    uint many;
    uint least;
    uint left;
};
static const uint NoLamp = 256u;
static const uint EndNames = 2u;
static const uint ViewNames = 4u;

// How many lamps stand for those a view's cell does not name, half of them drawn at first.
static const uint ViewDraws = 8u;
uint nameOf(uint names, uint k) { return names >> (8u * k) & 255u; }
bool isOther(uint names, uint k) { return k == 0u || nameOf(names, k) != nameOf(names, 0u); }
bool isNamed(Named n, uint lamp)
{
    return n.left > CodeNone && (nameOf(n.lamps, 0u) == lamp || nameOf(n.lamps, 1u) == lamp || nameOf(n.lamps, 2u) == lamp || nameOf(n.lamps, 3u) == lamp);
}
bool inRest(Named n, uint lamp, float weight) { return weight > 0.0 && !isNamed(n, lamp) && weightCode(weight, 0.0) <= n.least; }

// An end's from the one uint it keeps them in and back, and a view's cell's from two.
Named namedByEnd(uint names)
{
    Named n;
    n.lamps = names & 0xFFFFu | (names & 255u) << 16 | (names & 255u) << 24;
    n.many = EndNames;
    n.least = names >> 16 & 255u;
    n.left = names >> 24;
    return n;
}
uint namesOfEnd(Named n) { return n.lamps & 0xFFFFu | n.least << 16 | n.left << 24; }
Named namedByView(uint names, uint held)
{
    Named n;
    n.lamps = names;
    n.many = ViewNames;
    n.least = held >> 16 & 255u;
    n.left = held >> 24;
    return n;
}

// Chooses a cell's lamps out of all that stand.
Named chosenOf<P : IVoxelLamps>(VoxelLightFrame frame, P lamps, Spot s, uint many, float chance)
{
    uint4 names = uint4(NoLamp);
    float4 most = float4(0.0);
    float left = 0.0;
    for (uint l = 0u; l < frame.lamps; l++)
    {
        float w = lampWeight(s, lamps.lampAt(l));
        uint name = l;
        for (uint k = 0u; k < many; k++)
        {
            float under = most[k];
            uint last = names[k];
            if (w <= under)
                continue;
            most[k] = w;
            names[k] = name;
            w = under;
            name = last;
        }
        left += w;
    }
    Named n;
    n.lamps = 0u;
    n.many = many;
    n.least = 0u;
    n.left = CodeNone;
    if (names.x == NoLamp)
        return n;
    float least = most.x;
    for (uint k = 0u; k < 4u; k++)
    {
        bool stands = k < many && names[k] != NoLamp;
        n.lamps |= (stands ? names[k] : names.x) << (8u * k);
        least = stands ? most[k] : least;
    }
    n.least = weightCode(least, 0.0);
    n.left = weightCode(left, chance);
    return n;
}

// What the lamps a cell neither names nor gave up may give it together.
float restOf<P : IVoxelLamps>(VoxelLightFrame frame, P lamps, Spot s, Named named)
{
    float left = 0.0;
    for (uint l = 0u; l < frame.lamps; l++)
    {
        float w = lampWeight(s, lamps.lampAt(l));
        left += inRest(named, l, w) ? w : 0.0;
    }
    return left;
}

// The lamps at up to eight parts of the way over the weights of those `restOf` adds up, or NoLamp
// where there is none. One walk over the lamps finds them all, since what a walk loads is most of
// what an ask costs beside its rays.
struct Drawn
{
    uint4 low;
    uint4 high;
};
Drawn drawnFrom<P : IVoxelLamps>(VoxelLightFrame frame, P lamps, Spot s, Named named, float all, float4 low, float4 high)
{
    float4 toLow = low * all, toHigh = high * all;
    float sum = 0.0;
    Drawn drawn;
    drawn.low = uint4(NoLamp);
    drawn.high = uint4(NoLamp);
    for (uint l = 0u; l < frame.lamps && (any(sum <= toLow) || any(sum <= toHigh)); l++)
    {
        float w = lampWeight(s, lamps.lampAt(l));
        if (!inRest(named, l, w))
            continue;
        drawn.low = select(sum <= toLow, uint4(l), drawn.low);
        drawn.high = select(sum <= toHigh, uint4(l), drawn.high);
        sum += w;
    }
    return drawn;
}

// Where the draw of an end's place stands on that way. An end's four stand a quarter apart, however
// many of them there are each alone may stand anywhere, and the cells beside one another start a
// step of an even row in three dimensions apart.
float drawAt(uint2 key, uint draw, uint place)
{
    float3 at = float3(placeOfKey(key) & 1023);
    float start = dot(at, float3(0.8191725, 0.6710436, 0.5497005)) + voxelChance(voxelMix(draw ^ 0x3C6EF372u));
    return frac(start + float((place & 1u) << 1 | place >> 1 & 1u) * 0.25);
}

// The same for a view's cell, which has its first four draws together and all eight later. So they
// share the way evenly from any start within a quarter of it, the later four between the first, and
// the starts of the four cells a pixel mixes share that quarter.
float evenAcross(uint2 key, uint draw)
{
    int3 at = placeOfKey(key) & 1023;
    int m = int(sideOfKey(key) >> 1);
    return frac(float(at[(m + 1) % 3]) * 0.7548777 + float(at[(m + 2) % 3]) * 0.5698403 + voxelChance(voxelMix(draw ^ uint(at[m]) * 0x9E3779B9u ^ 0x3C6EF372u)));
}
float drawAcross(uint2 key, uint draw, uint k) { return frac((evenAcross(key, draw) + float(k & 3u) + float(k >> 2) * 0.5) * 0.25); }

// A ray to a lamp or to the sun from a place on a face, how far it goes and what the lamp gives the
// place as a part of the most it may give the cell's side, below 0 where it gives nothing.
static const uint SunRay = 257u;
struct ToLight
{
    float3 way;
    float far;
    float part;
};
ToLight toLight<P : IVoxelLamps>(VoxelLightFrame frame, P lamps, uint light, Spot s, float3 p)
{
    ToLight to;
    to.way = frame.sunWay;
    to.far = 4000.0;
    to.part = -1.0;
    if (light == SunRay)
        to.part = frame.sun && dot(s.way, frame.sunWay) > 0.0 ? 1.0 : -1.0;
    if (light >= NoLamp)
        return to;
    VoxelLamp lamp = lamps.lampAt(light);
    float whole = lampMost(s, lamp.place), here = lampAt(p, s.way, lamp.place);
    if (!lamp.stands || whole <= 0.0 || here <= 0.0)
        return to;
    float3 d = lamp.place - p;
    float t = length(d);
    to.way = d / t;
    to.far = t - lamp.size - 1e-3;
    to.part = here / whole;
    return to;
}

// That part as a cell sums it where the ray meets no face but its own.
uint partCode(VoxelLightFrame frame, float part, uint seed)
{
    return min(uint(min(part, 2.0) * PartOf + voxelChance(voxelMix(seed ^ frame.number * 0x9E3779B9u))), 1023u);
}

// A color in 6 bits a part, rounded by chance, and as an end sums it.
uint3 colorParts(float3 color, uint seed) { return min(uint3(floor(color * 63.0 + voxelChance(voxelMix(seed ^ 0x5BD1E995u)))), 63u); }
uint tintOf(uint3 parts) { return parts.x | parts.y << 10 | parts.z << 20; }

// A place on an end in a byte, the square of its cell's side it lies in, from a place in the end's
// own space, and the place in the world on the end's plane at that square's middle.
uint placeCode(Spot s, float3 own)
{
    int m = int(s.side >> 1), a = (m + 1) % 3, b = (m + 2) % 3;
    float3 f = saturate(own / s.wide - floor(s.own / s.wide)) * 16.0;
    return min(uint(f[a]), 15u) | min(uint(f[b]), 15u) << 4;
}
float3 placeAcross(Spot s, float2 part)
{
    int m = int(s.side >> 1), a = (m + 1) % 3, b = (m + 2) % 3;
    float3 low = floor(s.own / s.wide) * s.wide, q = s.own;
    q[a] = low[a] + part.x * s.wide;
    q[b] = low[b] + part.y * s.wide;
    q[m] = s.own[m] - (s.up[a] * (q[a] - s.own[a]) + s.up[b] * (q[b] - s.own[b])) / s.up[m];
    return placeOut(s.space, q);
}

float3 placeOnFace(Spot s, uint code)
{
    return placeAcross(s, float2((float(code & 15u) + 0.5) / 16.0, (float(code >> 4 & 15u) + 0.5) / 16.0));
}

// The four places a view's cell asks its lamps from, its own and three beside it, each half the
// cell's side farther on along one axis or both and back from the start where that ends.
float3 placeBeside(Spot s, uint k)
{
    if (k == 0u)
        return s.place;
    int m = int(s.side >> 1);
    float3 f = s.own / s.wide;
    return placeAcross(s, frac(float2(f[(m + 1) % 3] + 0.5 * float(k & 1u), f[(m + 2) % 3] + 0.5 * float(k >> 1))));
}
bool isSeen(uint seen, uint k) { return k == 0u || (seen >> (k - 1u) & 1u) != 0u; }

// Where the rays of an ask leave from. At the edge of a wall a cell's way leans between two faces,
// so a place beside its own may lie behind one of them. It is asked from where it was looked for,
// lifted, since what lies lower there was not seen.
float3 askedFrom(Spot s, bool view, uint codes, uint k)
{
    if (view)
        return placeBeside(s, k) + s.way * (k == 0u ? 0.001 : liftOf(s.cell));
    return placeOnFace(s, codes >> (8u * k) & 255u) + s.way * 0.001;
}

// Asks the sun and the lamps for their light from a place where a link ended, a thread a place. An
// end keeps the count of its places, how many of them the sun reaches and for each of the two lamps
// it names the sum of what reaches them as a part of the most, so a light's strength, color and
// angle are taken as they stand each frame and only its shadow is as old as the rays. Each of its
// first four places asks one more lamp, drawn from the others with a chance as large as its share
// of what they may give, and the end keeps the names of those that reach it. All threads of a frame
// choose the same names for an end and mark the same where the sun does not stand, so none undoes
// another's.
public void shadeVoxelEnds<L : IVoxelPlaces, R : IVoxelRays, P : IVoxelLamps, C : IVoxelAtomics, K : IVoxelAtomics, G : IVoxelClaims, I : IVoxelAtomics>(VoxelLightShape shape, VoxelLightFrame frame, L levels, R rays, P lamps, C cells, K links, G light, I lists, uint thread)
{
    if (thread >= lists.load(ListShares))
        return;
    uint at = sharesAt(shape) + ShareUints * thread, n = lists.load(at + 3u), color = lists.load(at + 4u);
    uint c = CellUints * n, e = n - shape.view;
    Spot s = spotOf(levels, cells, n);
    float3 own = askedPlace(lists, at), p = placeOut(s.space, own) + s.way * 0.001;
    uint2 key = keyAt(cells, n);
    uint places = cells.add(c + CellMet, 1u << 18) >> 18 & 127u, names = cells.load(c + CellNames);
    if (names == 0u)
    {
        names = namesOfEnd(chosenOf(frame, lamps, s, EndNames, voxelChance(voxelMix(key.x ^ key.y * 0x9E3779B9u ^ frame.draw))));
        cells.store(c + CellNames, names);
    }
    Named named = namedByEnd(names);
    uint first = nameOf(names, 0u), second = nameOf(names, 1u);
    // The sun, the lamps the end names and the one drawn. One that does not reach the place has the
    // first lamp's name, which is never drawn.
    uint4 to = uint4(SunRay, NoLamp, NoLamp, NoLamp), got = uint4(0u);
    if (named.left > CodeNone)
    {
        to.y = first;
        to.z = second != first ? second : NoLamp;
        if (places < EndPlaces)
            to.w = drawnFrom(frame, lamps, s, named, restOf(frame, lamps, s, named), float4(drawAt(key, frame.draw, places)), float4(0.0)).low.x;
    }
    for (uint i = 0u; i < 4u; i++)
    {
        ToLight ray = toLight(frame, lamps, to[i], s, p);
        uint seed = thread + max(i, 1u) - 1u;
        if (ray.part >= 0.0 && (ray.far <= 0.0 || rays.met(p, ray.way, ray.far, s.way, seed).kind == VoxelMissed))
            got[i] = i == 0u ? 1u : partCode(frame, ray.part, thread);
    }
    if (got.x != 0u)
        cells.add(c + CellMet, 1u << 25);
    if (named.left > CodeNone)
    {
        if ((got.y | got.z) != 0u)
            cells.add(c + CellLamps, got.y | got.z << 16);
        if (places < EndPlaces)
            light.add(restAt(shape) + e, (got.w != 0u ? to.w : first) << (8u * places));
        // With its last place an end that no ray came to from a lamp it names asks for another. The
        // threads of its other places may add theirs after this one reads them, so an end may ask
        // once more than it has to. That costs the rays of an ask and leaves no light wrong.
        if (places == EndPlaces - 1u && named.left > CodeZero)
        {
            uint held = cells.load(c + CellLamps), asks = (held & 0xFFFFu) == 0u ? WaitsFirst : 0u;
            asks |= second != first && held >> 16 == 0u ? WaitsSecond : 0u;
            if (asks != 0u)
            {
                bool waits = (links.load(waitsAt(shape, n)) & (WaitsFor | EndAsks)) != 0u;
                links.join(waitsAt(shape, n), asks | WaitsRest | (!waits && lists.load(ListNext) != 0u ? WaitsList : 0u));
                if (!waits)
                    lists.add(ListWaits, 1u);
            }
        }
    }
    if (!frame.sun)
        links.join(waitsAt(shape, n), WaitsSun << WaitsLacks);
    // The first 16 places give the end its color.
    if (places < 16u)
        light.add(tintAt(shape) + e, tintOf(uint3(color, color >> 6, color >> 12) & 63u));
    // The first four are kept. Each after them stands in for one of the four with the chance that
    // leaves all alike, since the first come from the cells whose links go out first.
    uint kept = places < EndPlaces ? places : uint(voxelChance(voxelMix(lists.load(at) ^ places * 0x9E3779B9u)) * float(places + 1u));
    if (kept >= EndPlaces)
        return;
    uint code = placeCode(s, own), keptAt = placesAt(shape) + e, held = light.load(keptAt);
    for (uint tries = 0u; tries < 8u && (held >> (8u * kept) & 255u) != code; tries++)
    {
        light.swap(keptAt, held, held & ~(255u << (8u * kept)) | code << (8u * kept));
        held = light.load(keptAt);
    }
}

// The lamps a cell gives up at most when it chooses anew.
static const uint MostGivenUp = 8u;

// The parts a view's cell keeps of its places are counted in, which halves, thirds and fourths are
// whole numbers of.
static const uint PartsOfPlaces = 12u;

// The names a cell holds with what the rays found of each, from the two uints it keeps them in and
// back.
Named namedIn(bool view, uint names, uint held) { return view ? namedByView(names, held) : namedByEnd(names); }
uint4 sumsIn(bool view, uint held)
{
    return view ? uint4(held, held >> 4, held >> 8, held >> 12) & 15u : uint4(held & 0xFFFFu, held >> 16, 0u, 0u);
}
uint2 namesOut(bool view, Named n, uint4 sum)
{
    if (!view)
        return uint2(namesOfEnd(n), sum.x | sum.y << 16);
    return uint2(n.lamps, sum.x | sum.y << 4 | sum.z << 8 | sum.w << 12 | n.least << 16 | n.left << 24);
}

// An ask with what is left of it, as the pass that chooses its lamps finds it and as the one that
// takes what its rays found does. A frame sends by fours, first one that looks which places beside
// the cell's own are in sight, then one for each name, then those to the lamps next in line, then
// those to the sun and to the draws. A first ask has a ray for each name and one for each draw.
struct AskPart
{
    bool view;
    bool first;     // a view's cell's first ask, from its own place alone
    bool sights;    // looks which places beside the cell's own are in sight
    bool sunny;     // asks the sun
    bool draws;     // asks the lamps drawn
    bool anew;      // draws all, not the later half alone
    bool chose;     // holds its own names, with an end's sums as for four places
    bool goesOn;    // adds the places beside to what a name has from the cell's own
    bool rest;      // whether the sun and the draws go in this frame
    uint sent;      // how many of the names left do
    uint spares;    // and how many of the lamps next in line
    uint asks;
    uint seen;
    uint places;
    uint kept;
    Named named;
    uint4 sum;
};

AskPart partOf<C : IVoxelReads, K : IVoxelReads, G : IVoxelReads>(VoxelLightShape shape, C cells, K links, G light, uint n, uint asks)
{
    uint c = CellUints * n, met = cells.load(c + CellMet), at = askedAt(shape, n);
    AskPart a;
    a.view = n < shape.view;
    a.first = isFirst(a.view, asks);
    a.sights = looksFor(a.view, asks);
    a.goesOn = (asks & (WaitsPlaces | WaitsAnew)) == WaitsPlaces;
    a.seen = met >> ViewSeenAt;
    a.places = a.view ? EndPlaces : met >> 18 & 127u;
    a.kept = min(a.places, EndPlaces);
    a.asks = a.kept == 0u ? 0u : asks;
    a.sunny = !a.view && (a.asks & WaitsSun) != 0u;
    a.anew = (a.asks & WaitsRest) != 0u;
    a.draws = a.anew || a.view && (a.asks & WaitsPlaces) != 0u;
    a.rest = false;
    a.sent = 0u;
    a.spares = 0u;
    uint2 held = uint2(links.load(at), links.load(at + 1u));
    // An ask that chose anew goes on with its own names, whose rest is summed up with the draws.
    a.chose = (asks & WaitsAnew) != 0u && (a.view ? (held.y >> 16 & 255u) != 0u : held.x != 0u);
    if (a.view)
        held.y = held.y & 0xFFFFFFu | CodeZero << 24;
    if (!a.chose && !a.first)
        held = a.view ? uint2(light.load(namesAt(shape, n)), light.load(namesAt(shape, n) + 1u)) : uint2(cells.load(c + CellNames), cells.load(c + CellLamps));
    a.named = namedIn(a.view, held.x, held.y);
    a.sum = sumsIn(a.view, held.y);
    return a;
}

// The name that is so many of those an ask still goes to.
uint askedName(uint names, uint h)
{
    uint k = 0u;
    for (uint left = h; k < ViewNames - 1u; k++)
        if ((names & nameWaits(k)) != 0u && left-- == 0u)
            break;
    return k;
}

// The first four of the lamps below the lowest of a cell's names, in the order of what they may
// give, and how many stand above them. Each of those without a name was given up.
struct Below
{
    uint4 next;
    float4 most;
    uint above;
};
Below belowOf<P : IVoxelLamps>(VoxelLightFrame frame, P lamps, Spot s, Named named)
{
    float under = 1e30;
    uint last = 0u;
    for (uint k = 0u; k < named.many; k++)
    {
        uint l = nameOf(named.lamps, k);
        float w = lampWeight(s, lamps.lampAt(l));
        if (isOther(named.lamps, k) && (w < under || w == under && l > last))
        {
            under = w;
            last = l;
        }
    }
    Below below;
    below.next = uint4(NoLamp);
    below.most = float4(0.0);
    below.above = 0u;
    for (uint l = 0u; l < frame.lamps; l++)
    {
        float w = lampWeight(s, lamps.lampAt(l));
        bool up = w > under || w == under && l <= last;
        below.above += up ? 1u : 0u;
        uint name = l;
        for (uint k = 0u; k < 4u && !up; k++)
        {
            float held = below.most[k];
            uint was = below.next[k];
            if (w <= held)
                continue;
            below.most[k] = w;
            below.next[k] = name;
            w = held;
            name = was;
        }
    }
    return below;
}

// What a ray of an ask goes to, beside its cell, a lamp's number and which of the places it leaves.
static const uint RayLamp = 0u;
static const uint RaySun = 1u;
static const uint RaySight = 2u;
static const uint RayNone = 3u;
uint askRay(uint cell, uint lamp, uint place, uint to) { return cell << 12 | (lamp & 255u) << 4 | place << 2 | to; }
uint lampOfRay(uint ray) { return (ray & 3u) == RayLamp ? ray >> 4 & 255u : NoLamp; }

// Chooses the lamps an ask goes to and lists its rays, a thread an ask. A cell that chooses anew
// keeps its names apart until all of the ask is through. What there is no room for goes in the
// frame after, as where a cell that asked for one name chose four.
public void chooseVoxelLamps<L : IVoxelPlaces, P : IVoxelLamps, C : IVoxelReads, K : IVoxelWrites, G : IVoxelReads, I : IVoxelWrites>(VoxelLightShape shape, VoxelLightFrame frame, L levels, P lamps, C cells, K links, G light, I lists, uint thread)
{
    if (thread >= lists.load(ListAskers))
        return;
    uint ask = askersAt(shape, thread), packed = lists.load(ask), n = packed >> 8 & 0xFFFFFu, asks = packed & 255u, fours = packed >> 28, ray = lists.load(ask + 1u), at = askedAt(shape, n);
    AskPart a = partOf(shape, cells, links, light, n, asks);
    Spot s = spotOf(levels, cells, n);
    if (gone(s.space))
        a.asks = 0u;
    uint2 key = keyAt(cells, n);
    float chance = a.view ? frac(evenAcross(key, frame.draw) * 4.0) : voxelChance(voxelMix(key.x ^ key.y * 0x9E3779B9u ^ frame.draw));
    if (a.asks != 0u && !a.chose && (a.first || (asks & WaitsAnew) != 0u || a.named.left == 0u) && (a.view || (asks & ~WaitsSun) != 0u))
    {
        Named had = a.named;
        uint4 parts = a.sum;
        a.named = chosenOf(frame, lamps, s, a.view ? ViewNames : EndNames, chance);
        a.sum = uint4(0u);
        // One that found no lamp holds its own names too.
        a.named.least = max(a.named.least, CodeNone);
        a.asks |= allNames(a.named.many) | WaitsRest | (a.first ? 0u : WaitsAnew);
        a.goesOn = false;
        a.chose = !a.first;
        // A lamp it shows that no change came between needs no ray again.
        uint known = a.view ? light.load(drawnAt(shape, n)) >> NamedOwn & 15u : 15u;
        bool keeps = a.chose && had.left > CodeNone && a.named.left > CodeNone && (!a.view || (asks & WaitsPlaces) == 0u);
        for (uint k = 0u; k < a.named.many && keeps; k++)
            for (uint j = 0u; j < had.many; j++)
                if (isOther(a.named.lamps, k) && isOther(had.lamps, j) && nameOf(a.named.lamps, k) == nameOf(had.lamps, j) && (asks & nameWaits(j)) == 0u && (known >> j & 1u) != 0u && parts[j] != 0u)
                {
                    a.sum[k] = a.view ? parts[j] : uint(float(parts[j] * EndPlaces) / float(a.places) + 0.5);
                    a.asks &= ~nameWaits(k);
                }
        uint2 own = namesOut(a.view, a.named, a.sum);
        links.store(at, own.x);
        links.store(at + 1u, a.view ? own.y & 0xFFFFFFu : own.y);
    }
    for (uint k = 0u; k < ViewNames; k++)
        if (a.named.left <= CodeNone || !isOther(a.named.lamps, k))
            a.asks &= ~nameWaits(k);
    if (a.named.left <= CodeNone)
        a.asks &= ~WaitsRest;
    uint names = a.asks & allNames(ViewNames), many = countbits(names), looks = a.sights && a.asks != 0u ? 1u : 0u;
    a.sent = a.first ? 0u : min(many, fours - looks);
    a.rest = a.asks != 0u && (a.first || many == 0u && looks == 0u && fours >= restFours(a.view, a.asks));
    a.spares = a.asks != 0u && !a.first && many != 0u && (a.asks & WaitsAnew) != 0u ? min(fours - looks - a.sent, 4u) : 0u;
    uint4 next = uint4(NoLamp);
    if (a.spares != 0u)
        next = belowOf(frame, lamps, s, a.named).next;
    // The lamps of the rays by fours, those a first ask names in the first.
    uint4 low = uint4(NoLamp), high = uint4(NoLamp);
    a.anew = (a.asks & WaitsRest) != 0u;
    bool draws = a.rest && a.named.left > CodeNone && (a.anew || a.view && (asks & WaitsPlaces) != 0u);
    if (draws && a.view && !a.first && !a.chose && (light.load(drawnAt(shape, n)) & DrawnByTurn) != 0u)
    {
        uint2 drawn = uint2(light.load(namesAt(shape, n) + 2u), light.load(namesAt(shape, n) + 3u));
        for (uint k = 0u; k < 4u; k++)
        {
            low[k] = a.anew ? nameOf(drawn.x, k) : NoLamp;
            high[k] = nameOf(drawn.y, k);
        }
    }
    else if (draws)
    {
        float all = restOf(frame, lamps, s, a.named);
        if (a.anew)
            a.named.left = weightCode(all, chance);
        float4 toLow = float4(0.0), toHigh = float4(0.0);
        for (uint k = 0u; k < 4u; k++)
        {
            toLow[k] = a.view ? drawAcross(key, frame.draw, k) : drawAt(key, frame.draw, k);
            toHigh[k] = a.view && !a.first ? drawAcross(key, frame.draw, EndPlaces + k) : 0.0;
        }
        Drawn drawn = drawnFrom(frame, lamps, s, a.named, all, toLow, toHigh);
        bool both = a.view && !a.first;
        low = both && a.anew ? drawn.low : low;
        high = both ? drawn.high : drawn.low;
    }
    for (uint k = 0u; k < ViewNames && a.first; k++)
        low[k] = (names & nameWaits(k)) != 0u ? nameOf(a.named.lamps, k) : NoLamp;
    bool lows = a.first || (a.view ? a.anew : a.sunny);
    for (uint i = 0u; i < EndPlaces * fours; i++)
    {
        uint four = i / EndPlaces, k = i % EndPlaces, lamp = NoLamp, to = RayNone, from = k;
        bool there = !a.first && (!a.view || looks != 0u || isSeen(a.seen, k));
        if (four < looks)
            to = k != 0u ? RaySight : RayNone;
        else if (four - looks < a.sent)
            lamp = there && !(a.goesOn && k == 0u) ? nameOf(a.named.lamps, askedName(names, four - looks)) : NoLamp;
        else if (four - looks < a.sent + a.spares)
            lamp = there ? next[four - looks - a.sent] : NoLamp;
        else if (a.rest)
        {
            // A draw from a place that is not in sight goes from the cell's own.
            uint part = four - looks - a.sent - a.spares;
            from = there ? k : 0u;
            if (part == 0u && lows && a.sunny)
                to = RaySun;
            else
                lamp = part == 0u && lows ? low[k] : part == (lows ? 1u : 0u) ? high[k] : NoLamp;
        }
        to = lamp != NoLamp ? RayLamp : to;
        lists.store(askRayAt(shape, ray + i), askRay(n, lamp, from, k >= a.kept || a.asks == 0u ? RayNone : to));
    }
    lists.store(ask, fours << 28 | n << 8 | a.asks);
    lists.store(ask + 1u, ray / EndPlaces | a.spares << 17 | a.sent << 20 | (a.rest ? 1u << 23 : 0u) | a.named.left << 24);
}

// What a cell waits for whose names changed, where a turn marked those it had before. One it has
// still keeps its mark, and for one it gave up meanwhile it chooses anew.
uint marksOnto(Named had, Named now, uint waits)
{
    uint marked = waits & allNames(ViewNames), onto = waits & ~marked;
    for (uint k = 0u; k < had.many && marked != 0u; k++)
    {
        if ((marked & nameWaits(k)) == 0u || had.left <= CodeNone || !isOther(had.lamps, k))
            continue;
        uint to = WaitsAnew | WaitsRest;
        for (uint j = 0u; j < now.many && now.left > CodeNone; j++)
            to = isOther(now.lamps, j) && nameOf(now.lamps, j) == nameOf(had.lamps, k) ? nameWaits(j) : to;
        onto |= to;
    }
    return onto;
}

// Takes what the rays of an ask found, and whether it is through and nothing waits behind it. A
// lamp no ray comes through from is given up for the one that may give the most of those below it,
// which the next frame asks where this one did not, and the draw is then made anew from what is
// left.
//
// What a cell shows of a lamp it names changes as soon as the lamp was asked, and its names only
// once all of an ask is through, so a cell that chooses anew goes on with those it has meanwhile.
bool takesPart<P : IVoxelLamps, C : IVoxelWrites, K : IVoxelWrites, G : IVoxelWrites>(VoxelLightShape shape, VoxelLightFrame frame, P lamps, C cells, K links, G light, Spot s, uint n, inout AskPart a, uint4 found, uint4 spare, uint open, uint4 low, uint4 high)
{
    uint c = CellUints * n, at = askedAt(shape, n), shownNames = a.view ? namesAt(shape, n) : 0u, names = a.asks & allNames(ViewNames);
    if (a.sights)
        cells.store(c + CellWide, cells.load(c + CellWide) & (1u << ViewSeenAt) - 1u | a.seen << ViewSeenAt);
    bool sunny = a.sunny && a.rest;
    if (sunny)
    {
        uint lacks = WaitsSun << WaitsLacks, waits = links.load(waitsAt(shape, n));
        links.store(waitsAt(shape, n), frame.sun ? waits & ~lacks : waits | lacks);
        a.asks &= ~WaitsSun;
    }
    float each = float(EndPlaces) / float(max(a.kept, 1u)), times = float(a.places) / float(EndPlaces);
    if (sunny && frame.sun)
        cells.store(c + CellMet, cells.load(c + CellMet) & (1u << 25) - 1u | uint(float(countbits(open & 15u)) * each * times + 0.5) << 25);
    // The names the cell shows, and what the rays found of those among them.
    uint2 held = a.view ? uint2(light.load(shownNames), light.load(shownNames + 1u)) : uint2(cells.load(c + CellNames), cells.load(c + CellLamps));
    Named shown = namedIn(a.view, held.x, held.y);
    uint4 parts = sumsIn(a.view, held.y);
    // What a turn chose is for the next to choose anew, so a lamp that lies hidden keeps its name.
    uint drawn = a.view ? light.load(drawnAt(shape, n)) : 0u;
    bool turned = !a.chose && (drawn & DrawnByTurn) != 0u;
    uint of = a.first ? 1u : 1u + countbits(a.seen);
    uint hidden = 0u;
    for (uint h = 0u; h < a.sent; h++)
    {
        uint j = askedName(names, h);
        uint all = found[h] + (a.goesOn ? min(a.sum[j], 1u) : 0u), got = a.view ? all * PartsOfPlaces / of : min(uint(float(all) * each * times + 0.5), 0xFFFFu);
        a.sum[j] = a.chose && !a.view ? uint(float(all) * each + 0.5) : got;
        a.asks &= ~nameWaits(j);
        hidden |= all == 0u && a.kept == EndPlaces && !turned ? 1u << j : 0u;
        for (uint k = 0u; k < shown.many && shown.left > CodeNone; k++)
            if (isOther(shown.lamps, k) && nameOf(shown.lamps, k) == nameOf(a.named.lamps, j))
            {
                parts[k] = got;
                drawn |= 1u << (NamedOwn + k);
            }
    }
    for (uint k = 0u; k < ViewNames && a.first; k++)
        a.sum[k] = (open >> k & 1u) * PartsOfPlaces;
    if (hidden != 0u)
    {
        Below below = belowOf(frame, lamps, s, a.named);
        for (uint given = 0u; given < 4u && hidden != 0u && below.next[given & 3u] != NoLamp && below.above + given < a.named.many + MostGivenUp; given++)
        {
            // The next in line may be hidden as well. The last of them goes among the names all the
            // same, from which the next frame looks further down.
            bool known = given < a.spares, hides = known && spare[given & 3u] == 0u;
            if (hides && given < 3u)
                continue;
            uint j = firstbitlow(hidden), gave = nameOf(a.named.lamps, j);
            hidden &= hidden - 1u;
            for (uint k = 0u; k < 4u; k++)
                if (k == j || j == 0u && nameOf(a.named.lamps, k) == gave)
                    a.named.lamps = a.named.lamps & ~(255u << (8u * k)) | below.next[given & 3u] << (8u * k);
            a.named.least = weightCode(below.most[given & 3u], 0.0);
            a.asks |= (known && !hides ? 0u : nameWaits(j)) | WaitsRest | WaitsAnew;
            if (!a.chose && !a.view)
                a.sum = uint4(float4(a.sum) / times + 0.5);
            a.chose = true;
            a.rest = false;
            a.sum[j] = !known ? 0u : a.view ? spare[given & 3u] * PartsOfPlaces / of : uint(float(spare[given & 3u]) * each + 0.5);
        }
    }
    if (a.rest)
        a.asks &= ~(WaitsRest | (a.view ? WaitsPlaces : 0u) | (a.first ? allNames(ViewNames) : 0u));
    // The first draws hold for a place as they are where only the later ones were asked.
    if (a.rest && a.draws)
    {
        uint none = nameOf(a.named.lamps, 0u);
        uint2 rest = uint2(0u);
        for (uint k = 0u; k < 4u; k++)
        {
            rest.x |= (low[k] != NoLamp && (a.view || (open >> k & 1u) != 0u) ? low[k] : none) << (8u * k);
            rest.y |= k < a.kept ? (high[k] != NoLamp && (a.view || (open >> (k + 4u) & 1u) != 0u) ? high[k] : none) << (8u * k) : 0u;
        }
        if (!a.view)
            light.store(restAt(shape) + n - shape.view, rest.y);
        else if (a.first)
        {
            light.store(shownNames + 2u, rest.y);
            drawn = open >> 4u & 15u | 15u << DrawnOwn;
        }
        else
        {
            uint of = a.anew ? 255u : 240u, kept = drawn & (15u << NamedOwn | (a.chose ? 0u : DrawnByTurn | 255u << DrawnScarce));
            if (a.anew)
                light.store(shownNames + 2u, rest.x);
            light.store(shownNames + 3u, rest.y);
            drawn = kept | drawn & (255u ^ of) | open & of | 255u << DrawnOwn;
        }
    }
    bool through = (a.asks & (allNames(ViewNames) | WaitsRest | (a.view ? WaitsPlaces : WaitsSun))) == 0u;
    a.asks = through ? 0u : a.asks & (a.view ? ~AsksSights : ~0u);
    if (a.view)
        light.store(drawnAt(shape, n), drawn | (a.first || a.chose && through ? 15u << NamedOwn : 0u));
    if (!through)
    {
        uint2 now = namesOut(a.view, a.named, a.sum), was = namesOut(a.view, shown, parts);
        if (a.chose)
        {
            links.store(at, now.x);
            links.store(at + 1u, now.y);
        }
        if (a.view)
        {
            links.store(at + 1u, now.y & 0xFFFFFFu | a.asks << 24);
            light.store(shownNames + 1u, was.y);
        }
        else
        {
            links.store(waitsAt(shape, n), links.load(waitsAt(shape, n)) & ~EndAsks | a.asks << EndAsksAt);
            cells.store(c + CellLamps, was.y);
        }
        return false;
    }
    if (!a.view)
    {
        if (a.chose)
            a.sum = min(uint4(float4(a.sum) * times + 0.5), 0xFFFFu);
        uint2 now = namesOut(false, a.named, a.sum);
        cells.store(c + CellNames, now.x);
        cells.store(c + CellLamps, now.y);
        // What a turn marked meanwhile named the lamps the end had before.
        uint waits = links.load(waitsAt(shape, n)) & ~EndAsks;
        waits = marksOnto(shown, a.named, waits);
        links.store(waitsAt(shape, n), waits);
        return (waits & WaitsFor) == 0u;
    }
    // The places without a lamp of their own go last and name the first one again.
    float4 by = float4(-1.0);
    for (uint k = 0u; k < ViewNames && a.named.left > CodeNone; k++)
        if (isOther(a.named.lamps, k))
            by[k] = a.sum[k] == 0u ? 0.0 : lampWeight(s, lamps.lampAt(nameOf(a.named.lamps, k)));
    uint4 order = uint4(nameOf(a.named.lamps, 0u), nameOf(a.named.lamps, 1u), nameOf(a.named.lamps, 2u), nameOf(a.named.lamps, 3u));
    for (uint i = 0u; i < 3u; i++)
        for (uint k = 0u; k < 3u - i; k++)
            if (by[k + 1u] > by[k])
            {
                float b = by[k];
                uint name = order[k], part = a.sum[k];
                by[k] = by[k + 1u];
                order[k] = order[k + 1u];
                a.sum[k] = a.sum[k + 1u];
                by[k + 1u] = b;
                order[k + 1u] = name;
                a.sum[k + 1u] = part;
            }
    order = select(by < 0.0, uint4(order.x), order);
    a.named.lamps = order.x | order.y << 8 | order.z << 16 | order.w << 24;
    uint2 now = namesOut(true, a.named, a.sum);
    light.store(shownNames, now.x);
    light.store(shownNames + 1u, now.y);
    links.store(at + 1u, 0u);
    if (a.first)
        return false;
    uint waits = cells.load(c + CellWide);
    if (!waitsAgain(waits))
    {
        cells.store(c + CellWide, waits & ~(WaitsPlaces << ViewWaitsAt));
        return true;
    }
    // What a turn marked meanwhile named the lamps the cell had before, and may have asked for
    // the places beside its own again.
    waits &= turned ? ~(WaitsPlaces << ViewWaitsAt) : ~0u;
    uint marked = waits >> ViewWaitsAt & 255u;
    marked = turned ? marked | ((marked & allNames(ViewNames)) != 0u ? allNames(ViewNames) : 0u) : marksOnto(shown, a.named, marked);
    cells.store(c + CellWide, waits & ~(255u << ViewWaitsAt) | marked << ViewWaitsAt);
    return false;
}

// Takes what the rays of the asks found, a thread an ask, and behind them what those of the copies
// that go on did, a thread a copy's lamp.
public void takeVoxelAsks<L : IVoxelPlaces, P : IVoxelLamps, C : IVoxelWrites, K : IVoxelWrites, G : IVoxelWrites, I : IVoxelAtomics>(VoxelLightShape shape, VoxelLightFrame frame, L levels, P lamps, C cells, K links, G light, I lists, uint thread)
{
    uint askers = lists.load(ListAskers), results = asksAt(shape) + AskUints * lists.load(ListLinks) + AskWay;
    if (thread >= askers)
    {
        if (thread - askers >= lists.load(ListCopyAsks))
            return;
        CopyAsk c = copyAsk(shape, frame, lists, thread - askers);
        uint sight = sightAt(shape, c.place, c.lamp), bits = lists.load(sight), got = results + AskUints * (lists.load(ListAskRays) + CopyRays * (thread - askers));
        for (uint i = 0u; i < CopyRays; i++)
        {
            uint k = c.part + 4u * i;
            bits = bits & ~(257u << k) | ((lists.load(got + AskUints * i) & 1023u) != 0u ? 257u : 256u) << k;
        }
        lists.store(sight, bits);
        return;
    }
    uint ask = askersAt(shape, thread), n = lists.load(ask) >> 8 & 0xFFFFFu, asks = lists.load(ask) & 255u, sent = lists.load(ask + 1u);
    Spot s = spotOf(levels, cells, n);
    if (gone(s.space))
        return;
    AskPart a = partOf(shape, cells, links, light, n, asks);
    a.spares = sent >> 17 & 7u;
    a.sent = sent >> 20 & 7u;
    a.rest = (sent >> 23 & 1u) != 0u;
    a.named.left = sent >> 24;
    a.draws = a.draws && a.named.left > CodeNone;
    uint looks = a.sights && a.asks != 0u ? 1u : 0u, ray = EndPlaces * (sent & 0x1FFFFu);
    results += AskUints * ray;
    // The places in sight, what the rays found of the names and of the lamps next in line, and of
    // the sun and the draws.
    uint4 found = uint4(0u), spare = uint4(0u), low = uint4(NoLamp), high = uint4(NoLamp);
    uint open = 0u;
    for (uint k = 1u; k < EndPlaces && looks != 0u; k++)
        a.seen = a.seen & ~(1u << (k - 1u)) | ((lists.load(results + AskUints * k) & 1023u) != 0u ? 1u << (k - 1u) : 0u);
    for (uint i = 0u; i < EndPlaces * (a.sent + a.spares); i++)
    {
        uint got = lists.load(results + AskUints * (EndPlaces * looks + i)) & 1023u, four = i / EndPlaces;
        got = !a.view ? got : isSeen(a.seen, i % EndPlaces) ? min(got, 1u) : 0u;
        if (four < a.sent)
            found[four] += got;
        else
            spare[four - a.sent] += got;
    }
    bool lows = a.first || (a.view ? a.anew : a.sunny);
    for (uint i = lows ? 0u : EndPlaces; i < 2u * EndPlaces && a.rest && (i < EndPlaces || a.draws); i++)
    {
        uint r = EndPlaces * (looks + a.sent + a.spares) + i - (lows ? 0u : EndPlaces), k = i % EndPlaces, lamp = lampOfRay(lists.load(askRayAt(shape, ray + r)));
        open |= (lists.load(results + AskUints * r) & 1023u) != 0u ? 1u << i : 0u;
        if (i < EndPlaces)
            low[k] = lamp;
        else
            high[k] = lamp;
    }
    if (takesPart(shape, frame, lamps, cells, links, light, s, n, a, found, spare, open, low, high))
        lists.add(ListWaits, ~0u);
}

// A lamp that a copy which goes on asks for where it stands, and the first of the parts of its box
// it asks from in this frame.
struct CopyAsk
{
    uint place;
    uint copy;
    uint lamp;
    uint part;
};
CopyAsk copyAsk<I : IVoxelReads>(VoxelLightShape shape, VoxelLightFrame frame, I lists, uint ask)
{
    uint pairs = max(lists.load(ListCopies) * frame.lamps, 1u), turn = (lists.load(ListCopyFrom) + ask) % (4u * pairs);
    CopyAsk a;
    a.place = lists.load(copiesAt(shape) + 3u * CopyPlaces + turn % pairs / frame.lamps);
    a.copy = lists.load(copiesAt(shape) + a.place);
    a.lamp = turn % pairs % frame.lamps;
    a.part = turn / pairs;
    return a;
}

// A ray with the side it leaves, to a light or along a link.
struct Ray
{
    float3 from;
    float3 up;
    ToLight to;
};

// The ray from the middle of a part of a copy's box to a lamp. It starts at the place its way
// leaves the box, so it meets nothing of the copy itself.
Ray rayOfCopy<L : IVoxelPlaces, P : IVoxelLamps>(L levels, P lamps, CopyAsk a, uint part)
{
    Space went = spaceOf(levels, a.copy != 0u, a.copy - 1u);
    VoxelLamp lamp = lamps.lampAt(a.lamp);
    Ray ray;
    ray.from = float3(0.0);
    ray.up = float3(0.0, 1.0, 0.0);
    ray.to.way = ray.up;
    ray.to.far = 0.0;
    ray.to.part = -1.0;
    if (!went.moves || gone(went) || !lamp.stands)
        return ray;
    float3 size = max(went.pose.most - went.pose.least, 1e-6);
    uint3 parts = cutOfBox(size);
    float3 o = went.pose.least + (float3(partOfBox(parts, part)) + 0.5) / float3(parts) * size;
    float3 d = placeIn(went, lamp.place) + went.pose.low - o, side = select(d >= 0.0, float3(1.0), float3(-1.0));
    float3 to = (select(d >= 0.0, went.pose.most, went.pose.least) - o) * side / max(abs(d), 1e-6);
    float t = min(min(to.x, to.y), to.z);
    ray.to.part = 1.0;
    // A lamp inside the box is in sight.
    if (t >= 1.0)
        return ray;
    float3 face = to.x <= t ? float3(side.x, 0.0, 0.0) : to.y <= t ? float3(0.0, side.y, 0.0) : float3(0.0, 0.0, side.z);
    ray.up = wayOut(went, face);
    ray.from = placeOut(went, o + d * t - went.pose.low) + ray.up * 0.001;
    float3 way = lamp.place - ray.from;
    float far = length(way);
    ray.to.way = way / far;
    ray.to.far = max(far - lamp.size - 1e-3, 0.0);
    return ray;
}

// The ray of an ask, whose way has the part -1 where nothing is to be asked.
Ray rayOfAsk<P : IVoxelLamps, G : IVoxelReads>(VoxelLightShape shape, VoxelLightFrame frame, P lamps, G light, Spot s, uint packed)
{
    uint cell = packed >> 12, kind = packed & 3u, k = packed >> 2 & 3u;
    Ray ray;
    ray.up = s.way;
    ray.from = s.place;
    ray.to.way = s.way;
    ray.to.far = 0.0;
    ray.to.part = -1.0;
    if (gone(s.space) || kind == RayNone)
        return ray;
    if (kind == RaySight)
    {
        // Whether one of the places beside the cell's own is in sight from there.
        ray.from = s.place + s.way * liftOf(s.cell);
        float3 d = askedFrom(s, true, 0u, k) - ray.from;
        float far = length(d);
        ray.to.far = far < 1e-3 ? 0.0 : far;
        ray.to.way = d / max(far, 1e-3);
        ray.to.part = 1.0;
        return ray;
    }
    bool view = cell < shape.view;
    ray.from = askedFrom(s, view, view ? 0u : light.load(placesAt(shape) + cell - shape.view), k);
    ray.to = toLight(frame, lamps, kind == RaySun ? SunRay : lampOfRay(packed), s, ray.from);
    return ray;
}

// Walks a ray and asks for the end it meets, a thread a ray. An end is a third as wide as its link
// is long, no finer than a few pixels from the eye and no finer than the store is there, so the
// ends of a cell's links are few where they lie far. A cell whose copy is gone sends nothing more,
// and the sweep lets it go.
//
// The rays of the asks stand behind the links' and those of the copies that go on behind both, and
// what one finds is taken by the pass after. A device runs threads side by side for as long as the
// longest of them takes, so each has one ray, and all of them leave from one place in the code,
// whose walks then run beside one another.
//
// An end asks from the places it keeps and holds of a lamp a part of as many places as it has. A
// sun that went meanwhile is lacked. A view's cell asks from four places of its side and holds for
// each lamp the part of those in sight from its own that a ray came through from. For the first
// time it asks from its own place alone. It keeps those it sees in the order of what they may give
// it, since a pixel takes the first two at its own place.
public void castVoxelLinks<L : IVoxelPlaces, R : IVoxelRays, P : IVoxelLamps, C : IVoxelReads, K : IVoxelWrites, G : IVoxelReads, I : IVoxelWrites>(VoxelLightShape shape, VoxelLightFrame frame, L levels, R rays, P lamps, C cells, K links, G light, I lists, uint thread)
{
    uint first = lists.load(ListLinks), last = first + lists.load(ListAskRays);
    bool copies = thread >= last, asks = thread >= first;
    if (copies && thread - last >= CopyRays * lists.load(ListCopyAsks))
        return;
    uint packed = copies ? 0u : lists.load(asks ? askRayAt(shape, thread - first) : raysAt(shape) + thread), at = asksAt(shape) + AskUints * thread;
    uint cell = asks ? packed >> 12 : packed >> 6, link = linkAt(shape, asks ? 0u : cell) + (packed & 63u), seed = asks ? thread : packed;
    Spot s = spotOf(levels, cells, cell);
    bool stands = !gone(s.space);
    Ray ray;
    if (copies)
    {
        uint r = thread - last;
        CopyAsk a = copyAsk(shape, frame, lists, r / CopyRays);
        ray = rayOfCopy(levels, lamps, a, a.part + 4u * (r % CopyRays));
    }
    else if (asks)
        ray = rayOfAsk(shape, frame, lamps, light, s, packed);
    else
    {
        ray.from = s.place + s.way * 0.001;
        ray.up = s.way;
        ray.to.way = wayOfLink(frame, keyAt(cells, cell), s, packed & 63u);
        ray.to.far = 4000.0;
        ray.to.part = stands ? 1.0 : -1.0;
    }
    VoxelMet met;
    met.kind = VoxelMissed;
    if (ray.to.part >= 0.0 && ray.to.far > 0.0)
        met = rays.met(ray.from, ray.to.way, ray.to.far, ray.up, seed);
    if (asks)
    {
        // A place or the sun in sight counts whole.
        uint got = ray.to.part < 0.0 || met.kind != VoxelMissed ? 0u : !copies && (packed & 3u) == RayLamp ? partCode(frame, ray.to.part, seed) : 1u;
        lists.store(at + AskWay, AskNone << 19 | got);
        return;
    }
    if (met.kind == VoxelMissed)
    {
        links.store(link, stands ? LinkSky : LinkLost);
        lists.store(at + AskWay, AskNone << 19);
        return;
    }
    float t = distance(met.place, s.place), least = max(t / 3.0, frame.endPixels * frame.pixel * distance(met.place, frame.eye));
    Space space = spaceOf(levels, met.copy != 0u, met.copy - 1u);
    uint l = space.moves ? space.pose.width : met.level;
    while (l < widestOf(levels, space) && cellOut(levels, space, l) < least)
        l++;
    uint3 color = colorParts(met.color, packed);
    asksFor(lists, at, space, l, placeIn(space, met.place), voxelWayBits(wayIn(space, met.face)), AskEnd, 0);
    lists.store(at + AskLink, link);
    lists.store(at + AskMet, lengthBits(t) | color.x << 12 | color.y << 18 | color.z << 24);
}

// Lists the ends whose links are read this frame, a thread an end, those whose links changed or
// that have no light yet, a fourth of the others, and all of them while a light changes.
public void listVoxelEnds<C : IVoxelReads, G : IVoxelReads, I : IVoxelAtomics>(VoxelLightShape shape, VoxelLightFrame frame, C cells, G light, I lists, uint end)
{
    if (end >= shape.ends || lists.load(ListRead) == 0u)
        return;
    uint state = cells.load(CellUints * (end + shape.view) + CellState);
    if ((state & StateAlive) == 0u)
        return;
    if (state >> 27 == (frame.number & 31u) || (end + frame.number & 3u) == 0u || lists.load(ListLit) < LongestTurn || light.load(end) == 0u)
        lists.store(onesAt(shape) + lists.add(ListEndOnes, 1u), end);
}

// An end's light by its color, its links' mean with the sun and its lamps. From is the part of the
// light its links read.
uint lightOfEnd<L : IVoxelPlaces, P : IVoxelLamps, Y : ISky, C : IVoxelReads, K : IVoxelReads, G : IVoxelReads>(VoxelLightShape shape, VoxelLightFrame frame, L levels, P lamps, Y sky, C cells, K links, G light, uint end, uint from)
{
    uint n = end + shape.view, c = CellUints * n, state = cells.load(c + CellState);
    uint met = cells.load(c + CellMet), places = met >> 18 & 127u;
    // One that has none has no light yet, or was emptied and keeps what it had until it gets some.
    if (places == 0u)
        return light.load(from + end);
    Spot s = spotOf(levels, cells, n);
    // An end whose copy is gone shows what it had until no link leads to it.
    if (gone(s.space))
        return light.load(from + end);
    uint2 key = keyAt(cells, n);
    float3 sum = float3(0.0);
    uint sent = min(sentOf(state), EndLinks), count = 0u, at = linkAt(shape, n);
    for (uint k = 0u; k < sent; k++)
    {
        uint to = links.load(at + k) & LinkEnd;
        if (to == LinkPending || to == LinkLost)
            continue;
        sum += to == LinkSky ? sky.skyAlong(wayOfLink(frame, key, s, k)) : voxelLightOf(light.load(from + to));
        count++;
    }
    if (count > 0u)
        sum /= float(count);
    float seen = 1.0 / float(places);
    if (frame.sun)
        sum += frame.sunLight * (max(dot(s.way, frame.sunWay), 0.0) * float(met >> 25) * seen);
    uint names = cells.load(c + CellNames), sums = cells.load(c + CellLamps);
    if (namedByEnd(names).left > CodeNone)
    {
        uint first = nameOf(names, 0u);
        for (uint j = 0u; j < EndNames; j++)
        {
            VoxelLamp lamp = lamps.lampAt(nameOf(names, j));
            if (lamp.stands)
                sum += lamp.light * (lampMost(s, lamp.place) / PartOf * seen * float(sums >> (16u * j) & 0xFFFFu));
        }
        // Each lamp drawn stands for as large a part of what the others may give as any, by the
        // part of its most it gives now and the part of that the cell's middle has.
        uint draws = min(places, EndPlaces), rest = light.load(restAt(shape) + end);
        float each = weightOf(namedByEnd(names).left) / float(draws);
        for (uint k = 0u; k < draws && each > 0.0; k++)
        {
            uint l = rest >> (8u * k) & 255u;
            VoxelLamp lamp = lamps.lampAt(l);
            float whole = lampMost(s, lamp.place);
            if (l != first && lamp.stands && lamp.most > 0.0 && whole > 0.0)
                sum += lamp.light * (each / lamp.most * min(lampAt(s.place, s.way, lamp.place) / whole, 2.0));
        }
    }
    uint tint = light.load(tintAt(shape) + end);
    return voxelLightCode(sum * float3(float(tint & 1023u), float(tint >> 10 & 1023u), float(tint >> 20 & 1023u)) / (63.0 * float(min(places, 16u))));
}

// Reads the links of the ends listed, a thread one of them, in two dispatches. The first makes
// their light from the light before it into a part of its own and the second reads that part, so
// light takes two bounces a frame and no thread reads what another writes.
public void lightVoxelEnds<L : IVoxelPlaces, P : IVoxelLamps, Y : ISky, C : IVoxelReads, K : IVoxelReads, G : IVoxelWrites, I : IVoxelWrites>(VoxelLightShape shape, VoxelLightFrame frame, L levels, P lamps, Y sky, C cells, K links, G light, I lists, bool second, uint thread)
{
    if (thread >= lists.load(ListEndOnes))
        return;
    uint e = lists.load(onesAt(shape) + thread);
    uint made = lightOfEnd(shape, frame, levels, lamps, sky, cells, links, light, e, second ? shape.ends : 0u);
    if (!second)
    {
        light.store(shape.ends + e, made);
        return;
    }
    uint was = light.load(e);
    if (made == was)
        return;
    // The light is read again in the next frame while any of it moves by more than its own
    // rounding. Ends that light one another could hand such a step round without end, so none is
    // taken once no ray has come for long.
    float3 a = voxelLightOf(made), b = voxelLightOf(was), d = abs(a - b);
    float most = max(max(max(a.x, a.y), a.z), max(max(b.x, b.y), b.z));
    if (max(max(d.x, d.y), d.z) > most / 250.0)
        lists.store(ListMoved, 1u);
    else if (lists.load(ListStill) >= StillFrames)
        return;
    light.store(e, made);
}

// How sharply the links near a cell's mirrored way count for the sky's share along it.
static const float Lobe = 12.0;

// The sky's share along a cell's mirrored way in 8 bits and the weight of the links it comes from
// in sixteenths beside it.
uint skyBits(float open, float near)
{
    return uint(near > 0.0 ? open / near * 255.0 + 0.5 : 0.0) << 16 | uint(min(near * 16.0 + 0.5, 255.0)) << 24;
}

// The stamp of a column of cells beside one, whatever their height, since a neighbor's plane may
// put it one off.
uint stampAt(VoxelLightShape shape, uint2 key, int2 step)
{
    int3 at = placeOfKey(key);
    int m = int(sideOfKey(key) >> 1);
    uint of = key.y >> 25 & 63u;
    if (levelOfKey(key) == OnCopy)
        of ^= voxelMix(copyOfKey(key));
    uint h = voxelMix(uint(at[(m + 2) % 3] + step.y) + of * 0x9E3779B9u);
    return stampsAt(shape) + (voxelMix(uint(at[(m + 1) % 3] + step.x) ^ h) & (StampSlots - 1u));
}
bool stirs<C : IVoxelReads, I : IVoxelReads>(VoxelLightShape shape, VoxelLightFrame frame, C cells, I lists, uint cell)
{
    return lists.load(stampAt(shape, keyAt(cells, cell), int2(0))) == frame.number + 1u;
}

// Lists the view's cells whose links are read this frame, a thread a cell, by the rule of the ends.
public void listVoxelViews<C : IVoxelReads, I : IVoxelAtomics>(VoxelLightShape shape, VoxelLightFrame frame, C cells, I lists, uint cell)
{
    if (cell >= shape.view || lists.load(ListRead) == 0u)
        return;
    uint state = cells.load(CellUints * cell + CellState);
    if ((state & StateAlive) == 0u || (state & StateWide) == 0u && cells.load(CellUints * cell + CellLife) + 2u < clockOf(frame))
        return;
    if (state >> 27 == (frame.number & 31u) || (cell + frame.number & 3u) == 0u || lists.load(ListLit) < LongestTurn)
        lists.store(onesAt(shape) + lists.add(ListLeads, 1u), cell);
}

// Reads the links of the view's cells listed, a thread one of them. Takes the mean of their light,
// the mean way it comes by, the sky's share along the way the eye is mirrored in the cell, and how
// far chance may have put the mean off.
public void gatherVoxelViews<L : IVoxelPlaces, Y : ISky, C : IVoxelWrites, K : IVoxelReads, G : IVoxelWrites, I : IVoxelWrites>(VoxelLightShape shape, VoxelLightFrame frame, L levels, Y sky, C cells, K links, G light, I lists, uint thread)
{
    if (thread >= lists.load(ListLeads))
        return;
    uint n = lists.load(onesAt(shape) + thread), state = cells.load(CellUints * n + CellState);
    uint2 key = keyAt(cells, n);
    Spot s = spotOf(levels, cells, n);
    if (gone(s.space))
        return;
    float3 normal = s.way, sum = float3(0.0), way = float3(0.0);
    float3 mirrored = reflect(normalize(s.place - frame.eye), normal);
    uint sent = min(sentOf(state), ViewLinks), count = 0u, at = linkAt(shape, n), leansOn = wideOf(cells, n);
    // Few links make far too much of a small bright place among them. So a fine cell's wide one
    // stands for it until it has the 16 that part the half sphere evenly.
    if ((state & StateWide) == 0u && sent < EndLinks && leansOn != 0u && shows(shape, cells, light, leansOn - 1u))
        sent = 0u;
    float squares = 0.0, open = 0.0, near = 0.0;
    for (uint k = 0u; k < sent; k++)
    {
        uint end = links.load(at + k) & LinkEnd;
        if (end == LinkPending || end == LinkLost)
            continue;
        float3 w = wayOfLink(frame, key, s, k), l = end == LinkSky ? sky.skyAlong(w) : voxelLightOf(light.load(end));
        float b = brightness(l);
        sum += l;
        squares += b * b;
        way += w * (b / max(0.2, dot(w, normal)));
        // The links lie by the cosine, so one near the horizon stands for more of the half sphere
        // than one above.
        float by = exp(Lobe * (dot(w, mirrored) - 1.0)) / max(dot(w, normal), 0.1);
        near += by;
        open += end == LinkSky ? by : 0.0;
        count++;
    }
    float share = 1.0 / float(max(count, 1u)), mean = brightness(sum) * share;
    // A cell whose light changed is mixed anew with the eight beside it. A small change waits for
    // their turns.
    uint made = voxelLightCode(sum * share), noise = cells.load(CellUints * n + CellNoise);
    float3 a = voxelLightOf(made), b = voxelLightOf(light.load(meanAt(shape) + n)), apart = abs(a - b);
    if ((count == 0u) != ((noise & 127u) == 0u) || max(max(apart.x, apart.y), apart.z) > StirringPart * max(max(max(a.x, a.y), a.z), max(max(b.x, b.y), b.z)))
        for (uint d = 0u; d < 9u; d++)
            lists.store(stampAt(shape, key, int2(int(d % 3u), int(d / 3u)) - 1), frame.number + 1u);
    light.store(meanAt(shape) + n, made);
    light.store(meanAt(shape) + shape.view + n, voxelWayBits(dot(way, way) > 1e-20 ? way : normal) | skyBits(open, near));
    // The low 7 bits of the noise hold the count of the links that ended somewhere.
    cells.store(CellUints * n + CellNoise, asuint(sqrt(max(squares * share - mean * mean, 0.0) * share)) & ~127u | count);
}

// Lists the view's cells that are mixed this frame, a thread a cell, those a change stirs, those
// that lean on a wide cell it stirs, new ones and a fourth of the others. The wide ones stand in
// the list from its front and the fine ones from its back.
public void pickVoxelViews<C : IVoxelReads, G : IVoxelReads, I : IVoxelAtomics>(VoxelLightShape shape, VoxelLightFrame frame, C cells, G light, I lists, uint cell)
{
    if (cell >= shape.view || lists.load(ListRead) == 0u)
        return;
    uint c = CellUints * cell, state = cells.load(c + CellState);
    if ((state & StateAlive) == 0u || (state & StateWide) == 0u && cells.load(c + CellLife) + 2u < clockOf(frame))
        return;
    uint shown = shownWay(shape, light, cell), wide = wideOf(cells, cell);
    bool stirred = stirs(shape, frame, cells, lists, cell);
    bool due = stirred || (shown & ShownMixed) == 0u;
    if (!due && (shown & ShownBare) == 0u)
        due = (cell + frame.number & 3u) == 0u || wide != 0u
            && ((shown & ShownStands) == 0u && shows(shape, cells, light, wide - 1u) || (shown & ShownLeans) != 0u && stirs(shape, frame, cells, lists, wide - 1u));
    if (!due)
        return;
    if ((state & StateWide) != 0u)
        lists.store(onesAt(shape) + lists.add(ListWideOnes, 1u), cell);
    else
        lists.store(onesAt(shape) + shape.view - 1u - lists.add(ListFineOnes, 1u), cell);
}

// Mixes what the view's cells listed show, a thread one of them, the wide ones in one dispatch and
// the fine ones in the next. A cell shows the mean of its links and of those of the eight beside it
// in its plane, by their counts, and the wide cell's light while those are few. A cell beside
// counts where a short ray finds it in sight and its light is as near as chance allows, so the mix
// smooths chance and keeps the edge of a shadow.
public void mixVoxelViews<L : IVoxelPlaces, R : IVoxelRays, C : IVoxelWrites, G : IVoxelWrites, T : IVoxelReads, I : IVoxelAtomics>(VoxelLightShape shape, VoxelLightFrame frame, L levels, R rays, C cells, G light, T table, I lists, bool fine, uint thread)
{
    if (thread >= lists.load(fine ? ListFineOnes : ListWideOnes))
        return;
    uint n = lists.load(fine ? onesAt(shape) + shape.view - 1u - thread : onesAt(shape) + thread), c = CellUints * n;
    Spot s = spotOf(levels, cells, n);
    if (gone(s.space))
        return;
    int m = int(s.side >> 1), a = (m + 1) % 3, b = (m + 2) % 3;
    uint packedNoise = cells.load(c + CellNoise), ownWay = light.load(meanAt(shape) + shape.view + n), sights = cells.load(c + CellSights);
    float own = float(packedNoise & 127u), noise = asfloat(packedNoise), all = own;
    float3 g = s.own / s.wide, mean = voxelLightOf(light.load(meanAt(shape) + n)), sum = mean * own, way = voxelWayOf(ownWay) * (brightness(mean) * own);
    float near = float(ownWay >> 24), open = near * float(ownWay >> 16 & 255u);
    for (uint d = 0u; d < 8u; d++)
    {
        uint q = d < 4u ? d : d + 1u, bits = 4u * d;
        int2 step = int2(int(q % 3u), int(q / 3u)) - 1;
        float3 o = g;
        o[a] = floor(g[a]) + float(step.x) + 0.5;
        o[b] = floor(g[b]) + float(step.y) + 0.5;
        o[m] = g[m] - (s.up[a] * (o[a] - g[a]) + s.up[b] * (o[b] - g[b])) / s.up[m];
        uint2 key = keyIn(s.space, int3(floor(o)), s.level, s.side, false);
        for (uint j = 0u; j < KeyPoints; j++)
        {
            uint slot, got = findCell(shape, cells, table, key, j, slot);
            if (got == 0u)
                continue;
            uint e = got & GotNumber, otherNoise = cells.load(CellUints * e + CellNoise), sent = otherNoise & 127u;
            Spot t = spotOf(levels, cells, e);
            if (!fits(s.place, s.way, t.place, t.way, s.cell))
                continue;
            // Whether a neighbor is in sight is asked once it has links, so the rays for sight come
            // as spread over the frames as the links do.
            if (sent == 0u)
                break;
            uint mark = 1u + voxelMix(cells.load(CellUints * e + CellPoint) ^ e * 0x9E3779B9u) % 7u;
            if ((sights >> bits & 7u) != mark)
            {
                // Past a frame's most rays for sight a neighbor is left out, and the cell is mixed
                // anew in the next frame.
                if (lists.add(ListLooks, 1u) >= MostLooks)
                {
                    lists.store(stampAt(shape, keyAt(cells, n), int2(0)), frame.number + 2u);
                    break;
                }
                sights = sights & ~(15u << bits) | (mark | (sees(rays, s, t, n + d) ? 8u : 0u)) << bits;
            }
            if ((sights >> bits & 8u) == 0u)
                break;
            float3 l = voxelLightOf(light.load(meanAt(shape) + e));
            float other = asfloat(otherNoise), apart = brightness(l) - brightness(mean);
            if (own >= 8.0 && sent >= 8u && apart * apart > frame.noises * frame.noises * (noise * noise + other * other))
                break;
            float part = step.x == 0 || step.y == 0 ? 0.5 : 0.25, weight = float(sent) * part;
            uint otherWay = light.load(meanAt(shape) + shape.view + e);
            sum += l * weight;
            way += voxelWayOf(otherWay) * (brightness(l) * weight);
            all += weight;
            float by = float(otherWay >> 24) * part;
            near += by;
            open += by * float(otherWay >> 16 & 255u);
            break;
        }
    }
    cells.store(c + CellSights, sights);
    // A cell near what changed in the store asks its face's color again.
    uint gives = shownWay(shape, light, n) >> ShownGivesAt << ShownGivesAt;
    if (gives == 0u)
        gives = givesOf(rays, s, n);
    if (all > 0.0)
    {
        sum /= all;
        way /= all;
    }
    float share = near > 0.0 ? open / (near * 255.0) : 0.0;
    uint wide = wideOf(cells, n);
    bool any = all > 0.0;
    if (wide != 0u && all < float(ViewLinks) && shows(shape, cells, light, wide - 1u))
    {
        any = true;
        float part = all / float(ViewLinks);
        float3 l = voxelLightOf(light.load(shownAt(shape) + wide - 1u));
        uint wideWay = shownWay(shape, light, wide - 1u);
        sum = sum * part + l * (1.0 - part);
        share = lerp(shareOf(wideWay), share, near > 0.0 ? part : 0.0);
        way = way * part + voxelWayOf(wideWay) * (brightness(l) * (1.0 - part));
    }
    light.store(shownAt(shape) + n, voxelLightCode(sum));
    light.store(shownAt(shape) + shape.view + n, voxelWayBits(dot(way, way) > 1e-20 ? way : s.way) | (any ? ShownStands : 0u) | uint(saturate(share) * 255.0 + 0.5) << 17
        | (wide != 0u && all < float(ViewLinks) ? ShownLeans : 0u) | ShownMixed | (all > 0.0 ? 0u : ShownBare)
        | gives);
}

// Forgets the links a cell was to send again and what an end waits for and lacks.
void forget<K : IVoxelWrites, I : IVoxelAtomics>(VoxelLightShape shape, K links, I lists, uint cell, bool ends)
{
    uint count = 0u;
    for (uint list = 0u; list < 2u; list++)
    {
        uint marks = countOf(marksOf(shape, links, cell, list));
        if (marks != 0u)
            setMarks(shape, links, cell, list, uint2(0u));
        count += marks;
    }
    uint waits = ends ? links.load(waitsAt(shape, cell)) : 0u;
    if (waits != 0u)
        links.store(waitsAt(shape, cell), 0u);
    count += (waits & (WaitsFor | EndAsks)) != 0u ? 1u : 0u;
    if (count != 0u)
        lists.add(ListWaits, 0u - count);
}

// Lets a cell go, its slot and its number.
void letGo<C : IVoxelWrites, K : IVoxelWrites, T : IVoxelWrites, I : IVoxelAtomics>(VoxelLightShape shape, C cells, K links, T table, I lists, uint cell)
{
    uint c = CellUints * cell, slot;
    if (findCell(shape, cells, table, keyAt(cells, cell), cells.load(c + CellState) >> 25 & 3u, slot) == (GotCell | cell))
        table.store(slot, 1u);
    cells.store(c + CellState, 0u);
    bool end = cell >= shape.view;
    if (lists.load(ListWaits) != 0u)
    {
        forget(shape, links, lists, cell, end);
        bool asks = !end && leftToAsk(shape, links, cell) != 0u;
        if (asks)
            links.store(askedAt(shape, cell) + 1u, 0u);
        if (asks || !end && waitsAgain(cells.load(c + CellWide)))
            lists.add(ListWaits, ~0u);
    }
    // With nothing that waits an end may still hold which lights it lacked, and its number is
    // another end's next.
    else if (end && links.load(waitsAt(shape, cell)) != 0u)
        links.store(waitsAt(shape, cell), 0u);
    lists.store(freeAt(shape, end) + lists.add(end ? ListFreeEnds : ListFreeView, 1u), cell);
}
void markEnds<C : IVoxelClaims, K : IVoxelReads>(VoxelLightShape shape, VoxelLightFrame frame, C cells, K links, uint cell, uint sent, uint ring)
{
    uint at = linkAt(shape, cell);
    for (uint k = 0u; k < sent; k++)
    {
        uint end = links.load(at + k) & LinkEnd;
        if (end < shape.ends)
            cells.least(CellUints * (shape.view + end) + CellLife, lifeOf(frame, ring));
    }
}

// Whether a way from a place comes through a box within a length, counted in the way's own.
bool crosses(float3 from, float3 way, float to, float3 low, float3 high)
{
    float3 by = 1.0 / select(abs(way) < 1e-9, float3(1e-9), way), a = (low - from) * by, b = (high - from) * by;
    float3 enter = min(a, b), leave = max(a, b);
    return max(max(enter.x, enter.y), max(enter.z, 0.0)) <= min(min(leave.x, leave.y), min(leave.z, to));
}

// Whether the way from an end to a light comes through a box of the turn. The end's places lie
// anywhere in its cell, so the box is held wider by one.
bool boxed<B : IVoxelLightBoxes>(VoxelLightTurn turn, B boxes, Spot s, float3 way, float to)
{
    VoxelLightBox about = boxes.about();
    if (turn.boxes > 1u && !crosses(s.place, way, to, about.low - about.margin - s.cell, about.high + about.margin + s.cell))
        return false;
    bool held = false;
    for (uint b = 0u; b < turn.boxes && !held; b++)
    {
        VoxelLightBox box = boxes.boxAt(b);
        held = crosses(s.place, way, to, box.low - box.margin - s.cell, box.high + box.margin + s.cell);
    }
    return held;
}

// How many times less than all lamps may give an end those have to that it takes a change of for
// certain. It takes one of fewer with a chance as large as their part of it, so the little that is
// left of many changes stays under this part in the mean.
static const float CertainPart = 16.0;

// What a cell asks again. An end asks the sun since it moved, since it came back and the end lacks
// it, or since the way to it comes through a box, and so a cell asks a lamp it names. Of the others
// a lamp that came, moved or has a box on its way may belong among the names where it weighs more
// than the least of them, for which the cell chooses anew, and else among those the draw is from.
// Lamps a copy lies before in both poses wait for the cell's own turn of `StillTurns`.
uint lightsCrossed<L : IVoxelPlaces, P : IVoxelLamps, B : IVoxelLightBoxes, I : IVoxelReads>(VoxelLightShape shape, VoxelLightFrame frame, VoxelLightTurn turn, L levels, P lamps, B boxes, I lists, Spot s, uint lacks, Named named, uint2 rest, uint2 drawn, uint draws, uint n)
{
    uint waits = 0u, seed = n ^ frame.number * 0x9E3779B9u;
    bool looks = (voxelMix(n) + frame.number / TurnFrames) % StillTurns == 0u;
    if (named.many == EndNames && frame.sun && dot(s.way, frame.sunWay) > 0.0 && (turn.sun || turn.sunBack && lacks != 0u || boxed(turn, boxes, s, frame.sunWay, 4000.0)))
        waits = WaitsSun;
    if (named.left == 0u || !turn.lamps && turn.boxes == 0u)
        return waits;
    // What the lamps the cell takes may give it together, from what it keeps, so those alone are
    // weighed that a change touches.
    float all = 0.0, above = 0.0, below = 0.0;
    for (uint k = 0u; k < named.many && named.left > CodeNone; k++)
        all += isOther(named.lamps, k) ? lampWeight(s, lamps.lampAt(nameOf(named.lamps, k))) : 0.0;
    all += weightOf(named.left);
    for (uint l = 0u; l < frame.lamps; l++)
    {
        VoxelLamp lamp = lamps.lampAt(l);
        float3 to = lamp.place - s.place;
        if (!lamp.stands || dot(s.way, to) <= 0.0)
            continue;
        bool isOne = isNamed(named, l), comes = lamp.moved || lamp.back && !isOne;
        if (!comes && !boxed(turn, boxes, s, to, 1.0))
            continue;
        float w = lampWeight(s, lamp);
        if (w <= 0.0)
            continue;
        bool heavy = weightCode(w, 0.0) > named.least || named.left <= CodeNone, drew = false;
        for (uint k = 0u; k < draws; k++)
            drew = drew || (drawn[k >> 2] >> (8u * (k & 3u)) & 255u) == l;
        // A view's cell keeps which lamps it drew, so of those it does not name the others that
        // weigh less than its names tell it nothing.
        if (!comes && named.many != EndNames && !isOne && !heavy && !drew)
            continue;
        uint by = comes ? CrossedNew : crossed(shape, turn, levels, boxes, lists, s, to);
        if (by == CrossedNot || by == CrossedStill && !looks)
            continue;
        if (isOne)
        {
            for (uint k = 0u; k < named.many; k++)
                waits |= isOther(named.lamps, k) && nameOf(named.lamps, k) == l ? nameWaits(k) : 0u;
            waits |= lamp.moved && weightCode(w, 0.0) < named.least ? WaitsAnew : 0u;
            continue;
        }
        if (heavy)
            above += w;
        else if (comes || named.many == EndNames)
            below += w;
        else
            waits |= WaitsRest;
        for (uint k = 0u; k < draws && lamp.moved; k++)
            waits |= (rest[k >> 2] >> (8u * (k & 3u)) & 255u) == l ? WaitsRest : 0u;
    }
    float chance = voxelChance(voxelMix(seed));
    if (above > 0.0 && above * CertainPart > all * chance)
        waits |= WaitsAnew;
    if (below > 0.0 && below * CertainPart > all * chance)
        waits |= WaitsRest;
    return (waits & WaitsAnew) != 0u ? waits | WaitsRest : waits;
}

// Whether an end lies on a copy, by its number.
bool endsOn<C : IVoxelReads>(C cells, uint end, uint number)
{
    uint2 key = keyAt(cells, end);
    return levelOfKey(key) == OnCopy && numberOf(copyOfKey(key)) == number;
}

// A way of the world in a copy's space at the length its scale gives it.
float3 turnedIn(Space s, float3 way) { return float3(dot(s.pose.inX.xyz, way), dot(s.pose.inY.xyz, way), dot(s.pose.inZ.xyz, way)); }

// Whether the box about a copy's thing, where it stands, comes into an end's cell. Such an end
// would keep the places the copy covers and the light on them, so it is emptied as by a change of
// the store.
bool standsIn(Space went, Spot s)
{
    float3 at = placeIn(went, s.place) + went.pose.low, off = max(max(went.pose.least - at, at - went.pose.most), 0.0);
    return !gone(went) && max(max(off.x, off.y), off.z) * went.pose.scale <= s.cell;
}

// Looks at a copy that has a place behind the lists, in a turn's first frame. It goes on where its
// pose is another than in the turn before, or where the turn names it alone. A place whose copy
// stands is free for another.
void turnsCopies<L : IVoxelPlaces, B : IVoxelLightBoxes, I : IVoxelWrites>(VoxelLightShape shape, VoxelLightFrame frame, VoxelLightTurn turn, L levels, B boxes, I lists, uint place)
{
    uint at = copiesAt(shape) + place, copy = lists.load(at), was = lists.load(at + CopyPlaces);
    if (copy == 0u)
        return;
    VoxelPose pose = levels.poseOf(copy - 1u);
    uint4 x = asuint(pose.outX), y = asuint(pose.outY), z = asuint(pose.outZ);
    uint now = voxelMix(x.x ^ voxelMix(x.y ^ voxelMix(x.z ^ voxelMix(x.w ^ voxelMix(y.x ^ voxelMix(y.y ^ voxelMix(y.z ^ voxelMix(y.w ^ voxelMix(z.x ^ voxelMix(z.y ^ voxelMix(z.z ^ voxelMix(z.w)))))))))))) | 1u;
    bool named = false;
    for (uint b = 0u; b < turn.boxes; b++)
        named = named || boxes.boxAt(b).copy == copy;
    bool goes = turn.moves && pose.scale > 0.0 && (named || was != 0u && was != now), leaves = pose.scale <= 0.0 || turn.moves && was != 0u && !goes;
    lists.store(at, leaves ? 0u : copy);
    lists.store(at + CopyPlaces, leaves ? 0u : now);
    lists.store(at + 2u * CopyPlaces, goes ? 1u : 0u);
    for (uint l = 0u; l < CopyLamps && was == 0u; l++)
        lists.store(sightAt(shape, place, l), 0u);
}

// A row of a pose that is kept.
float4 wentRow<I : IVoxelReads>(I lists, uint at) { return asfloat(uint4(lists.load(at), lists.load(at + 1u), lists.load(at + 2u), lists.load(at + 3u))); }

// Keeps where the copies stand that a turn names, and where each stood in the turn before. One
// thread does it before the turn's passes, since a pass may not read what another of its threads
// writes. Where several went on in one box no pose is known of any.
void keepsWent<L : IVoxelPlaces, B : IVoxelLightBoxes, I : IVoxelWrites>(VoxelLightShape shape, VoxelLightTurn turn, L levels, B boxes, I lists)
{
    bool several = false;
    for (uint b = 0u; b < turn.boxes; b++)
        several = several || boxes.boxAt(b).copy == VoxelLightSeveral;
    for (uint place = 0u; place < CopyPlaces && several; place++)
        lists.store(wentAt(shape, place), 0u);
    // The places that are taken, a bit each.
    uint2 taken = uint2(0u);
    for (uint b = 0u; b < turn.boxes && !several; b++)
    {
        uint copy = boxes.boxAt(b).copy, place = (copy - 1u) % CopyPlaces, bit = 1u << (place & 31u);
        if (copy == 0u || (taken[place >> 5u] & bit) != 0u)
            continue;
        taken[place >> 5u] |= bit;
        keepsPose(shape, levels, boxes.boxAt(b), lists);
    }
}

// Keeps the pose of the copy a box names.
void keepsPose<L : IVoxelPlaces, I : IVoxelWrites>(VoxelLightShape shape, L levels, VoxelLightBox box, I lists)
{
    uint at = wentAt(shape, box.copy - 1u);
    Space s = spaceOf(levels, true, box.copy - 1u);
    if (!s.moves || gone(s))
    {
        lists.store(at, 0u);
        return;
    }
    bool known = lists.load(at) == box.copy;
    lists.store(at, box.copy);
    lists.store(at + WentKnown, known ? 1u : 0u);
    float4 x = wentRow(lists, at + WentNow), y = wentRow(lists, at + WentNow + 4u), z = wentRow(lists, at + WentNow + 8u);
    float far = 0.0;
    float3 low = float3(1e9), high = float3(-1e9);
    for (uint k = 0u; k < 8u; k++)
    {
        float3 own = select(uint3(k & 1u, k & 2u, k & 4u) != 0u, s.pose.most, s.pose.least), stands = placeOut(s, own - s.pose.low);
        float4 p = float4(stands, 1.0);
        far = max(far, length(float3(dot(x, p), dot(y, p), dot(z, p)) - own));
        low = min(low, stands);
        high = max(high, stands);
    }
    // On a straight way no part of the thing is farther from both poses than half the way a corner
    // went. One that came back in the turn was as far past them as the turn's box reaches.
    float3 past = max(min(low, askedPlace(lists, at + WentLow)) - box.low, box.high - max(high, askedPlace(lists, at + WentHigh)));
    lists.store(at + WentReach, asuint(0.5 * far + max(max(past.x, past.y), max(past.z, 0.0)) / s.pose.scale));
    for (uint k = 0u; k < 3u; k++)
    {
        lists.store(at + WentLow + k, asuint(low[k]));
        lists.store(at + WentHigh + k, asuint(high[k]));
    }
    for (uint k = 0u; k < 4u; k++)
    {
        lists.store(at + WentBefore + k, asuint(x[k]));
        lists.store(at + WentBefore + 4u + k, asuint(y[k]));
        lists.store(at + WentBefore + 8u + k, asuint(z[k]));
        lists.store(at + WentNow + k, asuint(s.pose.inX[k]));
        lists.store(at + WentNow + 4u + k, asuint(s.pose.inY[k]));
        lists.store(at + WentNow + 8u + k, asuint(s.pose.inZ[k]));
    }
}

// Whether a way comes through a box of the thing's own, by the rows of a pose.
bool comesThrough<I : IVoxelReads>(I lists, uint at, Spot s, float3 to, float3 low, float3 high)
{
    float4 x = wentRow(lists, at), y = wentRow(lists, at + 4u), z = wentRow(lists, at + 8u), p = float4(s.place, 1.0);
    return all(low < high) && crosses(float3(dot(x, p), dot(y, p), dot(z, p)), float3(dot(x.xyz, to), dot(y.xyz, to), dot(z.xyz, to)), 1.0, low, high);
}

// What the boxes of a turn do on the way from a cell to a light. They may leave it as it was, or a
// copy lies across it in both poses, so the light comes through the thing's gaps if at all, or the
// way is another than it was. Where no pose is known the box of the turn says it. A thing's cells
// reach out of its box by one of them at most, and a cell asks from places within half its width.
// It may have asked between the two poses, so the box is held wider by how far the thing was from
// both, and narrower by as much for what lay across the way all the while.
static const uint CrossedNot = 0u;
static const uint CrossedStill = 1u;
static const uint CrossedNew = 2u;
uint crossed<L : IVoxelPlaces, B : IVoxelLightBoxes, I : IVoxelReads>(VoxelLightShape shape, VoxelLightTurn turn, L levels, B boxes, I lists, Spot s, float3 to)
{
    uint by = CrossedNot;
    for (uint b = 0u; b < turn.boxes && by != CrossedNew; b++)
    {
        VoxelLightBox box = boxes.boxAt(b);
        if (!crosses(s.place, to, 1.0, box.low - box.margin - s.cell, box.high + box.margin + s.cell))
            continue;
        uint at = wentAt(shape, box.copy - 1u);
        Space went = spaceOf(levels, box.copy != 0u && box.copy != VoxelLightSeveral, box.copy - 1u);
        if (!went.moves || gone(went) || lists.load(at) != went.copy + 1u || lists.load(at + WentKnown) == 0u)
        {
            by = CrossedNew;
            continue;
        }
        float reach = asfloat(lists.load(at + WentReach));
        float3 within = float3(0.5 * s.cell / went.pose.scale), out = within + max(went.pose.cell * float(1u << went.pose.width), reach), deep = within + reach;
        float3 least = went.pose.least, most = went.pose.most;
        if (!comesThrough(lists, at + WentNow, s, to, least - out, most + out) && !comesThrough(lists, at + WentBefore, s, to, least - out, most + out))
            continue;
        bool still = comesThrough(lists, at + WentNow, s, to, least + deep, most - deep) && comesThrough(lists, at + WentBefore, s, to, least + deep, most - deep);
        by = max(by, still ? CrossedStill : CrossedNew);
    }
    return by;
}

// The turns in which a cell asks once for the lamps a copy lies before in both poses.
static const uint StillTurns = 8u;

// A view's cell's draws, each with the first name in its place where no ray came through.
uint2 openDraws<G : IVoxelReads>(VoxelLightShape shape, G light, uint cell)
{
    uint at = namesAt(shape, cell), drawn = light.load(drawnAt(shape, cell)), none = light.load(at) & 255u;
    uint2 rest = uint2(light.load(at + 2u), light.load(at + 3u));
    for (uint k = 0u; k < 4u; k++)
    {
        rest.x = (drawn >> k & 1u) != 0u ? rest.x : rest.x & ~(255u << (8u * k)) | none << (8u * k);
        rest.y = (drawn >> (k + 4u) & 1u) != 0u ? rest.y : rest.y & ~(255u << (8u * k)) | none << (8u * k);
    }
    return rest;
}

// The parts of the half sphere a cell's own copy hides from it, a bit for each of those its links
// go to. A copy lies about its cells alike wherever it stands, so the links that ended on it say
// this without a ray. The wide cell a fine one leans on stands for it until it has 16 of its own.
uint2 hidByOwn<C : IVoxelReads, K : IVoxelReads>(VoxelLightShape shape, VoxelLightFrame frame, C cells, K links, Spot s, uint n)
{
    uint sent = sentOf(cells.load(CellUints * n + CellState)), wide = wideOf(cells, n);
    uint from = wide != 0u && sent < EndLinks ? wide - 1u : n;
    uint2 key = keyAt(cells, from), hid = uint2(0u);
    uint first = linkAt(shape, from), number = numberOf(s.space.copy);
    if (sideOfKey(key) != s.side || levelOfKey(key) != OnCopy || numberOf(copyOfKey(key)) != number)
        return hid;
    sent = min(sentOf(cells.load(CellUints * from + CellState)), ViewLinks);
    // None that is longer than the thing's box is wide from corner to corner ended on it.
    uint most = lengthBits(length(s.space.pose.most - s.space.pose.least) * s.space.pose.scale + 2.0 * s.cell);
    for (uint k = 0u; k < sent; k++)
    {
        uint link = links.load(first + k), to = link & LinkEnd;
        if (to >= LinkLost || link >> 20 > most || !endsOn(cells, shape.view + to, number))
            continue;
        uint2 part = partOfLink(frame, key, k) >> 29u;
        uint bit = 1u << (8u * (part.y & 3u) + part.x);
        hid |= uint2(part.y < 4u ? bit : 0u, part.y < 4u ? 0u : bit);
    }
    return hid;
}

// Whether a cell's own copy lies between it and a place outside the copy's box.
bool isHid(Spot s, uint2 hid, float3 place)
{
    if (all(hid == 0u))
        return false;
    float3 way = normalize(place - s.place), own = placeIn(s.space, place) + s.space.pose.low;
    float up = max(dot(way, s.way), 0.0), turn = atan2(dot(way, cross(s.way, s.edge)), dot(way, s.edge)) / (2.0 * 3.14159265);
    uint2 part = min(uint2(saturate(float2(1.0 - up * up, turn - floor(turn))) * 8.0), 7u);
    bool within = all(own >= s.space.pose.least) && all(own <= s.space.pose.most);
    return !within && ((part.y < 4u ? hid.x : hid.y) >> (8u * (part.y & 3u) + part.x) & 1u) != 0u;
}

// The part of a lamp in sight of a cell by its copy's rays, none where the copy itself hides it.
float seenBy<P : IVoxelLamps, I : IVoxelReads>(VoxelLightShape shape, P lamps, I lists, Spot s, PartsNear near, uint2 hid, uint lamp)
{
    return isHid(s, hid, lamps.lampAt(lamp).place) ? 0.0 : sightOf(near, lists.load(sightAt(shape, numberOf(s.space.copy) % CopyPlaces, lamp)));
}

// Whether a lamp is one of those with their bit in eight uints.
bool hasBit(uint4 low, uint4 high, uint lamp) { return ((lamp < 128u ? low[lamp >> 5] : high[lamp >> 5 & 3u]) >> (lamp & 31u) & 1u) != 0u; }

// Chooses the names and the draws of a view's cell on a copy that goes on, in each turn and without
// a ray, by what each lamp may give its face where the copy stands and by what the copy sees of it.
// It names the lamps that may give it the most of those the copy sees. The draws are from all
// others, a lamp the copy does not see by a part of its weight, which the draw's light is divided
// by, so what the copy's few rays miss is found late and never lost.
//
// A lamp the cell keeps, by name or by draw, keeps what its own rays found. One new to it shows
// what the copy's rays found until its own are sent, and nothing where the copy lies in the way.
uint steers<P : IVoxelLamps, G : IVoxelWrites, I : IVoxelReads>(VoxelLightShape shape, VoxelLightFrame frame, P lamps, G light, I lists, Spot s, uint2 key, uint2 hid, uint n)
{
    uint at = namesAt(shape, n);
    PartsNear near = partsNear(s);
    uint2 held = uint2(light.load(at), light.load(at + 1u)), before = uint2(light.load(at + 2u), light.load(at + 3u));
    Named was = namedByView(held.x, held.y);
    bool none = was.left <= CodeNone;
    uint drawn = light.load(drawnAt(shape, n)), next = DrawnByTurn;
    uint4 parts = sumsIn(true, held.y), names = uint4(NoLamp), of = uint4(0u), few = uint4(0u), fewer = uint4(0u);
    float4 most = float4(0.0);
    float all = 0.0;
    for (uint l = 0u; l < frame.lamps; l++)
    {
        float w = lampWeight(s, lamps.lampAt(l));
        if (w <= 0.0)
            continue;
        // The lamps the copy sees too little of, kept for the draws.
        float seen = seenBy(shape, lamps, lists, s, near, hid, l);
        if (seen < SeenPart && l < 128u)
            few[l >> 5] |= 1u << (l & 31u);
        else if (seen < SeenPart)
            fewer[l >> 5 & 3u] |= 1u << (l & 31u);
        uint part = min(uint(seen * float(PartsOfPlaces) + voxelChance(voxelMix(n ^ l * 0x9E3779B9u))), PartsOfPlaces);
        bool known = false;
        for (uint k = 0u; k < ViewNames && !none; k++)
            if (isOther(was.lamps, k) && nameOf(was.lamps, k) == l && (drawn >> (NamedOwn + k) & 1u) != 0u)
            {
                part = parts[k];
                known = true;
            }
        if (seen < SeenPart && !known)
        {
            all += w * ScarceChance;
            continue;
        }
        uint name = l;
        for (uint k = 0u; k < ViewNames; k++)
        {
            float under = most[k];
            uint last = names[k], had = of[k];
            if (w <= under)
                continue;
            most[k] = w;
            names[k] = name;
            of[k] = part;
            w = under;
            name = last;
            part = had;
        }
        // The one that falls out goes to the draws.
        if (w > 0.0)
            all += w * (name != NoLamp && hasBit(few, fewer, name) ? ScarceChance : 1.0);
    }
    Named now;
    now.many = ViewNames;
    now.lamps = 0u;
    now.least = 255u;
    now.left = CodeNone;
    if (names.x == NoLamp && all <= 0.0)
    {
        light.store(at + 1u, namesOut(true, now, uint4(0u)).y);
        light.store(drawnAt(shape, n), DrawnByTurn);
        return allNames(ViewNames) | WaitsRest | WaitsAnew;
    }
    // Those that stay keep their place, so what is left of an ask goes to the same lamps.
    uint4 to = uint4(NoLamp), sum = uint4(0u);
    uint taken = 0u;
    for (uint k = 0u; k < 4u; k++)
        for (uint j = 0u; j < 4u; j++)
            if (names[j] != NoLamp && !none && isOther(was.lamps, k) && nameOf(was.lamps, k) == names[j])
            {
                to[k] = names[j];
                sum[k] = of[j];
                taken |= 1u << j;
            }
    for (uint j = 0u; j < 4u; j++)
        for (uint k = 0u; k < 4u && names[j] != NoLamp && (taken >> j & 1u) == 0u; k++)
            if (to[k] == NoLamp)
            {
                to[k] = names[j];
                sum[k] = of[j];
                taken |= 1u << j;
            }
    // The first stands for the places left empty. With no lamp in sight it is one that gives the
    // face nothing, so the draws may hold any that does.
    if (to.x == NoLamp && any(to.yzw != NoLamp))
    {
        uint k = to.y != NoLamp ? 1u : to.z != NoLamp ? 2u : 3u;
        to.x = to[k];
        sum.x = sum[k];
        to[k] = NoLamp;
    }
    for (uint k = 0u; k < 4u; k++)
    {
        now.lamps |= (to[k] != NoLamp ? to[k] : to.x != NoLamp ? to.x : 255u) << (8u * k);
        sum[k] = to[k] != NoLamp ? sum[k] : 0u;
        for (uint j = 0u; j < 4u && !none; j++)
            if (to[k] != NoLamp && nameOf(was.lamps, j) == to[k])
                next |= (drawn >> (NamedOwn + j) & 1u) << (NamedOwn + k);
    }
    now.left = weightCode(all, frac(evenAcross(key, frame.draw) * 4.0));
    float4 low, high;
    for (uint k = 0u; k < 4u; k++)
    {
        low[k] = drawAcross(key, frame.draw, k) * all;
        high[k] = drawAcross(key, frame.draw, EndPlaces + k) * all;
    }
    uint4 a = uint4(NoLamp), b = uint4(NoLamp);
    float past = 0.0;
    for (uint l = 0u; l < frame.lamps && (any(past <= low) || any(past <= high)); l++)
    {
        float w = lampWeight(s, lamps.lampAt(l));
        if (w <= 0.0 || any(to == l))
            continue;
        a = select(past <= low, uint4(l), a);
        b = select(past <= high, uint4(l), b);
        past += w * (hasBit(few, fewer, l) ? ScarceChance : 1.0);
    }
    uint2 rest = uint2(0u);
    for (uint k = 0u; k < 2u * EndPlaces; k++)
    {
        uint i = k & 3u, l = k < EndPlaces ? a[i] : b[i], had = (k < EndPlaces ? before.x : before.y) >> (8u * i) & 255u, bits = 0u;
        if (l != NoLamp)
        {
            float seen = seenBy(shape, lamps, lists, s, near, hid, l);
            bool own = !none && had == l && (drawn >> (DrawnOwn + k) & 1u) != 0u;
            bits = (own ? drawn >> k & 1u : voxelChance(voxelMix((n * 8u + k) ^ l * 0x9E3779B9u)) < seen ? 1u : 0u) | (seen < SeenPart ? 1u << DrawnScarce : 0u) | (own ? 1u << DrawnOwn : 0u);
        }
        l = l != NoLamp ? l : now.lamps & 255u;
        rest.x |= k < EndPlaces ? l << (8u * i) : 0u;
        rest.y |= k < EndPlaces ? 0u : l << (8u * i);
        next |= bits << k;
    }
    uint2 out = namesOut(true, now, sum);
    light.store(at, out.x);
    light.store(at + 1u, out.y);
    light.store(at + 2u, rest.x);
    light.store(at + 3u, rest.y);
    light.store(drawnAt(shape, n), next);
    return allNames(ViewNames) | WaitsRest | WaitsAnew;
}

// Marks what a turn's changes touch. In the turn's first frame it goes over the ends, a thread an
// end, and finds those that ask the lights again, since one of them moved or its way comes through
// a box. An end a box touches gives up its places and its color and waits for no light, and keeps
// what it shows until a link gives it a place. The view's cells follow in the last two frames,
// where a lamp or the store changed, and where the store did the ends' links in the second. A link
// is sent again where its way comes through a box, as it was walked, and where it leads to an end
// that was emptied, so an end's new places come from all its links and not from those alone that
// come through what changed. All links of a cell beside a box are too, since a ray that starts in a
// full cell looks up to two cells about for a way out of it. A view's cell near a box asks which
// cells beside it are in sight and how much light its face gives back.
//
// A copy that moves lies in the box it names, so its own cells send all their links again and its
// ends ask the lights again. An end on it keeps its places and its color, which go along with it,
// and a view's cell what it knows of those beside it. Such a cell chooses its lamps anew here.
public void renewVoxelLights<L : IVoxelPlaces, P : IVoxelLamps, B : IVoxelLightBoxes, C : IVoxelWrites, K : IVoxelWrites, G : IVoxelWrites, I : IVoxelAtomics>(VoxelLightShape shape, VoxelLightFrame frame, VoxelLightTurn turn, L levels, P lamps, B boxes, C cells, K links, G light, I lists, uint thread)
{
    uint into = lists.load(turn.part == 0u ? ListNext : ListInto);
    if (thread == 0u)
    {
        lists.store(ListCalm, 0u);
        if (turn.part == 0u)
            lists.store(ListInto, into);
        if (turn.part == 0u)
            lists.store(ListMoving, turn.moves ? frame.movingRays : 0u);
        if (turn.part == 0u && turn.opens)
            lists.store(ListJump, max(lists.load(ListJump), frame.jumpFrames));
        lists.store(ListCopyLamps, frame.pixelLamps ? frame.lamps : 0u);
    }
    if (turn.part == 0u && thread < CopyPlaces)
        turnsCopies(shape, frame, turn, levels, boxes, lists, thread);
    uint half = TurnFrames / 2u;
    bool end = turn.part < half;
    uint n = end ? shape.view + thread : half * thread + turn.part % half;
    if (n >= (end ? shape.view + shape.ends : shape.view))
        return;
    uint c = CellUints * n, state = cells.load(c + CellState);
    if ((state & StateAlive) == 0u)
        return;
    Spot s = spotOf(levels, cells, n);
    if (gone(s.space))
        return;
    float near = 1e9;
    uint sent = min(sentOf(state), end ? EndLinks : ViewLinks), ahead = 0u;
    bool beside = false, touched = false;
    // A cell farther from the box about all of them than any of them reaches is beside none, and
    // for its links they all lie ahead where that box does.
    VoxelLightBox about = boxes.about();
    float3 apart = max(max(about.low - s.place, s.place - about.high), 0.0);
    bool reached = max(max(apart.x, apart.y), apart.z) <= max(1.5 * about.margin, max(about.margin, s.cell) + s.cell);
    if (!reached && dot(select(s.way > 0.0, about.high + about.margin, about.low - about.margin) - s.place, s.way) >= 0.0)
        ahead = (1u << turn.boxes) - 1u;
    for (uint b = 0u; b < turn.boxes && reached; b++)
    {
        VoxelLightBox box = boxes.boxAt(b);
        float3 off = max(max(box.low - s.place, s.place - box.high), 0.0);
        float far = max(max(off.x, off.y), off.z);
        near = min(near, far);
        // A copy that went on changed no cell of the store, so beside it nothing is lost but on the
        // copy itself.
        bool goes = box.copy != 0u;
        beside = beside || far <= 1.5 * box.margin && (!goes || s.space.moves && (box.copy == VoxelLightSeveral || numberOf(s.space.copy) == box.copy - 1u));
        touched = touched || far <= box.margin + s.cell && (box.copy == 0u || box.copy == VoxelLightSeveral || standsIn(spaceOf(levels, true, box.copy - 1u), s));
        // No link leaves a face to a box that lies behind it.
        float3 corner = select(s.way > 0.0, box.high + box.margin, box.low - box.margin);
        ahead |= dot(corner - s.place, s.way) >= 0.0 ? 1u << b : 0u;
    }
    if (turn.part == 0u)
    {
        uint at = waitsAt(shape, n), held = links.load(at), before = held & (WaitsFor | WaitsList), waits = 0u;
        if ((held & WaitsFor) == 0u)
            before = 0u;
        if (touched && !s.space.moves)
        {
            uint e = n - shape.view;
            cells.store(c + CellMet, 0u);
            cells.store(c + CellLamps, 0u);
            cells.store(c + CellNames, 0u);
            light.store(tintAt(shape) + e, 0u);
            light.store(placesAt(shape) + e, 0u);
            light.store(restAt(shape) + e, 0u);
            waits = WaitsEmpty;
        }
        else
        {
            uint draws = min(cells.load(c + CellMet) >> 18 & 127u, EndPlaces);
            uint asks = lightsCrossed(shape, frame, turn, levels, lamps, boxes, lists, s, held >> WaitsLacks & WaitsSun, namedByEnd(cells.load(c + CellNames)), uint2(light.load(restAt(shape) + n - shape.view), 0u), uint2(0u), draws, n ^ frame.draw);
            waits = before != 0u ? before | asks : asks != 0u ? asks | (into != 0u ? WaitsList : 0u) : 0u;
            waits |= held & (WaitsSun << WaitsLacks | EndAsks);
        }
        if (waits != held)
            links.store(at, waits);
        uint now = (waits & (WaitsFor | EndAsks)) != 0u ? 1u : 0u, then = (held & (WaitsFor | EndAsks)) != 0u ? 1u : 0u;
        if (now != then)
            lists.add(ListWaits, now - then);
        return;
    }
    // A cell on a copy that may go on asks for the copy's place behind the lists.
    if (!end && frame.pixelLamps && turn.moves && beside && s.space.moves)
    {
        uint number = numberOf(s.space.copy), place = copiesAt(shape) + number % CopyPlaces;
        if (lists.load(place) == 0u)
            lists.most(place, number + 1u);
    }
    uint held = cells.load(c + CellWide);
    if (!end && frame.pixelLamps && (held >> ViewWaitsAt & WaitsNew) == 0u)
    {
        uint at = namesAt(shape, n);
        uint asks = rides(shape, cells, lists, n, true) ? steers(shape, frame, lamps, light, lists, s, keyAt(cells, n), hidByOwn(shape, frame, cells, links, s, n), n)
            : lightsCrossed(shape, frame, turn, levels, lamps, boxes, lists, s, 0u, namedByView(light.load(at), light.load(at + 1u)), openDraws(shape, light, n), uint2(light.load(at + 2u), light.load(at + 3u)), drawsOf(held), n ^ frame.draw);
        // What changed in the cell itself may stand between its places.
        if (!s.space.moves && near <= s.cell)
            asks |= WaitsPlaces | allNames(ViewNames) | WaitsRest;
        if (asks != 0u)
        {
            if (!waitsAgain(held))
            {
                held = held & ~ViewList | (into != 0u ? ViewList : 0u);
                if (leftToAsk(shape, links, n) == 0u)
                    lists.add(ListWaits, 1u);
            }
            cells.store(c + CellWide, held | asks << ViewWaitsAt);
        }
    }
    // Lamps alone move no link.
    if (turn.boxes == 0u)
        return;
    uint2 key = keyAt(cells, n), marks = uint2(0u);
    uint first = linkAt(shape, n);
    for (uint k = 0u; k < sent; k++)
    {
        uint link = links.load(first + k), to = link & LinkEnd;
        bool again = beside;
        if (to < LinkLost && (links.load(waitsAt(shape, shape.view + to)) & WaitsEmpty) != 0u)
        {
            links.store(first + k, to);
            again = true;
        }
        if (again && k < 32u)
            marks.x |= 1u << k;
        else if (again)
            marks.y |= 1u << (k - 32u);
    }
    // The copy of the last box a way came through, whose place is read once for the ways after it.
    Space went = spaceOf(levels, false, 0u);
    uint read = 0u;
    for (uint k = 0u; k < sent && !beside && ahead != 0u; k++)
    {
        if (((k < 32u ? marks.x >> k : marks.y >> (k - 32u)) & 1u) != 0u)
            continue;
        uint link = links.load(first + k), to = link & LinkEnd;
        float t = to >= LinkLost ? 4000.0 : lengthOf(link) * 1.004;
        float3 way = wayOfLink(frame, key, s, k);
        bool again = false;
        uint left = ahead;
        if (turn.boxes > 1u && !crosses(s.place, way, t, about.low - about.margin, about.high + about.margin))
            left = 0u;
        for (; left != 0u && !again; left &= left - 1u)
        {
            VoxelLightBox box = boxes.boxAt(firstbitlow(left));
            if (!crosses(s.place, way, t, box.low - box.margin, box.high + box.margin))
                continue;
            // Of the links about a copy that went on those alone end elsewhere that ended on it or
            // come through the box about it where it stands.
            again = box.copy == 0u || box.copy == VoxelLightSeveral || to < LinkLost && endsOn(cells, shape.view + to, box.copy - 1u);
            if (again)
                continue;
            if (read != box.copy)
                went = spaceOf(levels, true, box.copy - 1u);
            read = box.copy;
            float slack = went.pose.cell * float(1u << went.pose.width);
            again = gone(went) || crosses(placeIn(went, s.place) + went.pose.low, turnedIn(went, way), t, went.pose.least - slack, went.pose.most + slack);
        }
        if (again && k < 32u)
            marks.x |= 1u << k;
        else if (again)
            marks.y |= 1u << (k - 32u);
    }
    if (any(marks != 0u))
    {
        uint2 mine = marksOf(shape, links, n, into);
        marks &= ~(mine | marksOf(shape, links, n, 1u - into));
        uint count = countOf(marks);
        if (count != 0u)
        {
            setMarks(shape, links, n, into, mine | marks);
            lists.add(ListWaits, count);
        }
    }
    if (!end && !s.space.moves && near <= 2.0 * s.cell)
    {
        cells.store(c + CellSights, 0u);
        if (near <= s.cell)
        {
            uint at = shownAt(shape) + shape.view + n;
            light.store(at, light.load(at) & (1u << ShownGivesAt) - 1u);
            lists.store(stampAt(shape, keyAt(cells, n), int2(0)), frame.number + 1u);
        }
        lists.store(ListMoved, 1u);
    }
}

// Lets go of the cells nothing reads, a thread a cell of a fourth of the pool and the table. A
// count of links cannot tell, since two walls link to each other. So 16 frames are an epoch of four
// rounds. In the first the view's cells mark what they link to as the first ring, in the second
// that ring marks the next, in the third that one the last, and in the fourth each end that neither
// this epoch nor the one before marked is let go, so no link names a cell that is gone.
public void sweepVoxelLights<L : IVoxelPlaces, C : IVoxelClaims, K : IVoxelWrites, T : IVoxelWrites, I : IVoxelAtomics>(VoxelLightShape shape, VoxelLightFrame frame, L levels, C cells, K links, T table, I lists, uint thread)
{
    uint n = SweepParts * thread + frame.number % SweepParts, round = frame.number / SweepParts % 4u;
    if (n < shape.view)
    {
        uint c = CellUints * n, state = cells.load(c + CellState);
        if ((state & StateAlive) != 0u)
        {
            // The fuller the pool is, the sooner a cell no pixel reads is let go.
            uint used = lists.load(ListNewView) - lists.load(ListFreeView), age = clockOf(frame) - cells.load(c + CellLife);
            uint most = shape.view / 4u * 3u > used ? 32u : shape.view / 8u * 7u > used ? 12u : 1u;
            // A cell stands up to two of its widths from a pixel that reads it, so one is let go
            // only that far past the reach, or it would be made again in the next frame.
            Spot spot = spotOf(levels, cells, n);
            float past = distance(spot.place, frame.eye) - 2.0 * spot.cell;
            if (gone(spot.space) || age > most || (state & StateWide) == 0u && past > asfloat(lists.load(ListReach)))
                letGo(shape, cells, links, table, lists, n);
            else
            {
                uint held = cells.load(c + CellWide), wide = held & WideCell, sent = sentOf(state);
                if (wide != 0u && sent == ViewLinks)
                    cells.store(c + CellWide, held & ~WideCell);
                else if (wide != 0u)
                    cells.store(CellUints * (wide - 1u) + CellLife, clockOf(frame));
                if (round == 0u)
                    markEnds(shape, frame, cells, links, n, sent, 1u);
            }
        }
    }
    if (n < shape.ends)
    {
        uint e = shape.view + n, c = CellUints * e, state = cells.load(c + CellState), life = cells.load(c + CellLife), ring = life & 255u;
        if ((state & StateAlive) != 0u)
        {
            if (round == 1u && ring <= 1u || round == 2u && ring == 2u)
                markEnds(shape, frame, cells, links, e, sentOf(state), ring + 1u);
            // An end that falls to the third ring gives up its links.
            if (round == 2u && ring > 2u && sentOf(state) > 0u)
            {
                cells.store(c + CellState, state & ~(127u << 16));
                if (lists.load(ListWaits) != 0u)
                    forget(shape, links, lists, e, false);
            }
            if (round == 3u && life >> 8 > 0xFFFFFFu - epochOf(frame) + 1u)
                letGo(shape, cells, links, table, lists, e);
        }
    }
    // A slot that was let go is empty again where the next one is.
    if (n <= shape.slots && table.load(n) == 1u && table.load((n + 1u) & shape.slots) == 0u)
        table.store(n, 0u);
}

// The memory a group of 64 threads shares while its 8 by 8 pixels read the light, in uints, the
// slots of a small table its threads claim, kept as atomics, and what they note beside it. Where
// a cell is some pixels wide a group sees far fewer cells than it has slots, so each is looked up
// once for the group. In a picture so coarse that it sees more, a pixel looks up by itself those
// that found no slot.
public static const uint VoxelLookClaims = 384u;
public static const uint VoxelLookNotes = 1856u;

static const uint LookSlots = 128u;
static const uint LookHash = 0u;        // a key's hash, by which a slot is claimed
static const uint LookAny = 128u;       // one more than a pixel that reads the key
static const uint LookOwn = 256u;       // one more than a pixel that stands in the key's column
static const uint NoteKey = 0u;         // two uints a slot
static const uint NoteHas = 256u;       // what the cell has to show, with the parts of its lamps
static const uint NotePlace = 384u;     // three uints a slot
static const uint NoteWay = 768u;
static const uint NoteLight = 896u;
static const uint NoteShown = 1024u;
static const uint NotePixel = 1152u;    // seven uints a pixel, its place, its ways, slots and copy
static const uint PixelUints = 7u;
static const uint PixelWays = 3u;
static const uint PixelSlots = 4u;      // four slots in a uint for each of two levels
static const uint PixelCopy = 6u;       // one more than the copy's number
static const uint NoteNames = 1600u;    // the four lamps the cell names
static const uint NoteLamps = 1728u;    // the light of those but the first two and of its draws
static const uint NoSlot = 255u;

// Whether a cell has bounced light to show and whether it has asked its lamps, below the parts of
// its places the four it names reach.
static const uint HasLight = 1u;
static const uint HasLamps = 2u;
static const uint HasPartsAt = 8u;

float3 notedPlace<N : IVoxelReads>(N notes, uint at)
{
    return float3(asfloat(notes.load(at)), asfloat(notes.load(at + 1u)), asfloat(notes.load(at + 2u)));
}
void notePlace<N : IVoxelWrites>(N notes, uint at, float3 place)
{
    notes.store(at, asuint(place.x));
    notes.store(at + 1u, asuint(place.y));
    notes.store(at + 2u, asuint(place.z));
}

// How wide a cell a pixel reads at a place, the level of it, and how much of the next level's light
// it mixes in over the last part of the level's reach. On a copy the width of its cells stands for
// the level, and none is finer than the ones rays read it at.
float wantedAt(VoxelLightFrame frame, float3 p) { return frame.cellPixels * frame.pixel * distance(p, frame.eye); }
uint levelFor<L : IVoxelLevels>(L levels, Space space, float3 p, float wanted)
{
    uint most = widestOf(levels, space), l = space.moves ? space.pose.width : min(voxelLevelOf(levels, p), most);
    while (l < most && cellOut(levels, space, l) < wanted)
        l++;
    return l;
}
float mixOf<L : IVoxelLevels>(VoxelLightFrame frame, L levels, Space space, uint level, float wanted)
{
    if (frame.band <= 0.0 || level >= widestOf(levels, space))
        return 0.0;
    return saturate((wanted / cellOut(levels, space, level) - (1.0 - frame.band)) / frame.band);
}

// The cell of one of the four columns about a place, where the place's plane crosses the column's
// middle, with its weight, so a slanted plane has one cell a column.
int3 columnOf(float3 p, float3 n, uint side, float cell, uint q, out float weight)
{
    float3 g = p / cell, o = g;
    int m = int(side >> 1), a = (m + 1) % 3, b = (m + 2) % 3;
    float2 low = floor(float2(g[a], g[b]) - 0.5), f = float2(g[a], g[b]) - 0.5 - low;
    o[a] = low.x + float(q & 1u) + 0.5;
    o[b] = low.y + float(q >> 1) + 0.5;
    o[m] = g[m] - (n[a] * (o[a] - g[a]) + n[b] * (o[b] - g[b])) / n[m];
    weight = ((q & 1u) != 0u ? f.x : 1.0 - f.x) * ((q >> 1) != 0u ? f.y : 1.0 - f.y);
    return int3(floor(o));
}

// The column a place stands in itself, of the four.
uint ownColumn(float3 p, uint side, float cell)
{
    float3 g = p / cell;
    int m = int(side >> 1), a = (m + 1) % 3, b = (m + 2) % 3;
    return (g[a] - floor(g[a]) < 0.5 ? 1u : 0u) | (g[b] - floor(g[b]) < 0.5 ? 2u : 0u);
}

// How much more or less light a bent way takes than the cell's own face, for which the light was
// gathered. A cell keeps the mean way of its light and not its spread, so half a sphere of even
// light about that way is taken, of which a way far from it still sees a part. What a bent way sees
// below the face is the surface itself, which gives back the part of its light its color says. The
// pixel's own face is left out, since a slope that is off would move the ratio far where the light
// comes in flat.
float leans(uint shown, float3 face, float3 bent)
{
    float3 w = voxelWayOf(shown);
    float gives = max(float(shown >> ShownGivesAt) - 1.0, 0.0) / GivesParts;
    return (1.0 + dot(w, bent)) / max(1.0 + dot(w, face), 0.2) + 0.5 * gives * (1.0 - dot(face, bent));
}

float3 pixelAt(VoxelLightFrame frame, int2 at, float depth)
{
    return frame.eye + (frame.corner + frame.right * (float(at.x) + 0.5) + frame.down * (float(at.y) + 0.5)) * depth;
}

// The face a pixel lies on by the slope of the depth, since the way a renderer gives is bent by the
// normal map. Of the two pixels beside it along each axis the one nearer in depth is taken. Where
// neither lies on its face the bent way stands in.
float3 faceOf<D : IVoxelPicture>(VoxelLightFrame frame, D picture, int2 at, float depth, float3 p, float3 bent)
{
    int2 size = int2(frame.size);
    float3 a = float3(0.0), b = float3(0.0);
    float bestA = 1e30, bestB = 1e30;
    for (int k = 0; k < 4; k++)
    {
        int2 q = at + (k < 2 ? int2(2 * k - 1, 0) : int2(0, 2 * k - 5));
        if (any(q < 0) || any(q >= size))
            continue;
        float e = picture.depthAt(uint2(q));
        if (e <= 0.0)
            continue;
        float off = abs(e - depth);
        float3 to = (pixelAt(frame, q, e) - p) * ((k & 1) != 0 ? 1.0 : -1.0);
        if (abs(dot(to, bent)) > 0.7 * length(to))
            continue;
        if (k < 2 && bestA > off)
        {
            bestA = off;
            a = to;
        }
        if (k >= 2 && bestB > off)
        {
            bestB = off;
            b = to;
        }
    }
    float3 n = cross(a, b);
    float l = dot(n, n);
    if (l <= 0.0)
        return bent;
    n *= (dot(n, frame.eye - p) > 0.0 ? 1.0 : -1.0) / sqrt(l);
    return dot(n, bent) >= 0.5 ? n : bent;
}

// Empties a group's table, the first of the four steps a group of 64 threads reads its pixels in,
// each a call by every thread with a barrier on the group's memory after it.
public void clearVoxelLooks<H : IVoxelWrites, N : IVoxelWrites>(H looks, N notes, uint thread)
{
    for (uint s = thread; s < LookSlots; s += 64u)
    {
        looks.store(LookHash + s, 0u);
        looks.store(LookAny + s, 0u);
        looks.store(LookOwn + s, 0u);
        notes.store(NoteHas + s, 0u);
    }
}

// The second step, a thread a pixel, puts the keys of the four cells about it into the group's
// table, eight where two levels mix.
public void noteVoxelPixel<L : IVoxelPlaces, D : IVoxelPicture, H : IVoxelClaims, N : IVoxelWrites>(VoxelLightFrame frame, L levels, D picture, H looks, N notes, uint thread, uint2 at)
{
    uint note = NotePixel + PixelUints * thread;
    notes.store(note + PixelWays, ~0u);
    notes.store(note + PixelSlots, ~0u);
    notes.store(note + PixelSlots + 1u, ~0u);
    if (at.x >= frame.size.x || at.y >= frame.size.y)
        return;
    float depth = picture.depthAt(at);
    if (depth <= 0.0)
        return;
    uint ways = picture.waysAt(at), copy = picture.copyAt(at);
    Space space = spaceOf(levels, copy != 0u, copy - 1u);
    if (gone(space))
        return;
    float3 p = pixelAt(frame, int2(at), depth);
    if (frame.slope)
        ways = ways & 0xFFFF0000u | voxelWayBits(faceOf(frame, picture, int2(at), depth, p, voxelWayOf(ways >> 16)));
    float3 n = voxelWayOf(ways & 0xFFFFu);
    notePlace(notes, note, p);
    notes.store(note + PixelWays, ways);
    notes.store(note + PixelCopy, copy);
    float wanted = wantedAt(frame, p);
    float3 inside = placeIn(space, p), up = wayIn(space, n);
    uint l = levelFor(levels, space, p, wanted), many = mixOf(frame, levels, space, l, wanted) > 0.0 ? 2u : 1u, side = sideOf(up);
    for (uint k = 0u; k < many; k++)
    {
        float wide = cellIn(levels, space, l + k);
        uint own = ownColumn(inside, side, wide), slots = 0u;
        for (uint q = 0u; q < 4u; q++)
        {
            float weight;
            uint2 key = keyIn(space, columnOf(inside, up, side, wide, q, weight), l + k, side, false);
            uint h = hashOf(key, 0u) | 1u, slot = NoSlot;
            for (uint t = 0u; t < 12u && slot == NoSlot; t++)
            {
                uint s = ((h >> 8) + t) & (LookSlots - 1u), was = looks.swap(LookHash + s, 0u, h);
                // A swap may give a 0 and write nothing, so the slot is read again after one.
                if (was == 0u && looks.load(LookHash + s) != h || was != 0u && was != h)
                    continue;
                slot = s;
                if (was == 0u)
                {
                    notes.store(NoteKey + 2u * s, key.x);
                    notes.store(NoteKey + 2u * s + 1u, key.y);
                }
                looks.most(LookAny + s, thread + 1u);
                if (q == own)
                    looks.most(LookOwn + s, thread + 1u);
            }
            slots |= slot << (8u * q);
        }
        notes.store(note + PixelSlots + k, slots);
    }
}

// Asks for the cell of a key a pixel stands in and for the wide one it leans on.
void askLook<L : IVoxelPlaces, C : IVoxelWrites, T : IVoxelReads, I : IVoxelClaims>(VoxelLightShape shape, VoxelLightFrame frame, L levels, C cells, T table, I lists, Space space, uint2 key, float3 p, uint face)
{
    float3 n = voxelWayOf(face);
    uint l = widthOfKey(key), slot;
    // Past the reach the wide cell alone is asked for, and a pixel there reads that one.
    float away = distance(p, frame.eye), cell = cellIn(levels, space, l);
    bool reached = asfloat(lists.load(ListReach)) >= away;
    float3 inside = placeIn(space, p), up = wayIn(space, n);
    uint wide = min(l + 2u, widestOf(levels, space));
    float across = cellIn(levels, space, wide), weight;
    int3 about = columnOf(inside, up, sideOf(up), across, ownColumn(inside, sideOf(up), across), weight);
    uint leaned = reached ? 0u : findCell(shape, cells, table, keyIn(space, about, wide, sideOf(up), false), 0u, slot);
    if (leaned != 0u)
    {
        // The pixel may read fine cells beside it and never this one. It is kept all the same,
        // since one let go would be asked for again, and its rays would wake every pass.
        uint life = CellUints * (leaned & GotNumber) + CellLife;
        if (cells.load(life) != clockOf(frame))
            cells.store(life, clockOf(frame));
        return;
    }
    lists.most(ListFarthest, asuint(away));
    // Several groups of pixels see the same cell, and the first of a frame asks for it.
    uint tag = hashOf(key, frame.number + 16u) | 1u;
    if (lists.put(seenAt(shape) + (hashOf(key, 9u) & (SeenSlots - 1u)), tag) == tag)
        return;
    uint a = lists.add(ListAsked, 2u);
    if (a + 2u > shape.asks)
        return;
    // The place asked from is the pixel's own, and the row its plane crosses the column's middle in
    // may be the next one. A place moved along the plane into that row could lie in a wall on the
    // face, since the face the depth gives leans at an edge, and rays would come out behind it.
    int m = int(sideOf(up) >> 1);
    uint to = asksAt(shape) + AskUints * a, bits = space.moves ? voxelWayBits(up) : face;
    asksFor(lists, to, space, wide, inside, bits, AskWide, about[m] - int(floor(inside[m] / across)));
    asksFor(lists, to + AskUints, space, l, inside, bits, reached ? AskFine : AskNone, placeOfKey(key)[m] - int(floor(inside[m] / cell)));
}

// One more than the cell whose lamps a view's cell shows, its own once it has asked them and those
// of its wide one before, or 0 where neither has.
bool hasLamps(VoxelLightFrame frame) { return frame.pixelLamps && frame.lamps != 0u; }
uint lampCell<C : IVoxelReads>(VoxelLightFrame frame, C cells, uint cell)
{
    if (!hasLamps(frame))
        return 0u;
    uint held = cells.load(CellUints * cell + CellWide), wide = held & WideCell;
    if ((held >> ViewWaitsAt & WaitsNew) == 0u)
        return cell + 1u;
    return wide != 0u && (cells.load(CellUints * (wide - 1u) + CellWide) >> ViewWaitsAt & WaitsNew) == 0u ? wide : 0u;
}

// What a cell's third and fourth lamp and its draws give a place about it, as the lamps stand in
// this frame. The draws stand for equal parts of what the lamps the cell does not name may give,
// each by the part of its most its lamp gives now and the part of that the place has.
float3 otherLamps<L : IVoxelPlaces, P : IVoxelLamps, C : IVoxelReads, G : IVoxelReads>(VoxelLightShape shape, L levels, P lamps, C cells, G light, uint cell, float3 p, float3 n)
{
    uint at = namesAt(shape, cell), held = light.load(at + 1u), draws = drawsOf(cells.load(CellUints * cell + CellWide));
    Named named = namedByView(light.load(at), held);
    float3 sum = float3(0.0);
    if (named.left <= CodeNone)
        return sum;
    for (uint k = 2u; k < ViewNames; k++)
    {
        VoxelLamp lamp = lamps.lampAt(nameOf(named.lamps, k));
        if (lamp.stands)
            sum += lamp.light * (lampAt(p, n, lamp.place) * float(held >> (4u * k) & 15u) / float(PartsOfPlaces));
    }
    float each = weightOf(named.left) / float(draws);
    uint drawn = light.load(drawnAt(shape, cell));
    Spot s = spotOf(levels, cells, cell);
    for (uint k = 0u; k < draws && each > 0.0; k++)
    {
        uint l = light.load(at + 2u + (k >> 2)) >> (8u * (k & 3u)) & 255u;
        VoxelLamp lamp = lamps.lampAt(l);
        float whole = lampMost(s, lamp.place);
        if ((drawn >> k & 1u) != 0u && !isNamed(named, l) && lamp.stands && lamp.most > 0.0 && whole > 0.0)
            sum += lamp.light * (each / ((drawn >> (DrawnScarce + k) & 1u) != 0u ? ScarceChance : 1.0) / lamp.most * min(lampAt(p, n, lamp.place) / whole, 2.0));
    }
    return sum;
}

// Loads the cell of a key the group reads, or asks for it and for the wide one it leans on.
void loadLook<L : IVoxelPlaces, P : IVoxelLamps, C : IVoxelWrites, G : IVoxelReads, T : IVoxelReads, I : IVoxelClaims, H : IVoxelReads, N : IVoxelWrites>(VoxelLightShape shape, VoxelLightFrame frame, L levels, P lamps, C cells, G light, T table, I lists, H looks, N notes, uint s)
{
    if (looks.load(LookHash + s) == 0u)
        return;
    uint2 key = uint2(notes.load(NoteKey + 2u * s), notes.load(NoteKey + 2u * s + 1u));
    uint own = looks.load(LookOwn + s), note = NotePixel + PixelUints * ((own != 0u ? own : looks.load(LookAny + s)) - 1u);
    uint face = notes.load(note + PixelWays) & 0xFFFFu, l = widthOfKey(key), slot;
    bool room = false;
    float3 p = notedPlace(notes, note), n = voxelWayOf(face);
    Space space = spaceOfKey(levels, key);
    for (uint j = 0u; j < KeyPoints; j++)
    {
        uint got = findCell(shape, cells, table, key, j, slot);
        if (got == 0u)
        {
            room = true;
            continue;
        }
        uint c = got & GotNumber;
        Spot spot = spotOf(levels, cells, c);
        if (!fits(p, n, spot.place, spot.way, spot.cell))
            continue;
        if (cells.load(CellUints * c + CellLife) != clockOf(frame))
            cells.store(CellUints * c + CellLife, clockOf(frame));
        uint from = shownCell(shape, cells, light, c), shown = shownWay(shape, light, from);
        uint has = (shown & ShownStands) != 0u ? HasLight : 0u, lit = lampCell(frame, cells, c);
        if (lit != 0u)
        {
            uint at = namesAt(shape, lit - 1u);
            has |= HasLamps | (light.load(at + 1u) & 0xFFFFu) << HasPartsAt;
            notes.store(NoteNames + s, light.load(at));
            notes.store(NoteLamps + s, voxelLightCode(otherLamps(shape, levels, lamps, cells, light, lit - 1u, spot.place, spot.way)));
        }
        if (has == 0u)
            return;
        notes.store(NoteHas + s, has);
        notePlace(notes, NotePlace + 3u * s, spot.place);
        notes.store(NoteWay + s, space.moves ? voxelWayBits(spot.way) : cells.load(CellUints * c + CellState) & 0xFFFFu);
        notes.store(NoteLight + s, light.load(shownAt(shape) + from));
        notes.store(NoteShown + s, shown);
        return;
    }
    if (own != 0u && room)
        askLook(shape, frame, levels, cells, table, lists, space, key, p, face);
}

// The third step, a thread two slots of the group's table, looks each key up once for the group.
public void loadVoxelLooks<L : IVoxelPlaces, P : IVoxelLamps, C : IVoxelWrites, G : IVoxelReads, T : IVoxelReads, I : IVoxelClaims, H : IVoxelReads, N : IVoxelWrites>(VoxelLightShape shape, VoxelLightFrame frame, L levels, P lamps, C cells, G light, T table, I lists, H looks, N notes, uint thread)
{
    for (uint s = thread; s < LookSlots; s += 64u)
        loadLook(shape, frame, levels, lamps, cells, light, table, lists, looks, notes, s);
}

// What the lamps give a pixel, their light with the weight of the cells it comes by, and of the
// first four lamps those cells name the part of the cells' places each reaches, summed over the
// cells that name it, with the weight of these and of all.
struct PixelLamps
{
    float4 sum;
    uint4 names;
    float4 parts;
    float4 by;
    float all;
};

// What a lamp gives a pixel by the way a normal map bends its face to.
float lampOn(float3 p, float3 n, float3 bent, float3 lamp) { return dot(n, lamp - p) > 0.0 ? lampAt(p, bent, lamp) : 0.0; }

// Adds what one cell knows of the lamps. The first two it names are worked out at the pixel, so a
// light close to its lamp is the pixel's own, and the others came with the cell. What a cell brings
// goes to nothing with its weight, so no step comes where two cells name different lamps.
void takeLamps<P : IVoxelLamps>(inout PixelLamps held, P lamps, uint names, uint parts, float3 others, float3 p, float3 n, float3 bent, float weight, float share)
{
    held.sum += float4(others, 1.0) * weight;
    held.all += weight * share;
    for (uint k = 0u; k < ViewNames; k++)
    {
        uint l = nameOf(names, k), at = 4u;
        float part = float(parts >> (4u * k) & 15u) / float(PartsOfPlaces);
        if (!isOther(names, k))
            continue;
        if (k < 2u && part > 0.0)
        {
            VoxelLamp lamp = lamps.lampAt(l);
            if (lamp.stands)
                held.sum += float4(lamp.light * (part * weight * lampOn(p, n, bent, lamp.place)), 0.0);
        }
        for (uint i = 0u; i < 4u && at == 4u; i++)
            at = held.names[i] == l || held.names[i] == NoLamp ? i : 4u;
        if (at == 4u)
            continue;
        held.names[at] = l;
        held.parts[at] += part * weight * share;
        held.by[at] += weight * share;
    }
}

// The light a pixel reads from one column, looked up by itself, with the column's weight. It is
// nothing where no cell of the column's key fits the pixel or the one that does waits for its
// light.
float4 columnAlone<L : IVoxelPlaces, P : IVoxelLamps, C : IVoxelWrites, G : IVoxelReads, T : IVoxelReads>(VoxelLightShape shape, VoxelLightFrame frame, L levels, P lamps, C cells, G light, T table, Space space, float3 p, float3 n, float3 bent, bool leaning, uint level, uint q, float share, inout float open, inout PixelLamps held)
{
    float3 inside = placeIn(space, p), up = wayIn(space, n);
    float weight;
    uint side = sideOf(up);
    uint2 key = keyIn(space, columnOf(inside, up, side, cellIn(levels, space, level), q, weight), level, side, false);
    for (uint j = 0u; j < KeyPoints; j++)
    {
        uint slot, got = findCell(shape, cells, table, key, j, slot);
        if (got == 0u)
            continue;
        uint c = got & GotNumber;
        Spot spot = spotOf(levels, cells, c);
        uint from = shownCell(shape, cells, light, c), shown = shownWay(shape, light, from), lit = lampCell(frame, cells, c);
        if (!fits(p, n, spot.place, spot.way, spot.cell) || (shown & ShownStands) == 0u && lit == 0u)
            continue;
        if (cells.load(CellUints * c + CellLife) != clockOf(frame))
            cells.store(CellUints * c + CellLife, clockOf(frame));
        if (lit != 0u)
        {
            uint at = namesAt(shape, lit - 1u);
            takeLamps(held, lamps, light.load(at), light.load(at + 1u), otherLamps(shape, levels, lamps, cells, light, lit - 1u, spot.place, spot.way), p, n, bent, weight, share);
        }
        if ((shown & ShownStands) == 0u)
            break;
        open += shareOf(shown) * weight;
        return float4(voxelLightOf(light.load(shownAt(shape) + from)) * (leaning ? leans(shown, spot.way, bent) : 1.0), 1.0) * weight;
    }
    return float4(0.0);
}

// The same from the four columns of a level about it.
float4 lightAlone<L : IVoxelPlaces, P : IVoxelLamps, C : IVoxelWrites, G : IVoxelReads, T : IVoxelReads>(VoxelLightShape shape, VoxelLightFrame frame, L levels, P lamps, C cells, G light, T table, Space space, float3 p, float3 n, float3 bent, bool leaning, uint level, float share, inout float open, inout PixelLamps held)
{
    float4 sum = float4(0.0);
    for (uint q = 0u; q < 4u; q++)
        sum += columnAlone(shape, frame, levels, lamps, cells, light, table, space, p, n, bent, leaning, level, q, share, open, held);
    return sum;
}

// Asks for the cell a pixel stands in where none of its key fits the pixel. Another pixel of the
// group may have answered for the key from another plane, or the group's table may have had no
// place left for it. A key that holds its four points is not asked for, since it takes no more.
void askAlone<L : IVoxelPlaces, C : IVoxelWrites, T : IVoxelReads, I : IVoxelClaims>(VoxelLightShape shape, VoxelLightFrame frame, L levels, C cells, T table, I lists, Space space, float3 p, uint face, uint level)
{
    float3 n = voxelWayOf(face), inside = placeIn(space, p), up = wayIn(space, n);
    float wide = cellIn(levels, space, level), weight;
    uint side = sideOf(up);
    uint2 key = keyIn(space, columnOf(inside, up, side, wide, ownColumn(inside, side, wide), weight), level, side, false);
    bool room = false;
    for (uint j = 0u; j < KeyPoints; j++)
    {
        uint slot, got = findCell(shape, cells, table, key, j, slot);
        if (got == 0u)
        {
            room = true;
            continue;
        }
        uint c = got & GotNumber;
        Spot spot = spotOf(levels, cells, c);
        if (!fits(p, n, spot.place, spot.way, spot.cell))
            continue;
        // It stands and waits for its light.
        if (cells.load(CellUints * c + CellLife) != clockOf(frame))
            cells.store(CellUints * c + CellLife, clockOf(frame));
        return;
    }
    if (room)
        askLook(shape, frame, levels, cells, table, lists, space, key, p, face);
}

// What a pixel reads, the light its surface takes as light over pi, to be multiplied by its color,
// the share of the sky open along the way the eye is mirrored in it, and whether any cell stood
// there to read. Where the frame says that the cells ask the lamps, the light these give it
// themselves in the same measure, and by index the two that give it the most with the part of each
// that is not hidden, for what a surface mirrors of them, VoxelLamps where there is none.
public struct VoxelPixelLight
{
    public float3 light;
    public float sky;
    public bool found;
    public float3 lamps;
    public uint2 brightest;
    public float2 parts;
};

// The two lamps that give a pixel the most of those its cells name. A lamp's part is the mean over
// the cells that name it, and where these have less than half of the weight it goes with their
// weight, so what a surface mirrors has no step either.
void brightestOf<P : IVoxelLamps>(inout VoxelPixelLight pixel, P lamps, PixelLamps held, float3 p, float3 n, float3 bent)
{
    float2 most = float2(0.0);
    for (uint k = 0u; k < 4u && held.names[k] != NoLamp; k++)
    {
        VoxelLamp lamp = lamps.lampAt(held.names[k]);
        float part = held.parts[k] / max(max(held.by[k], 0.5 * held.all), 1e-6);
        float gives = lamp.stands ? brightness(lamp.light) * lampOn(p, n, bent, lamp.place) * part : 0.0;
        if (gives > most.x)
        {
            most = float2(gives, most.x);
            pixel.brightest = uint2(held.names[k], pixel.brightest.x);
            pixel.parts = float2(part, pixel.parts.x);
        }
        else if (gives > most.y)
        {
            most.y = gives;
            pixel.brightest.y = held.names[k];
            pixel.parts.y = part;
        }
    }
}

// The last step, a thread a pixel, weighs the cells the group loaded by the pixel's nearness. A
// column that found no slot in the group's table is looked up by the pixel alone, and so are all
// four where none of the loaded cells fits. The pixel then asks for the cell it stands in, if there
// is none, and takes the light of cells four times as wide and then sixteen.
public VoxelPixelLight lightVoxelPixel<L : IVoxelPlaces, P : IVoxelLamps, C : IVoxelWrites, G : IVoxelReads, T : IVoxelReads, I : IVoxelClaims, N : IVoxelReads>(VoxelLightShape shape, VoxelLightFrame frame, L levels, P lamps, C cells, G light, T table, I lists, N notes, uint thread)
{
    VoxelPixelLight pixel;
    pixel.light = float3(0.0);
    pixel.sky = 0.0;
    pixel.found = false;
    pixel.lamps = float3(0.0);
    pixel.brightest = uint2(VoxelLamps);
    pixel.parts = float2(0.0);
    uint note = NotePixel + PixelUints * thread, ways = notes.load(note + PixelWays);
    if (ways == ~0u)
        return pixel;
    float3 p = notedPlace(notes, note), n = voxelWayOf(ways & 0xFFFFu), bent = voxelWayOf(ways >> 16);
    bool leaning = (ways & 0xFFFFu) != ways >> 16;
    float wanted = wantedAt(frame, p);
    uint copy = notes.load(note + PixelCopy);
    Space space = spaceOf(levels, copy != 0u, copy - 1u);
    float3 inside = placeIn(space, p), up = wayIn(space, n);
    uint l = levelFor(levels, space, p, wanted), side = sideOf(up);
    float part = mixOf(frame, levels, space, l, wanted);
    float4 near = float4(0.0), far = float4(0.0), nearLamps = float4(0.0), farLamps = float4(0.0);
    float2 open = float2(0.0);
    PixelLamps held;
    held.names = uint4(NoLamp);
    held.parts = float4(0.0);
    held.by = float4(0.0);
    held.all = 0.0;
    for (uint k = 0u; k < (part > 0.0 ? 2u : 1u); k++)
    {
        uint slots = notes.load(note + PixelSlots + k);
        float cell = cellOut(levels, space, l + k), wide = cellIn(levels, space, l + k), opened = 0.0, share = k == 0u ? 1.0 - part : part;
        float4 sum = float4(0.0);
        held.sum = float4(0.0);
        for (uint q = 0u; q < 4u; q++)
        {
            uint s = slots >> (8u * q) & 255u;
            if (s == NoSlot)
                sum += columnAlone(shape, frame, levels, lamps, cells, light, table, space, p, n, bent, leaning, l + k, q, share, opened, held);
            uint has = s == NoSlot ? 0u : notes.load(NoteHas + s);
            if (has == 0u)
                continue;
            float3 way = voxelWayOf(notes.load(NoteWay + s));
            if (!fits(p, n, notedPlace(notes, NotePlace + 3u * s), way, cell))
                continue;
            float weight;
            columnOf(inside, up, side, wide, q, weight);
            if ((has & HasLamps) != 0u)
                takeLamps(held, lamps, notes.load(NoteNames + s), has >> HasPartsAt, voxelLightOf(notes.load(NoteLamps + s)), p, n, bent, weight, share);
            if ((has & HasLight) == 0u)
                continue;
            uint shown = notes.load(NoteShown + s);
            opened += shareOf(shown) * weight;
            sum += float4(voxelLightOf(notes.load(NoteLight + s)) * (leaning ? leans(shown, way, bent) : 1.0), 1.0) * weight;
        }
        // One pixel answers for a key, and where two planes face one way within a cell it may stand
        // on the other one.
        if (k == 0u && (sum.w <= 1e-3 || hasLamps(frame) && held.sum.w <= 1e-3))
        {
            opened = 0.0;
            sum = lightAlone(shape, frame, levels, lamps, cells, light, table, space, p, n, bent, leaning, l, share, opened, held);
        }
        if (k == 0u && sum.w <= 1e-3 || (slots >> (8u * ownColumn(inside, side, wide)) & 255u) == NoSlot)
            askAlone(shape, frame, levels, cells, table, lists, space, p, ways & 0xFFFFu, l + k);
        if (k == 0u)
        {
            near = sum;
            nearLamps = held.sum;
            open.x = opened;
        }
        else
        {
            far = sum;
            farLamps = held.sum;
            open.y = opened;
        }
    }
    for (uint more = 2u; more <= 4u && (near.w <= 1e-3 || hasLamps(frame) && nearLamps.w <= 1e-3); more += 2u)
    {
        float opened = 0.0;
        held.sum = float4(0.0);
        float4 wider = lightAlone(shape, frame, levels, lamps, cells, light, table, space, p, n, bent, leaning, min(l + more, widestOf(levels, space)), 1.0 - part, opened, held);
        if (near.w <= 1e-3)
        {
            near = wider;
            open.x = opened;
        }
        if (nearLamps.w <= 1e-3)
            nearLamps = held.sum;
    }
    bool nearFound = near.w > 1e-3, farFound = far.w > 1e-3;
    if (nearFound)
    {
        pixel.light = near.xyz / near.w;
        pixel.sky = open.x / near.w;
    }
    if (farFound)
    {
        pixel.light = nearFound ? lerp(pixel.light, far.xyz / far.w, part) : far.xyz / far.w;
        pixel.sky = nearFound ? lerp(pixel.sky, open.y / far.w, part) : open.y / far.w;
    }
    // The way mirrored by a bent way may run below the face, where the surface itself closes it.
    if (leaning)
        pixel.sky *= saturate(1.0 + 4.0 * dot(reflect(normalize(p - frame.eye), bent), n));
    pixel.sky = saturate(pixel.sky);
    pixel.found = nearFound || farFound;
    if (!hasLamps(frame))
        return pixel;
    float3 nearer = nearLamps.xyz / max(nearLamps.w, 1e-6), farther = farLamps.xyz / max(farLamps.w, 1e-6);
    pixel.lamps = farLamps.w <= 1e-3 ? nearer : nearLamps.w <= 1e-3 ? farther : lerp(nearer, farther, part);
    brightestOf(pixel, lamps, held, p, n, bent);
    return pixel;
}
