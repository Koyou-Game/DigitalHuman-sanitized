// Single function for Shader Graph Custom Function (File mode).
// If ports still don't appear, use Type: String and paste from WatercolorFlow_String.txt

float2 Hash21(float2 p)
{
    p = frac(p * float2(123.34, 456.21));
    p += dot(p, p.yx + 19.19);
    return frac(p);
}

float WatercolorNoise(float2 uv)
{
    float2 i = floor(uv);
    float2 f = frac(uv);
    f = f * f * (3.0 - 2.0 * f);
    float a = dot(Hash21(i), 1.0);
    float b = dot(Hash21(i + float2(1, 0)), 1.0);
    float c = dot(Hash21(i + float2(0, 1)), 1.0);
    float d = dot(Hash21(i + float2(1, 1)), 1.0);
    return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
}

void WatercolorFlow_float(
    float2 UV,
    float Time,
    float3 ColorA,
    float3 ColorB,
    float Blend,
    float FlowSpeed,
    float BleedSoftness,
    out float3 OutColor
)
{
    float2 flow = float2(0.3, 0.7) * FlowSpeed * Time;
    float2 uvFlow = UV + flow;
    uvFlow.x += sin(Time + UV.y * 3.0) * 0.02;
    uvFlow.y += cos(Time * 0.7 + UV.x * 2.0) * 0.02;

    float grad = Blend * 0.7 + (uvFlow.x + uvFlow.y) * 0.15;
    float n = WatercolorNoise(uvFlow * 8.0);
    grad += (n - 0.5) * BleedSoftness;
    grad = saturate(grad);

    float t = smoothstep(0.0, 1.0, grad);
    OutColor = lerp(ColorA, ColorB, t);
}
