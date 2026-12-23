// The second plane a cell keeps where two double-sided faces of different ways pass as near it, as
// where two walls cross, over the cascade field_code_cpu.slang built from the same triangles, a
// thread a cell. A cell that keeps one sheet's plane takes beside it that of the nearest sheet of
// another way within three quarters of a cell of its middle, its nearest point within the sheet and
// not on its rim, the rule an engine's build of the field keeps it by.
import rc_field_code;

// The triangles as field_code_cpu.slang takes them and the codes it gave.
RWStructuredBuffer<float> triangles;
RWStructuredBuffer<float> codes;

// Each cell's second plane, three floats, or none.
RWStructuredBuffer<float> seconds;

static const int Size = 32;
static const float Cell = 0.25;

[shader("compute")]
[numthreads(4, 4, 4)]
void test(uint3 id : SV_DispatchThreadID)
{
    uint index = (id.z * Size + id.y) * Size + id.x;
    float3 p = float3(-Size * Cell * 0.5) + (float3(id) + 0.5) * Cell;
    uint kept = uint(codes[index * 2]) | (uint(codes[index * 2 + 1]) << 16u);
    uint second = EmptyCode;
    int count = int(triangles[0]);
    for (int t = 0; t < count && (kept & (Rim | DoubleSided)) == DoubleSided; t++)
    {
        int at = 1 + t * 11;
        float3 a = float3(triangles[at], triangles[at + 1], triangles[at + 2]);
        float3 b = float3(triangles[at + 3], triangles[at + 4], triangles[at + 5]);
        float3 c = float3(triangles[at + 6], triangles[at + 7], triangles[at + 8]);
        if (triangles[at + 10] < 0.5 || !holdsSurface(a, b, c))
            continue;
        float d;
        uint back;
        uint code = cellCode(p, a, b, c, bool3(false), true, uint(triangles[at + 9]), Cell, d, back);
        if (d < Cell * 0.75 && (code & Rim) == 0u && ((kept >> WayShift) & 255u) != ((code >> WayShift) & 255u))
            second = min(second, code);
    }
    float3 sheet = second == EmptyCode ? float3(0.0) : sheetOf(second);
    seconds[index * 3] = sheet.x;
    seconds[index * 3 + 1] = sheet.y;
    seconds[index * 3 + 2] = sheet.z;
}
