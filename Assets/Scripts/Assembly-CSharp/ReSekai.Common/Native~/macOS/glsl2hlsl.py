# glsl2hlsl.py: turns the GLSLPROGRAM blocks of ShaderLab files (GLSL as Unity's HLSLcc writes it for GLES3, variants merged
# with #if defined(KEYWORD)) into HLSLPROGRAM blocks that Unity compiles for any graphics API. Everything outside
# GLSLPROGRAM ... ENDGLSL stays byte-identical. Nothing is per shader: unknown constructs stop with an error. Files whose
# programs need an OpenGL ES only extension (GLES_ONLY below) are left as they are.
#
#   python3 glsl2hlsl.py <in.shader> <out.shader>        one file
#   python3 glsl2hlsl.py --check <files...>             convert in memory, report failures
#   python3 glsl2hlsl.py --inplace <list file>          convert every file named in the list in place (all or none:
#                                                       nothing is written unless every file converts); exit 1 on failure
# ReSekaiMacBuild runs --inplace on the project's GLSL-only shaders before a macOS build and puts the originals back after.
import os, re, sys

TYPEMAP = {}
for n in '234':
    TYPEMAP['vec' + n] = 'float' + n; TYPEMAP['ivec' + n] = 'int' + n; TYPEMAP['uvec' + n] = 'uint' + n; TYPEMAP['bvec' + n] = 'bool' + n
SCALARS = {'float': 'float', 'int': 'int', 'uint': 'uint', 'bool': 'bool'}
CTORS = dict(TYPEMAP, **SCALARS)
# GLSL's mediump is the game's `half`: it stays half (HLSL min16float; Metal half). The names with m are made by Precision below.
CTORS.update({'mvec' + n: 'min16float' + n for n in '234'}); CTORS['mfloat'] = 'min16float'
QUAL = r'(?:(highp|mediump|lowp)\s+)?'
def hlsl_type(t, qual=None):
    h = TYPEMAP.get(t, SCALARS.get(t))
    return 'min16' + h if h and qual in ('mediump', 'lowp') and h.startswith('float') else h
SAMPLERS = {'sampler2D': ('Texture2D', 'SamplerState'), 'sampler3D': ('Texture3D', 'SamplerState'),
            'samplerCube': ('TextureCube', 'SamplerState'), 'sampler2DArray': ('Texture2DArray', 'SamplerState'),
            'sampler2DShadow': ('Texture2D', 'SamplerComparisonState'), 'samplerCubeShadow': ('TextureCube', 'SamplerComparisonState'),
            'sampler2DArrayShadow': ('Texture2DArray', 'SamplerComparisonState'), 'sampler2DMS': ('Texture2DMS<float4>', None)}
RENAME = {'fract': 'frac', 'inversesqrt': 'rsqrt', 'roundEven': 'round', 'dFdx': 'ddx', 'dFdy': 'ddy', 'mix': 'lerp',
          'floatBitsToUint': 'asuint', 'floatBitsToInt': 'asint', 'uintBitsToFloat': 'asfloat', 'intBitsToFloat': 'asfloat',
          'mod': 'rs_mod'}
VERT_IN = {'POSITION': 'POSITION', 'NORMAL': 'NORMAL', 'TANGENT': 'TANGENT', 'COLOR': 'COLOR', 'BLENDWEIGHTS': 'BLENDWEIGHTS',
           'BLENDINDICES': 'BLENDINDICES'}
# The source of a full-screen pass (URP's Blitter name). The GLSL keeps no sampler state; URP's own shaders read this
# texture through an inline linear clamp sampler, and passes that read outside 0..1 or between texels (blur taps,
# aberration) depend on it: with the texture's own state (point, repeat) they wrap at the borders and fringe at edges.
CLAMPED = {'_BlitTexture'}
# Unity's matrices that lead to clip space. The GLSL was compiled for OpenGL's clip depth, -w (near) .. w (far); on Metal the
# matrices give w .. 0. The position is right either way, but shaders also derive other things from clip z (fog distance,
# the blur radius the characters write for depth of field) with OpenGL's formulas: see Stage.entry.
CLIP_MATRICES = {'unity_MatrixVP', 'glstate_matrix_projection', 'glstate_matrix_mvp'}
STATIC_MACROS = {'HLSLCC_ENABLE_UNIFORM_BUFFERS': True, 'UNITY_SUPPORTS_UNIFORM_LOCATION': True, 'GL_EXT_shader_texture_lod': False}
PRELUDE = r'''#define rs_mod(x, y) ((x) - (y) * floor((x) / (y)))
#define lessThan(a, b) ((a) < (b))
#define lessThanEqual(a, b) ((a) <= (b))
#define greaterThan(a, b) ((a) > (b))
#define greaterThanEqual(a, b) ((a) >= (b))
#define equal(a, b) ((a) == (b))
#define notEqual(a, b) ((a) != (b))
#ifndef UNITY_RUNTIME_INSTANCING_ARRAY_SIZE
#define UNITY_RUNTIME_INSTANCING_ARRAY_SIZE 250
#endif
float4 rs_pad(float v) { return float4(v, 0, 0, 0); } float4 rs_pad(float2 v) { return float4(v, 0, 0); } float4 rs_pad(float3 v) { return float4(v, 0); } float4 rs_pad(float4 v) { return v; }
int4 rs_pad(int v) { return int4(v, 0, 0, 0); } int4 rs_pad(int2 v) { return int4(v, 0, 0); } int4 rs_pad(int3 v) { return int4(v, 0); } int4 rs_pad(int4 v) { return v; }
uint4 rs_pad(uint v) { return uint4(v, 0, 0, 0); } uint4 rs_pad(uint2 v) { return uint4(v, 0, 0); } uint4 rs_pad(uint3 v) { return uint4(v, 0); } uint4 rs_pad(uint4 v) { return v; }
float4 rs_tex(Texture2D t, SamplerState s, float2 c) { return t.Sample(s, c); }
float4 rs_tex(Texture3D t, SamplerState s, float3 c) { return t.Sample(s, c); }
float4 rs_tex(TextureCube t, SamplerState s, float3 c) { return t.Sample(s, c); }
float4 rs_tex(Texture2DArray t, SamplerState s, float3 c) { return t.Sample(s, c); }
float rs_tex(Texture2D t, SamplerComparisonState s, float3 c) { return t.SampleCmpLevelZero(s, c.xy, c.z); }
float rs_tex(TextureCube t, SamplerComparisonState s, float4 c) { return t.SampleCmpLevelZero(s, c.xyz, c.w); }
float rs_tex(Texture2DArray t, SamplerComparisonState s, float4 c) { return t.SampleCmpLevelZero(s, c.xyz, c.w); }
float4 rs_texb(Texture2D t, SamplerState s, float2 c, float b) { return t.SampleBias(s, c, b); }
float4 rs_texb(Texture3D t, SamplerState s, float3 c, float b) { return t.SampleBias(s, c, b); }
float4 rs_texb(TextureCube t, SamplerState s, float3 c, float b) { return t.SampleBias(s, c, b); }
float4 rs_texb(Texture2DArray t, SamplerState s, float3 c, float b) { return t.SampleBias(s, c, b); }
float4 rs_texl(Texture2D t, SamplerState s, float2 c, float l) { return t.SampleLevel(s, c, l); }
float4 rs_texl(Texture3D t, SamplerState s, float3 c, float l) { return t.SampleLevel(s, c, l); }
float4 rs_texl(TextureCube t, SamplerState s, float3 c, float l) { return t.SampleLevel(s, c, l); }
float4 rs_texl(Texture2DArray t, SamplerState s, float3 c, float l) { return t.SampleLevel(s, c, l); }
float rs_texl(Texture2D t, SamplerComparisonState s, float3 c, float l) { return t.SampleCmpLevelZero(s, c.xy, c.z); }
float4 rs_fetch(Texture2D t, int2 c, int l) { return t.Load(int3(c, l)); }
float4 rs_fetch(Texture3D t, int3 c, int l) { return t.Load(int4(c, l)); }
float4 rs_fetch(Texture2DArray t, int3 c, int l) { return t.Load(int4(c, l)); }
float4 rs_fetch(Texture2DMS<float4> t, int2 c, int i) { return t.Load(c, i); }
float4 rs_gather0(Texture2D t, SamplerState s, float2 c) { return t.GatherRed(s, c); }
float4 rs_gather1(Texture2D t, SamplerState s, float2 c) { return t.GatherGreen(s, c); }
float4 rs_gather2(Texture2D t, SamplerState s, float2 c) { return t.GatherBlue(s, c); }
float4 rs_gather3(Texture2D t, SamplerState s, float2 c) { return t.GatherAlpha(s, c); }
uint packHalf2x16(float2 v) { return f32tof16(v.x) | (f32tof16(v.y) << 16); }
float2 unpackHalf2x16(uint u) { return float2(f16tof32(u & 0xffffu), f16tof32(u >> 16)); }
int bitfieldInsert(int b, int i, int o, int n) { uint m = n >= 32 ? 0xffffffffu : (((1u << n) - 1u) << o); return int((uint(b) & ~m) | ((uint(i) << o) & m)); }
uint bitfieldInsert(uint b, uint i, int o, int n) { uint m = n >= 32 ? 0xffffffffu : (((1u << n) - 1u) << o); return (b & ~m) | ((i << o) & m); }
uint bitfieldExtract(uint v, int o, int n) { return n >= 32 ? (v >> o) : ((v >> o) & ((1u << n) - 1u)); }
int bitfieldExtract(int v, int o, int n) { return n >= 32 ? (v >> o) : ((v << (32 - o - n)) >> (32 - n)); }
'''

