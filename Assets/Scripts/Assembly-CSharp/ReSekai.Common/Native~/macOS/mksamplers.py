# mksamplers.py : writes samplers.tsv for glsl2hlsl.py from the game's Android app.
#
#   python3 mksamplers.py <assets/bin/Data of the APK> <samplers.tsv>        (needs UnityPy)
#
# The project's shaders are the app's OpenGL ES programs, and OpenGL ES knows no sampler states written in a shader
# (SamplerState sampler_LinearClamp): there the texture's own state is used, and the GLSL says nothing. The same Shader
# objects also hold the Vulkan programs, which do say it. This reads them: the parameter block gives the names of the
# textures and the states of the samplers, the SPIR-V (packed as SMOL-V) which texture is read through which sampler.
# Everything is taken from the data; no line of the table is written by hand. Run it again when the game's shaders change.
#
# One line per texture that a program reads through a sampler of the shader's own:
#   shader <tab> subshader <tab> pass <tab> V or F <tab> texture <tab> sampler
# with one line per shader in front, `shader <tab> passes <tab> 4` (one number per subshader), so that glsl2hlsl.py notices a
# table that was made for another version of the shader;
# and, for _BlitTexture, also "own" (glsl2hlsl.py has a rule for it that is meant for shaders the table does not know).
# A texture that is read in two ways gets "KEYWORD+KEYWORD=sampler,sampler;..." : its reads in program order per variant.
import sys, os, re, struct, collections
import UnityPy
from UnityPy.helpers import CompressionHelper
UNITY = '2022.3.62f2'
UnityPy.config.FALLBACK_UNITY_VERSION = UNITY
VULKAN, VULKAN_PROGRAM = 18, 25          # shader compiler platform, program type
VERSION = "2022.3.62f2"
VERSION = 202012090                      # of the program blobs

def trees(d):
    """name -> typetree of every Shader in an assets/bin/Data folder (.splitN files joined)."""
    g = collections.defaultdict(list)
    for f in os.listdir(d):
        m = re.match(r"(.*)\.split(\d+)$", f)
        if m: g[m.group(1)].append((int(m.group(2)), f))
        elif not f.endswith((".resS", ".resource", ".json", ".config", ".info")): g[f].append((0, f))
    for n, parts in sorted(g.items()):
        if not os.path.isfile(os.path.join(d, parts[0][1])): continue
        try: env = UnityPy.load(b"".join(open(os.path.join(d, p), "rb").read() for _, p in sorted(parts)))
        except Exception: continue
        for o in env.objects:
            if o.type.name == "Shader":
                t = o.read_typetree(); yield t["m_ParsedForm"]["m_Name"], t
class Blob:
    def __init__(self, t, platform):
        pi = t["platforms"].index(platform)
        off, cl, dl = t["offsets"][pi], t["compressedLengths"][pi], t["decompressedLengths"][pi]
        if not isinstance(off, (list, tuple)): off, cl, dl = [off], [cl], [dl]
        b = bytes(t["compressedBlob"])
        self.S = [bytes(CompressionHelper.decompress_lz4(b[o:o + c], u)) for o, c, u in zip(off, cl, dl)]
        n = struct.unpack_from("<i", self.S[0], 0)[0]
        self.E = [struct.unpack_from("<iii", self.S[0], 4 + 12 * i) for i in range(n)]
    def entry(self, i): o, l, s = self.E[i]; return self.S[s][o:o + l]
def params(b):
    p = 0
    def i4():
        nonlocal p; v = struct.unpack_from("<i", b, p)[0]; p += 4; return v
    def st():
        nonlocal p; n = i4(); s = b[p:p + n].decode(); p += (n + 3) & ~3; return s
    if i4() != VERSION: raise ValueError("version")
    def members():
        for _ in range(i4()): st(); [i4() for _ in range(6)]
    for _ in range(i4()):
        st(); i4(); members()
        for _ in range(i4()): st(); i4(); i4(); i4(); members()
    tex, smp = [], []
    for _ in range(i4()):
        n = st(); k = i4()
        if k == 0: tex.append((n, i4(), i4(), i4()))
        elif k == 4: smp.append((i4(), i4()))
        elif k in (1, 2, 3): i4(); i4()
        else: raise ValueError("kind %d" % k)
    if p != len(b): raise ValueError("rest %d of %d" % (len(b) - p, len(b)))
    return tex, smp

def state(v):
    """Unity's packed inline sampler state -> the name that means the same in HLSL"""
    f = {0: 'Point', 1: 'Linear', 2: 'Trilinear'}[v & 3]; w = {(v >> s) & 3 for s in (2, 4, 6)}
    if len(w) != 1 or v >> 8: raise ValueError('sampler state %#x' % v)
    return 'sampler_%s%s' % (f, {0: 'Repeat', 1: 'Clamp', 2: 'Mirror', 3: 'MirrorOnce'}[w.pop()])