# The same reads for a mediump sampler, a texture of min16float4: only so is the value half from the read on. (Texture2D and a
# cast is not enough: the compiler keeps the float value and compares it with half ones later.)
PRELUDE += '\n'.join(re.sub(r'^float4 (rs_\w+)\((Texture(?:2D|3D|Cube|2DArray)) t', r'min16float4 \1(\2<min16float4> t', l)
                     for l in PRELUDE.split('\n') if re.match(r'float4 rs_\w+\(Texture(2D|3D|Cube|2DArray) t', l)) + '\n'
PRELUDE += ' '.join('min16float4 rs_pad(min16float%s v) { return min16float4(%s); }' % (n, 'v' + ', 0' * (4 - (int(n) if n else 1))) for n in ('', '2', '3', '4')) + '\n'

PRELUDE += ' '.join('float%s rs_f(min16float%s v) { return v; }' % (n, n) for n in ('', '2', '3', '4')) + '\n'

class Fail(Exception): pass

# Functions with the same name and meaning in GLSL and HLSL, or defined in the prelude above. Any other name has to be a
# constructor, one of RENAME, a texture function or a function of the shader itself.
SAME = set('''abs acos all any asin atan ceil clamp cos cosh cross degrees distance dot exp exp2 floor isinf isnan length log log2
max min normalize pow radians reflect refract sign sin sinh smoothstep sqrt step tan tanh trunc
lessThan lessThanEqual greaterThan greaterThanEqual equal notEqual packHalf2x16 unpackHalf2x16 bitfieldInsert bitfieldExtract
rs_f if for while switch return'''.split())

# ---- precision ---------------------------------------------------------------------------------------------------------
# HLSLcc writes one GPU instruction per statement, and the game's shaders run it in one precision: the highest of what it
# reads and what it writes. HLSL decides operator by operator instead, and float3(...) turns a half expression into a float
# one. So every line is read here, and
# - in a mediump statement the literals and constructors are marked: vec3(...) -> mvec3(...), 0.5 -> mfloat(0.5) (min16float
#   later, with the other types);
# - in a highp statement every mediump value is widened before it is used: rs_f(u_xlat16_1.xyz).
# Texture reads have the precision of their sampler, dot() and comparisons that of their operands, whatever the target.
TOKEN = re.compile(r'\s*(?:((?:\d+\.\d*|\.\d+)(?:[eE][-+]?\d+)?|\d+[eE][-+]?\d+)|(0[xX][0-9a-fA-F]+u?|\d+u?)|([A-Za-z_]\w*)|(<<=|>>=|\+\+|--|<<|>>|<=|>=|==|!=|&&|\|\||\^\^|[-+*/%&|^]=|[-+*/%<>=!~&|^?:,.()\[\]{};]))')
BINARY = [('||',), ('^^',), ('&&',), ('|',), ('^',), ('&',), ('==', '!='), ('<', '>', '<=', '>='), ('<<', '>>'), ('+', '-'), ('*', '/', '%')]
BOOL_OPS = {'||', '^^', '&&', '==', '!=', '<', '>', '<=', '>='}
TO_HIGH = {'intBitsToFloat', 'uintBitsToFloat', 'unpackHalf2x16'}
FLOATS = {'float', 'vec2', 'vec3', 'vec4'}

class Node:
    __slots__ = ('kind', 'prec', 'kids', 'tok')
    def __init__(self, kind, prec=None, kids=(), tok=None): self.kind, self.prec, self.kids, self.tok = kind, prec, kids, tok

def higher(ps):
    ps = [p for p in ps if p]
    return ('h' if 'h' in ps else 'm') if ps else None