# ---- SMOL-V (github.com/aras-p/smol-v), decoding only -----------------------------------------------------------------
SWAP = [(71, 0), (61, 1), (62, 2), (65, 3), (79, 4), (72, 7), (248, 8), (59, 9), (133, 10), (129, 11), (32, 14), (127, 15)]
REMAP = {}
for a, b in SWAP: REMAP[a] = b; REMAP[b] = a
COMPACT = 13
# (operands stored relative to the result id, the rest as varints instead of raw words); everything else is (0, raw)
T = {}
def _t(ops, d, v):
    for o in ops: T[o] = (d, v)
_t([3, 8, 12, 14, 15, 16, 17] + list(range(19, 40)) + [41, 42, 45, 54, 59, 65, 71, 72, 246, 247], 0, 1)
_t([13, 78, 79, 82, 87, 88, 91, 92, 95, 98], 2, 1); _t([61, 77, 81, 249], 1, 1); _t([62], 2, 1)
_t([89, 90, 93, 94, 96, 97, 99, 250], 3, 1); _t([44, 51, 80, 57], 9, 0)
_t([83, 84, 100, 101, 102, 103, 104, 105, 106, 107] + list(range(109, 125)) + [126, 127] + list(range(154, 160)) + [168, 200, 204, 205] + list(range(207, 210)), 1, 0)
_t(list(range(128, 154)) + list(range(160, 168)) + list(range(170, 192)) + list(range(194, 200)), 2, 0)
_t([169, 202, 203], 3, 0); _t([201], 4, 0)
NO_RESULT = {0, 2, 3, 4, 5, 6, 8, 10, 14, 15, 16, 17, 39, 56, 62, 63, 64, 71, 72, 74, 75, 76, 99, 218, 219, 220, 221, 224, 225, 228, 246, 247, 249, 250, 251, 252, 253, 254, 255, 256, 257, 317, 330, 331}
NO_TYPE = {7, 11, 73, 248} | set(range(19, 39))
# words after a member decoration of this kind; for every other kind the stream says how many
DECO_EXTRA = dict([(k, 0) for k in (0, 2, 3, 4, 5)] + [(k, 1) for k in range(29, 38)])
def decode(b, p):
    """b[p:] starts with the magic; returns (list of instructions [op, words...], end)."""
    assert b[p:p + 4] == b'LOMS'
    ver, gen, bound, schema, size = struct.unpack_from('<5I', b, p + 4); p += 24
    smol = ver >> 24
    def vi():
        nonlocal p; v = sh = 0
        while True:
            c = b[p]; p += 1; v |= (c & 127) << sh; sh += 7
            if c < 128: return v
    zz = lambda v: -((v + 1) >> 1) if v & 1 else v >> 1
    out = []; total = 20; prev = prevd = 0
    while total < size:
        v = vi(); ln = ((v >> 20) << 4) | ((v >> 4) & 15); op = ((v >> 4) & 0xFFF0) | (v & 15); op = REMAP.get(op, op); ln += 1
        sw = op == COMPACT
        if op in (79, COMPACT): ln += 4
        if op == 71: ln += 2
        if op in (61, 65): ln += 3
        if sw: op = 79
        I = [op]; k = 1
        if op not in NO_RESULT and op not in NO_TYPE: I.append(vi()); k += 1
        if op not in NO_RESULT: prev = (prev + zz(vi())) & 0xffffffff; I.append(prev); k += 1
        if op in (71, 72): prevd = prevd + zz(vi()); I.append(prevd); k += 1
        if op == 72:
            n = b[p]; p += 1; mi = mo = 0
            for m in range(n):
                mi += vi(); d = vi(); ex = DECO_EXTRA.get(d, -1); L = vi() + 4 if ex == -1 else 4 + ex; w = []
                if d == 35: mo += vi(); w = [mo]
                else: w = [vi() for _ in range(L - 4)]
                out.append([72, prevd, mi, d] + w); total += 4 * L
            continue
        dl, var = T.get(op, (0, 0))
        for _ in range(dl):
            if k < ln: I.append(prev - zz(vi())); k += 1
        if sw and ln <= 9: p_extra = b[p]; p += 1; k = ln
        elif not var:
            while k < ln: I.append(struct.unpack_from('<I', b, p)[0]); p += 4; k += 1
        else:
            while k < ln: I.append(vi()); k += 1
        out.append(I); total += 4 * ln
    if total != size: raise ValueError('size %d of %d' % (total, size))
    return out, p, size