class Precision:
    """Marks the mediump literals and constructors of one stage's function bodies, line by line."""
    def __init__(self, text):
        self.sym = {}; self.fn = {}; self.sampler = {}
        for m in re.finditer(r'(?:^|[\s(,;])' + QUAL + r'(float|[biu]?vec[234]|int|uint|bool)\s+(\w+)\s*(?=[\[;,)=(])', text, re.M):
            q, t, n = m.groups()
            p = None if t not in FLOATS else 'm' if q in ('mediump', 'lowp') else 'h'
            d = self.fn if text[m.end():m.end() + 1] == '(' else self.sym
            d.setdefault(n, set()).add(p)
        for m in re.finditer(r'uniform\s+' + QUAL + r'sampler\w+\s+(\w+)', text):
            self.sampler.setdefault(m.group(2), set()).add('m' if m.group(1) in ('mediump', 'lowp') else 'h')
    def of(self, d, n): return higher(d[n]) if n in d else None   # declared differently in two variants: the higher one

    def line(self, s):
        self.s = s; self.t = []; p = 0; end = len(s.rstrip())
        while p < end:
            m = TOKEN.match(s, p)
            if not m: raise Fail('token at: ' + s[p:p + 40])
            k = m.lastindex; self.t.append((k, m.group(k), m.start(k))); p = m.end()
        self.i = 0; self.edit = {}; self.wrap = []
        while self.i < len(self.t): self.statement()
        open_, close = {}, {}
        for a, b in self.wrap: open_[a] = open_.get(a, 0) + 1; close[b] = close.get(b, 0) + 1
        out, p = '', 0
        for i, (k, v, a) in enumerate(self.t):
            if i not in self.edit and i not in open_ and i not in close: continue
            out += s[p:a] + 'rs_f(' * open_.get(i, 0) + self.edit.get(i, v) + ')' * close.get(i, 0); p = a + len(v)
        return out + s[p:]

    def peek(self, o=0): return self.t[self.i + o][1] if self.i + o < len(self.t) else None
    def take(self, v=None):
        x = self.peek()
        if x is None or (v is not None and x != v): raise Fail('expected %s, got %s in: %s' % (v, x, self.s.strip()))
        self.i += 1; return x

    def statement(self):
        x = self.peek()
        if x in ('{', '}', ';', ':', ')', 'else', 'break', 'continue', 'discard', 'default', 'do'): self.i += 1; return
        if x == 'for':
            # an int loop: nothing in its head has a precision
            self.i += 1; self.take('('); d = 1
            while d: v = self.take(); d += (v == '(') - (v == ')')
            return
        if x in ('if', 'while', 'switch'):
            self.i += 1; self.take('('); self.settle(self.comma(), None); self.take(')'); return
        if x == 'case': self.i += 1; self.settle(self.expr(), None); return
        if x == 'return':
            self.i += 1
            if self.peek() != ';': self.settle(self.comma(), None)
            return
        q = None
        if x in ('highp', 'mediump', 'lowp', 'const'):
            q = x; self.i += 1; x = self.peek()
        if self.t[self.i][0] == 3 and self.i + 1 < len(self.t) and self.t[self.i + 1][0] == 3:
            t = self.take(); n = self.take(); want = self.of(self.sym, n) if t in FLOATS else None
            if self.peek() == '[':
                self.i += 1; self.settle(self.comma(), None); self.take(']')
            if self.peek() == '=': self.i += 1; e = self.expr(); self.settle(e, higher((want, e.prec)))
            return
        n = self.comma(); self.settle(n, None)

    # ---- grammar (precedence climbing); every node knows the precision GLSL gives it, None for literals and integers
    def comma(self):
        n = self.expr()
        while self.peek() == ',': self.i += 1; n = Node('comma', None, (n, self.expr()))
        return n
    def expr(self):
        a = self.ternary()
        if self.peek() in ('=', '+=', '-=', '*=', '/=', '%=', '&=', '|=', '^=', '<<=', '>>='):
            self.i += 1; b = self.expr(); return Node('assign', a.prec, (a, b))
        return a
    def ternary(self):
        c = self.binary(0)
        if self.peek() == '?':
            self.i += 1; a = self.expr(); self.take(':'); b = self.expr()
            return Node('?', higher((a.prec, b.prec)), (c, a, b))
        return c
    def binary(self, l):
        if l == len(BINARY): return self.unary()
        a = self.binary(l + 1)
        while self.peek() in BINARY[l] and self.t[self.i][0] == 4:
            o = self.take(); b = self.binary(l + 1)
            p = higher((a.prec, b.prec))
            a = Node('cmp', None, (a, b)) if o in BOOL_OPS else Node('op', p, (a, b))
        return a
    def unary(self):
        if self.peek() in ('-', '+', '!', '~', '++', '--'):
            o = self.take(); a = self.unary(); return Node('op', a.prec, (a,)) if o != '!' else Node('cmp', None, (a,))
        return self.postfix()
    def postfix(self):
        k, v, _ = self.t[self.i] if self.i < len(self.t) else (0, None, 0); at = self.i
        if v == '(':
            self.i += 1; n = self.comma(); self.take(')'); n = Node('op', n.prec, (n,))
        elif k == 1: self.i += 1; n = Node('lit', None, (), at)
        elif k == 2: self.i += 1; n = Node('int')
        elif k == 3:
            self.i += 1
            if self.peek() == '(' : n = self.callnode(v, at)
            else: n = Node('id', 'h' if v.startswith('gl_') and v not in ('gl_VertexID', 'gl_InstanceID') else self.of(self.sym, v), (), at)
        else: raise Fail('expression: ' + self.s.strip())
        while self.peek() in ('[', '.', '++', '--'):
            o = self.take()
            if o == '[': j = self.comma(); self.take(']'); n = Node('index', n.prec, (n, j), (at, self.i - 1))
            elif o == '.':
                f = self.take()
                n = Node('field', n.prec if re.match(r'[xyzwrgbastpq]{1,4}$', f) else self.of(self.sym, f), (n,), (at, self.i - 1))
        return n
    def callnode(self, name, at):
        self.take('('); a = []
        while self.peek() != ')':
            a.append(self.expr())
            if self.peek() == ',': self.i += 1
        self.take(')')
        if name in FLOATS: return Node('ctor', higher(x.prec for x in a), a, at)
        if name in SCALARS or name in TYPEMAP: return Node('other', None, a)
        if name.startswith(('texture', 'texelFetch')):
            smp = self.t[at + 2][1]
            return Node('other', None if name == 'textureSize' else self.of(self.sampler, smp) or 'h', a, (at, self.i - 1))
        if name in TO_HIGH: return Node('other', 'h', a)
        if name.startswith(('floatBitsTo', 'lessThan', 'greaterThan', 'equal', 'notEqual')): return Node('cmp', None, a)
        if name in self.fn: return Node('other', self.of(self.fn, name), a, (at, self.i - 1))
        return Node('dot' if name == 'dot' else 'op', higher(x.prec for x in a), a, at)      # built-in function: the highest of its arguments

    def settle(self, n, want):
        """want: the precision of the statement n belongs to ('m', 'h'), None where nothing asks for one"""
        k = n.kind
        if k == 'lit':
            if want == 'm': self.edit[n.tok] = 'mfloat(%s)' % self.t[n.tok][1]
        elif k in ('id', 'field', 'index'):
            if k == 'index': self.settle(n.kids[1], None)
            base = n
            while base.kind in ('field', 'index'): base = base.kids[0]
            if base.kind == 'other': self.settle(base, None)
            elif base.kind != 'id': self.settle(base, want); return      # (a + b).x, lessThan(a, b).xy
            if want == 'h' and n.prec == 'm': self.wrap.append(n.tok if isinstance(n.tok, tuple) else (n.tok, n.tok))
        elif k == 'ctor':
            p = higher((n.prec, want))
            if p == 'm': self.edit[n.tok] = 'm' + self.t[n.tok][1]
            for x in n.kids:
                if x.kind != 'lit': self.settle(x, p)
        elif k in ('op', '?'):
            p = higher((n.prec, want)); kids = n.kids
            if k == '?': self.settle(kids[0], None); kids = kids[1:]
            for x in kids: self.settle(x, p)
        elif k in ('cmp', 'dot'):
            p = higher(x.prec for x in n.kids)
            for x in n.kids: self.settle(x, p)
        elif k == 'assign':
            self.settle(n.kids[0], None)
            self.settle(n.kids[1], higher((n.prec, n.kids[1].prec)))
        else:
            for x in n.kids: self.settle(x, x.prec)
            if want == 'h' and n.prec == 'm' and n.tok: self.wrap.append(n.tok)      # a texture read by itself

POSITION_WRITE = re.compile(r'\s*gl_Position(?:\.\w*[xy]\w*)?\s*=')
def sources(lines, at):
    """The names an assignment depends on, found by reading upwards; coming out of an #else or #elif, the branches it excludes are skipped."""
    names = set(re.findall(r'[A-Za-z_]\w*', lines[at].split('=', 1)[1])); nested = 0; skip = False
    for l in reversed(lines[:at]):
        d = re.match(r'\s*#\s*(if|ifdef|ifndef|elif|else|endif)\b', l)
        if d:
            if d.group(1) == 'endif': nested += 1
            elif nested == 0: skip = d.group(1)[0] != 'i'
            elif d.group(1)[0] == 'i': nested -= 1
            continue
        m = None if skip else re.match(r'\s*(\w+)(?:\.\w+)?(?:\[[^\]]*\])?\s*=(?!=)\s*(.*);$', l)
        if m and m.group(1) in names: names.update(re.findall(r'[A-Za-z_]\w*', m.group(2)))
    return names

def find_close(s, i, open_ch='(', close_ch=')'):
    """s[i] == open_ch; returns index of the matching close."""
    d = 0
    for k in range(i, len(s)):
        c = s[k]
        if c == open_ch: d += 1
        elif c == close_ch:
            d -= 1
            if d == 0: return k
    raise Fail('unbalanced %s in: %s' % (open_ch, s[:120]))

def split_args(s):
    out, d, cur = [], 0, ''
    for c in s:
        if c in '([': d += 1
        elif c in ')]': d -= 1
        if c == ',' and d == 0: out.append(cur.strip()); cur = ''
        else: cur += c
    if cur.strip(): out.append(cur.strip())
    return out