# ---- which texture through which sampler ------------------------------------------------------------------------------
def reads(I):
    """(texture, sampler) of every sampling instruction in order, as (set, binding); sampler None = the texture's own"""
    deco = collections.defaultdict(dict); ty = {}; var = {}; load = {}; acc = {}; pair = {}; out = []
    for x in I:
        o = x[0]
        if o == 71 and len(x) >= 3: deco[x[1]][x[2]] = x[3] if len(x) > 3 else 1
        elif 19 <= o <= 33: ty[x[1]] = x
        elif o == 59: var[x[2]] = x[1]
        elif o == 61: load[x[2]] = x[3]
        elif o == 65: acc[x[2]] = x[3]
        elif o == 86: pair[x[2]] = (x[3], x[4])
    def place(l, want):
        v = load.get(l); v = acc.get(v, v); t = ty.get(var.get(v), (0,) * 4)
        if t[0] != 32 or ty.get(t[3], (0,))[0] != want: raise ValueError('id %s is not of type %d' % (l, want))
        return deco[v][34], deco[v][33]
    for x in I:
        if 87 <= x[0] <= 94 or x[0] in (96, 97):
            if x[3] in pair: out.append((place(pair[x[3]][0], 25), place(pair[x[3]][1], 26)))
            else: out.append((place(x[3], 27), None))
    return out

def modules(b):
    """(stage, instructions) of a Vulkan program entry. In front of the first module lie (offset, size) pairs, vertex first and
    fragment second; the size proves that every instruction was read as it was written."""
    first = b.find(b'LOMS')
    if first < 0: return
    head = first - 172; pairs = [struct.unpack_from('<2i', b, head + 8 * k) for k in range(2)]; base = first - min(o for o, n in pairs if n)
    for stage, (o, n) in zip('VF', pairs):
        if not n: continue
        I, e, _ = decode(b, base + o)
        if e != base + o + n: raise ValueError('module of %d bytes read as %d' % (n, e - base - o))
        if {0: 'V', 4: 'F'}.get(next(x[1] for x in I if x[0] == 15)) != stage: raise ValueError('stage')
        yield stage, I

def table(name, t):
    """(subshader, pass, stage, texture) -> {keywords: [states in program order]}"""
    R = {}; B = Blob(t, VULKAN); kn = t['m_ParsedForm'].get('m_KeywordNames') or []; at = lambda i: (i >> 16 & 0xff, i & 0xffff)
    for si, ss in enumerate(t['m_ParsedForm']['m_SubShaders']):
        for pi, ps in enumerate(ss['m_Passes']):
            q = ps['progVertex']
            for tier, subs in enumerate(q.get('m_PlayerSubPrograms') or []):
                for k, sp in enumerate(subs):
                    if sp['m_GpuProgramType'] != VULKAN_PROGRAM: continue
                    tex, smp = params(B.entry(q['m_ParameterBlobIndices'][tier][k]))
                    names = {at(i): (n, s) for n, i, s, _ in tex}; states = {at(i): state(v) for i, v in smp}
                    kws = tuple(sorted(kn[z] for z in sp['m_KeywordIndices']))
                    for stage, I in modules(B.entry(sp['m_BlobIndex'])):
                        for tb, sb in reads(I):
                            if tb not in names: continue            # the parameter block does not name it: nothing to say
                            n, own = names[tb]
                            if sb is not None and sb not in states and (own == -1 or own & 0xffff != sb[1]): raise ValueError('%s: %s is read through the sampler of another texture' % (name, n))
                            R.setdefault((si, pi, stage, n), {}).setdefault(kws, []).append(states[sb] if sb in states else 'own')
    return R

if __name__ == '__main__':
    data, out = sys.argv[1:3]; S = {}; count = shaders = 0
    for name, t in sorted(trees(data), key=lambda x: x[0]):
        if VULKAN not in t['platforms']: continue
        shaders += 1; rows = table(name, t); count += sum(len(x) for v in rows.values() for x in v.values())
        passes = ','.join(str(len(ss['m_Passes'])) for ss in t['m_ParsedForm']['m_SubShaders'])
        S.setdefault(name, []).append((passes, rows))
    L = []
    for name, objects in S.items():
        inline = any(x != 'own' for _, rows in objects for v in rows.values() for z in v.values() for x in z)
        blit = any(k[3] == '_BlitTexture' for _, rows in objects for k in rows)
        if not inline and not blit: continue
        if any(o != objects[0] for o in objects[1:]): raise SystemExit('two shaders named %s read their textures differently: the table cannot tell them apart' % name)
        passes, rows = objects[0]; L.append('\t'.join((name, 'passes', passes)))
        for (si, pi, stage, tex), v in sorted(rows.items()):
            vals = set().union(*v.values())
            if vals == {'own'} and tex != '_BlitTexture': continue
            st = vals.pop() if len(vals) == 1 else ';'.join('+'.join(k) + '=' + ','.join(s) for k, s in sorted(v.items()))
            L.append('\t'.join((name, str(si), str(pi), stage, tex, st)))
    with open(out, 'w', encoding='utf-8') as f:
        f.write('# Sampler states written in the game\'s shaders, for glsl2hlsl.py. Made by mksamplers.py from the Android app; do not edit.\n')
        f.write('\n'.join(L) + '\n')
    print('%d shaders, %d reads, %d lines for %d shaders' % (shaders, count, len(L), len({l.split('\t')[0] for l in L})))