class Stage:
    def __init__(self, kind, text, prog, line0=1):
        self.kind, self.text, self.prog, self.line0, self.at = kind, text, prog, line0, None
        self.ins, self.outs = {}, {}          # name -> (hlsl type, flat)
        self.samplers = {}                    # name -> glsl sampler type
        self.images = {}                      # name -> hlsl element type
        self.ssbo = {}                        # member name -> buffer name
        self.builtins = set()
        self.clip = False                     # a vertex stage that uses one of CLIP_MATRICES
        self.ioprec = {}                      # stage input / output -> set of 'is mediump' over the variants
        self.precision = Precision(text)
        self.sites = []; self.site_lines = []; self.inline = set()     # reads whose sampler state is not the texture's own

    # ---- expressions -----------------------------------------------------------------------------------------
    def expr(self, s):
        s = self.precision.line(s)
        s = re.sub(r'\b(mediump|lowp)\s+(float|vec[234])\b', r'm\2', s)      # a declaration inside a body
        s = re.sub(r'\b(highp|mediump|lowp)\s+', '', s)
        s = self.calls(s)
        s = self.matrices(s)
        for m, b in self.ssbo.items(): s = re.sub(r'\b%s\s*\[' % re.escape(m), b + '[', s)
        s = re.sub(r'\b([biu]?)vec([234])\b', lambda m: {'': 'float', 'i': 'int', 'u': 'uint', 'b': 'bool'}[m.group(1)] + m.group(2), s)
        s = re.sub(r'\bmvec([234])\b', r'min16float\1', s); s = re.sub(r'\bmfloat\b', 'min16float', s)
        for g in re.findall(r'\bgl_\w+', s):
            if g not in ('gl_Position', 'gl_VertexID', 'gl_InstanceID', 'gl_FragCoord', 'gl_FragDepth'): raise Fail('builtin ' + g)
            self.builtins.add(g)
        return s

    def calls(self, s):
        """Rewrites constructors, renamed builtins and texture functions, innermost arguments first."""
        out, i = '', 0
        pat = re.compile(r'\b([A-Za-z_]\w*)\s*\(')
        while True:
            m = pat.search(s, i)
            if not m: return out + s[i:]
            name = m.group(1); op = m.end() - 1
            if i < m.start() and s[m.start() - 1] == '.': name = '.' + name   # method-like (not in GLSL, but be safe)
            cl = find_close(s, op)
            args = split_args(self.calls(s[op + 1:cl]))
            out += s[i:m.start()] + self.call(name, args)
            i = cl + 1

    def call(self, name, a):
        j = ', '.join(a)
        if name in CTORS:
            t = CTORS[name]
            if len(a) == 1: return '((%s)(%s))' % (t, a[0])
            return '%s(%s)' % (t, j)
        if name in RENAME: return '%s(%s)' % (RENAME[name], j)
        if name == 'atan' and len(a) == 2: return 'atan2(%s)' % j
        if name in ('texture', 'textureLod', 'texelFetch', 'textureGather', 'textureGrad', 'textureProj', 'textureOffset', 'textureLodOffset', 'texelFetchOffset', 'textureSize'):
            return self.tex(name, a)
        if name == 'imageStore':
            t = a[0]; v = a[2]
            el = self.images.get(t)
            if not el: raise Fail('imageStore on unknown image ' + t)
            return '%s[%s] = (%s)%s' % (t, a[1], el, ('(%s).x' % v) if el == 'float' else v)
        if name in ('texture2D', 'texture2DLodEXT', 'textureCube', 'shadow2D', 'texture2DProj'): raise Fail('old texture function ' + name)
        if name not in SAME and name not in self.precision.fn: raise Fail('unknown function ' + name)
        return '%s(%s)' % (name, j)

    def tex(self, fn, a):
        s = a[0]
        if s not in self.samplers: raise Fail('%s on unknown sampler %s' % (fn, s))
        smp = self.sampler_name(s) if fn not in ('texelFetch',) else None
        if fn == 'texture':
            if len(a) == 2: return 'rs_tex(%s, %s, %s)' % (s, smp, a[1])
            if len(a) == 3: return 'rs_texb(%s, %s, %s, %s)' % (s, smp, a[1], a[2])
        if fn == 'textureLod' and len(a) == 3: return 'rs_texl(%s, %s, %s, %s)' % (s, smp, a[1], a[2])
        if fn == 'texelFetch' and len(a) == 3: return 'rs_fetch(%s, %s, %s)' % (s, a[1], a[2])
        if fn == 'textureGather':
            comp = a[2] if len(a) > 2 else '0'
            if comp not in ('0', '1', '2', '3'): raise Fail('textureGather component ' + comp)
            return 'rs_gather%s(%s, %s, %s)' % (comp, s, smp, a[1])
        raise Fail('texture function %s(%d args)' % (fn, len(a)))

    def sampler_name(self, s):
        """The sampler of one read. samplers.tsv knows what the game's program uses; for a shader it does not list, the
        source of a full-screen pass is read with a linear clamp sampler (CLAMPED)."""
        if self.prog.samplers is None:
            state = 'sampler_LinearClamp' if self.prog.screen and s in CLAMPED else 'own'
        else:
            key = (self.kind[0].upper(), s); state = self.prog.samplers.get(key, 'own')
            if key in self.prog.samplers: self.prog.used.add(key)
            elif s in CLAMPED: raise Fail('samplers.tsv lists this shader, but not %s in this pass (made for another version of the game?)' % s)
        if isinstance(state, dict):
            # the game reads this texture in two ways, by keyword or by place: settled once the whole stage is converted
            self.sites.append((s, state)); return 'rs_site%d' % (len(self.sites) - 1)
        if state == 'own': return 'sampler' + s
        self.inline.add(state); return state

    def settle_sites(self):
        """rs_siteN -> the state it has in every variant. The table has, for each keyword set, the states of the reads in
        program order; the reads of a variant are the sites left by its #if lines."""
        if not self.sites: return
        got = [{} for _ in self.sites]
        for tex, table in {n: t for n, t in self.sites}.items():
            for kws, states in table.items():
                seq = [i for i in active_sites(self.body, set(kws)) if self.sites[i][0] == tex]
                for k in kws:
                    if k not in self.prog.keywords: raise Fail('samplers.tsv: %s is no keyword of this pass (made for another version of the game?)' % k)
                if len(seq) != len(states): raise Fail('%s: %d reads with keywords %s, samplers.tsv has %d (made for another version of the shader?)' % (tex, len(seq), '+'.join(kws) or 'none', len(states)))
                for i, st in zip(seq, states): got[i][kws] = st
        L = []
        for i, g in enumerate(got):
            vals = sorted(set(g.values()))
            if not vals: raise Fail('a read of %s that no variant in samplers.tsv reaches (made for another version of the game?)' % self.sites[i][0])
            self.inline.update(v for v in vals if v != 'own')
            name = lambda v: 'sampler' + self.sites[i][0] if v == 'own' else v
            if len(vals) == 1: L.append('#define rs_site%d %s' % (i, name(vals[0]))); continue
            for kw in sorted(set().union(*g)):
                on = {v for k, v in g.items() if kw in k}; off = {v for k, v in g.items() if kw not in k}
                if len(on) == 1 and len(off) == 1: break
            else: raise Fail('sampler of a read of %s depends on several keywords' % self.sites[i][0])
            L += ['#if defined(%s)' % kw, '#define rs_site%d %s' % (i, name(on.pop())), '#else', '#define rs_site%d %s' % (i, name(off.pop())), '#endif']
        self.site_lines = L

    def matrices(self, s):
        """hlslcc_mtx4x4NAME[k] holds column k of matrix NAME; Unity binds the matrix itself by NAME."""
        out, i = '', 0
        pat = re.compile(r'hlslcc_mtx4x4(\w+)\s*\[')
        while True:
            m = pat.search(s, i)
            if not m: return out + s[i:]
            name = m.group(1); ob = m.end() - 1; cb = find_close(s, ob, '[', ']'); k = s[ob + 1:cb].strip()
            pre = s[i:m.start()]
            if pre.endswith('.'):
                # member of a struct (instancing arrays): take the whole base expression in front of the dot
                j = len(pre) - 1; d = 0
                while j > 0:
                    c = pre[j - 1]
                    if c == ']': d += 1
                    elif c == '[': d -= 1
                    elif d == 0 and not (c.isalnum() or c in '_.'): break
                    j -= 1
                base = pre[j:]
                out += pre[:j] + 'transpose(%s%s)[%s]' % (base, name, k)
            else:
                n = self.prog.matsize.get(name, 4)
                if n == 4 and self.kind == 'vertex' and name in CLIP_MATRICES and self.prog.gl_depth: self.clip = True; out += pre + 'rs_clip(transpose(%s)[%s])' % (name, k)
                elif n == 4: out += pre + 'transpose(%s)[%s]' % (name, k)
                else: out += pre + 'transpose(%s[(%s) / 4])[(%s) %% 4]' % (name, k, k)
            i = cb + 1

    # ---- declarations ---------------------------------------------------------------------------------------
    def decl_type(self, t, name, dims, qual=None):
        """A declaration of `t name[dims]` (GLSL types); returns HLSL text without the semicolon."""
        if name.startswith('hlslcc_mtx4x4'):
            real = name[len('hlslcc_mtx4x4'):]
            n = int(dims) if dims and dims.isdigit() else None
            if t != 'vec4' or n is None or n % 4: raise Fail('matrix array %s %s[%s]' % (t, name, dims))
            self.prog.matsize[real] = n
            return '%sfloat4x4 %s%s' % ('min16' if qual in ('mediump', 'lowp') else '', real, '' if n == 4 else '[%d]' % (n // 4))
        ht = hlsl_type(t, qual) or t
        return '%s %s%s' % (ht, name, '[%s]' % dims if dims is not None else '')

    def convert(self):
        text = self.text
        # `sampler2DShadow hlslcc_zcmpNAME` is HLSLcc's second declaration of the texture NAME, for reads with comparison;
        # Unity only knows NAME.
        for n in sorted(set(re.findall(r'\bhlslcc_zcmp(\w+)', text))):
            if re.search(r'\b(?:texture\w*|texelFetch)\(\s*%s\b' % n, text): raise Fail(n + ' is read with and without comparison')
            text = re.sub(r'^[^\n]*\buniform\b[^\n]*\bsampler\w+\s+%s\s*;$' % n, '', text, flags=re.M)
            text = re.sub(r'\bhlslcc_zcmp%s\b' % n, n, text)
        # storage buffers (procedural instancing): `buffer NAME { TYPE MEMBER[]; };` -> StructuredBuffer<TYPE> NAME
        def ssbo(m):
            self.ssbo[m.group(3)] = m.group(1)
            return 'RS_SSBO %s %s' % (m.group(2), m.group(1)) + '\n' * m.group(0).count('\n')      # keeps the line numbers
        text = re.sub(r'layout\(std430[^)]*\)\s+(?:readonly\s+)?buffer\s+(\w+)\s*\{\s*\n\s*(\w+)\s+(\w+)\[\]\s*;\s*\n\s*\};', ssbo, text)
        out = []
        stack = []            # ['static', value, taken] | ['dyn', infunc at #if, pending at #if]
        def live(frames): return all(e[0] == 'dyn' or e[1] for e in frames)
        infunc = False; pending = False
        infunc = False; pending = False
        for number, raw in enumerate(text.split('\n')):
            self.at = self.line0 + number
            line = raw.rstrip(); st = line.strip()
            # ---- preprocessor (anywhere)
            if st.startswith('#'):
                m = re.match(r'#\s*(if|ifdef|ifndef|elif|else|endif)\b\s*(.*)$', st)
                if m:
                    d, arg = m.group(1), m.group(2).strip()
                    for w in re.findall(r'[A-Za-z_]\w*', arg):
                        if w not in self.prog.macros and w not in STATIC_MACROS and w != 'defined': raise Fail('#%s %s: %s is no keyword of this pass' % (d, arg, w))
                    if d in ('if', 'ifdef', 'ifndef'):
                        if arg in STATIC_MACROS:
                            v = STATIC_MACROS[arg] if d != 'ifndef' else not STATIC_MACROS[arg]
                            stack.append(['static', v, v]); continue
                        if live(stack): out.append(st)
                        stack.append(['dyn', infunc, pending]); continue
                    if not stack: raise Fail('stray ' + st)
                    top = stack[-1]
                    if top[0] == 'static':
                        if d == 'else': top[1] = not top[2]; continue
                        if d == 'endif': stack.pop(); continue
                        raise Fail('#elif on a static macro')
                    if d == 'endif':
                        stack.pop()
                        if live(stack): out.append(st)
                        continue
                    if live(stack[:-1]): out.append(st)
                    infunc, pending = top[1], top[2]   # every branch starts where the #if started
                    continue
                if not live(stack): continue
                if re.match(r'#\s*(version|extension)\b', st): continue
                if re.match(r'#\s*define\s+(HLSLCC_ENABLE_UNIFORM_BUFFERS|UNITY_UNIFORM|UNITY_SUPPORTS_UNIFORM_LOCATION|UNITY_LOCATION|UNITY_BINDING)\b', st): continue
                if re.match(r'#\s*(define|undef)\b', st): out.append(st); continue
                raise Fail('preprocessor line ' + st)
            if not live(stack) or not st: continue
            # ---- function bodies: HLSLcc writes the closing brace in column 0
            if infunc:
                if line == '}': out.append('}'); infunc = False; self.has_main = True
                else:
                    if self.kind == 'vertex' and self.prog.screen and number in self.prog.matrix_writes: out.append('#define RS_MATRIX 1')
                    out.append(self.expr(line))
                continue
            if pending:
                if st != '{': raise Fail('expected { after a function header, got ' + st)
                out.append('{'); infunc = True; pending = False; continue
            m = re.match(r'precision\s+(\w+)\s+(\w+)\s*;', st)
            if m:
                if m.group(2) == 'float' and m.group(1) != 'highp': raise Fail('default precision ' + st)
                continue
            m = re.match(r'RS_SSBO (\w+) (\w+)$', st)
            if m: out.append('StructuredBuffer<%s> %s;' % m.groups()); continue
            if st in ('};', '}'): out.append('};'); continue
            m = re.match(r'(?:UNITY_BINDING\(\d+\)\s+)?uniform\s+(\w+)\s*\{$', st)
            if m: out.append('cbuffer %s {' % m.group(1)); continue
            m = re.match(r'struct\s+(\w+)\s*\{$', st)
            if m: out.append('struct %s {' % m.group(1)); continue
            # samplers and images
            m = re.match(r'(?:UNITY_LOCATION\(\d+\)\s+)?uniform\s+' + QUAL + r'(sampler\w+)\s+(\w+)\s*;$', st)
            if m:
                q, t, n = m.groups()
                if t not in SAMPLERS: raise Fail('sampler type ' + t)
                self.samplers[n] = t; tt, ss = SAMPLERS[t]
                if q in ('mediump', 'lowp') and '<' not in tt and not t.endswith('Shadow'): tt += '<min16float4>'
                out.append('%s %s;' % (tt, n) + (' %s sampler%s;' % (ss, n) if ss else '')); continue
            m = re.match(r'(?:writeonly\s+)?layout\(binding\s*=\s*(\d+),\s*(\w+)\)\s+(?:(?:highp|mediump|lowp)\s+)?uniform\s+image2D\s+(\w+)\s*;$', st)
            if m:
                b, fmt, n = m.groups()
                el = {'r32f': 'float', 'rgba32f': 'float4', 'rgba16f': 'float4', 'rgba8': 'float4'}.get(fmt)
                if not el: raise Fail('image format ' + fmt)
                self.images[n] = el; out.append('RWTexture2D<%s> %s : register(u%s);' % (el, n, b)); continue
            # loose uniforms
            m = re.match(r'uniform\s+' + QUAL + r'(\w+)\s+(\w+)\s*(?:\[\s*(\w+)\s*\])?\s*;$', st)
            if m: out.append(self.decl_type(m.group(2), m.group(3), m.group(4), m.group(1)) + ';'); continue
            # stage inputs and outputs
            m = re.match(r'(?:layout\(location\s*=\s*\d+\)\s*)?(flat\s+)?(in|out)\s+' + QUAL + r'(\w+)\s+(\w+)\s*;$', st)
            if m:
                flat, io, q, t, n = m.groups()
                ht = TYPEMAP.get(t, SCALARS.get(t))
                if not ht: raise Fail('in/out type ' + t)
                d = self.ins if io == 'in' else self.outs
                d.setdefault(n, [set(), bool(flat)])[0].add(ht)
                self.ioprec.setdefault(n, set()).add(q in ('mediump', 'lowp'))
                out.append('static %s %s;' % (hlsl_type(t, q), n)); out.append('#define RS_DECL_%s 1' % n); continue
            # members (indented: cbuffer and struct members) and globals (column 0)
            m2 = re.match(r'(\w+)\[(\d+)\]\s+(\w+)\s*;$', st)        # GLSL `uint[14] value;`
            if m2 and line.startswith('\t'): out.append('\t%s %s[%s];' % (TYPEMAP.get(m2.group(1), m2.group(1)), m2.group(3), m2.group(2))); continue
            m = re.match(r'(?:UNITY_UNIFORM\s+)?' + QUAL + r'(\w+)\s+(\w+)\s*(?:\[\s*(\w*)\s*\])?\s*;$', st)
            if m and line[:1] in ('\t', ' '):
                out.append('\t' + self.decl_type(m.group(2), m.group(3), m.group(4), m.group(1)) + ';'); continue
            if m and (m.group(2) in TYPEMAP or m.group(2) in SCALARS) and not st.startswith('UNITY_UNIFORM'):
                out.append('static ' + self.decl_type(m.group(2), m.group(3), m.group(4), m.group(1)) + ';'); continue
            # functions
            m = re.match(QUAL + r'(\w+)\s+(\w+)\s*\(([^)]*)\)\s*(\{?)(.*)$', st)
            if m and (m.group(2) in TYPEMAP or m.group(2) in SCALARS or m.group(2) == 'void'):
                rq, rt, fn, params, brace, rest = m.groups()
                oneline = None
                if brace and rest.strip():
                    if not rest.rstrip().endswith('}'): raise Fail('function line ' + st)
                    oneline = rest.rstrip()[:-1]
                if fn == 'main':
                    if params.strip() not in ('', 'void'): raise Fail('main with parameters')
                    head = 'void rs_main()'
                else:
                    ps = []
                    for p in split_args(params):
                        pm = re.match(r'(?:(in|out|inout)\s+)?' + QUAL + r'(\w+)\s+(\w+)$', p.strip())
                        if not pm: raise Fail('parameter ' + p)
                        ps.append(('%s ' % pm.group(1) if pm.group(1) in ('out', 'inout') else '') + (hlsl_type(pm.group(3), pm.group(2)) or pm.group(3)) + ' ' + pm.group(4))
                    head = '%s %s(%s)' % (hlsl_type(rt, rq) or rt, fn, ', '.join(ps))
                if oneline is not None: out.append(head + ' { ' + self.expr(oneline) + ' }')
                elif brace: out.append(head + ' {'); infunc = True
                else: out.append(head); pending = True
                continue
            raise Fail('unknown line: ' + st)
        self.at = None
        if stack: raise Fail('unclosed #if')
        if infunc or pending: raise Fail('unclosed function')
        self.body = out
        self.settle_sites()

    def io_type(self, t, n):
        return 'min16' + t if t.startswith('float') and self.ioprec.get(n) == {True} else t

    # ---- entry point -----------------------------------------------------------------------------------------
    def entry(self):
        L = []
        # A variant that never assigns gl_FragDepth must not have a depth output: Metal cannot create a pass that draws
        # into a target without a depth attachment when its fragment stage writes depth, and nothing is drawn (URP's
        # CopyDepth writes colour or depth by keyword; 2026-12-15: _CameraDepthTexture stayed empty, so everything that
        # reads the scene depth saw the far plane). The define goes before each assignment, inside whatever #if the
        # assignment is in, so the wrapper below follows the variant.
        if self.kind != 'vertex' and 'gl_FragDepth' in self.builtins:
            marked = []
            for line in self.body:
                if re.search(r'\bgl_FragDepth\s*=(?!=)', line): marked += ['#ifndef RS_DECL_gl_FragDepth', '#define RS_DECL_gl_FragDepth 1', '#endif']
                marked.append(line)
            self.body = marked
        for n in sorted(self.inline): L.append('SamplerState %s;' % n)
        L += self.site_lines
        if self.clip:
            L += ['static bool rs_gldepth;', '#if defined(UNITY_REVERSED_Z) || defined(SHADER_API_METAL) || defined(SHADER_API_D3D11) || defined(SHADER_API_VULKAN)',
                  'float4 rs_clip(float4 c) { return rs_gldepth ? float4(c.xy, c.w - 2.0 * c.z, c.w) : c; }', '#else', 'float4 rs_clip(float4 c) { return c; }', '#endif']
        for g in sorted(self.builtins):
            L.append('static %s %s;' % ({'gl_Position': 'float4', 'gl_FragCoord': 'float4', 'gl_FragDepth': 'float', 'gl_VertexID': 'int', 'gl_InstanceID': 'int'}[g], g))
        self.globals = L
        W = []
        if self.kind == 'vertex':
            W.append('struct rs_VIn {')
            for n, (ts, f) in sorted(self.ins.items()):
                t = widest(ts, n)
                m = re.match(r'in_([A-Z]+?)(\d*)$', n)
                if not m: raise Fail('vertex input ' + n)
                sem = 'TEXCOORD' + m.group(2) if m.group(1) == 'TEXCOORD' else VERT_IN.get(m.group(1))
                if not sem: raise Fail('vertex input semantic ' + n)
                if m.group(1) in ('COLOR', 'BLENDWEIGHTS', 'BLENDINDICES', 'NORMAL', 'TANGENT', 'POSITION') and m.group(2) not in ('', '0'): raise Fail('vertex input index ' + n)
                W.append('\t%s %s : %s;' % (self.io_type(t, n), n, sem))
            if 'gl_VertexID' in self.builtins: W.append('\tuint rs_vid : SV_VertexID;')
            if 'gl_InstanceID' in self.builtins: W.append('\tuint rs_iid : SV_InstanceID;')
            W.append('};')
            W.append('struct rs_V2F {\n\tfloat4 gl_Position : SV_POSITION;')
            for n in self.prog.varyings:
                t, f = self.prog.vtype[n]
                W.append('\t%s%s %s : TEXCOORD%d;' % ('nointerpolation ' if f else '', self.prog.vary_type(n), n, self.prog.varyings.index(n)))
            W.append('};')
            W.append('rs_V2F rs_vert(rs_VIn i) {')
            for n in sorted(self.ins): W += guard(n, '\t%s = i.%s;' % (n, n))   # narrower declarations truncate
            if 'gl_VertexID' in self.builtins: W.append('\tgl_VertexID = (int)i.rs_vid;')
            if 'gl_InstanceID' in self.builtins: W.append('\tgl_InstanceID = (int)i.rs_iid;')
            if self.clip:
                # Run twice: for the position with the platform's clip depth, for everything handed to the fragment stage with
                # OpenGL's, which the formulas in the GLSL are made for. What does not depend on clip z is the same in both
                # runs, and the compiler merges it.
                W.append('\trs_gldepth = false; rs_main();\n\trs_V2F o = (rs_V2F)0;\n\to.gl_Position = gl_Position;\n\trs_gldepth = true; rs_main();')
            else: W.append('\trs_main();\n\trs_V2F o = (rs_V2F)0;\n\to.gl_Position = gl_Position;')
            if self.prog.screen:
                # Clip space written by hand for GL: depth -w (near) .. w (far) becomes Unity's reversed depth w .. 0 where
                # UNITY_REVERSED_Z is set, 0 .. w elsewhere; on platforms whose texture rows run top-down the picture is
                # turned over so texture coordinates made for GL still meet the right rows (only with Cull Off: turning
                # it over reverses the winding).
                # Where a script gives the position (a tile of an atlas, a lens flare), the script has already turned it for
                # this platform: the picture stays where it is and the quad's texture coordinates are turned instead. Vertices
                # 0 and 1, 2 and 3 of the quad differ only in height, so they come from a second run with the other one.
                if self.prog.matrix_writes: W.append('#ifndef RS_MATRIX')
                W.append('#if defined(UNITY_REVERSED_Z) || defined(SHADER_API_METAL) || defined(SHADER_API_D3D11) || defined(SHADER_API_VULKAN)')
                W.append('\to.gl_Position.z = (o.gl_Position.w - o.gl_Position.z) * 0.5;')
                if self.prog.placed:
                    if 'gl_VertexID' in self.builtins: W.append('\tgl_VertexID ^= 1; rs_main();')
                elif self.prog.cull_off: W.append('\to.gl_Position.y = -o.gl_Position.y;')
                W.append('#endif')
                if self.prog.matrix_writes: W.append('#endif')
            for n in self.prog.varyings:
                if n in self.outs: W += guard(n, '\to.%s = rs_pad(%s);' % (n, n) if len(self.outs[n][0]) > 1 or widest(self.outs[n][0], n) != self.prog.vtype[n][0] else '\to.%s = %s;' % (n, n))
            W.append('\treturn o;\n}')
        else:
            W.append('struct rs_V2F {\n\tfloat4 rs_pos : SV_POSITION;')
            for n in self.prog.varyings:
                t, f = self.prog.vtype[n]
                W.append('\t%s%s %s : TEXCOORD%d;' % ('nointerpolation ' if f else '', self.prog.vary_type(n), n, self.prog.varyings.index(n)))
            W.append('};')
            targets = sorted(n for n in self.outs)
            W.append('struct rs_FOut {')
            for n in targets:
                m = re.match(r'SV_(?:Target|TARGET)(\d)$', n)
                if not m: raise Fail('fragment output ' + n)
                W += guard(n, '\t%s %s : SV_Target%s;' % (self.io_type(widest(self.outs[n][0], n), n), n, m.group(1)))
            if 'gl_FragDepth' in self.builtins: W += guard('gl_FragDepth', '\tfloat rs_depth : SV_Depth;')
            W.append('};')
            W.append('rs_FOut rs_frag(rs_V2F i) {')
            for n in self.prog.varyings:
                if n in self.ins: W += guard(n, '\t%s = i.%s;' % (n, n))
            if 'gl_FragCoord' in self.builtins: W.append('\tgl_FragCoord = float4(i.rs_pos.xyz, 1.0 / i.rs_pos.w);   // GL keeps 1/w there')
            W.append('\trs_main();\n\trs_FOut o = (rs_FOut)0;')
            for n in targets: W += guard(n, '\to.%s = rs_pad(%s);' % (n, n) if len(self.outs[n][0]) > 1 else '\to.%s = %s;' % (n, n))
            if 'gl_FragDepth' in self.builtins: W += guard('gl_FragDepth', '\to.rs_depth = gl_FragDepth;')
            W.append('\treturn o;\n}')
        self.wrapper = W

def active_sites(body, kws):
    """The rs_siteN of a converted stage body in order, with the #if lines decided for one keyword set."""
    out, st = [], []
    def cond(a):
        e = re.sub(r'defined\s*\(\s*(\w+)\s*\)|defined\s+(\w+)', lambda m: ' %s ' % ((m.group(1) or m.group(2)) in kws), a)
        e = e.replace('&&', ' and ').replace('||', ' or ').replace('!', ' not ')
        if re.sub(r'\b(True|False|and|or|not|0|1)\b|[()\s]', '', e): raise Fail('#if ' + a)
        return bool(eval(e, {'__builtins__': {}}))
    for l in body:
        m = re.match(r'#\s*(if|ifdef|ifndef|elif|else|endif)\b\s*(.*)$', l)
        if not m:
            if all(x[0] for x in st): out += [int(i) for i in re.findall(r'\brs_site(\d+)\b', l)]
            continue
        d, a = m.groups()
        if d == 'if': v = cond(a); st.append([v, v])
        elif d == 'ifdef': v = a in kws; st.append([v, v])
        elif d == 'ifndef': v = a not in kws; st.append([v, v])
        elif d == 'elif': v = not st[-1][1] and cond(a); st[-1] = [v, v or st[-1][1]]
        elif d == 'else': st[-1] = [not st[-1][1], True]
        else: st.pop()
    return out

def guard(name, line):
    return ['#ifdef RS_DECL_%s' % name, line, '#endif']

def widest(types, name):
    base = {re.sub(r'\d$', '', t) for t in types}
    if len(base) != 1: raise Fail('%s has types %s' % (name, sorted(types)))
    return max(types, key=lambda t: int(t[-1]) if t[-1].isdigit() else 1)

class Program:
    def vary_type(self, n):
        """half where every variant of both stages says so"""
        t = self.vtype[n][0]
        ps = self.v.ioprec.get(n, set()) | self.f.ioprec.get(n, set())
        return 'min16' + t if t.startswith('float') and ps == {True} else t

    def __init__(self, body, cull_off=True, samplers=None, line0=1):
        self.matsize = {}
        self.used = set()                     # keys of `samplers` that a read asked for
        self.samplers = samplers              # (stage, texture) -> state, from samplers.tsv; None for a shader it does not list
        self.cull_off = cull_off
        lines = body.split('\n')
        self.pragmas = [l for l in lines if l.startswith('#pragma')]
        for p in self.pragmas:
            if not re.match(r'#pragma\s+multi_compile\s', p): raise Fail('pragma ' + p)
        stages = {}; start = {}
        # what an #if may ask for: the pass's keywords and what the program defines itself
        self.keywords = {w for p in self.pragmas for w in p.split()[2:] if w.strip('_')}
        self.macros = self.keywords | set(re.findall(r'^\s*#\s*define\s+(\w+)', body, re.M))
        i = 0
        while i < len(lines):
            m = re.match(r'#ifdef (VERTEX|FRAGMENT)$', lines[i])
            if m:
                d = 1; j = i + 1
                while j < len(lines):
                    if re.match(r'#\s*if', lines[j]): d += 1
                    elif re.match(r'#\s*endif', lines[j]):
                        d -= 1
                        if d == 0: break
                    j += 1
                stages[m.group(1)] = '\n'.join(lines[i + 1:j]); start[m.group(1)] = line0 + i + 1; i = j
            elif lines[i].strip() and not lines[i].startswith('#pragma'): raise Fail('outside the stages: ' + lines[i])
            i += 1
        if set(stages) != {'VERTEX', 'FRAGMENT'}: raise Fail('stages ' + str(sorted(stages)))
        self.v = Stage('vertex', stages['VERTEX'], self, start['VERTEX']); self.f = Stage('fragment', stages['FRAGMENT'], self, start['FRAGMENT'])
        # OpenGL's depth range is built into the formulas that turn clip z into a distance: they need the near and far planes
        # or a fog factor. Elsewhere clip z is passed on as it is (into a matrix the scripts made for this platform, for one).
        # (far - near alone is a length, the same everywhere.)
        near, far = r'_ProjectionParams\.y', r'_ProjectionParams\.z'
        text = re.sub(r'\(-%s\) \+ %s|%s \+ \(-%s\)|%s - %s' % (near, far, far, near, far, near), '', body)
        self.gl_depth = bool(re.search(r'\b_ProjectionParams\.\w*[yzw]|\b\w*(?:FogFactor|FogParams)\b', text))
        # A position that comes from no matrix is clip space written by hand, in GL's convention (full-screen passes). A pass
        # can switch between that and a matrix by keyword: RS_MATRIX marks the variants with one. placed: a script gives it.
        self.screen = self.placed = False; self.matrix_writes = set(); vl = stages['VERTEX'].split('\n')
        for n, l in enumerate(vl):
            if not POSITION_WRITE.match(l): continue
            src = sources(vl, n)
            if any(x.startswith('hlslcc_mtx') for x in src): self.matrix_writes.add(n); continue
            self.screen = True
            if any(x.startswith(('_', 'unity_')) for x in src): self.placed = True
        if self.placed and (self.matrix_writes or 'gl_VertexID' in stages['VERTEX'] and 'uint(gl_VertexID) >> ' not in stages['VERTEX']): raise Fail('a script gives the position, but not of a quad made from vertex numbers')
        # declarations first (matrix sizes are needed by expressions in both stages)
        for st in (self.v, self.f):
            try: st.convert()
            except Fail as e: raise Fail('%s%s stage: %s' % ('line %d, ' % st.at if st.at else '', st.kind, e))
        self.varyings = sorted(n for n in self.v.outs if n != 'gl_Position')
        self.vtype = {}
        for n in self.varyings:
            ts = set(self.v.outs[n][0]) | (set(self.f.ins[n][0]) if n in self.f.ins else set())
            self.vtype[n] = (widest(ts, n), self.v.outs[n][1])
        for n in self.f.ins:
            if n not in self.vtype: raise Fail('fragment input %s not written by the vertex stage' % n)
        self.v.entry(); self.f.entry()

    def hlsl(self):
        L = ['#pragma vertex rs_vert', '#pragma fragment rs_frag', '#pragma target 4.5'] + self.pragmas + [PRELUDE.rstrip()]
        for st, mac in ((self.v, 'SHADER_STAGE_VERTEX'), (self.f, 'SHADER_STAGE_FRAGMENT')):
            L.append('#if defined(%s)' % mac)
            L += st.globals + st.body + st.wrapper
            L.append('#endif')
        return '\n'.join(L)

# Android's external images (the GL_OES_EGL_image_external extension: surfaces of the camera and the video decoder) exist
# in OpenGL ES only. A program written for them has nothing to become on another graphics API, so its file stays as it is:
# no program there, as on any device without the extension.
GLES_ONLY = 'GL_OES_EGL_image_external'

# samplers.tsv, written by mksamplers.py from the game's Android app: which reads use a sampler state written in the shader
# (sampler_LinearClamp, ...) instead of the texture's own. OpenGL ES has no such thing, so the GLSL does not say.
# Without it, or with one that does not fit the shaders, the picture would be wrong without a word: both stop the build.
STATE = re.compile(r'own|sampler_(Point|Linear|Trilinear)(Clamp|Repeat|Mirror|MirrorOnce)$')
TABLE_FILE = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'samplers.tsv')
def load_samplers(path):
    """shader -> {'passes': [per subshader], (subshader, pass): {(stage, texture): state or {keywords: [states]}}}"""
    if not os.path.isfile(path): raise Fail(path + ' is missing')
    t = {}
    for n, l in enumerate(open(path, encoding='utf-8'), 1):
        l = l.rstrip('\n')
        if not l or l.startswith('#'): continue
        c = l.split('\t')
        try:
            if len(c) == 3 and c[1] == 'passes': t.setdefault(c[0], {})['passes'] = [int(x) for x in c[2].split(',')]; continue
            shader, sub, pas, stage, tex, state = c; place = int(sub), int(pas)
            if stage not in ('V', 'F'): raise ValueError('stage ' + stage)
            if '=' in state: state = {tuple(k for k in v.split('=')[0].split('+') if k): v.split('=')[1].split(',') for v in state.split(';')}
            for x in ([state] if isinstance(state, str) else [y for z in state.values() for y in z]):
                if not STATE.match(x): raise ValueError('sampler ' + x)
            rows = t.setdefault(shader, {}).setdefault(place, {})
            if rows.get((stage, tex), state) != state: raise ValueError('two different lines for one texture')
            rows[(stage, tex)] = state
        except ValueError as e: raise Fail('samplers.tsv line %d: %s' % (n, e))
    if not t: raise Fail(path + ' has no lines')
    return t
_table = None
def sampler_table():
    global _table
    if _table is None: _table = load_samplers(TABLE_FILE)
    return _table

class Skip(Exception): pass

def convert_file(text):
    if GLES_ONLY in text: raise Skip('uses ' + GLES_ONLY + ' (OpenGL ES only), left as it is')
    name = re.search(r'^\s*Shader\s+"([^"]+)"', text, re.M)
    known = sampler_table().get(name.group(1)) if name else None
    used = set()
    def place(p):
        """(subshader, pass) of the program at p, counted as Unity does: UsePass and GrabPass are passes too"""
        subs = [m.start() for m in re.finditer(r'^\s*SubShader\b', text[:p], re.M)]
        return len(subs) - 1, len(re.findall(r'^\s*(?:Pass\s*\{|UsePass\b|GrabPass\b)', text[subs[-1]:p], re.M)) - 1
    def rep(m):
        # the ShaderLab state of the pass this program belongs to (read only)
        head = text[text.rfind('Pass {', 0, m.start()):m.start()]
        culls = re.findall(r'^\s*Cull\s+(\w+)', head, re.M)
        at = place(m.start()); rows = None if known is None else known.get(at, {})
        try: p = Program(m.group(1), cull_off=bool(culls) and culls[-1] == 'Off', samplers=rows, line0=text.count('\n', 0, m.start(1)) + 1)
        except Fail as e: raise Fail('subshader %d, pass %d, %s' % (at + (e,)))
        used.update((at, k) for k in p.used)
        return 'HLSLPROGRAM\n' + p.hlsl() + '\nENDHLSL'
    new, n = re.subn(r'GLSLPROGRAM\n(.*?)\nENDGLSL', rep, text, flags=re.S)
    if not n: raise Fail('no GLSLPROGRAM')
    if known is not None:
        stale = 'samplers.tsv does not fit this shader (made for another version of the game?): '
        subs = re.split(r'^\s*SubShader\b', text, flags=re.M)[1:]; count = [len(re.findall(r'^\s*(?:Pass\s*\{|UsePass\b|GrabPass\b)', x, re.M)) for x in subs]
        if known.get('passes', count) != count: raise Fail(stale + '%s passes, the table has %s' % (count, known['passes']))
        for at, rows in known.items():
            for k in (rows if at != 'passes' else ()):
                if (at, k) not in used: raise Fail(stale + 'no read of %s in subshader %d, pass %d' % (k[1], at[0], at[1]))
    return new, n

if __name__ == '__main__':
    def run(f):
        """(text, None), or (None, message)"""
        try: return convert_file(open(f, encoding='utf-8').read())[0], None
        except Fail as e: return None, '%s: %s' % (f, e)
        except (ValueError, IndexError, KeyError, TypeError, AttributeError) as e: return None, '%s: %s: %s' % (f, type(e).__name__, e)
    try: sampler_table()
    except Fail as e: print(e); sys.exit(1)
    if sys.argv[1] == '--inplace':
        files = [l.rstrip('\n') for l in open(sys.argv[2], encoding='utf-8') if l.strip()]
        done, bad, left = {}, [], []
        for f in files:
            try: text, err = run(f)
            except Skip as e: left.append('%s: %s' % (f, e)); continue
            if err: bad.append(err)
            else: done[f] = text
        if bad:
            print('\n'.join(bad)); print('%d of %d shaders cannot be converted; nothing was changed' % (len(bad), len(files))); sys.exit(1)
        for f, text in done.items(): open(f, 'w', encoding='utf-8').write(text)
        if left: print('\n'.join(left))
        print('%d shaders converted to HLSL' % len(done) + (', %d left as GLSL' % len(left) if left else ''))
    elif sys.argv[1] == '--check':
        bad = left = 0
        for f in sys.argv[2:]:
            try: err = run(f)[1]
            except Skip as e: left += 1; print('LEFT %s: %s' % (f, e)); continue
            if err: bad += 1; print('FAIL ' + err)
        print('%d of %d failed' % (bad, len(sys.argv) - 2) + (', %d left as GLSL' % left if left else '')); sys.exit(1 if bad else 0)
    else:
        text, err = run(sys.argv[1])
        if err: print(err); sys.exit(1)
        open(sys.argv[2], 'w', encoding='utf-8').write(text)
